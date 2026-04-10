using UnityEngine;

namespace Game.SheepDash
{
    /// <summary>
    /// 小鸡：单格黄色方块，无头尾；放在 Ignore Raycast 层，点击只选羊。
    /// </summary>
    public sealed class SheepDashChickenView : MonoBehaviour
    {
        public int ChickenId { get; private set; }

        public void Initialize(int chickenId, float cellSize, float bodyHeight, Vector3 boardOrigin)
        {
            ChickenId = chickenId;
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Mesh";
            cube.transform.SetParent(transform, false);
            cube.transform.localPosition = new Vector3(0f, bodyHeight * 0.5f, 0f);
            cube.transform.localScale = new Vector3(cellSize * 0.88f, bodyHeight * 0.95f, cellSize * 0.88f);
            var mr = cube.GetComponent<MeshRenderer>();
            mr.material.color = new Color(1f, 0.92f, 0.2f);
            Destroy(cube.GetComponent<Collider>());

            var ignoreLayer = LayerMask.NameToLayer("Ignore Raycast");
            if (ignoreLayer >= 0)
            {
                gameObject.layer = ignoreLayer;
            }
        }

        public void SetCellPosition(int x, int z, float cellSize, float bodyHeight, Vector3 boardOrigin)
        {
            var c = SheepDashWorldUtil.CellCenterWorld(x, z, cellSize, boardOrigin);
            c.y += bodyHeight * 0.5f;
            transform.position = c;
        }
    }
}
