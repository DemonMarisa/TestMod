using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TestMod.Assets;
using TestMod.Assets.Effects;
using TestMod.Core.Configs;
using TestMod.Core.Graphics;
using TestMod.Core.Utilities;

namespace TestMod.Core.MetaBalls
{
    public abstract class BaseMetaBall : ModSystem
    {
        #region 基础属性
        /// <summary>
        /// 该粒子存在了多少帧，一般不需要手动修改这个值
        /// </summary>
        public int Time;
        /// <summary>
        /// 粒子的存在时间上限
        /// </summary>
        public int Lifetime = 0;
        public float Scale = 1f;
        public Vector2 Position;
        public Vector2 Velocity;
        public Vector2 Origin;
        public float Rotation;
        /// <summary>
        /// 生命周期的进度，介于0到1之间。
        /// 0表示粒子刚生成，1表示粒子消失。
        /// </summary>
        public float LifetimeRatio => Time / (float)Lifetime;
        public virtual Texture2D Texture => TextureRegistry.WhiteCircle.Value;
        public virtual Texture2D BgTexture => TextureRegistry.StreamGougeTexture.Value;
        #endregion
        // 这个元球的列表
        public static readonly List<BaseMetaBall> ThisActiveMetaBalls = [];
        // 这个元球对应的渲染目标
        public static RenderTarget2D AlphaTexture;
        #region 加载卸载
        public override void Load()
        {
            // 初始化渲染目标
            ResizeRenderTarget();
            // 在检查Mono时进行预渲染
            On_Main.CheckMonoliths += DrawRenderTarget;
            On_Main.DrawDust += PrepareRenderTarget;
        }

        public override void Unload()
        {
            AlphaTexture?.Dispose();
            AlphaTexture = null;
            ThisActiveMetaBalls.Clear();

            On_Main.CheckMonoliths -= DrawRenderTarget;
            On_Main.DrawDust -= PrepareRenderTarget;
        }

        public static void ResizeRenderTarget()
        {
            if (Main.dedServ)
                return;

            Main.QueueMainThreadAction(() =>
            {
                AlphaTexture?.Dispose();
                AlphaTexture = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
            });
        }
        #endregion

        #region 逻辑部分
        /// <summary>
        /// 在世界内生成粒子
        /// </summary>
        /// <returns></returns>
        public BaseMetaBall Spawn()
        {
            if (Main.netMode == NetmodeID.Server)
                return this;

            // 初始化时间
            Time = 0;
            // 如果粒子数量过多，则清除第一个粒子并添加
            if (ThisActiveMetaBalls.Count > TestConfig.Instance.ParticleLimit)
                ThisActiveMetaBalls.RemoveAt(0);

            // 用于控制总数的列表
            ThisActiveMetaBalls.Add(this);

            OnSpawn();
            return this;
        }

        public virtual void OnSpawn()
        {
        }
        public virtual void Update()
        {
        }

        public virtual void OnKill()
        {
        }

        // 粒子更新
        public override void PostUpdateDusts()
        {
            if (Main.dedServ)
                return;

            if (ThisActiveMetaBalls.Count == 0)
                return;

            if (RenderTargetsManager.ScreenSizeChanged)
                ResizeRenderTarget();

            for (int i = 0; i < ThisActiveMetaBalls.Count; i++)
            {
                ThisActiveMetaBalls[i].Update();
                ThisActiveMetaBalls[i].Position += ThisActiveMetaBalls[i].Velocity;
                ThisActiveMetaBalls[i].Time++;

                if (ThisActiveMetaBalls[i].Time >= ThisActiveMetaBalls[i].Lifetime)
                    ThisActiveMetaBalls.RemoveAt(i);
            }
        }
        #endregion

        #region 外部渲染使用
        public virtual void DrawRenderTarget(On_Main.orig_CheckMonoliths orig)
        {
            if (Main.dedServ)
            {
                orig();
                return;
            }

            if (ThisActiveMetaBalls.Count == 0)
            {
                orig();
                return;
            }

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null);

            Main.graphics.GraphicsDevice.Textures[0] = AlphaTexture;
            Main.graphics.GraphicsDevice.Textures[1] = BgTexture;

            TestShaders.MetaballShader.Parameters["bakcGroundSize"].SetValue(BgTexture.Size());
            TestShaders.MetaballShader.Parameters["renderTargetSize"].SetValue(AlphaTexture.Size());
            TestShaders.MetaballShader.Parameters["edgeColor"].SetValue(new Color(255, 0, 255, 255).ToVector4());
            TestShaders.MetaballShader.Parameters["uTime"].SetValue((float)Main.time);

            TestShaders.MetaballShader.CurrentTechnique.Passes[0].Apply();

            Main.spriteBatch.Draw(AlphaTexture, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
        }

        public virtual void PrepareRenderTarget(On_Main.orig_DrawDust orig, Main self)
        {
            if (Main.dedServ)
            {
                orig(self);
                return;
            }

            if (ThisActiveMetaBalls.Count == 0)
            {
                orig(self);
                return;
            }

            TestModUtilities.SwapToTarget(AlphaTexture);

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null);

            for (int i = 0; i < ThisActiveMetaBalls.Count; i++)
            {
                Main.spriteBatch.Draw(Texture, ThisActiveMetaBalls[i].Position - Main.screenPosition, null, Color.White, Rotation, Texture.Size() / 2, ThisActiveMetaBalls[i].Scale, 0, 0);
            }

            Main.spriteBatch.End();

            Main.graphics.GraphicsDevice.SetRenderTargets(null);
        }
        #endregion
    }
}
