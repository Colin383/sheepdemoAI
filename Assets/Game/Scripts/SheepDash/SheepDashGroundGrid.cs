using UnityEngine;

namespace Game.SheepDash
{
    /// <summary>
    /// 在棋盘平面绘制 14×20（可配置）格子地砖，棋盘格中心与棋子逻辑一致。
    /// </summary>
    public sealed class SheepDashGroundGrid : MonoBehaviour
    {
        [SerializeField] private Color colorA = new Color(0.72f, 0.88f, 0.55f);
        [SerializeField] private Color colorB = new Color(0.58f, 0.76f, 0.42f);
        [SerializeField] private float yOffset = -0.02f;

        public void Rebuild(int width, int height, float cellSize, Vector3 boardOrigin, Transform parent)
        {
            transform.SetParent(parent, false);
            transform.localPosition = Vector3.zero;

            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            var matA = CreateUnlitMaterial(colorA);
            var matB = CreateUnlitMaterial(colorB);

            // Plane 默认在 XZ 平面、法线 +Y；不要用 Quad+Euler(90)，否则正面朝下会被背面剔除，俯视看不到格子。
            const float planeMeshSize = 10f;

            for (var z = 0; z < height; z++)
            {
                for (var x = 0; x < width; x++)
                {
                    var tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
                    tile.name = $"Cell_{x}_{z}";
                    tile.transform.SetParent(transform, false);
                    tile.transform.localRotation = Quaternion.identity;
                    var alt = (x + z) % 2 == 0;
                    var mr = tile.GetComponent<MeshRenderer>();
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    mr.receiveShadows = false;
                    mr.sharedMaterial = alt ? matA : matB;

                    var cx = boardOrigin.x + (x + 0.5f) * cellSize;
                    var cz = boardOrigin.z + (z + 0.5f) * cellSize;
                    tile.transform.position = new Vector3(cx, boardOrigin.y + yOffset, cz);
                    var s = (cellSize / planeMeshSize) * 0.98f;
                    tile.transform.localScale = new Vector3(s, 1f, s);

                    Destroy(tile.GetComponent<MeshCollider>());
                }
            }
        }

        private static Material CreateUnlitMaterial(Color c)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }

            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            var m = new Material(shader);
            if (m.HasProperty("_BaseColor"))
            {
                m.SetColor("_BaseColor", c);
            }
            else if (m.HasProperty("_Color"))
            {
                m.SetColor("_Color", c);
            }
            else
            {
                m.color = c;
            }

            if (m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 0f);
            }

            return m;
        }
    }
}
