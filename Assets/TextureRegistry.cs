using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;

namespace TestMod.Assets
{
    public class TextureRegistry : ModSystem
    {
        #region 路径
        public static string ExtraTexturesPath => "TestMod/Assets/ExtraTextures";
        public static string TexturesPath => "TestMod/Assets/Textures";
        #endregion

        #region 材质
        #region ShizukuSword
        public static Asset<Texture2D> ShizukuSwordGlow { get; private set; }
        public static Asset<Texture2D> ShizukuSwordTrail { get; private set; }
        public static Asset<Texture2D> WhiteCube { get; private set; }
        public static Asset<Texture2D> WhiteCircle { get; private set; }
        public static Asset<Texture2D> InvisibleProj { get; private set; }
        public static Asset<Texture2D> StreamGougeTexture { get; private set; }
        #endregion
        #endregion

        #region 加载卸载
        public override void Load()
        {
            ShizukuSwordTrail = ModContent.Request<Texture2D>($"{ExtraTexturesPath}/Trails/ShizukuSword_Trail", AssetRequestMode.ImmediateLoad);
            ShizukuSwordGlow = ModContent.Request<Texture2D>($"{ExtraTexturesPath}/Trails/ShizukuSword_Glow", AssetRequestMode.ImmediateLoad);

            WhiteCube = ModContent.Request<Texture2D>($"{TexturesPath}/WhiteCube", AssetRequestMode.ImmediateLoad);
            WhiteCircle = ModContent.Request<Texture2D>($"{TexturesPath}/WhiteCircle", AssetRequestMode.ImmediateLoad);
            InvisibleProj = ModContent.Request<Texture2D>($"{TexturesPath}/InvisibleProj", AssetRequestMode.ImmediateLoad);

            StreamGougeTexture = ModContent.Request<Texture2D>($"{ExtraTexturesPath}/BackGrounds/StreamGougeLayer", AssetRequestMode.ImmediateLoad);
        }

        public override void Unload()
        {
            ShizukuSwordTrail = null;
            ShizukuSwordGlow = null;

            WhiteCube = null;
            WhiteCircle = null;

            InvisibleProj = null;
            StreamGougeTexture = null;
        }
        #endregion
    }
}
