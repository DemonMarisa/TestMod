using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Transactions;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using TestMod.Assets;
using TestMod.Core.Graphics.PixelRenderingSystem;
using TestMod.Core.Utilities;
using static Terraria.GameContent.TextureAssets;

namespace TestMod.Core.Graphics.Primitives
{
    public static class PrimitiveRenderer
    {
        public static BasicEffect BaseEffect;
        #region 拖尾最终绘制
        /// <summary>
        /// 整体方法调用
        /// 使用自定义shader
        /// </summary>
        /// <param name="primitiveInfo">渲染要使用的信息, 详情请查看 <see cref="PrimitiveInfo"/> <br/></param>
        public static void RenderTrail(PrimitiveInfo primitiveInfo)
        {
            if (!SafetyChecks(primitiveInfo))
                return;

            PrivateRender(primitiveInfo);
        }

        /// <summary>
        /// 整体方法调用
        /// 不使用自定义shader，只使用材质
        /// </summary>
        /// <param name="primitiveInfo">渲染要使用的信息, 详情请查看 <see cref="PrimitiveInfo"/> <br/></param>
        public static void RenderTrail(PrimitiveInfo primitiveInfo, Texture2D texture)
        {
            if (!SafetyChecks(primitiveInfo))
                return;

            PrivateRender(primitiveInfo, texture);
        }
        #endregion

        #region 片源绘制

        #region 使用shader的绘制
        /// <summary>
        /// 实际渲染部分
        /// </summary>
        /// <param name="primitiveInfo">渲染要使用的信息, 详情请查看 <see cref="PrimitiveInfo"/> <br/></param>
        public static void PrivateRender(PrimitiveInfo primitiveInfo)
        {
            #region 渲染状态配置
            // 光栅化设置：
            // CullNone：禁用背面剔除
            Main.instance.GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            // ScissorTestEnable=true + ScissorRectangle：启用硬件屏幕裁剪
            // 自动丢弃屏幕外图元片段，减少像素着色器执行
            Main.instance.GraphicsDevice.RasterizerState.ScissorTestEnable = true;
            Main.instance.GraphicsDevice.ScissorRectangle = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            #endregion
            
            #region 屏幕矩阵计算
            Matrix view;
            Matrix projection;

            if (primitiveInfo.Pixelate)
                CalcuatePixelatedPerspectiveMatrices(out view, out projection);
            else
                TestModUtilities.CalculatePerspectiveMatricies(out view, out projection);
            #endregion

            #region shader选择
            // 着色器选择： 优先使用用户自定义着色器(MainSettings.Shader) 默认回退到标准图元着色器
            // 矩阵传递：uWorldViewProjection：合并的视图投影矩阵 着色器内使用：vertexPos * uWorldViewProjection
            var shaderToUse = primitiveInfo.Shader ?? GameShaders.Misc["TestMod:StandardPrimitiveShader"];
            // 着色器配置：查询并设置shader中的值，这样uWorldViewProjection的值就被设置成了view * projection的值。
            // 注意，参数类型必须匹配，而且你不能向shader里没有被声明的参数赋值，否则就会出现NullReference等异常。
            shaderToUse.Shader.Parameters["uWorldViewProjection"].SetValue(view * projection);
            // 应用时机：Apply() 将着色器状态提交到GPU渲染管线
            shaderToUse.Apply();
            #endregion

            #region 生成需要的旋转和位置
            List<Vector2> validPositions;
            List<float> validRot;
            AssignPointsRectangleTrail(primitiveInfo, out validPositions, out validRot);
            #endregion

            // 自动生成三角形并绘制
            Main.graphics.GraphicsDevice.DrawUserPrimitives(
                PrimitiveType.TriangleStrip, 
                AssignVerticesTrail(primitiveInfo, validPositions, validRot).ToArray(), 
                0,
                AssignVerticesTrail(primitiveInfo, validPositions, validRot).Count - 2
                );
        }
        #endregion

        #region 不使用自定义shader的绘制
        /// <summary>
        /// 实际渲染部分
        /// 不使用自定义shader的绘制
        /// 只需要传进来一个贴图即可
        /// 必须手动套用新矩阵，不然会出现问题，以后要全部换成shader绘制
        /// </summary>
        /// <param name="primitiveInfo">渲染要使用的信息, 详情请查看 <see cref="PrimitiveInfo"/> <br/></param>
        public static void PrivateRender(PrimitiveInfo primitiveInfo, Texture2D texture)
        {
            #region 渲染状态配置
            // 光栅化设置：
            // CullNone：禁用背面剔除
            Main.instance.GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            // ScissorTestEnable=true + ScissorRectangle：启用硬件屏幕裁剪
            // 自动丢弃屏幕外图元片段，减少像素着色器执行
            Main.instance.GraphicsDevice.RasterizerState.ScissorTestEnable = true;
            Main.instance.GraphicsDevice.ScissorRectangle = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            #endregion
            #region 矩阵替换
            Matrix view, projection;
            
            // 计算矩阵
            if (primitiveInfo.Pixelate)
                CalcuatePixelatedPerspectiveMatrices(out view, out projection);
            else
                TestModUtilities.CalculatePerspectiveMatricies(out view, out projection);

            BaseEffect = BaseEffect ?? new BasicEffect(Main.graphics.GraphicsDevice) { VertexColorEnabled = true, TextureEnabled = false };
            Effect effect = BaseEffect;

            BaseEffect.View = view;
            BaseEffect.Projection = projection;
            #endregion

            #region 生成需要的旋转和位置
            List<Vector2> validPositions;
            List<float> validRot;
            AssignPointsRectangleTrail(primitiveInfo, out validPositions, out validRot);
            #endregion
            
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                Main.graphics.GraphicsDevice.Textures[0] = texture;
                // 自动生成三角形并绘制
                Main.graphics.GraphicsDevice.DrawUserPrimitives(
                    PrimitiveType.TriangleStrip,
                    AssignVerticesTrail(primitiveInfo, validPositions, validRot).ToArray(),
                    0,
                    AssignVerticesTrail(primitiveInfo, validPositions, validRot).Count - 2
                    );
            }

        }
        #endregion

        #endregion

        #region 创建位置
        public static bool AssignPointsRectangleTrail(PrimitiveInfo primitiveInfo,out List<Vector2> validPositions, out List<float> validRot)
        {
            List<Vector2> Positions = new List<Vector2>();
            List<float> Rot = new List<float>();

            if (!primitiveInfo.Smoothen)
            {
                for (int i = 0; i < primitiveInfo.Positions.Length; i++)
                {
                    if (primitiveInfo.Positions[i] != Vector2.Zero)
                    {
                        Positions.Add(primitiveInfo.Positions[i]);
                        Rot.Add(primitiveInfo.Rotate[i]);
                    }
                }
            }
            validPositions = Positions;
            validRot = Rot;
            return false;
        }
        #endregion

        #region 创建顶点
        /// <summary>
        /// 根据结构体返回绘制需要的顶点列表
        /// </summary>
        /// <param name="primitiveInfo">渲染要使用的信息, 详情请查看 <see cref="PrimitiveInfo"/> <br/></param>
        public static List<CustomVertexPositionColorTexture> AssignVerticesTrail(PrimitiveInfo primitiveInfo, List<Vector2> validPositions, List<float> Rot)
        {
            List<CustomVertexPositionColorTexture> Vertexlist = new List<CustomVertexPositionColorTexture>();

            for (int i = 0; i < validPositions.Count; i++)
            {
                Vector2 DrawPos = validPositions[i] + primitiveInfo.PositionsOffset - Main.screenPosition;

                float progress = (float)i / validPositions.Count;

                Color DrawColor = primitiveInfo.Color;

                // DrawPos.Y - halftextureHeight 这减用于确定一个片的Y高度，不一定必须要是贴图的一半，也可以是任意数值
                // 贴图的正上方
                Vertexlist.Add(new CustomVertexPositionColorTexture(
                    position: new Vector2(DrawPos.X, DrawPos.Y) - new Vector2(0, primitiveInfo.Width).RotatedBy(Rot[i] - primitiveInfo.RotateOffset),
                    color: DrawColor,
                    // 将一个片平均分成20份，这里是上半部分的点
                    textureCoordinate: new Vector3(progress, 0, 0) // V=0表示上端
                    ));

                // 贴图的正上方
                Vertexlist.Add(new CustomVertexPositionColorTexture(
                    position: new Vector2(DrawPos.X, DrawPos.Y) + new Vector2(0, primitiveInfo.Width).RotatedBy(Rot[i] - primitiveInfo.RotateOffset),
                    color: DrawColor,
                    // 将一个片平均分成20份，这里是下半部分的点
                    textureCoordinate: new Vector3(progress, 1, 0) // V=1表示下端
                    ));
            }
            return Vertexlist;
        }
        #endregion

        #region 绘制安全性检查
        /// <summary>
        /// 绘制的安全性检查
        /// </summary>
        /// <param name="primitiveInfo">渲染要使用的信息, 详情请查看 <see cref="PrimitiveInfo"/> <br/></param>
        public static bool SafetyChecks(PrimitiveInfo primitiveInfo)
        {
            // 点数量不够组成三角形不绘制
            if (primitiveInfo.Positions.Length <= 2)
                return false;

            // 确保对应的接口正确
            if (primitiveInfo.Pixelate && !PixelRendererSystem.CurrentlyRendering)
                throw new Exception("错误: 像素化渲染必须在指定接口中进行");
            else if (!primitiveInfo.Pixelate && PixelRendererSystem.CurrentlyRendering)
                throw new Exception("错误: 非像素化渲染不能在像素化接口中进行");

            return true;
        }
        #endregion

        #region 像素特效的重设屏幕矩阵
        public static void CalcuatePixelatedPerspectiveMatrices(out Matrix viewMatrix, out Matrix projectionMatrix)
        {
            // 正交投影：将3D空间线性映射到2D屏幕
            // 参数解释：(left, right, bottom, top, zNear, zFar)
            // 坐标系：屏幕左上角(0, 0)，右下角(screenWidth, screenHeight)

            // 由于缩放，正常的变换计算不适用于像素化图元。
            // 使用正交投影
            projectionMatrix = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);
            // 禁用透视变换
            // 视图矩阵：Matrix.Identity（单位矩阵）
            // 含义：不使用任何视图变换，直接使用屏幕坐标
            viewMatrix = Matrix.Identity;
        }
        #endregion

    }
}
