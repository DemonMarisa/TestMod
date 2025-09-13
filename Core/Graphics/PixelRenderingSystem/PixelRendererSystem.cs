using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;
using TestMod.Assets;
using TestMod.Core.Graphics.Primitives;
using TestMod.Core.Utilities;

namespace TestMod.Core.Graphics.PixelRenderingSystem
{
    public class PixelRendererSystem : ModSystem
    {
        #region 基础属性
        public static RenderTarget2D BehindProjectileTarget;
        public static List<IDrawPixelated> BehindProjectileDraw;

        public static RenderTarget2D AfterProjectileTarget;
        public static List<IDrawPixelated> AfterProjectileDraw;
        /// <summary>
        /// 当系统渲染源时
        /// </summary>
        public static bool CurrentlyRendering
        {
            get;
            private set;
        }

        #endregion

        #region 加载
        public override void Load()
        {
            if (Main.dedServ)
                return;

            // 在检查Mono时进行预渲染
            On_Main.CheckMonoliths += DrawToTargets;
            // 最终渲染的Hook
            On_Main.DrawProjectiles += DrawTarget_Projectiles;

            // 初始化渲染列表
            BehindProjectileDraw = new List<IDrawPixelated>();
            AfterProjectileDraw = new List<IDrawPixelated>();
            ResizeRenderTarget();
        }
        #endregion
        public override void Unload()
        {
            On_Main.CheckMonoliths -= DrawToTargets;
            On_Main.DrawProjectiles -= DrawTarget_Projectiles;
        }
        #region 获取渲染信息

        public static void DrawToTargets(On_Main.orig_CheckMonoliths orig)
        {
            if (Main.gameMenu)
            {
                orig();
                return;
            }

            // 重置表单
            BehindProjectileDraw.Clear();
            AfterProjectileDraw.Clear();

            // 遍历所有弹幕
            for (int i = 0; i < Main.projectile.Length; i++)
            {
                Projectile proj = Main.projectile[i];
                // 如果弹幕是活跃的，是mod弹幕，弹幕是否实现IDrawPixelated接口
                if (proj.active && proj.ModProjectile != null && proj.ModProjectile is IDrawPixelated pixelProjectile)
                {
                    switch (pixelProjectile.Layer)
                    {
                        case DrawhookLayer.BehindProjectile:
                            BehindProjectileDraw.Add(pixelProjectile);
                            break;
                        case DrawhookLayer.AfterProjectile:
                            AfterProjectileDraw.Add(pixelProjectile);
                            break;
                    }
                }
            }

            CurrentlyRendering = true;

            // 以半分辨率预渲染目标
            DrawPrimsToRenderTarget(BehindProjectileTarget, BehindProjectileDraw);
            DrawPrimsToRenderTarget(AfterProjectileTarget, AfterProjectileDraw);
            
            Main.graphics.GraphicsDevice.SetRenderTargets(null);

            CurrentlyRendering = false;

            orig();
        }
        #endregion

        #region 预渲染半分辨率
        public static void DrawPrimsToRenderTarget(RenderTarget2D target, List<IDrawPixelated> queuedEntities)
        {
            if (queuedEntities.Count != 0)
            {
                TestModUtilities.SwapToTarget(target);

                RenderTargetsManager.NoViewMatrixPrims = true;

                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);

                foreach (IDrawPixelated primDraw in queuedEntities)
                    primDraw.DrawPixelated(Main.spriteBatch);

                Main.spriteBatch.End();

                RenderTargetsManager.NoViewMatrixPrims = false;
            }
        }
        #endregion

        #region 重设渲染目标大小
        public static void ResizeRenderTarget()
        {
            Main.QueueMainThreadAction(() =>
            {
                ResetRenderTargets(ref BehindProjectileTarget);
                ResetRenderTargets(ref AfterProjectileTarget);
            });
        }

        public static void ResetRenderTargets(ref RenderTarget2D renderTarget2d)
        {
            if (renderTarget2d != null && !renderTarget2d.IsDisposed)
                renderTarget2d.Dispose();
            renderTarget2d = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth / 2, Main.screenHeight / 2);
        }
        #endregion

        #region 最终输出渲染
        public static void DrawTarget_Projectiles(On_Main.orig_DrawProjectiles orig, Main self)
        {
            DrawBehindProjectile();
            orig(self);
            DrawAfterProjectile();
        }

        public static void DrawBehindProjectile()
        {
            if (BehindProjectileDraw.Count > 0)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                Main.spriteBatch.Draw(BehindProjectileTarget, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 2f, SpriteEffects.None, 0);
                Main.spriteBatch.End();
            }
        }

        public static void DrawAfterProjectile()
        {
            if (AfterProjectileDraw.Count > 0)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                Main.spriteBatch.Draw(AfterProjectileTarget, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 2f, SpriteEffects.None, 0);
                Main.spriteBatch.End();
            }
        }
        #endregion
    }
}
