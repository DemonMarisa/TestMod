using Microsoft.Xna.Framework.Graphics;

namespace TestMod.Core.Graphics.PixelRenderingSystem
{
    public enum DrawhookLayer
    {
        BehindProjectile,
        AfterProjectile
    }

    public interface IDrawPixelated
    {
        public DrawhookLayer Layer
        {
            get;
        }

        public void DrawPixelated(SpriteBatch spriteBatch);
    }
}
