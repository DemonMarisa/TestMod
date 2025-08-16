using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using TestMod.Core.Utilities;
using TestMod.Assets;
using TestMod.Core.Graphics.Primitives;
using TestMod.Core.Graphics.PixelRenderingSystem;

namespace TestMod.Content.Proj.Shizuku
{
    public class TestShizukuSwordProj : ModProjectile, IDrawPixelated
    {
        public Player Owner => Main.player[Projectile.owner];
        public DrawhookLayer Layer
        {
            get
            {
                return DrawhookLayer.BehindProjectile;
            }
        }

        #region 顶点绘制使用
        public float totalOldPos = 20;
        public static Asset<Texture2D> TrailTexture;
        #endregion

        public override void SetStaticDefaults()
        {
            TrailTexture = ModContent.Request<Texture2D>("TestMod/Content/Proj/Shizuku/TestShizukuSwordProj_Trail");
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = (int)totalOldPos;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 112;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.timeLeft = 18000;
            Projectile.tileCollide = false;
            Projectile.Opacity = 0f;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            Vector2 newpos = Vector2.Lerp(Projectile.Center, Main.MouseWorld, 0.5f);
            //Projectile.velocity = Vector2.UnitY;
            
            Projectile.velocity = (newpos - Projectile.Center).SafeNormalize(Vector2.UnitY) * 18f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            
            base.AI();
        }
        // new Vector2(Projectile.width / 2, Projectile.height / 2)
        public void DrawPixelated(SpriteBatch spriteBatch)
        {
            
            PrimitiveInfo primitiveInfo = new PrimitiveInfo(Projectile.oldPos, new Vector2(Projectile.width / 2, Projectile.height / 2), Color.White, 35, Projectile.oldRot, MathHelper.PiOver4, null, false, true);
            PrimitiveRenderer.RenderTrail(primitiveInfo);
            
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // 基础传入属性
            SpriteBatch spriteBatch = Main.spriteBatch;

            #region 顶点绘制拖尾
            #region 重置绘制批次，采用屏幕矩阵绘制
            spriteBatch.End();
            spriteBatch.Begin(
                SpriteSortMode.Immediate,
                BlendState.Additive,
                SamplerState.AnisotropicClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.GameViewMatrix.TransformationMatrix);// 屏幕矩阵
            #endregion
            /*
            PrimitiveInfo primitiveInfo = new PrimitiveInfo(Projectile.oldPos, new Vector2(Projectile.width /2, Projectile.height / 2), Color.White, 35, Projectile.oldRot, MathHelper.PiOver4, null, false, false);
            PrimitiveRenderer.RenderTrail(primitiveInfo, TextureRegistry.ShizukuSwordTrail.Value);
            */

            // PrimitiveInfo primitiveInfo = new PrimitiveInfo(Projectile.oldPos, new Vector2(Projectile.width / 2, Projectile.height / 2), Color.White, 35, Projectile.oldRot, MathHelper.PiOver4, null, false, false);
            // PrimitiveRenderer.RenderTrail(primitiveInfo);

            // PixelRendererSystem.RenderPixelated(primitiveInfo);
            #endregion

            #region 绘制基础弹幕
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.AnisotropicClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.GameViewMatrix.TransformationMatrix);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Projectile.BaseProjPreDraw(texture, lightColor, MathHelper.ToRadians(7));
            #endregion

            #region 在基础弹幕上层绘制发光
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.Additive,
                SamplerState.AnisotropicClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.GameViewMatrix.TransformationMatrix);

            Texture2D Glowtexture = TextureRegistry.ShizukuSwordGlow.Value;
            Projectile.BaseProjPreDraw(Glowtexture, Color.White, MathHelper.ToRadians(7), 0.5f);
            #endregion

            // 重置批次到默认状态
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }

        public void DrawTrail()
        {
            GraphicsDevice graphicsDevice = Main.graphics.GraphicsDevice;

            Vector2[] oldPos = Projectile.oldPos;
            #region 过滤掉零向量
            List<Vector2> validPositions = new List<Vector2>();
            List<float> OldRot = new List<float>();

            for (int i = 0; i < oldPos.Length; i++)
            {
                if (oldPos[i] != Vector2.Zero)
                {
                    validPositions.Add(oldPos[i]);
                    OldRot.Add(Projectile.oldRot[i]);
                }
            }
            #endregion

            #region 保存对应点
            List<CustomVertexPositionColorTexture> Vertexlist = new List<CustomVertexPositionColorTexture>();

            for (int i = 0; i < validPositions.Count; i++)
            {
                Vector2 DrawPos = validPositions[i] + new Vector2(Projectile.width / 2f, Projectile.height / 2f) - Main.screenPosition;

                float progress = (float)i / validPositions.Count;
                Color SourceColor = new Color(0, 155, 255, 255);
                Color EndColor = new Color(0, 255, 155, 55);

                Color DrawColor = Color.Lerp(SourceColor, EndColor, (float)i / validPositions.Count);

                // DrawPos.Y - halftextureHeight 这减用于确定一个片的Y高度，不一定必须要是贴图的一半，也可以是任意数值
                // 贴图的正上方
                Vertexlist.Add(new CustomVertexPositionColorTexture(
                    position: new Vector2(DrawPos.X, DrawPos.Y) - new Vector2(0, 35).RotatedBy(OldRot[i] - MathHelper.PiOver4),
                    color: DrawColor,
                    // 将一个片平均分成20份，这里是上半部分的点
                    textureCoordinate: new Vector3(progress, 0, 0) // V=0表示上端
                    ));

                // 贴图的正上方
                Vertexlist.Add(new CustomVertexPositionColorTexture(
                    position: new Vector2(DrawPos.X, DrawPos.Y) + new Vector2(0, 35).RotatedBy(OldRot[i] - MathHelper.PiOver4),
                    color: DrawColor,
                    // 将一个片平均分成20份，这里是下半部分的点
                    textureCoordinate: new Vector3(progress, 1, 0) // V=1表示下端
                    ));
            }
            #endregion

            #region 最终绘制
            // Main.NewText(Vertexlist.Count);
            // 因为至少有三个点才可以绘制，所以这里要判断一下。
            if (Vertexlist.Count >= 3)
            {
                graphicsDevice.Textures[0] = TextureRegistry.ShizukuSwordTrail.Value;
                graphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, Vertexlist.ToArray(), 0, Vertexlist.Count - 2);
            }
            #endregion
        }
    }
}
