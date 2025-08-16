using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using TestMod.Assets;
using TestMod.Core.Configs;
using TestMod.Core.ParticleSystem;

namespace TestMod.Core.Physics.RopeSystem
{
    public abstract class BaseRope
    {
        #region 基础数据
        /// <summary>
        /// 一个 0-1 的插值因子，用于决定速度积分增量的阻尼程度。
        /// </summary>
        public float MovementSpeedDampingCoefficient { get; set; }

        /// <summary>
        /// 构成此绳子的所有段节（segment）的集合
        /// </summary>
        public RopeSegment[] Segments { get; set; }

        /// <summary>
        /// 控制此绳子行为的一系列设置。
        /// </summary>
        public RopeSettings Settings { get; set; }

        /// <summary>
        /// 绳子中每个段节之间的期望距离。
        /// </summary>
        public float DistancePerSegment { get; set; }

        /// <summary>
        /// 在更新绳子时施加在其上的重力向量。
        /// </summary>
        public Vector2 Gravity { get; set; }

        /// <summary>
        /// 将段节约束到其期望长度时执行的迭代步数。值越高意味着精度越高，但性能越低。
        /// </summary>
        public int ConstraintSteps { get; set; }

        /// <summary>
        /// 一个计时器，当在<see cref="Settings"/>中启用了风力响应时，该计时器会根据风力增加。
        /// </summary>
        public float WindTime { get; set; }

        /// <summary>
        /// 指示此绳子是否应与物块（tiles）发生碰撞
        /// </summary>
        public bool InteractWithTiles => Settings.TileColliderArea is not null;

        /// <summary>
        /// 指示此绳子是否应该被删除
        /// </summary>
        public bool ShouldKill { get; set; }
        #endregion
        #region 生成绳子
        /// <summary>
        /// 在世界内生成粒子
        /// </summary>
        /// <returns></returns>
        public BaseRope Spawn()
        {
            if (Main.netMode == NetmodeID.Server)
                return this;

            // 最多维护1024根绳子
            if (RopeManager.ActiveRope.Count > 1024)
                return this;

            // 用于控制总数的列表
            RopeManager.ActiveRope.Add(this);

            OnSpawn();
            return this;
        }
        public virtual void OnSpawn() { }
        #endregion
        #region 更新绳子
        /// <summary>
        /// 更新此绳子，使其移动。
        /// </summary>
        public void BaseUpdate()
        {
            // 额外要更新的内容，因为如果有修改位置的内容，提前更新会让结果更加准确
            Update();

            // 第一步：更新每个段节的位置 (韦尔莱积分)
            for (var i = 0; i < Segments.Length; i++)
            {
                // 计算基于旧位置和阻尼的运动步长
                // 所以初始化的时候最好给旧位置一定的偏移，避免零向量导致不更新位置
                var movementStep = (Segments[i].Position - Segments[i].OldPosition) * (1f - MovementSpeedDampingCoefficient);
                // 忽略非常小的移动
                if (movementStep.Length() < 0.02f)
                    movementStep = Vector2.Zero;
                // 保存当前位置作为下一帧的旧位置
                Segments[i].OldPosition = Segments[i].Position;
                // 如果段节不是固定的
                if (!Segments[i].FixedInPlace)
                    // 应用运动步长和重力
                    Move(ref Segments[i].Position, movementStep + Gravity);
            }

            // 第二步：应用约束（多次迭代以稳定绳子长度）
            for (var i = 0; i < ConstraintSteps; i++)
                Constrain();

            // 第四步：处理额外响应
            if (Settings.RespondToEntityMovement)
                HandleEntityMovementResponse();// 响应实体（玩家）移动

            // 响应风力
            if (Settings.RespondToWind)
                HandleWindResponse();
        }

        #endregion
        #region 移动的方法

        /// <summary>
        /// 移动一个给定的位置，如果绳子需要，则遵守物块交互规则。
        /// </summary>
        /// <param name="position">要移动的位置向量（引用传递）。</param>
        /// <param name="baseVelocity">要考虑的基础速度。</param>
        public void Move(ref Vector2 position, Vector2 baseVelocity)
        {
            // 只要给碰撞区域填了数值就进行碰撞检测
            if (!InteractWithTiles || Settings.TileColliderArea is null)
            {
                position += baseVelocity;
                return;
            }

            // 如果需要物块交互，则在移动前处理碰撞。
            int width = (int)Settings.TileColliderArea.Value.X;
            int height = (int)Settings.TileColliderArea.Value.Y;
            // 进行无斜坡碰撞检测
            var newVelocity = Collision.noSlopeCollision(position, baseVelocity, width, height + 2, true, true);
            // 再次检测（可能用于修正）
            newVelocity = Collision.noSlopeCollision(position, newVelocity, width, height, true, true);
            var finalVelocity = baseVelocity;
            // 如果在某个方向上检测到碰撞（新速度分量绝对值变小），则将该方向速度清零
            if (Math.Abs(baseVelocity.X) > Math.Abs(newVelocity.X))
                finalVelocity.X = 0f;
            if (Math.Abs(baseVelocity.Y) > Math.Abs(newVelocity.Y))
                finalVelocity.Y = 0f;

            position += finalVelocity;
        }

        #endregion
        #region 绳子约束，对实体和风响应的部分
        /// <summary>
        /// 使绳子对实体（如玩家）的移动做出响应。
        /// </summary>
        public void HandleEntityMovementResponse()
        {
            for (var i = 0; i < Segments.Length; i++)
            {
                ref RopeSegment ropeSegment = ref Segments[i];
                // 跳过固定的段节
                if (ropeSegment.FixedInPlace)
                    continue;

                foreach (var player in Main.ActivePlayers)// 遍历所有活跃玩家
                {
                    // 计算玩家接近程度（0到1插值），距离越近影响越大
                    float playerProximityInterpolant = Utils.GetLerpValue(37f, 10f, player.Distance(ropeSegment.Position), true);
                    // 将玩家的速度按比例（基于距离和绳子质量）添加到段节位置
                    ropeSegment.Position += player.velocity * playerProximityInterpolant / Settings.Mass * 0.16f;
                }
            }
        }

        /// <summary>
        /// 使绳子对风力做出响应。
        /// </summary>
        public void HandleWindResponse()
        {
            // 更新风力计时器（基于当前风速）
            WindTime += Main.windSpeedCurrent / 60f;
            if (MathF.Abs(WindTime) >= 4000f)
                WindTime = 0f;

            // 计算用于视觉效果的风速（带限幅）
            var windSpeed = Math.Clamp(Main.WindForVisuals * 2f, -1.3f, 1.3f);
            // 基于时间和位置计算风浪波形（余弦波）
            var windWave = MathF.Cos(WindTime * 3.42f + Segments[0].Position.Length() * 0.06f);
            // 计算风的作用力向量（主要水平方向）
            var wind = Vector2.UnitX * (windWave + Main.windSpeedCurrent) * -0.2f;

            // 将风力（按风速插值调整并按质量缩放）应用到绳子的最后一个段节
            Segments[^1].Position += wind * Utils.GetLerpValue(0.3f, 0.75f, windSpeed, true) / Settings.Mass;
        }

        public void Constrain()
        {
            // 遍历每一个体节，-1是因为遍历的体节为当前体节与下一个体节，所以要-1避免索引越界
            for (var i = 0; i < Segments.Length - 1; i++)
            {
                // 计算当前两段节间的实际长度
                var segmentLength = Segments[i].Position.Distance(Segments[i + 1].Position);

                // 计算实际长度与理想长度的偏差
                var distanceFromIdealLength = segmentLength - DistancePerSegment;

                // 计算修正力方向（从i+1指向i）和大小（偏差量）
                Vector2 correctiveForce = (Segments[i].Position - Segments[i + 1].Position).SafeNormalize(Vector2.Zero) * distanceFromIdealLength;

                // 检查段节是否固定
                var pinned = Segments[i].FixedInPlace;
                var nextPinned = Segments[i + 1].FixedInPlace;

                // 如果有一个固定，修正力全由另一个承担
                // 如果都自由，则各承担一半
                correctiveForce *= pinned || nextPinned ? 1f : 0.5f;

                // 应用修正力（移动非固定段节）
                if (!pinned)
                    Move(ref Segments[i].Position, -correctiveForce); // 段节i向i+1方向修正

                if (!nextPinned)
                    Move(ref Segments[i + 1].Position, correctiveForce); // 段节i+1向i方向修正
            }
        }
        #endregion
        #region 可继承的方法
        #region 绘制
        public virtual bool PreDraw()
        {
            return true;
        }

        public virtual void Draw()
        {
            if(PreDraw())
            {
                Texture2D whiteBall = TextureRegistry.WhiteCircle.Value;
                Texture2D stick = TextureRegistry.WhiteCube.Value;
                for (var i = 0; i < Segments.Length; i++)
                {
                    Main.spriteBatch.Draw(whiteBall, Segments[i].Position - Main.screenPosition, null, Color.White, 0, whiteBall.Size() / 2, 0.1f, 0, 0f);
                }
                for (var i = 0; i < Segments.Length - 1; i++)
                {
                    float rot = (Segments[i + 1].Position - Segments[i].Position).ToRotation();
                    var segmentLength = Segments[i].Position.Distance(Segments[i + 1].Position);
                    // 长度x4是因为缩放从1f - 0.25f
                    // 这里加的偏移量是为了让演示的更好看一点，可以无视
                    Main.spriteBatch.Draw(stick, Segments[i].Position - Main.screenPosition + new Vector2(2, 2), new Rectangle(0, 0, (int)segmentLength * 4, 16), Color.White, rot, new Vector2(stick.Width / 2, 0), 0.25f, 0, 0f);
                }
            }
        }
        #endregion
        #region 杀死
        public virtual void OnKill()
        {

        }
        #endregion
        #region 除更新本体外的额外更新内容
        public virtual void Update()
        {

        }
        #endregion
        #endregion
    }
}
