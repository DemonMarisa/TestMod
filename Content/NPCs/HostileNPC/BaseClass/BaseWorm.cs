using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TestMod.Content.NPCs.HostileNPC.BaseClass
{
    // 蠕虫类型的枚举，用以区分蠕虫的头、身体和尾段
    #region 枚举
    public enum WormSegmentType
    {
        /// <summary>
        /// 蠕虫的头部，对于任何蠕虫来说，只有一个头部是活跃的
        /// The head segment for the worm.  Only one "head" is considered to be active for any given worm
        /// </summary>
        Head,
        /// <summary>
        /// 蠕虫的身体，跟随它前面的蠕虫段
        /// The body segment.  Follows the segment in front of it
        /// </summary>
        Body,
        /// <summary>
        /// 蠕虫的尾部，与身体段具有相同的AI。
        /// 对于任何蠕虫来说，只有一个尾部是活跃的
        /// The tail segment.  Has the same AI as the body segments.  Only one "tail" is considered to be active for any given worm
        /// </summary>
        Tail
    }
    #endregion
    /// <summary>
    /// 不会分裂的蠕虫基类
    /// 会分裂指像世界吞噬者那样会分裂成多个NPC的敌人
    /// The base class for non-separating Worm enemies.
    /// </summary>
    #region 基类定义
    public abstract class BaseWorm : ModNPC
    {
        #region 基础信息
        // AI数组使用说明：
        // ai[] usage:
        // 确认谁该跟随这个体节
        // ai[0] = "follower" segment, the segment that's following this segment
        // 确认这个体节该跟随哪个体节
        // ai[1] = "following" segment, the segment that this segment is following
        // 在将更改同步到冲突检测时使用
        // localAI[0] = used when syncing changes to collision detection
        // 确认Init()是否被调用，用于初始化
        // localAI[1] = checking if Init() was called

        /// <summary>
        /// 这个NPC属于蠕虫的头部、身体还是尾部
        /// </summary>
        public abstract WormSegmentType SegmentType { get; }

        /// <summary>
        /// NPC的最大移动速度
        /// </summary>
        public float MoveSpeed { get; set; }

        /// <summary>
        /// NPC的加速度
        /// </summary>
        public float Acceleration { get; set; }

        /// <summary>
        /// 获取蠕虫头部的NPC实例。
        /// reallife用于确认这个NPC是哪个NPC的部件
        /// 伤害集中： 当玩家攻击这个设置了 realLife 的 NPC 部件时，造成的伤害不会减少这个部件自身的 life 值。相反，伤害会直接作用到 realLife 指向的那个目标 NPC 的 life 值上。
        /// 生命同步： 所有设置了相同 realLife 值的部件 NPC，以及那个被指向的目标 NPC 本身，共享同一个生命值池（即目标 NPC 的 life 值）。攻击任何一个部件都等同于直接攻击目标 NPC。
        /// 死亡判定统一： 只有当 realLife 指向的那个目标 NPC 的 life 值降至 0 或以下（死亡）时，所有将其 realLife 设置为该目标 NPC whoAmI 的部件 NPC 才会同时死亡。部件 NPC 自身的 life 值通常不会被改变或用于死亡判断。
		/// The NPC instance of the head segment for this worm.
        /// </summary>
		public NPC HeadSegment => Main.npc[NPC.realLife];

        /// <summary>
        /// 获取当前分段跟随的前一分段的NPC实例
        /// The NPC instance of the segment that this segment is following (ai[1]).  For head segments, this property always returns <see langword="null"/>.
        /// </summary>
        public NPC FollowingNPC => SegmentType == WormSegmentType.Head ? null : Main.npc[(int)NPC.ai[1]];

        /// <summary>
        /// 获取跟随当前分段的后一分段的NPC实例
        /// The NPC instance of the segment that is following this segment (ai[0]).  For tail segment, this property always returns <see langword="null"/>.
        /// </summary>
        public NPC FollowerNPC => SegmentType == WormSegmentType.Tail ? null : Main.npc[(int)NPC.ai[0]];
        // 最终效果

        // 当为头部时
        // FollowingNPC = null（无跟随对象）
        // FollowerNPC = 身体段1（通过 ai[0] 获取）

        // 当为身体1时
        // FollowingNPC = 头部段（通过 ai[1] 获取）
        // FollowerNPC = 身体段2（通过 ai[0] 获取）

        // 当为身体2时
        // FollowingNPC = 身体段1（通过 ai[1] 获取）
        // FollowerNPC = 尾部（通过 ai[0] 获取）

        // 当为尾部时
        // FollowingNPC = 身体段2（通过 ai[1] 获取）
        // FollowerNPC = null（无跟随者）

        // 只有头部绘制血条
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            return SegmentType == WormSegmentType.Head ? null : false;
        }
        #endregion
        #region AI逻辑
        // 开始销毁
        private bool startDespawning;

        public sealed override bool PreAI()
        {
            if (NPC.localAI[1] == 0)
            {
                NPC.localAI[1] = 1f;
                Init();
            }

            if (SegmentType == WormSegmentType.Head)
            {
                HeadAI();

                if (!NPC.HasValidTarget)
                {
                    NPC.TargetClosest(true);

                    // If the NPC is a boss and it has no target, force it to fall to the underworld quickly
                    if (!NPC.HasValidTarget && NPC.boss)
                    {
                        NPC.velocity.Y += 8f;

                        MoveSpeed = 1000f;

                        if (!startDespawning)
                        {
                            startDespawning = true;

                            // Despawn after 90 ticks (1.5 seconds) if the NPC gets far enough away
                            NPC.timeLeft = 90;
                        }
                    }
                }
            }
            else
            {
                BodyTailAI();
            }

            return true;
        }

        // Not visible to public API, but is used to indicate what AI to run
        internal virtual void HeadAI() { }

        internal virtual void BodyTailAI() { }

        public abstract void Init();
        #endregion
    }
    #endregion
}
