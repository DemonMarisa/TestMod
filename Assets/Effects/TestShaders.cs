using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace TestMod.Assets.Effects
{
    public class TestShaders : ModSystem
    {
        // 当未提供特定着色器时，用作基本绘图的默认值。此着色器仅渲染顶点颜色数据，无需修改。
        private const string ShaderPath = "Assets/Effects/Overlays/";
        internal const string ShaderPrefix = "TestMod:";
        // 用于法杖发射弹幕的shader
        public static Effect StandardPrimitiveShader;

        public static Effect FadedUVMapStreak;

        // 测试用灰度shader
        public static Effect npcEffect;
        // 测试用彩虹shader
        public static Effect RainbowScale;
        // 测试用白色描边shader
        public static Effect WhiteEdge;

        public static Effect MetaballShader;

        public static void LoadShaders()
        {
            if (Main.dedServ)
                return;

            // Shorthand to load shaders immediately.
            // Strings provided to LoadShader are the .xnb file paths.
            static Effect LoadShader(string path)
            {
                return TestMod.Instance.Assets.Request<Effect>($"{ShaderPath}{path}", AssetRequestMode.ImmediateLoad).Value;
            }

            StandardPrimitiveShader = LoadShader("StandardPrimitiveShader");
            RegisterMiscShader(StandardPrimitiveShader, "PrimitivePass", "StandardPrimitiveShader");

            FadedUVMapStreak = LoadShader("FadedUVMapStreak");
            RegisterMiscShader(FadedUVMapStreak, "TrailPass", "FadedUVMapStreak");
            /*
            // These two shaders are often (but not always) used together.
            MetaballEdgeShader = LoadShader("Metaballs/MetaballEdgeShader");
            RegisterMiscShader(MetaballEdgeShader, "ParticlePass", "MetaballEdge");
            */
            npcEffect = LoadShader("GrayScale");
            RegisterMiscShader(npcEffect, "Test", "GrayScale");

            RainbowScale = LoadShader("RainbowScale");
            RegisterMiscShader(RainbowScale, "Rainbow", "RainbowScale");

            WhiteEdge = LoadShader("WhiteEdge");
            RegisterMiscShader(RainbowScale, "Edge", "WhiteEdge");

            MetaballShader = LoadShader("MetaBallShader");
            RegisterMiscShader(MetaballShader, "TestModMetalBallPass", "MetaBallShader");
        }

        public static void RegisterMiscShader(Effect shader, string passName, string registrationName)
        {
            Ref<Effect> shaderPointer = new(shader);
            MiscShaderData passParamRegistration = new(shaderPointer, passName);
            GameShaders.Misc[$"{ShaderPrefix}{registrationName}"] = passParamRegistration;
        }
    }
}
