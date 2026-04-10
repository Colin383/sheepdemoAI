using DG.Tweening;
using UnityEngine;

namespace Game.SheepDash
{
    /// <summary>
    /// 双格羊占位：身体沿头尾方向拉长；红色为头、蓝色为尾（相对滑动朝向）。
    /// </summary>
    public sealed class SheepDashPieceView : MonoBehaviour
    {
        [SerializeField] private Transform bodyRoot;
        [SerializeField] private MeshRenderer bodyRenderer;
        [SerializeField] private MeshRenderer headMarker;
        [SerializeField] private MeshRenderer tailMarker;

        public int PieceId { get; private set; }

        public void Initialize(int pieceId, SheepDashPieceKind kind)
        {
            PieceId = pieceId;
            if (!bodyRoot)
            {
                BuildVisuals();
            }

            if (bodyRenderer)
            {
                bodyRenderer.material.color = KindToBodyColor(kind);
            }

            if (headMarker)
            {
                headMarker.material.color = new Color(0.95f, 0.25f, 0.2f);
            }

            if (tailMarker)
            {
                tailMarker.material.color = new Color(0.2f, 0.45f, 1f);
            }
        }

        /// <summary>
        /// 根据尾格与朝向设置世界位置与旋转（头 = 尾 + 朝向）。
        /// </summary>
        public void ApplyFromPiece(SheepDashPiece piece, float cellSize, float bodyHeight, Vector3 boardOrigin)
        {
            var center = SheepDashWorldUtil.ComputeSheepCenterWorld(
                piece.TailX,
                piece.TailZ,
                piece.Direction,
                cellSize,
                boardOrigin,
                bodyHeight);

            transform.position = center;
            transform.rotation = Quaternion.Euler(0f, DirectionToYaw(piece.Direction), 0f);

            var length = cellSize * 2f * 0.92f;
            var thick = cellSize * 0.72f;
            if (bodyRoot)
            {
                bodyRoot.localScale = new Vector3(thick, bodyHeight, length);
            }

            var halfLen = length * 0.5f;
            const float markerR = 0.12f;
            if (headMarker)
            {
                headMarker.transform.localPosition = new Vector3(0f, bodyHeight * 0.55f, halfLen - markerR);
                headMarker.transform.localScale = Vector3.one * markerR * 2f;
            }

            if (tailMarker)
            {
                tailMarker.transform.localPosition = new Vector3(0f, bodyHeight * 0.55f, -halfLen + markerR);
                tailMarker.transform.localScale = Vector3.one * markerR * 2f;
            }

            var col = GetComponent<BoxCollider>();
            if (col)
            {
                col.center = new Vector3(0f, bodyHeight * 0.5f, 0f);
                col.size = new Vector3(cellSize * 0.85f, bodyHeight, cellSize * 2f * 0.92f);
            }
        }

        private void BuildVisuals()
        {
            var bodyGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bodyGo.name = "Body";
            bodyGo.transform.SetParent(transform, false);
            bodyRoot = bodyGo.transform;
            bodyRenderer = bodyGo.GetComponent<MeshRenderer>();
            Destroy(bodyGo.GetComponent<Collider>());

            var headGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            headGo.name = "Head";
            headGo.transform.SetParent(transform, false);
            headMarker = headGo.GetComponent<MeshRenderer>();
            Destroy(headGo.GetComponent<Collider>());

            var tailGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tailGo.name = "Tail";
            tailGo.transform.SetParent(transform, false);
            tailMarker = tailGo.GetComponent<MeshRenderer>();
            Destroy(tailGo.GetComponent<Collider>());

            var box = gameObject.AddComponent<BoxCollider>();
            box.center = Vector3.up * 0.25f;
            box.size = new Vector3(0.85f, 0.5f, 1.85f);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        private static float DirectionToYaw(SheepDashGridDirection d)
        {
            return d switch
            {
                SheepDashGridDirection.North => 0f,
                SheepDashGridDirection.East => 90f,
                SheepDashGridDirection.South => 180f,
                SheepDashGridDirection.West => -90f,
                _ => 0f,
            };
        }

        private static Color KindToBodyColor(SheepDashPieceKind kind)
        {
            return kind switch
            {
                SheepDashPieceKind.WhiteSheep => new Color(0.95f, 0.95f, 0.95f),
                SheepDashPieceKind.PinkSheep => new Color(1f, 0.65f, 0.75f),
                _ => Color.white,
            };
        }
    }
}
