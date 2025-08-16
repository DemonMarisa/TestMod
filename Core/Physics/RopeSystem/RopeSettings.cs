using Microsoft.Xna.Framework;

namespace TestMod.Core.Physics.RopeSystem
{
    /// <summary>
    /// 绳段要传入的信息
    /// </summary>
    public struct RopeSettings(int fixedInPlaceIndex, bool respondToEntityMovement, bool respondToWind, float mass = 1f, Vector2? tileColliderArea = null)
    {
        /// <summary>
        /// 数组中的第几个点是固定的，注意使用的时候不要越界访问
        /// -1就是没有固定的点
        /// </summary>
        public int FixedInPlaceIndex = fixedInPlaceIndex;

        /// <summary>
        /// 是否对实体（如玩家）的移动做出响应。
        /// </summary>
        public bool RespondToEntityMovement = respondToEntityMovement;

        /// <summary>
        /// 是否对风做出响应。
        /// </summary>
        public bool RespondToWind = respondToWind;

        /// <summary>
        /// 如果有物块碰撞时，检测的碰撞区域
        /// </summary>
        public Vector2? TileColliderArea = tileColliderArea;

        /// <summary>
        /// 绳子每一个节点的质量
        /// </summary>
        public float Mass = mass;
    }
}
