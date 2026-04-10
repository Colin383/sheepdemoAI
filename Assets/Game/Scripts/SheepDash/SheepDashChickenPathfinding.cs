using System.Collections.Generic;
using UnityEngine;

namespace Game.SheepDash
{
    /// <summary>
    /// 小鸡四连通 BFS：从当前格走到任意边界格（最短），用于自动离场。
    /// </summary>
    public static class SheepDashChickenPathfinding
    {
        private static readonly Vector2Int[] Dirs =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
        };

        /// <summary>
        /// 若存在到达棋盘边界的空路径，返回从起点到某一格边界格（含）的格子序列；否则 false。
        /// </summary>
        public static bool TryFindExitPath(SheepDashBoardModel model, ChickenPiece chicken, out List<Vector2Int> pathCells)
        {
            pathCells = null;
            var sx = chicken.X;
            var sz = chicken.Z;
            var w = model.Width;
            var h = model.Height;

            if (IsBorder(sx, sz, w, h))
            {
                pathCells = new List<Vector2Int> { new Vector2Int(sx, sz) };
                return true;
            }

            var visited = new bool[w, h];
            var parent = new Vector2Int[w, h];
            var hasParent = new bool[w, h];
            var q = new Queue<Vector2Int>();
            q.Enqueue(new Vector2Int(sx, sz));
            visited[sx, sz] = true;

            Vector2Int? goal = null;

            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                if (IsBorder(cur.x, cur.y, w, h))
                {
                    goal = cur;
                    break;
                }

                for (var d = 0; d < Dirs.Length; d++)
                {
                    var nx = cur.x + Dirs[d].x;
                    var nz = cur.y + Dirs[d].y;
                    if (nx < 0 || nx >= w || nz < 0 || nz >= h)
                    {
                        continue;
                    }

                    if (visited[nx, nz])
                    {
                        continue;
                    }

                    if (IsBlockedForChicken(model, nx, nz, chicken))
                    {
                        continue;
                    }

                    visited[nx, nz] = true;
                    parent[nx, nz] = cur;
                    hasParent[nx, nz] = true;
                    q.Enqueue(new Vector2Int(nx, nz));
                }
            }

            if (goal == null)
            {
                return false;
            }

            var path = new List<Vector2Int>();
            var g = goal.Value;
            path.Add(g);
            while (g.x != sx || g.y != sz)
            {
                if (!hasParent[g.x, g.y])
                {
                    return false;
                }

                g = parent[g.x, g.y];
                path.Add(g);
            }

            path.Reverse();
            pathCells = path;
            return pathCells.Count > 0;
        }

        private static bool IsBorder(int x, int z, int w, int h)
        {
            return x == 0 || x == w - 1 || z == 0 || z == h - 1;
        }

        private static bool IsBlockedForChicken(SheepDashBoardModel model, int x, int z, ChickenPiece self)
        {
            if (model.GetPieceAt(x, z) != null)
            {
                return true;
            }

            var ch = model.GetChickenAt(x, z);
            return ch != null && ch != self;
        }
    }
}
