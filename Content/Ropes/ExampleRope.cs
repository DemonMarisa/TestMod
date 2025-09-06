using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using TestMod.Content.Proj.Typeless;
using TestMod.Core.Physics.RopeSystem;

namespace TestMod.Content.Ropes
{
    // 这是一个绳子使用案例
    // 因为绳子不一定要绑定
    public class ExampleRope : BaseRope
    {
        public int Index = -1;
        /// <summary>
        /// 初始化一个Rope实例。
        /// </summary>
        /// <param name="start">绳子的起始位置。</param>
        /// <param name="end">绳子的结束位置。</param>
        /// <param name="segmentCount">绳子包含的段节数量。</param>
        /// <param name="distancePerSegment">每个段节之间的期望距离。</param>
        /// <param name="gravity">施加在绳子上的重力向量。</param>
        /// <param name="settings">控制绳子行为的设置。</param>
        /// <param name="constraintSteps">约束求解的迭代步数（默认为10）。</param>
        /// <param name="movementSpeedDampingCoefficient">速度积分增量的阻尼程度。</param>
        public ExampleRope(Vector2 start, Vector2 end, int segmentCount, float distancePerSegment, Vector2 gravity, RopeSettings settings, int constraintSteps = 10, float movementSpeedDampingCoefficient = 1f, int ProjIndex = -1)
        {
            // 初始化绳子数组
            Segments = new RopeSegment[segmentCount];

            for (int i = 0; i < segmentCount; i++)
            {
                Vector2 segmentPos = Vector2.Lerp(start, end, i / (segmentCount - 1f));
                Segments[i].Position = segmentPos;
                Segments[i].OldPosition = segmentPos + new Vector2(0, -1);
            }

            if (settings.FixedInPlaceIndex >= 0)
                Segments[settings.FixedInPlaceIndex].FixedInPlace = true;

            // 应用一大堆数据
            DistancePerSegment = distancePerSegment;
            Gravity = gravity;
            ConstraintSteps = constraintSteps;

            Settings = settings;
            MovementSpeedDampingCoefficient = movementSpeedDampingCoefficient;

            Index = ProjIndex;
        }
        public float Wave = 0;
        public override void Update()
        {
            
            // Segments[0].FixedInPlace = true;
            Wave += 0.05f;
            Gravity = new Vector2(0, 5);
            float alphaFactor = (float)Math.Sin(Wave) * 1f;
            Gravity = Gravity.RotatedBy(alphaFactor);
            MovementSpeedDampingCoefficient = 0.72f;
            ConstraintSteps = 35;

            if (Main.projectile[Index].active)
                Segments[0].Position = Main.projectile[Index].Center;
            else
                ShouldKill = true;

            // Main.NewText("Gravity  : " + Gravity);
        }
    }
}
