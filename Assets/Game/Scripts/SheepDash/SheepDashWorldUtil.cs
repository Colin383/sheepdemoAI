using UnityEngine;

namespace Game.SheepDash
{
    public static class SheepDashWorldUtil
    {
        public static Vector3 CellCenterWorld(int x, int z, float cellSize, Vector3 boardOrigin)
        {
            return boardOrigin + new Vector3((x + 0.5f) * cellSize, 0f, (z + 0.5f) * cellSize);
        }

        /// <summary>
        /// 双格羊包围盒中心：尾格中心与头格中心的平均，再抬高半身高。
        /// </summary>
        public static Vector3 ComputeSheepCenterWorld(
            int tailX,
            int tailZ,
            SheepDashGridDirection direction,
            float cellSize,
            Vector3 boardOrigin,
            float bodyHeight)
        {
            SheepDashGridDirectionUtil.ToDelta(direction, out var dx, out var dz);
            var hx = tailX + dx;
            var hz = tailZ + dz;
            var tc = CellCenterWorld(tailX, tailZ, cellSize, boardOrigin);
            var hc = CellCenterWorld(hx, hz, cellSize, boardOrigin);
            var c = (tc + hc) * 0.5f;
            c.y += bodyHeight * 0.5f;
            return c;
        }
    }
}
