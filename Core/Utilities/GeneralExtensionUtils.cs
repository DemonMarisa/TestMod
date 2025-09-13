using Microsoft.Xna.Framework;
using Terraria;
using TestMod.Core.GlobalInstances.Players;
using TestMod.Core.GlobalInstances.Projectiles;

namespace TestMod.Core.Utilities
{
    public static partial class TestModUtilities
    {
        /// <summary>
        /// 获取TestModPlayer实例
        /// </summary>
        /// <param name="projectile"></param>
        /// <returns></returns>
        public static TestModPlayer TMPlayer(this Player player)
        {
            return player.GetModPlayer<TestModPlayer>();
        }
        /// <summary>
        /// 获取TestModGlobalProjectileInfo实例
        /// </summary>
        /// <param name="projectile"></param>
        /// <returns></returns>
        public static TestModGlobalProjectileInfo TMGProj(this Projectile projectile) => projectile.GetGlobalProjectile<TestModGlobalProjectileInfo>();

        public static Vector2 GetPlayerToMouseVector()
        {
            Player player = Main.player[Main.myPlayer];

            Vector2 vector = player.Center - Main.MouseWorld;
            vector.SafeNormalize(Vector2.UnitY);

            return vector;
        } 
    }
}
