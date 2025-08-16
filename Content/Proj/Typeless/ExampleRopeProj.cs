using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using TestMod.Assets;
using TestMod.Content.Ropes;
using TestMod.Core.Graphics.Primitives;
using TestMod.Core.Physics.RopeSystem;
using TestMod.Core.Utilities;

namespace TestMod.Content.Proj.Typeless
{
    public class ExampleRopeProj : ModProjectile
    {
        public override string Texture => $"{TextureRegistry.TexturesPath}/InvisibleProj";
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            RopeSettings rs = new(0, false, false, 0.08f);
            new ExampleRope(Main.MouseWorld, Main.MouseWorld, 20, 10, new Vector2(0, 5), rs, 35, 0.1f, Projectile.whoAmI).Spawn();
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;
            Projectile.Center = Main.MouseWorld;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }

        #region 方法合集

        #endregion
    }
}
