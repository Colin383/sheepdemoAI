using System.Collections.Generic;

namespace Game.SheepDash
{
    /// <summary>
    /// 滑动演算结果（不修改棋盘时可先计算，再在动画结束后 Apply）。
    /// </summary>
    public sealed class SheepDashSlideOutcome
    {
        public SheepDashPiece Piece;
        public SheepDashSlideResult Result;
        /// <summary>
        /// 尾格在每一步滑动后的位置（含起点）。用于动画与中心点推算。
        /// </summary>
        public List<(int tailX, int tailZ)> TailPathPoints = new List<(int, int)>();
        /// <summary>
        /// <see cref="SheepDashSlideResult.Moved"/> 时最终尾格。
        /// </summary>
        public int FinalTailX;
        public int FinalTailZ;
        /// <summary>
        /// 离场时：尾格目标（可能越界），用于把羊滑出棋盘。
        /// </summary>
        public bool HasExitTailBeyondBounds;
        public int ExitTailX;
        public int ExitTailZ;
    }
}
