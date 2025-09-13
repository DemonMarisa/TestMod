using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TestMod.Content.Proj.Typeless;
using TestMod.Core.GlobalInstances.Players.DrawLayer;
using TestMod.Core.Graphics.PixelRenderingSystem;
using TestMod.Core.Metaballs;
using TestMod.Core.Physics.RopeSystem;
using TestMod.Core.Utilities;

namespace TestMod.Content.Items
{
    public class Test : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.damage = 55;
            Item.DamageType = DamageClass.Generic;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useTurn = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.height = 42;
            Item.rare = ItemRarityID.Orange;
            Item.shootSpeed = 12;
            Item.shoot = ProjectileID.TerraBlade2;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<ExampleMetaBallProj>(),0,0,player.whoAmI);
            return false;
        }
        public override bool? UseItem(Player player)
        {
            //RopeSettings rs = new(0, true, true, 0.5f);
            //Rope.NewRope(Main.MouseWorld, Main.MouseWorld + new Vector2(0, 100), 20, 25, Vector2.Zero, rs, 35, 0.5f, true);
            /*
            if (true)
                CalcuatePixelatedPerspectiveMatrices(out view, out projection);
            else
                TestModUtilities.CalculatePerspectiveMatricies(out view, out projection);
            */
            /*
            TestModUtilities.CalculatePerspectiveMatricies(out view, out projection);
            Main.NewText("view : " + view);
            Main.NewText("projection : " + projection);
            Main.NewText("view * projection : " + view * projection);
            */
            /*
            for (int i =0; i < RopeManager.ActiveRope.Count; i++)
            {
                RopeManager.ActiveRope[i].ShouldKill = true;
            }
            */

            Vector2 vector = Main.MouseWorld - player.Center;
            vector = vector.SafeNormalize(Vector2.UnitY) * 4;

            for (int i = 0; i < 300; i++)
            {
                new BaseMetaBall(player.Center + vector * i + new Vector2(Main.rand.Next(-10, 10), Main.rand.Next(-10, 10)), new Vector2(1f, 0).RotatedBy(Main.rand.NextFloat(-6, 6)) * Main.rand.NextFloat(0, 1), 0.25f, Main.rand.Next(120, 240)).Spawn();
            }

            return true;
        }
    }
}
