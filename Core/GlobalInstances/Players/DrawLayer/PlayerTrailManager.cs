using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace TestMod.Core.GlobalInstances.Players.DrawLayer
{
    public class PlayerTrailManager : ModSystem
    {
        public static bool CanDrawAfterImage = false;
        public override void Load()
        {
            On_Main.DrawPlayers_AfterProjectiles += DrawPlayers_AfterProjectiles;
        }
        public override void Unload()
        {
            On_Main.DrawPlayers_AfterProjectiles -= DrawPlayers_AfterProjectiles;
        }

        public static void DrawPlayers_AfterProjectiles(On_Main.orig_DrawPlayers_AfterProjectiles orig, Main self)
        {
            Player player = Main.player[Main.myPlayer];

            CanDrawAfterImage = true;

            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);

            Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.position, 0, player.Center);

            Main.spriteBatch.End();

            CanDrawAfterImage = false;

            orig(self);
        }
    }
}
