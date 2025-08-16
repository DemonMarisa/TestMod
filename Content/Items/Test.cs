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
using TestMod.Core.GlobalInstances.Players.DrawLayer;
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
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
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
            for (int i =0; i < RopeManager.ActiveRope.Count; i++)
            {
                RopeManager.ActiveRope[i].ShouldKill = true;
            }
            return true;
        }

        public static void CalcuatePixelatedPerspectiveMatrices(out Matrix viewMatrix, out Matrix projectionMatrix)
        {
            // 正交投影：将3D空间线性映射到2D屏幕
            // 参数解释：(left, right, bottom, top, zNear, zFar)
            // 坐标系：屏幕左上角(0, 0)，右下角(screenWidth, screenHeight)

            // 由于缩放，正常的变换计算不适用于像素化图元。
            // 使用正交投影
            projectionMatrix = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);
            // 禁用透视变换
            // 视图矩阵：Matrix.Identity（单位矩阵）
            // 含义：不使用任何视图变换，直接使用屏幕坐标
            viewMatrix = Matrix.Identity;
        }
    }
}
