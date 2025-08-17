using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using TestMod.Content.Proj.Shizuku;
using Terraria.Graphics.Renderers;
using TestMod.Content.Particles;
using TestMod.Core.ParticleSystem;

namespace TestMod.Content.Items
{
    public class TestShizukuSword : ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Item.damage = 114;
            Item.width = 60;
            Item.height = 64;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1f;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.autoReuse = true;
            // Item.shoot = ModContent.ProjectileType<TestShizukuSwordProj>();
            Item.UseSound = SoundID.Item82;
            Item.shootSpeed = 12f;
        }
        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

    }
}
