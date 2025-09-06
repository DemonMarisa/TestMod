using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
        public static void FastBeginDraw(BlendState blendState, SamplerState samplerState)
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, blendState, samplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        }
        public static void FastBeginDraw(BlendState blendState)
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, blendState, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        }
        public static void FastBeginDraw(BlendState blendState, SamplerState samplerState, Matrix matrix)
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, blendState, samplerState, DepthStencilState.None, RasterizerState.CullNone, null, matrix);
        }
    }
}
