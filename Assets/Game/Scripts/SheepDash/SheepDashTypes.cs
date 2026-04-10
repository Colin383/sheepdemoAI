using System;
using UnityEngine;

namespace Game.SheepDash
{
    /// <summary>
    /// 网格朝向：X 为左右，Z 为前后（对应世界坐标）。
    /// </summary>
    public enum SheepDashGridDirection
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3,
    }

    public enum SheepDashPieceKind
    {
        WhiteSheep = 0,
        PinkSheep = 1,
    }

    public enum SheepDashSlideResult
    {
        Invalid = 0,
        BlockedNoMove = 1,
        Moved = 2,
        Escaped = 3,
    }

    /// <summary>
    /// 尾格坐标 + 朝向（头在尾格沿朝向的下一格），羊占两格。
    /// </summary>
    [Serializable]
    public struct SheepDashPieceSpawn
    {
        public int TailX;
        public int TailZ;
        public SheepDashGridDirection Direction;
        public SheepDashPieceKind Kind;
    }

    /// <summary>小鸡出生格（占一格，无朝向）。</summary>
    [Serializable]
    public struct SheepDashChickenSpawn
    {
        public int X;
        public int Z;
    }

    public static class SheepDashGridDirectionUtil
    {
        public static SheepDashGridDirection Opposite(SheepDashGridDirection d)
        {
            return d switch
            {
                SheepDashGridDirection.North => SheepDashGridDirection.South,
                SheepDashGridDirection.South => SheepDashGridDirection.North,
                SheepDashGridDirection.East => SheepDashGridDirection.West,
                SheepDashGridDirection.West => SheepDashGridDirection.East,
                _ => d,
            };
        }

        /// <summary>
        /// 网格增量 (dx, dz)。North 为 +Z。
        /// </summary>
        public static void ToDelta(SheepDashGridDirection d, out int dx, out int dz)
        {
            switch (d)
            {
                case SheepDashGridDirection.North:
                    dx = 0;
                    dz = 1;
                    break;
                case SheepDashGridDirection.South:
                    dx = 0;
                    dz = -1;
                    break;
                case SheepDashGridDirection.East:
                    dx = 1;
                    dz = 0;
                    break;
                case SheepDashGridDirection.West:
                    dx = -1;
                    dz = 0;
                    break;
                default:
                    dx = 0;
                    dz = 0;
                    break;
            }
        }
    }
}
