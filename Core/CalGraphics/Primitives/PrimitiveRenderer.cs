using Humanizer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Graphics.Shaders;
using TestMod.Core.Utilities;

namespace TestMod.Core.Graphics.Primitives
{
    /// <summary>
    /// This manages rendering primitives in via the provided <see cref="RenderTrail"/> method.<br/><br/>
    /// <b>To use normally, in the draw method of an NPC or Projectile call <see cref="RenderTrail"/>.</b><br/>
    /// <list type="bullet">
    /// <item>The first param should be the positions to use for the trail.</item>
    /// <item>The second is a struct that allows you to choose a desired configuration of settings to use with the trail, to allow for customization.</item>
    /// <item>The third controls how many points are created for the trail, and the fourth determines whether the primitive is subsequently rendered.</item>
    /// </list>
    /// If you wish to use pixelation, you <b>MUST</b> make the NPC/Projectile inherit <see cref="IPixelatedPrimitiveRenderer"/> and use <see cref="IPixelatedPrimitiveRenderer.RenderPixelatedPrimitives"/> instead of predraw..<br/>
    /// You can also optionally specify a render layer with <see cref="IPixelatedPrimitiveRenderer.LayerToRenderTo"/>. It is <see cref="PixelationPrimitiveLayer.BeforeNPCs"/> by default.
    /// </summary>
    public static class PrimitiveRenderer
    {
        #region Static Members
        private static DynamicVertexBuffer VertexBuffer;

        private static DynamicIndexBuffer IndexBuffer;

        private static PrimitiveSettings MainSettings;

        private static Vector2[] MainPositions;

        private static VertexPosition2DColorTexture[] MainVertices;

        private static short[] MainIndices;

        private const short MaxPositions = 1000;

        private const short MaxVertices = 3072;

        private const short MaxIndices = 8192;

        private static short PositionsIndex;

        private static short VerticesIndex;

        private static short IndicesIndex;

        internal static void Initialize()
        {
            Main.QueueMainThreadAction(() =>
            {
                MainPositions = new Vector2[MaxPositions];
                MainVertices = new VertexPosition2DColorTexture[MaxVertices];
                MainIndices = new short[MaxIndices];
                VertexBuffer ??= new DynamicVertexBuffer(Main.instance.GraphicsDevice, VertexPosition2DColorTexture.VertexDeclaration2D, MaxVertices, BufferUsage.WriteOnly);
                IndexBuffer ??= new DynamicIndexBuffer(Main.instance.GraphicsDevice, IndexElementSize.SixteenBits, MaxIndices, BufferUsage.WriteOnly);
            });
        }

        private static void PerformPixelationSafetyChecks(PrimitiveSettings settings)
        {
            // Don't allow accidental screw ups with these.
            if (settings.Pixelate && !PrimitivePixelationSystem.CurrentlyRendering)
                throw new Exception("Error: Primitives using pixelation MUST be prepared/rendered from the IPixelatedPrimitiveRenderer.RenderPixelatedPrimitives method, did you forget to use the interface?");
            else if (!settings.Pixelate && PrimitivePixelationSystem.CurrentlyRendering)
                throw new Exception("Error: Primitives not using pixelation MUST NOT be prepared/rendered from the IPixelatedPrimitiveRenderer.RenderPixelatedPrimitives method.");
        }

        /// <summary>
        /// Renders a primitive trail.
        /// </summary>
        /// <param name="positions">The list of positions to use. Keep in mind that these are expected to be in <b>world position</b>, and <see cref="Main.screenPosition"/> is automatically subtracted from them all.<br/>At least 4 points are required to use smoothing.</param>
        /// <param name="settings">The primitive draw settings to use.</param>
        /// <param name="pointsToCreate">The amount of points to use. More is higher detailed, but less performant. By default, is the number of positions provided. <b>Going above 100 is NOT recommended.</b></param>
        public static void RenderTrail(List<Vector2> positions, PrimitiveSettings settings, int? pointsToCreate = null) => RenderTrail(positions.ToArray(), settings, pointsToCreate);

        /// <summary>
        /// 渲染轨迹
        /// </summary>
        /// <param name="positions">渲染要使用的点，是处于世界坐标中<b>world position</b>, 并且会自动减去 <see cref="Main.screenPosition"/> <br/>至少需要四个点来组成三角形</param>
        /// <param name="settings">The primitive draw settings to use.</param>
        /// <param name="pointsToCreate">The amount of points to use. More is higher detailed, but less performant. By default, is the number of positions provided. <b>Going above 100 is NOT recommended.</b></param>
        public static void RenderTrail(Vector2[] positions, PrimitiveSettings settings, int? pointsToCreate = null)
        {
            // 安全性检查
            PerformPixelationSafetyChecks(settings);

            // Return if not enough to draw anything.
            if (positions.Length <= 2)
                return;

            // Return if too many to draw anything,
            if (positions.Length >= MaxPositions)
                return;

            // 如果此值为 false，则无法创建正确的位置跟踪，并且不应继续渲染。
            if (!AssignPointsRectangleTrail(positions, settings, pointsToCreate ?? positions.Length))// 路径点处理
                return;

            // 只有一个点或更少的路径没有任何可连接的内容，因此无法创建路径。
            // 至少需要三个点才能连成一个三角形
            if (MainPositions.Length <= 2)
                return;

            MainSettings = settings;

            AssignVerticesRectangleTrail();// 顶点生成
            AssignIndicesRectangleTrail();// 索引生成

            // 否则渲染时不会浪费资源创建集合。
            PrivateRender();// 实际渲染
            return;
        }

        private static void PrivateRender()
        {
            //索引有效性检查：
            //IndicesIndex % 6 != 0：确保索引数量是6的倍数（每个四边形由2个三角形组成，共6个索引）
            //失败场景：如果索引数量不匹配，会导致图元断裂或渲染错误

            //顶点数量检查：
            //VerticesIndex <= 3：至少需要4个顶点才能形成1个四边形（2个三角形）
            //优化意义：避免提交无效的小批量数据，减少GPU开销

            if (IndicesIndex % 6 != 0 || VerticesIndex <= 3)
                return;

            #region 渲染状态配置
            // 光栅化设置：
            // CullNone：禁用背面剔除（适用于2D场景）
            // 原因：拖尾图元可能从任意角度观察，无固定"背面"
            Main.instance.GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            // ScissorTestEnable=true + ScissorRectangle：启用硬件屏幕裁剪
            // 自动丢弃屏幕外图元片段，减少像素着色器执行
            Main.instance.GraphicsDevice.RasterizerState.ScissorTestEnable = true;
            Main.instance.GraphicsDevice.ScissorRectangle = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            #endregion

            // 矩阵计算（核心差异点）
            Matrix view;
            Matrix projection;
            #region 像素化与普通渲染的区别
            // 特性         像素化模式         常规模式
            // 投影类型      正交投影          透视投影
            // 坐标系      屏幕像素坐标        世界坐标
            // 相机影响         无          受游戏相机控制
            // 渲染目标  离屏RenderTarget     直接到屏幕
            #endregion
            // 像素化特殊处理
            if (MainSettings.Pixelate)
                CalcuatePixelatedPerspectiveMatrices(out view, out projection);
            else
                TestModUtilities.CalculatePerspectiveMatricies(out view, out projection);

            #region shader选择
            // 着色器选择：
            // 优先使用用户自定义着色器(MainSettings.Shader)
            // 默认回退到标准图元着色器
            // 矩阵传递：
            // uWorldViewProjection：合并的视图投影矩阵
            // 着色器内使用：vertexPos * uWorldViewProjection
            var shaderToUse = MainSettings.Shader ?? GameShaders.Misc["CalamityMod:StandardPrimitiveShader"];
            // 着色器配置
            // 查询并设置shader中的值
            // 这样uWorldViewProjection的值就被设置成了view * projection的值。
            // 注意，参数类型必须匹配，而且你不能向shader里没有被声明的参数赋值，否则就会出现NullReference等异常。
            shaderToUse.Shader.Parameters["uWorldViewProjection"].SetValue(view * projection);
            // 应用时机：
            // Apply() 将着色器状态提交到GPU渲染管线
            shaderToUse.Apply();
            #endregion
            Main.NewText("view : " + view);
            Main.NewText("projection : " + projection);
            Main.NewText("view * projection : " + view * projection);
            #region GPU数据更新
            // GPU缓冲区更新
            // 顶点缓冲区：
            // 数据：VertexPosition2DColorTexture 结构数组
            // 参数：(数据源, 起始位置, 元素数量, 选项)
            // 更新顶点缓冲区（动态丢弃旧数据）
            VertexBuffer.SetData(
                data: MainVertices,
                startIndex: 0,
                elementCount: VerticesIndex,
                options: SetDataOptions.Discard
            );
            // 索引缓冲区：
            // 元素类型：16位短整数(IndexElementSize.SixteenBits)
            // 更新索引缓冲区（16位索引）
            IndexBuffer.SetData(
                data: MainIndices,
                startIndex: 0,
                elementCount: IndicesIndex,
                options: SetDataOptions.Discard
            );
            #endregion
            // 设置图形管线状态
            Main.instance.GraphicsDevice.SetVertexBuffer(VertexBuffer);
            Main.instance.GraphicsDevice.Indices = IndexBuffer;
            // 提交绘制命令
            Main.instance.GraphicsDevice.DrawIndexedPrimitives(
                primitiveType: PrimitiveType.TriangleList,
                baseVertex: 0,
                minVertexIndex: 0,
                numVertices: VerticesIndex,
                startIndex: 0,
                primitiveCount: IndicesIndex / 3 // 三角形数量 = 索引数/3
            );
        }
        #endregion

        #region Set Preperation
        private static bool AssignPointsRectangleTrail(Vector2[] positions, PrimitiveSettings settings, int pointsToCreate)
        {
            // 需要手动开启平滑，如果不开启平滑，用线性差值处理
            if (!settings.Smoothen)
            {
                PositionsIndex = 0;

                // 确保没有零向量
                positions = positions.Where(originalPosition => originalPosition != Vector2.Zero).ToArray();

                if (positions.Length <= 2)
                    return false;

                // 在一定长度上重新映射原始位置。
                // 遍历传入的每一个点
                for (int i = 0; i < pointsToCreate; i++)
                {
                    // 平滑进度
                    float completionRatio = i / (float)(pointsToCreate - 1f);
                    // 当前索引
                    int currentIndex = (int)(completionRatio * (positions.Length - 1));
                    // 当前要平滑的点
                    Vector2 currentPoint = positions[currentIndex];
                    // 下一个要平滑的点
                    Vector2 nextPoint = positions[(currentIndex + 1) % positions.Length];

                    // 29FEB2024: Ozzatron: 即使在平滑关闭的情况下，也需要应用偏移功能。
                    Vector2 finalPos = Vector2.Lerp(currentPoint, nextPoint, completionRatio * (positions.Length - 1) % 0.99999f) - Main.screenPosition;
                    if (settings.OffsetFunction != null)
                        finalPos += settings.OffsetFunction(completionRatio);

                    MainPositions[PositionsIndex] = finalPos;
                    PositionsIndex++;
                }
                return true;
            }

            // 由于第一个点是手动添加的，因此应从第二个位置开始添加点，而不是第一个位置。
            PositionsIndex = 1;

            //创建样条线的控制点。
            List<Vector2> controlPoints = new();
            for (int i = 0; i < positions.Length; i++)
            {
                // 不要合并归零的点。
                // 它们几乎可以肯定是不完整的 oldPos 数组的结果。
                if (positions[i] == Vector2.Zero)
                    continue;

                float completionRatio = i / (float)positions.Length;

                Vector2 offset = -Main.screenPosition;

                if (settings.OffsetFunction != null)
                    offset += settings.OffsetFunction(completionRatio);

                controlPoints.Add(positions[i] + offset);
            }

            // 避免索引错误
            if (controlPoints.Count <= 4)
                return false;

            for (int j = 0; j < pointsToCreate; j++)
            {
                float splineInterpolant = j / (float)pointsToCreate;
                float localSplineInterpolant = splineInterpolant * (controlPoints.Count - 1f) % 1f;
                int localSplineIndex = (int)(splineInterpolant * (controlPoints.Count - 1f));

                Vector2 farLeft;
                Vector2 left = controlPoints[localSplineIndex];
                Vector2 right = controlPoints[localSplineIndex + 1];
                Vector2 farRight;

                // 特殊情况：如果样条线尝试访问上一个/下一个索引，但索引已经位于最开始/结束处，只需通过创建一个从前一个虚拟点镜像来作弊一点。
                if (localSplineIndex <= 0)
                {
                    Vector2 mirrored = left * 2f - right;
                    farLeft = mirrored;
                }
                else
                    farLeft = controlPoints[localSplineIndex - 1];

                if (localSplineIndex >= controlPoints.Count - 2)
                {
                    Vector2 mirrored = right * 2f - left;
                    farRight = mirrored;
                }
                else
                    farRight = controlPoints[localSplineIndex + 2];

                MainPositions[PositionsIndex] = Vector2.CatmullRom(farLeft, left, right, farRight, localSplineInterpolant);
                PositionsIndex++;
            }

            // Manually insert the front and end points.
            MainPositions[0] = controlPoints.First();
            MainPositions[PositionsIndex] = controlPoints.Last();
            PositionsIndex++;
            return true;
        }

        private static void AssignVerticesRectangleTrail()
        {
            VerticesIndex = 0;
            for (int i = 0; i < PositionsIndex; i++)
            {
                float completionRatio = (i - 1f) / (float)(PositionsIndex - 1);
                float widthAtVertex = MainSettings.WidthFunction(completionRatio);
                Color vertexColor = MainSettings.ColorFunction(completionRatio);
                Vector2 currentPosition = MainPositions[i];
                Vector2 directionToAhead = i == PositionsIndex - 1 ? (MainPositions[i] - MainPositions[i - 1]).SafeNormalize(Vector2.Zero) : (MainPositions[i + 1] - MainPositions[i]).SafeNormalize(Vector2.Zero);
                Vector2 leftCurrentTextureCoord = new(completionRatio, 0.5f - widthAtVertex * 0.5f);
                Vector2 rightCurrentTextureCoord = new(completionRatio, 0.5f + widthAtVertex * 0.5f);

                // 指向下一个点，与方向远开 90 度，并用它来标记矩形的边缘。
                // 这不会为了性能而使用 RotatedBy（可能有很多跟踪点）。
                // DemonMarisa : RotatedBy不吃性能，别被误导了
                Vector2 sideDirection = new(-directionToAhead.Y, directionToAhead.X);

                Vector2 left = currentPosition - sideDirection * widthAtVertex;
                Vector2 right = currentPosition + sideDirection * widthAtVertex;

                // 如果需要，覆盖初始顶点位置。
                if (i == 0 && MainSettings.InitialVertexPositionsOverride.HasValue && MainSettings.InitialVertexPositionsOverride.Value.Item1 != Vector2.Zero && MainSettings.InitialVertexPositionsOverride.Value.Item2 != Vector2.Zero)
                {
                    left = MainSettings.InitialVertexPositionsOverride.Value.Item1;
                    right = MainSettings.InitialVertexPositionsOverride.Value.Item2;
                }

                // 如果需要，覆盖初始顶点位置。
                // 这些三角形是根据该点的条带宽度定义的。
                // 由此产生的矩形组合构成了轨迹本身。
                MainVertices[VerticesIndex] = new VertexPosition2DColorTexture(left, vertexColor, leftCurrentTextureCoord, widthAtVertex);
                VerticesIndex++;
                MainVertices[VerticesIndex] = new VertexPosition2DColorTexture(right, vertexColor, rightCurrentTextureCoord, widthAtVertex);
                VerticesIndex++;
            }
        }

        private static void AssignIndicesRectangleTrail()
        {
            // 这基本上是将顶点列表中的每个点表示为
            // 指标。这些索引应该组合在一起创建一个小矩形，该矩形的作用
            // 作为小径上的一段。这是通过拆分索引（或者更确切地说，点）来实现的
            // 分成 2 个三角形，这需要 6 个点。
            // 这里的逻辑基本上决定了哪些索引连接在一起。
            IndicesIndex = 0;
            for (short i = 0; i < PositionsIndex - 2; i++)
            {
                short connectToIndex = (short)(i * 2);
                MainIndices[IndicesIndex] = connectToIndex;
                IndicesIndex++;

                MainIndices[IndicesIndex] = (short)(connectToIndex + 1);
                IndicesIndex++;

                MainIndices[IndicesIndex] = (short)(connectToIndex + 2);
                IndicesIndex++;

                MainIndices[IndicesIndex] = (short)(connectToIndex + 2);
                IndicesIndex++;

                MainIndices[IndicesIndex] = (short)(connectToIndex + 1);
                IndicesIndex++;

                MainIndices[IndicesIndex] = (short)(connectToIndex + 3);
                IndicesIndex++;
            }
        }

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

        /// <summary>
        /// 计算顶点着色器使用的透视矩阵。
        /// </summary>
        /// <param name="viewMatrix">The view matrix.</param>
        /// <param name="projectionMatrix">The projection matrix.</param>
        public static void CalculatePerspectiveMatricies(out Matrix viewMatrix, out Matrix projectionMatrix)
        {
            // 常规模式(CalculatePerspectiveMatricies)：
            // 使用游戏标准透视矩阵
            // 包含世界 - 视图 - 投影变换（处理相机移动、缩放等）

            Vector2 zoom = Main.GameViewMatrix.Zoom;
            Matrix zoomScaleMatrix = Matrix.CreateScale(zoom.X, zoom.Y, 1f);

            // 屏幕边界。
            int width = Main.instance.GraphicsDevice.Viewport.Width;
            int height = Main.instance.GraphicsDevice.Viewport.Height;

            // 获取一个面向 Z 轴的矩阵（这些计算是相对于 2D 世界的）。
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
    }
}
