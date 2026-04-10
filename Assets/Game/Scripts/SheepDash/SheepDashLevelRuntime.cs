using System.Collections.Generic;
using Bear.Logger;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Game.SheepDash
{
    /// <summary>
    /// Sheep Dash 堵车原型：14×20 棋盘（可改）、双格羊、滑动 DOTween 动画、头(红)/尾(蓝) 标记。
    /// </summary>
    public sealed class SheepDashLevelRuntime : MonoBehaviour, IDebuger
    {
        [Header("Board")]
        [SerializeField] private int boardWidth = 14;
        [SerializeField] private int boardHeight = 20;
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private Vector3 boardOrigin = Vector3.zero;
        [SerializeField] private float pieceHeight = 0.55f;
        [SerializeField] private int randomSeed;

        [Header("Animation")]
        [SerializeField] private float slideStepDuration = 0.14f;

        [Header("Level")]
        [Tooltip("内置关索引：0=大图堵车关，1=教学小关，2=小鸡演示，3=参考图对称人形关（羊+鸡）。仅当下方 initialSpawns 为空时生效。")]
        [SerializeField] private int startLevelIndex;
        [SerializeField] private List<SheepDashPieceSpawn> initialSpawns = new List<SheepDashPieceSpawn>();
        [SerializeField] private List<SheepDashChickenSpawn> chickenSpawns = new List<SheepDashChickenSpawn>();

        [Header("Ground")]
        [SerializeField] private bool buildGroundTiles = true;

        [Header("Input (editor/dev)")]
        [SerializeField] private LayerMask raycastMask = ~0;
        [SerializeField] private Camera targetCamera;

        [Header("Events")]
        [SerializeField] private UnityEvent onVictory;

        private SheepDashBoardModel _model;
        private readonly Dictionary<int, SheepDashPieceView> _views = new Dictionary<int, SheepDashPieceView>();
        private bool _isAnimating;
        private SheepDashGroundGrid _groundGrid;
        private int _currentLevelIndex;
        private readonly Dictionary<int, SheepDashChickenView> _chickenViews = new Dictionary<int, SheepDashChickenView>();

        /// <summary>当前内置关索引（与 <see cref="SheepDashSampleLevels.LevelCount"/> 对应）。</summary>
        public int CurrentLevelIndex => _currentLevelIndex;

        private void Awake()
        {
            if (!targetCamera)
            {
                targetCamera = Camera.main;
            }

            if (initialSpawns == null || initialSpawns.Count == 0)
            {
                _currentLevelIndex = Mathf.Clamp(startLevelIndex, 0, SheepDashSampleLevels.LevelCount - 1);
                var data = SheepDashSampleLevels.GetLevelData(_currentLevelIndex);
                initialSpawns = data.Sheep;
                chickenSpawns = data.Chickens ?? new List<SheepDashChickenSpawn>();
            }
            else
            {
                _currentLevelIndex = Mathf.Clamp(startLevelIndex, 0, SheepDashSampleLevels.LevelCount - 1);
                if (chickenSpawns == null)
                {
                    chickenSpawns = new List<SheepDashChickenSpawn>();
                }
            }

            EnsureBoardCoversSpawns();

            if (buildGroundTiles)
            {
                var groundGo = new GameObject("SheepDash_Ground");
                groundGo.transform.SetParent(transform, false);
                _groundGrid = groundGo.AddComponent<SheepDashGroundGrid>();
                _groundGrid.Rebuild(boardWidth, boardHeight, cellSize, boardOrigin, transform);
            }

            BuildModelFromSpawns();
            SpawnViews();
        }

        private void Start()
        {
            ProcessChickensAutomatically();
        }

        /// <summary>
        /// 场景里若曾保存过 6×8 等小棋盘，会覆盖脚本默认值；按当前关卡占用格扩展宽高，避免大图关仍用 6×8。
        /// </summary>
        private void EnsureBoardCoversSpawns()
        {
            var hasSheep = initialSpawns != null && initialSpawns.Count > 0;
            var hasChicken = chickenSpawns != null && chickenSpawns.Count > 0;
            if (!hasSheep && !hasChicken)
            {
                return;
            }

            var maxX = 0;
            var maxZ = 0;
            if (hasSheep)
            {
                for (var i = 0; i < initialSpawns.Count; i++)
                {
                    var s = initialSpawns[i];
                    SheepDashGridDirectionUtil.ToDelta(s.Direction, out var dx, out var dz);
                    var hx = s.TailX + dx;
                    var hz = s.TailZ + dz;
                    maxX = Mathf.Max(maxX, s.TailX, hx);
                    maxZ = Mathf.Max(maxZ, s.TailZ, hz);
                }
            }

            if (hasChicken)
            {
                for (var i = 0; i < chickenSpawns.Count; i++)
                {
                    var c = chickenSpawns[i];
                    maxX = Mathf.Max(maxX, c.X);
                    maxZ = Mathf.Max(maxZ, c.Z);
                }
            }

            var needW = maxX + 1;
            var needH = maxZ + 1;
            if (needW > boardWidth)
            {
                boardWidth = needW;
            }

            if (needH > boardHeight)
            {
                boardHeight = needH;
            }
        }

        /// <summary>
        /// 切换到内置关（0..<see cref="SheepDashSampleLevels.LevelCount"/>-1），会清空并重建棋盘与羊。
        /// </summary>
        public void LoadLevel(int index)
        {
            if (index < 0 || index >= SheepDashSampleLevels.LevelCount)
            {
                this.LogWarning($"LoadLevel: 无效 index={index}，有效范围 0..{SheepDashSampleLevels.LevelCount - 1}");
                return;
            }

            _currentLevelIndex = index;
            var levelData = SheepDashSampleLevels.GetLevelData(index);
            initialSpawns = levelData.Sheep;
            chickenSpawns = levelData.Chickens ?? new List<SheepDashChickenSpawn>();
            EnsureBoardCoversSpawns();
            _isAnimating = false;

            foreach (var kv in _views)
            {
                if (kv.Value)
                {
                    kv.Value.transform.DOKill();
                    Destroy(kv.Value.gameObject);
                }
            }

            _views.Clear();

            foreach (var kv in _chickenViews)
            {
                if (kv.Value)
                {
                    kv.Value.transform.DOKill();
                    Destroy(kv.Value.gameObject);
                }
            }

            _chickenViews.Clear();
            _model = null;
            BuildModelFromSpawns();
            SpawnViews();

            if (buildGroundTiles && _groundGrid != null)
            {
                _groundGrid.Rebuild(boardWidth, boardHeight, cellSize, boardOrigin, transform);
            }

            this.Log($"SheepDash 已加载关卡 {index}（羊 {initialSpawns.Count}，小鸡 {chickenSpawns.Count}）。");
        }

        private void Update()
        {
            if (_isAnimating)
            {
                return;
            }

            if (Input.touchCount > 0)
            {
                var touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    TryPickAndSlide(touch.position);
                }
            }
            else if (Input.GetMouseButtonDown(0))
            {
                TryPickAndSlide(Input.mousePosition);
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                UseRemovePowerUp();
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                UseShufflePowerUp();
            }

            if (Input.GetKeyDown(KeyCode.F))
            {
                UseFlipPowerUp();
            }

            if (Input.GetKeyDown(KeyCode.LeftBracket))
            {
                var n = (_currentLevelIndex - 1 + SheepDashSampleLevels.LevelCount) % SheepDashSampleLevels.LevelCount;
                LoadLevel(n);
            }

            if (Input.GetKeyDown(KeyCode.RightBracket))
            {
                var n = (_currentLevelIndex + 1) % SheepDashSampleLevels.LevelCount;
                LoadLevel(n);
            }
        }

        public void UseRemovePowerUp()
        {
            if (_model == null || _model.IsCleared || _isAnimating)
            {
                return;
            }

            if (_model.TryRemoveRandomPiece())
            {
                SyncViewsAfterModelChange();
                CheckVictory();
            }
        }

        public void UseShufflePowerUp()
        {
            if (_model == null || _model.IsCleared || _isAnimating)
            {
                return;
            }

            _model.ShufflePiecePositions();
            SyncViewsAfterModelChange();
        }

        public void UseFlipPowerUp()
        {
            if (_model == null || _model.IsCleared || _isAnimating)
            {
                return;
            }

            _model.FlipAllDirections();
            SyncViewsAfterModelChange();
        }

        private void BuildModelFromSpawns()
        {
            _model = new SheepDashBoardModel(boardWidth, boardHeight, randomSeed);
            for (var i = 0; i < initialSpawns.Count; i++)
            {
                var s = initialSpawns[i];
                if (!_model.TryAddPiece(s.TailX, s.TailZ, s.Direction, s.Kind))
                {
                    this.LogWarning($"Spawn skipped (overlap or out of bounds): tail=({s.TailX},{s.TailZ}) dir={s.Direction}");
                }
            }

            if (chickenSpawns != null)
            {
                for (var i = 0; i < chickenSpawns.Count; i++)
                {
                    var c = chickenSpawns[i];
                    if (!_model.TryAddChicken(c.X, c.Z))
                    {
                        this.LogWarning($"Chicken spawn skipped (overlap or out of bounds): ({c.X},{c.Z})");
                    }
                }
            }
        }

        private void SpawnViews()
        {
            foreach (var kv in _views)
            {
                if (kv.Value)
                {
                    Destroy(kv.Value.gameObject);
                }
            }

            _views.Clear();

            foreach (var kv in _chickenViews)
            {
                if (kv.Value)
                {
                    Destroy(kv.Value.gameObject);
                }
            }

            _chickenViews.Clear();

            var pieces = _model.Pieces;
            for (var i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i];
                var go = new GameObject($"SheepDashPiece_{p.Id}");
                go.transform.SetParent(transform, false);
                var view = go.AddComponent<SheepDashPieceView>();
                view.Initialize(p.Id, p.Kind);
                view.ApplyFromPiece(p, cellSize, pieceHeight, boardOrigin);
                _views[p.Id] = view;
            }

            var chickens = _model.Chickens;
            for (var i = 0; i < chickens.Count; i++)
            {
                var ch = chickens[i];
                var go = new GameObject($"SheepDashChicken_{ch.Id}");
                go.transform.SetParent(transform, false);
                var cv = go.AddComponent<SheepDashChickenView>();
                cv.Initialize(ch.Id, cellSize, pieceHeight, boardOrigin);
                cv.SetCellPosition(ch.X, ch.Z, cellSize, pieceHeight, boardOrigin);
                _chickenViews[ch.Id] = cv;
            }
        }

        private void SyncViewsAfterModelChange()
        {
            var toRemove = new List<int>();
            foreach (var kv in _views)
            {
                var id = kv.Key;
                var found = false;
                var pieces = _model.Pieces;
                for (var i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i].Id == id)
                    {
                        found = true;
                        kv.Value.ApplyFromPiece(pieces[i], cellSize, pieceHeight, boardOrigin);
                        break;
                    }
                }

                if (!found)
                {
                    toRemove.Add(id);
                }
            }

            for (var i = 0; i < toRemove.Count; i++)
            {
                var id = toRemove[i];
                if (_views.TryGetValue(id, out var v) && v)
                {
                    v.transform.DOKill();
                    Destroy(v.gameObject);
                }

                _views.Remove(id);
            }
        }

        private void TryPickAndSlide(Vector3 screenPosition)
        {
            if (_model == null || _model.IsCleared || !targetCamera)
            {
                return;
            }

            var ray = targetCamera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out var hit, 200f, raycastMask, QueryTriggerInteraction.Ignore))
            {
                return;
            }

            var view = hit.collider.GetComponentInParent<SheepDashPieceView>();
            if (!view)
            {
                return;
            }

            var piece = FindPieceById(view.PieceId);
            if (piece == null)
            {
                return;
            }

            var outcome = _model.ComputeSlideOutcome(piece.TailX, piece.TailZ);
            if (outcome == null || outcome.Result == SheepDashSlideResult.Invalid)
            {
                return;
            }

            if (outcome.Result == SheepDashSlideResult.BlockedNoMove)
            {
                return;
            }

            var centers = BuildAnimationCenters(outcome);
            if (centers.Count < 2)
            {
                _model.ApplySlideOutcome(outcome);
                SyncViewsAfterModelChange();
                CheckVictory();
                ProcessChickensAutomatically();
                return;
            }

            if (!_views.TryGetValue(outcome.Piece.Id, out var pieceView) || !pieceView)
            {
                return;
            }

            _isAnimating = true;
            pieceView.transform.DOKill();
            var seq = DOTween.Sequence();
            var t = pieceView.transform;
            if (centers.Count > 0)
            {
                t.position = centers[0];
            }

            for (var i = 0; i < centers.Count - 1; i++)
            {
                var next = centers[i + 1];
                seq.Append(t.DOMove(next, slideStepDuration).SetEase(Ease.Linear));
            }

            seq.OnComplete(() =>
            {
                _isAnimating = false;
                _model.ApplySlideOutcome(outcome);
                SyncViewsAfterModelChange();
                CheckVictory();
                ProcessChickensAutomatically();
            });
        }

        /// <summary>
        /// 小鸡无视朝向：有通往边线的四连通空路径时自动沿最短路径离场（可连锁）。
        /// </summary>
        private void ProcessChickensAutomatically()
        {
            if (_model == null || _isAnimating)
            {
                return;
            }

            ChickenPiece target = null;
            List<Vector2Int> path = null;
            foreach (var c in _model.Chickens)
            {
                if (SheepDashChickenPathfinding.TryFindExitPath(_model, c, out var p))
                {
                    target = c;
                    path = p;
                    break;
                }
            }

            if (target == null || path == null || path.Count == 0)
            {
                CheckVictory();
                return;
            }

            if (!_chickenViews.TryGetValue(target.Id, out var chickenView) || !chickenView)
            {
                return;
            }

            var centers = BuildChickenAnimationCenters(path);
            if (centers.Count < 2)
            {
                _model.RemoveChicken(target);
                Destroy(chickenView.gameObject);
                _chickenViews.Remove(target.Id);
                CheckVictory();
                ProcessChickensAutomatically();
                return;
            }

            _isAnimating = true;
            chickenView.transform.DOKill();
            var seq = DOTween.Sequence();
            var t = chickenView.transform;
            t.position = centers[0];
            for (var i = 0; i < centers.Count - 1; i++)
            {
                var next = centers[i + 1];
                seq.Append(t.DOMove(next, slideStepDuration).SetEase(Ease.Linear));
            }

            seq.OnComplete(() =>
            {
                _isAnimating = false;
                _model.RemoveChicken(target);
                if (chickenView)
                {
                    Destroy(chickenView.gameObject);
                }

                _chickenViews.Remove(target.Id);
                CheckVictory();
                ProcessChickensAutomatically();
            });
        }

        private List<Vector3> BuildChickenAnimationCenters(List<Vector2Int> pathCells)
        {
            var list = new List<Vector3>(pathCells.Count + 1);
            for (var i = 0; i < pathCells.Count; i++)
            {
                var cell = pathCells[i];
                var c = SheepDashWorldUtil.CellCenterWorld(cell.x, cell.y, cellSize, boardOrigin);
                c.y += pieceHeight * 0.5f;
                list.Add(c);
            }

            var last = pathCells[pathCells.Count - 1];
            if (TryGetBorderExitStep(last.x, last.y, boardWidth, boardHeight, out var edx, out var edz))
            {
                var lc = SheepDashWorldUtil.CellCenterWorld(last.x, last.y, cellSize, boardOrigin);
                lc.y += pieceHeight * 0.5f;
                lc += new Vector3(edx * cellSize, 0f, edz * cellSize);
                list.Add(lc);
            }

            return list;
        }

        private static bool TryGetBorderExitStep(int x, int z, int w, int h, out int edx, out int edz)
        {
            if (x == 0)
            {
                edx = -1;
                edz = 0;
                return true;
            }

            if (x == w - 1)
            {
                edx = 1;
                edz = 0;
                return true;
            }

            if (z == 0)
            {
                edx = 0;
                edz = -1;
                return true;
            }

            if (z == h - 1)
            {
                edx = 0;
                edz = 1;
                return true;
            }

            edx = 0;
            edz = 0;
            return false;
        }

        private List<Vector3> BuildAnimationCenters(SheepDashSlideOutcome outcome)
        {
            var list = new List<Vector3>();
            var piece = outcome.Piece;
            for (var i = 0; i < outcome.TailPathPoints.Count; i++)
            {
                var (tx, tz) = outcome.TailPathPoints[i];
                list.Add(SheepDashWorldUtil.ComputeSheepCenterWorld(tx, tz, piece.Direction, cellSize, boardOrigin, pieceHeight));
            }

            if (outcome.HasExitTailBeyondBounds)
            {
                list.Add(SheepDashWorldUtil.ComputeSheepCenterWorld(
                    outcome.ExitTailX,
                    outcome.ExitTailZ,
                    piece.Direction,
                    cellSize,
                    boardOrigin,
                    pieceHeight));
            }

            return list;
        }

        private SheepDashPiece FindPieceById(int id)
        {
            var pieces = _model.Pieces;
            for (var i = 0; i < pieces.Count; i++)
            {
                if (pieces[i].Id == id)
                {
                    return pieces[i];
                }
            }

            return null;
        }

        private void CheckVictory()
        {
            if (_model != null && _model.IsCleared)
            {
                onVictory?.Invoke();
                this.Log("Level cleared (all animals left).");
            }
        }

    }
}
