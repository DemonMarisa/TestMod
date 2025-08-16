using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace TestMod.Core.GlobalInstances.Players
{
    public class TestModPlayer : ModPlayer
    {
        public Vector2[] OldPositions = new Vector2[8];

        public override void PostUpdateMiscEffects()
        {
            // Go through the old positions for the player.
            for (int i = OldPositions.Length - 1; i > 0; i--)
            {
                if (OldPositions[i - 1] == Vector2.Zero)
                    OldPositions[i - 1] = Player.position;

                OldPositions[i] = OldPositions[i - 1];
            }
            OldPositions[0] = Player.position;
        }
    }
}
