using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMod.Core.Graphics.Primitives
{
    /// <summary>
    /// 用于使用NPC或射弹成功渲染具有像素化的图元。
    /// </summary>
    public interface IPixelatedPrimitiveRenderer
    {
        /// <summary>
        /// 要渲染图元的图层。
        /// </summary>
        PixelationPrimitiveLayer LayerToRenderTo => PixelationPrimitiveLayer.BeforeProjectiles;

        /// <summary>
        /// 在此处渲染使用像素化的图元。
        /// </summary>
        void RenderPixelatedPrimitives(SpriteBatch spriteBatch, PixelationPrimitiveLayer layer);
    }
}
