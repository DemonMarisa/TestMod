using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace TestMod.Core.Graphics.Primitives
{
    public readonly struct PrimitiveInfo(Vector2[] positions, Vector2 positionsOffset,
        Color color, float width, float[] rot, float Offset, MiscShaderData Shader,
        bool smoothen = true, bool pixelate = false)
    {
        /// <summary>
        /// 传入顶点的位置
        /// </summary>
        public readonly Vector2[] Positions = positions;

        /// <summary>
        /// 传入顶点的位置
        /// </summary>
        public readonly Vector2 PositionsOffset = positionsOffset;

        /// <summary>
        /// 渲染片的颜色
        /// </summary>
        public readonly Color Color = color;

        /// <summary>
        /// 渲染片的宽度
        /// </summary>
        public readonly float Width = width;

        /// <summary>
        /// 渲染片的宽度的旋转量
        /// </summary>
        public readonly float[] Rotate = rot;

        /// <summary>
        /// 渲染片的宽度
        /// </summary>
        public readonly float RotateOffset = Offset;

        /// <summary>
        /// 渲染时接收的shader
        /// 使用自定义shader的时候一定要记得有matrix uWorldViewProjection属性，因为像素化渲染与常规渲染所使用的矩阵不同
        /// </summary>
        public readonly MiscShaderData Shader = Shader;

        /// <summary>
        /// 是否开启平滑，开启后会平滑每一个顶点的位置
        /// </summary>
        public readonly bool Smoothen = smoothen;

        /// <summary>
        /// 是否开启像素化渲染，以半分辨率渲染后再进行2倍缩放
        /// </summary>
        public readonly bool Pixelate = pixelate;
    }
}
