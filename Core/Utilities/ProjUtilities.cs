using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Graphics.Shaders;

namespace TestMod.Core.Utilities
{
    public static partial class TestModUtilities
    {
        /*
        /// <summary>
        /// 新的追踪方法，这个会指定一个NPC, 且可以自定义输入额外更新，以及强制速度不受距离影响
        /// 目前没有角度限制等一类的东西，如果需要则可以补上。
        /// </summary>
        /// <param name="proj">射弹</param>
        /// <param name="target">射弹目标</param>
        /// <param name="distRequired">最大范围</param>
        /// <param name="speed">射弹速度</param>
        /// <param name="inertia">惯性</param>
        /// <param name="giveExtraUpdate">给予额外更新，默认1</param>
        /// <param name="forceSpeed">指定射弹无视距离，使射弹使用你输入的速度。这个效果有一个距离特判，即距离比你输入的射弹速度还短的时候才会生效, 一般可无视。</param>
        /// <param name="maxAngleChage">角度限制，默认为空. </param>
        /// <param name="ignoreDist">使这个射弹无视索敌距离(distRequired), 默认取否. </param>
        public static void HomingNPCBetter(this Projectile proj, NPC target, float distRequired, float speed, float inertia, int giveExtraUpdate = 1, float? forceSpeed = null, float? maxAngleChage = null, bool ignoreDist = false)
        {
            //一般来说你用这个方法就说明target理论上应当可以被追，但……just in case
            if (!proj.friendly || target == null || !target.active)
                return;
            bool canHome;

            float curDist = Vector2.Distance(target.Center, proj.Center);
            //存储射弹当前额外更新
            if (proj.CalamityInheritance().StoreEU == -1)
                proj.CalamityInheritance().StoreEU = proj.extraUpdates;

            if (!target.chaseable || (curDist > distRequired && !ignoreDist))
                canHome = false;
            else canHome = true;
            if (canHome)
            {
                //给予额外更新
                proj.extraUpdates = proj.CalamityInheritance().StoreEU + giveExtraUpdate;
                //开始追踪target
                Vector2 home = (target.Center - proj.Center).SafeNormalize(Vector2.UnitY);
                Vector2 velo = (proj.velocity * inertia + home * speed) / (inertia + 1f);
                //这里给了一个角度限制
                if (maxAngleChage.HasValue)
                {
                    float curAngle = proj.velocity.ToRotation();
                    float tarAngle = velo.ToRotation();
                    float angleDiffer = MathHelper.WrapAngle(tarAngle - curAngle);
                    //转弧度
                    float maxRadians = MathHelper.ToRadians(maxAngleChage.Value);
                    if (Math.Abs(angleDiffer) > maxRadians)
                    {
                        float clampedAngle = curAngle + Math.Sign(angleDiffer) * maxRadians;
                        float setSpeed = velo.Length();
                        velo = new Vector2((float)Math.Cos(clampedAngle), (float)Math.Sin(clampedAngle)) * setSpeed;
                    }
                }
                //除非你当前距离比射弹速度还少, 我们才会重新设定速度
                if (forceSpeed.HasValue && curDist < speed)
                    velo = proj.velocity.SafeNormalize(Vector2.Zero) * home * forceSpeed.Value;
                //设定速度
                proj.velocity = velo;
            }
            //否则返回射弹原本的额外更新
            else proj.extraUpdates = proj.CalamityInheritance().StoreEU;
        }
        */

        ///<summary>
        ///跟踪玩家
        ///不会自动和玩家重叠时消失
        ///<param name="player">玩家</param>
        ///<param name="proj">要跟踪玩家的弹幕.</param>
        ///<param name="inertia">惯性.</param>
        ///<param name="acceleration">加速度，一般填1-3左右.</param>
        ///<param name="homingVelocity">跟踪速度</param>
        ///</summary>
        public static void HomeInPlayer(this Player player, Projectile proj, float inertia, float homingVelocity, float? acceleration, bool needALittleBitFarAwayFromPlayer = false, float awayDist = 0f, bool usePrognosis = false)
        {
            // 计算制导向量
            Vector2 homeDirection = (player.Center + player.velocity - proj.Center).SafeNormalize(Vector2.UnitY);
            Vector2 newVelocity = (proj.velocity * inertia + homeDirection * homingVelocity) / (inertia + 1f);

            proj.velocity = newVelocity;

            if (acceleration.HasValue)
                proj.velocity *= 1 + acceleration.Value / 100;

            if (!needALittleBitFarAwayFromPlayer)
                return;

            float xDist = player.Center.X - proj.Center.X;
            float yDist = player.Center.Y - proj.Center.Y;
            float dist = TryGetVectorMud(xDist, yDist);
            if (dist < awayDist)
            {
                proj.velocity *= 0.90f;
            }
        }
        public static float TryGetVectorMud(float distanceX, float distanceY)
        {
            return (float)Math.Sqrt(distanceX * distanceX + distanceY * distanceY);
        }

        // Cached for efficiency purposes.
        internal static readonly FieldInfo UImageFieldMisc0 = typeof(MiscShaderData).GetField("_uImage0", BindingFlags.NonPublic | BindingFlags.Instance);
        internal static readonly FieldInfo UImageFieldMisc1 = typeof(MiscShaderData).GetField("_uImage1", BindingFlags.NonPublic | BindingFlags.Instance);
        internal static readonly FieldInfo UImageFieldArmor = typeof(ArmorShaderData).GetField("_uImage", BindingFlags.NonPublic | BindingFlags.Instance);

        /// <summary>
        /// Manually sets the texture of a <see cref="MiscShaderData"/> instance, since vanilla's implementation only supports strings that access vanilla textures.
        /// </summary>
        /// <param name="shader">The shader to bind the texture to.</param>
        /// <param name="texture">The texture to bind.</param>
        public static MiscShaderData SetShaderTexture(this MiscShaderData shader, Asset<Texture2D> texture, int index = 1)
        {
            switch (index)
            {
                case 0:
                    UImageFieldMisc0.SetValue(shader, texture);
                    break;
                case 1:
                    UImageFieldMisc1.SetValue(shader, texture);
                    break;
            }
            return shader;
        }
    }
}
