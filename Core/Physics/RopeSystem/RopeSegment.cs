using Microsoft.Xna.Framework;

namespace TestMod.Core.Physics.RopeSystem
{
    /// <summary>
    /// 储存一个绳段的信息，包含位置、速度等物理数据，以及确定绳索是否固定到位且不受标准物理约束的值。
    /// </summary>
    public struct RopeSegment(Vector2 position)
    {
        /// <summary>
        /// 体节的当前位置
        /// </summary>
        public Vector2 Position = position;

        /// <summary>
        /// 体节上一帧的位置
        /// </summary>
        public Vector2 OldPosition = position;

        /// <summary>
        /// 是否固定
        /// </summary>
        public bool FixedInPlace;
    }
}
