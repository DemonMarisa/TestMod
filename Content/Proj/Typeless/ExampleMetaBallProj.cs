using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using TestMod.Assets;
using TestMod.Assets.Effects;
using TestMod.Core.Utilities;

namespace TestMod.Content.Proj.Typeless
{
    public class ExampleMetaBallProj : ModProjectile
    {
        public RenderTarget2D rt2D;
        public override string Texture => $"{TextureRegistry.TexturesPath}/WhiteCube";

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
        }

        public override void OnSpawn(IEntitySource source)
        {
            rt2D = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;
            Projectile.position = Main.MouseWorld;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Main.graphics.GraphicsDevice.Textures[0] = TextureRegistry.WhiteCube.Value;
            Main.graphics.GraphicsDevice.Textures[1] = TextureRegistry.StreamGougeTexture.Value;
            Vector2 coordes = new Vector2(0, 0);
            TestShaders.MetaballShader.Parameters["bakcGroundSize"].SetValue(TextureRegistry.StreamGougeTexture.Size());
            TestShaders.MetaballShader.Parameters["screenSize"].SetValue(TextureRegistry.WhiteCube.Size());
            TestShaders.MetaballShader.CurrentTechnique.Passes["TestModMetalBallPass"].Apply();

            Main.spriteBatch.Draw(TextureRegistry.WhiteCube.Value, Projectile.position - Main.screenPosition, null ,Color.White, 0, Vector2.Zero , 10, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}
