using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using TestMod.Assets;
using TestMod.Core.Graphics.PixelRenderingSystem;
using TestMod.Core.Graphics.Primitives;
using TestMod.Core.Utilities;

namespace TestMod.Content.Proj.Typeless
{
    public class ExamplePixelRendererProj : ModProjectile, IDrawPixelated, ILocalizedModType
    {
        // 设置绘制图层到弹幕前方
        public DrawhookLayer Layer => DrawhookLayer.AfterProjectile;

        public override void SetStaticDefaults()
        {
            // 保存旧朝向与旧位置
            ProjectileID.Sets.TrailingMode[Type] = 2;
            // 一共爆粗20个数据
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
        }

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 112;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.Opacity = 0f;
            Projectile.ignoreWater = true;

            Projectile.TMGProj().UsePixelRendering = true;
        }

        public override void AI()
        {
            // 跟随鼠标的AI
            Vector2 newpos = Vector2.Lerp(Projectile.Center, Main.MouseWorld, 0.5f);
            Projectile.velocity = (newpos - Projectile.Center).SafeNormalize(Vector2.UnitY) * 18f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        // 如果你要渲染像素化拖尾，必须在这个接口处实现
        public void DrawPixelated(SpriteBatch spriteBatch)
        {
            // 拖尾绘制
            /*
            GameShaders.Misc["TestMod:FadedUVMapStreak"].SetShaderTexture(TextureRegistry.ShizukuSwordTrail, 1);
            PrimitiveInfo primitiveInfo = new(Projectile.oldPos, new Vector2(Projectile.width / 2, Projectile.height / 2), Color.White, 35, Projectile.oldRot, MathHelper.PiOver4, GameShaders.Misc["TestMod:FadedUVMapStreak"], false, true);
            PrimitiveRenderer.RenderTrail(primitiveInfo);
            */
            GameShaders.Misc["TestMod:StandardPrimitiveShader"].SetShaderTexture(TextureRegistry.ShizukuSwordTrail);
            PrimitiveInfo primitiveInfo = new(Projectile.oldPos, new Vector2(Projectile.width / 2, Projectile.height / 2), Color.White, 35, Projectile.oldRot, MathHelper.PiOver4, null, false, true);
            PrimitiveRenderer.RenderTrail(primitiveInfo);
        }

        // 如果你要渲染常规拖尾，那可以在其他地方实现
        // 原因为两者绘制时使用的屏幕矩阵不同，所以必须区分像素渲染与常规渲染
        public override bool PreDraw(ref Color lightColor)
        {
            // 拖尾绘制
            // 常规材质绘制
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Projectile.BaseProjPreDraw(texture, lightColor, MathHelper.ToRadians(7));
            return false;
        }
    }
}
