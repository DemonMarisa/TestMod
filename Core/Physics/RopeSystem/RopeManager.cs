using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace TestMod.Core.Physics.RopeSystem
{
    public class RopeManager : ModSystem
    {
        public static readonly List<BaseRope> ActiveRope = [];

        #region 加载卸载
        public override void Load()
        {
            On_Main.DrawDust += DrawRopes;
        }
        public override void Unload()
        {
            On_Main.DrawDust -= DrawRopes;
        }
        #endregion

        /// <summary>
        /// 清除世界状态时调用（例如退出世界时）。
        /// </summary>
        public override void ClearWorld()
        {
            ActiveRope.Clear();
        }

        /// <summary>
        /// 在世界更新后调用
        /// </summary>
        public override void PostUpdateWorld()
        {
            if (Main.dedServ)
                return;

            if (ActiveRope.Count == 0)
                return;

            for (var i = 0; i < ActiveRope.Count; i++)
            {
                ActiveRope[i].BaseUpdate();
            }

            // 移除生命周期已结束的粒子
            ActiveRope.RemoveAll(rope =>
            {
                if (rope.ShouldKill)
                {
                    rope.OnKill();
                    return true;
                }
                return false;
            });
        }

        // 绘制粒子
        public static void DrawRopes(On_Main.orig_DrawDust orig, Main self)
        {
            // 调用源
            orig(self);

            if (Main.dedServ)
                return;

            if (ActiveRope.Count == 0)
                return;

            #region 渲染粒子
            for (int i = 0; i < ActiveRope.Count; i++)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

                ActiveRope[i].Draw();

                Main.spriteBatch.End();
            }
            #endregion
        }
    }
}
