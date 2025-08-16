using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace TestMod.Core.Utilities
{
    public static partial class TestModUtilities
    {
        #region 基础PreDrew绘制
        public static void BaseProjPreDraw(this Projectile proj, Texture2D texture, Color lightColor, float rotOffset = 0f, float scale = 1f)
        {
            Vector2 drawPosition = proj.Center - Main.screenPosition;
            float drawRotation = proj.rotation + (proj.spriteDirection == -1 ? MathHelper.Pi : 0f);
            Vector2 rotationPoint = texture.Size() / 2f;
            SpriteEffects flipSprite = (proj.spriteDirection * Main.player[proj.owner].gravDir == -1) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.spriteBatch.Draw(texture, drawPosition, null, lightColor, drawRotation + rotOffset, rotationPoint, proj.scale * Main.player[proj.owner].gravDir * scale, flipSprite, 0f);
        }
        #endregion
        #region 粒子环
        /// <summary>
        /// 一个固定用来往外扩展出圆形粒子的函数(具体参考圣时之锤)
        /// <param name="pos">1:粒子原始生成位置</param>
        /// <param name="dustCounts">2:粒子数量</param>
        /// <param name="dustScale">3:粒子大小</param>
        /// <param name="dustType">4:粒子类型</param>
        /// <param name="dustGravity">5:粒子是否受到重力影响</param>
        /// <param name="xPos">6:粒子水平位置偏移</param>
        /// <param name="dustAlpha">7:粒子透明度, 默认255</param>
        /// <param name="yPos">8:粒子垂直位置偏移, 默认0f</param>
        /// <param name="xVel">9:粒子水平速度, 默认xVel = xPos</param>
        /// </summary>
        public static void DustCircle(Vector2 pos, float dustCounts, float dustScale, int dustType, bool dustGravity,
                                      float xPos, int? dustAlpha = 255, float? yPos = 0f, float? xVel = null,
                                      float? yVel = 0f)
        {
            float xOffset = xPos;
            float yOffset = 0f;
            float xVelocity = xOffset;
            float yVelocity = 0f;
            int alphaVal = 255;
            if (dustAlpha.HasValue) alphaVal = dustAlpha.Value;
            if (yPos.HasValue) yOffset = yPos.Value;
            if (xVel.HasValue) xVelocity = xVel.Value;
            if (yVel.HasValue) yVelocity = yVel.Value;

            float rotArg = 360f / dustCounts;
            for (int i = 0; i < dustCounts; i++)
            {
                float rorate = MathHelper.ToRadians(i * rotArg);
                Vector2 dustPos = new Vector2(xPos, yOffset).RotatedBy(rorate);
                Vector2 dustVelocity = new Vector2(xVelocity, yVelocity).RotatedBy(rorate);
                Dust dust = Dust.NewDustPerfect(pos + dustPos, dustType, new Vector2(dustVelocity.X, dustVelocity.Y), alphaVal, default);
                dust.noGravity = dustGravity;
                dust.velocity = dustVelocity;
                dust.scale = dustScale;
            }
        }
        #endregion

        /// <summary>
        /// Calculates perspective matrices for usage by vertex shaders.
        /// </summary>
        /// <param name="viewMatrix">The view matrix.</param>
        /// <param name="projectionMatrix">The projection matrix.</param>
        public static void CalculatePerspectiveMatricies(out Matrix viewMatrix, out Matrix projectionMatrix)
        {
            Vector2 zoom = Main.GameViewMatrix.Zoom;
            Matrix zoomScaleMatrix = Matrix.CreateScale(zoom.X, zoom.Y, 1f);

            // Screen bounds.
            int width = Main.instance.GraphicsDevice.Viewport.Width;
            int height = Main.instance.GraphicsDevice.Viewport.Height;

            // Get a matrix that aims towards the Z axis (these calculations are relative to a 2D world).
            viewMatrix = Matrix.CreateLookAt(Vector3.Zero, Vector3.UnitZ, Vector3.Up);

            // Offset the matrix to the appropriate position.
            viewMatrix *= Matrix.CreateTranslation(0f, -height, 0f);

            // Flip the matrix around 180 degrees.
            viewMatrix *= Matrix.CreateRotationZ(MathHelper.Pi);

            // Account for the inverted gravity effect.
            if (Main.LocalPlayer.gravDir == -1f)
                viewMatrix *= Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0f, height, 0f);

            // And account for the current zoom.
            viewMatrix *= zoomScaleMatrix;

            projectionMatrix = Matrix.CreateOrthographicOffCenter(0f, width * zoom.X, 0f, height * zoom.Y, 0f, 1f) * zoomScaleMatrix;
        }


        /// <summary>
        /// 将当前渲染目标设置为提供的渲染目标。
        /// </summary>
        /// <param name="rt">要交换到的渲染目标</param>
        public static bool SwapToTarget(RenderTarget2D rt)
        {
            GraphicsDevice gD = Main.graphics.GraphicsDevice;
            SpriteBatch spriteBatch = Main.spriteBatch;

            if (Main.gameMenu || Main.dedServ || spriteBatch is null || rt is null || gD is null)
                return false;

            gD.SetRenderTarget(rt);
            gD.Clear(Color.Transparent);
            return true;
        }
    }
}
