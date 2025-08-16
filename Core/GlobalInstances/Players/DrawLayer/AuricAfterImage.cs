using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Map;
using Terraria.ModLoader;
using TestMod.Content.Items;
using TestMod.Core.Configs;

namespace TestMod.Core.GlobalInstances.Players.DrawLayer
{
    public class AuricAfterImage : PlayerDrawLayer
    {
        // 残影绘制，在这里画完后图层在玩家上方，要在别的地方再画一遍玩家才可以
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.LastVanillaLayer);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            return false;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            var modPlayer = drawPlayer.GetModPlayer<TestModPlayer>();
            List<DrawData> existingDrawData = drawInfo.DrawDataCache;

            for (float i = 0f; i < modPlayer.OldPositions.Length; i += 1.7f)
            {
                float completionRatio = i / (float)modPlayer.OldPositions.Length;
                float scale = MathHelper.Lerp(1f, 0.6f, completionRatio);
                float opacity = MathHelper.Lerp(0.12f, 0.03f, completionRatio);
                List<DrawData> afterimages = new List<DrawData>();
                for (int j = 0; j < existingDrawData.Count; j++)
                {
                    var drawData = existingDrawData[j];
                    drawData.position = existingDrawData[j].position - drawPlayer.position + drawPlayer.oldPosition;
                    drawData.color = Color.Goldenrod * opacity;
                    drawData.scale = new Vector2(scale);
                    afterimages.Add(drawData);

                    var drawData2 = existingDrawData[j];
                    drawData2.position = existingDrawData[j].position - drawPlayer.position + drawPlayer.oldPosition;
                    drawData2.color = Color.DarkGoldenrod * opacity;
                    drawData2.scale = new Vector2(scale);
                    afterimages.Add(drawData2);
                }
                drawInfo.DrawDataCache.AddRange(afterimages);
            }
        }
    }
}
