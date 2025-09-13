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
            Projectile.timeLeft = 180;
            // 跟随鼠标的AI
            Vector2 newpos = Vector2.Lerp(Projectile.Center, Main.MouseWorld, 0.5f);
            Projectile.velocity = Projectile.rotation.ToRotationVector2() * 6;
            Projectile.rotation = Projectile.rotation.AngleTowards(Projectile.AngleTo(Main.MouseWorld), 1f);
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
            PrimitiveInfo primitiveInfo = new(Projectile.oldPos, new Vector2(Projectile.width / 2, Projectile.height / 2), new Color(255, 255, 255, 0), 35, Projectile.oldRot, MathHelper.PiOver4, null, false, true);
            PrimitiveRenderer.RenderTrail(primitiveInfo);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition;
            float drawRotation = Projectile.rotation + (Projectile.spriteDirection == -1 ? MathHelper.Pi : 0f);
            Vector2 rotationPoint = texture.Size() / 2f;
            SpriteEffects flipSprite = (Projectile.spriteDirection * Main.player[Projectile.owner].gravDir == -1) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            // 这里位置与缩放x0.5f是必须的，因为渲染画布是半分辨率，你也可以使用矩阵变换，但是那样太繁琐了
            // 同时不能调用原版Main中的spritebatch，因为原版的渲染管线矩阵变换有些问题，我也不是很清楚具体原因
            // 如果调用原版提供的spritebatch绘制，那么会导致渲染结果异常
            spriteBatch.Draw(texture, drawPosition * 0.5f, null, Color.White, drawRotation, rotationPoint, Projectile.scale * Main.player[Projectile.owner].gravDir * 0.5f, flipSprite, 0f);
        }

        // 如果你要渲染常规拖尾，那可以在其他地方实现
        // 原因为两者绘制时使用的屏幕矩阵不同，所以必须区分像素渲染与常规渲染
        public override bool PreDraw(ref Color lightColor)
        {
            // 拖尾绘制
            // 常规材质绘制
            /*
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Projectile.BaseProjPreDraw(texture, lightColor, MathHelper.ToRadians(7));
            */
            return false;
        }
    }
}
