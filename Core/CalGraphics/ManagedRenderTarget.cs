using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace TestMod.Core.Graphics
{
    /// <summary>
    /// Wrapper class for <see cref="RenderTarget2D"/> that safely handles resizing, unloading and auto-disposal if not currently in use to save on GPU memory.
    /// </summary>
    public class ManagedRenderTarget : IDisposable
    {
        private RenderTarget2D target;

        public readonly RenderTargetCreationCondition CreationCondition;

        public readonly bool ShouldResetUponScreenResize;

        public readonly bool ShouldAutoDispose;

        public bool WaitingForFirstInitialization
        {
            get;
            private set;
        } = true;

        public bool IsUninitialized => target is null || target.IsDisposed;

        public bool IsDisposed
        {
            get;
            private set;
        }

        /// <summary>
        /// The actual <see cref="RenderTarget2D"/> instance that the wrapper contains.
        /// </summary>
        public RenderTarget2D Target
        {
            get
            {
                if (IsUninitialized)
                {
                    target = CreationCondition(Main.screenWidth, Main.screenHeight);
                    WaitingForFirstInitialization = false;
                    IsDisposed = false;
                }

                TimeSinceLastAccessed = 0;
                return target;
            }
            private set => target = value;
        }

        public int Width => Target.Width;

        public int Height => Target.Height;

        public Vector2 Size => new(Width, Height);

        /// <summary>
        /// How many frames since this target has been gotten. Used to dispose of unused targets for the sake of performance.
        /// </summary>
        public int TimeSinceLastAccessed;

        public delegate RenderTarget2D RenderTargetCreationCondition(int screenWidth, int screenHeight);

        // 出于某种原因，向此构造函数添加更多参数会导致非常低端的 pc 在 FNA 中崩溃。我无法弄清楚为什么，所以不要使用它们。
        public static RenderTarget2D CreateScreenSizedTarget(int screenWidth, int screenHeight) => new(Main.instance.GraphicsDevice, screenWidth, screenHeight);

        public ManagedRenderTarget(bool shouldResetUponScreenResize, RenderTargetCreationCondition creationCondition, bool shouldAutoDispose = true)
        {
            ShouldResetUponScreenResize = shouldResetUponScreenResize;
            CreationCondition = creationCondition;
            ShouldAutoDispose = shouldAutoDispose;
            RenderTargetManager.ManagedTargets.Add(this);
        }

        /// <summary>
        /// Sets the current render target to the provided one.
        /// </summary>
        /// <param name="target">The render target to swap to</param>
        /// <param name="flushColor">The color to clear the screen with. Transparent by default</param>
        public void SwapTo(Color? flushColor = null) => Target.SwapTo(flushColor);

        /// <summary>
        /// Automatically called by <see cref="RenderTargetManager"/>, do not call!
        /// </summary>
        public void Dispose()
        {
            if (IsDisposed)
                return;

            IsDisposed = true;
            target?.Dispose();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Automatically called by <see cref="RenderTargetManager"/>, do not call!
        /// </summary>
        public void Recreate(int screenWidth, int screenHeight)
        {
            Dispose();
            IsDisposed = false;

            target = CreationCondition(screenWidth, screenHeight);
            TimeSinceLastAccessed = 0;
        }

        public static implicit operator RenderTarget2D(ManagedRenderTarget target) => target.Target;
    }
}
