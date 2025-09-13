
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using TestMod.Assets;
using TestMod.Assets.Effects;

namespace TestMod.Core.GlobalInstances.NPCs
{
    public class TestModGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public override bool IsLoadingEnabled(Mod mod)
        {
            return false;
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.Npc[npc.type].Value;
            Main.graphics.GraphicsDevice.Textures[1] = TextureRegistry.StreamGougeTexture.Value;
            TestShaders.MetaballShader.Parameters["bakcGroundSize"].SetValue(TextureRegistry.StreamGougeTexture.Size());
            TestShaders.MetaballShader.Parameters["screenSize"].SetValue(new Vector2(TextureAssets.Npc[npc.type].Size().X, (float)(TextureAssets.Npc[npc.type].Size().Y / npc.frameCounter)));
            TestShaders.MetaballShader.CurrentTechnique.Passes["TestModMetalBallPass"].Apply();
            return true;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        }
    }
}
