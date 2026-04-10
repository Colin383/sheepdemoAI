using System;
using System.Collections.Generic;

namespace Game.SheepDash
{
    /// <summary>
    /// 堵车玩法：羊占两格；小鸡占一格，阻挡羊滑动，可被寻路离场。
    /// </summary>
    public sealed class SheepDashBoardModel
    {
        private readonly SheepDashPiece[,] _cells;
        private readonly ChickenPiece[,] _chickenCells;
        private readonly List<SheepDashPiece> _pieces;
        private readonly List<ChickenPiece> _chickens;
        private int _nextId = 1;
        private int _nextChickenId = 1;
        private readonly System.Random _rng;

        public int Width { get; }
        public int Height { get; }
        public IReadOnlyList<SheepDashPiece> Pieces => _pieces;
        public IReadOnlyList<ChickenPiece> Chickens => _chickens;

        public SheepDashBoardModel(int width, int height, int randomSeed = 0)
        {
            Width = width;
            Height = height;
            _cells = new SheepDashPiece[width, height];
            _chickenCells = new ChickenPiece[width, height];
            _pieces = new List<SheepDashPiece>();
            _chickens = new List<ChickenPiece>();
            _rng = new System.Random(randomSeed == 0 ? Environment.TickCount : randomSeed);
        }

        public SheepDashPiece GetPieceAt(int x, int z)
        {
            if (!IsInside(x, z))
            {
                return null;
            }

            return _cells[x, z];
        }

        public ChickenPiece GetChickenAt(int x, int z)
        {
            if (!IsInside(x, z))
            {
                return null;
            }

            return _chickenCells[x, z];
        }

        public bool TryAddPiece(int tailX, int tailZ, SheepDashGridDirection direction, SheepDashPieceKind kind)
        {
            SheepDashGridDirectionUtil.ToDelta(direction, out var dx, out var dz);
            var hx = tailX + dx;
            var hz = tailZ + dz;
            if (!IsInside(tailX, tailZ) || !IsInside(hx, hz))
            {
                return false;
            }

            if (_cells[tailX, tailZ] != null || _cells[hx, hz] != null)
            {
                return false;
            }

            if (_chickenCells[tailX, tailZ] != null || _chickenCells[hx, hz] != null)
            {
                return false;
            }

            var piece = new SheepDashPiece(_nextId++, tailX, tailZ, direction, kind);
            _cells[tailX, tailZ] = piece;
            _cells[hx, hz] = piece;
            _pieces.Add(piece);
            return true;
        }

        public bool TryAddChicken(int x, int z)
        {
            if (!IsInside(x, z))
            {
                return false;
            }

            if (_cells[x, z] != null || _chickenCells[x, z] != null)
            {
                return false;
            }

            var c = new ChickenPiece(_nextChickenId++, x, z);
            _chickenCells[x, z] = c;
            _chickens.Add(c);
            return true;
        }

        public void RemoveChicken(ChickenPiece c)
        {
            if (IsInside(c.X, c.Z) && _chickenCells[c.X, c.Z] == c)
            {
                _chickenCells[c.X, c.Z] = null;
            }

            _chickens.Remove(c);
        }

        /// <summary>
        /// 纯演算，不修改棋盘；动画结束后再 <see cref="ApplySlideOutcome"/>。
        /// </summary>
        public SheepDashSlideOutcome ComputeSlideOutcome(int x, int z)
        {
            var piece = GetPieceAt(x, z);
            if (piece == null)
            {
                return null;
            }

            SheepDashGridDirectionUtil.ToDelta(piece.Direction, out var dx, out var dz);

            var curTx = piece.TailX;
            var curTz = piece.TailZ;
            piece.GetHead(out var curHx, out var curHz);

            var outcome = new SheepDashSlideOutcome { Piece = piece };
            outcome.TailPathPoints.Add((curTx, curTz));

            while (true)
            {
                var nTx = curTx + dx;
                var nTz = curTz + dz;
                var nHx = curHx + dx;
                var nHz = curHz + dz;

                if (!IsInside(nTx, nTz) || !IsInside(nHx, nHz))
                {
                    outcome.Result = SheepDashSlideResult.Escaped;
                    outcome.HasExitTailBeyondBounds = true;
                    outcome.ExitTailX = nTx;
                    outcome.ExitTailZ = nTz;
                    return outcome;
                }

                if (IsOccupiedByOtherForSheep(nTx, nTz, piece) || IsOccupiedByOtherForSheep(nHx, nHz, piece))
                {
                    if (curTx == piece.TailX && curTz == piece.TailZ)
                    {
                        outcome.Result = SheepDashSlideResult.BlockedNoMove;
                        outcome.TailPathPoints.Clear();
                        outcome.TailPathPoints.Add((curTx, curTz));
                        return outcome;
                    }

                    outcome.Result = SheepDashSlideResult.Moved;
                    outcome.FinalTailX = curTx;
                    outcome.FinalTailZ = curTz;
                    return outcome;
                }

                curTx = nTx;
                curTz = nTz;
                curHx = nHx;
                curHz = nHz;
                outcome.TailPathPoints.Add((curTx, curTz));
            }
        }

        public void ApplySlideOutcome(SheepDashSlideOutcome outcome)
        {
            if (outcome == null)
            {
                return;
            }

            if (outcome.Result == SheepDashSlideResult.Invalid || outcome.Result == SheepDashSlideResult.BlockedNoMove)
            {
                return;
            }

            var p = outcome.Piece;
            ClearPieceFromGrid(p);

            if (outcome.Result == SheepDashSlideResult.Escaped)
            {
                _pieces.Remove(p);
                return;
            }

            if (outcome.Result == SheepDashSlideResult.Moved)
            {
                p.TailX = outcome.FinalTailX;
                p.TailZ = outcome.FinalTailZ;
                PlacePieceOnGrid(p);
            }
        }

        public void FlipAllDirections()
        {
            for (var i = 0; i < _pieces.Count; i++)
            {
                var p = _pieces[i];
                ClearPieceFromGrid(p);
                p.GetHead(out var hx, out var hz);
                p.Direction = SheepDashGridDirectionUtil.Opposite(p.Direction);
                p.TailX = hx;
                p.TailZ = hz;
            }

            for (var i = 0; i < _pieces.Count; i++)
            {
                PlacePieceOnGrid(_pieces[i]);
            }
        }

        public void ShufflePiecePositions()
        {
            if (_pieces.Count <= 1)
            {
                return;
            }

            var placements = new List<(int tx, int tz, SheepDashGridDirection dir)>(_pieces.Count);
            for (var i = 0; i < _pieces.Count; i++)
            {
                var p = _pieces[i];
                placements.Add((p.TailX, p.TailZ, p.Direction));
            }

            ShufflePiecesList(_pieces, _rng);

            for (var x = 0; x < Width; x++)
            {
                for (var z = 0; z < Height; z++)
                {
                    _cells[x, z] = null;
                }
            }

            for (var i = 0; i < _pieces.Count; i++)
            {
                var p = _pieces[i];
                var pl = placements[i];
                p.TailX = pl.tx;
                p.TailZ = pl.tz;
                p.Direction = pl.dir;
                PlacePieceOnGrid(p);
            }
        }

        public bool TryRemoveRandomPiece()
        {
            var total = _pieces.Count + _chickens.Count;
            if (total == 0)
            {
                return false;
            }

            var r = _rng.Next(0, total);
            if (r < _pieces.Count)
            {
                var piece = _pieces[r];
                ClearPieceFromGrid(piece);
                _pieces.RemoveAt(r);
                return true;
            }

            var ci = r - _pieces.Count;
            var chicken = _chickens[ci];
            RemoveChicken(chicken);
            return true;
        }

        public bool IsCleared => _pieces.Count == 0 && _chickens.Count == 0;

        private void PlacePieceOnGrid(SheepDashPiece p)
        {
            _cells[p.TailX, p.TailZ] = p;
            p.GetHead(out var hx, out var hz);
            _cells[hx, hz] = p;
        }

        private void ClearPieceFromGrid(SheepDashPiece p)
        {
            if (IsInside(p.TailX, p.TailZ) && _cells[p.TailX, p.TailZ] == p)
            {
                _cells[p.TailX, p.TailZ] = null;
            }

            p.GetHead(out var hx, out var hz);
            if (IsInside(hx, hz) && _cells[hx, hz] == p)
            {
                _cells[hx, hz] = null;
            }
        }

        private bool IsOccupiedByOtherForSheep(int x, int z, SheepDashPiece self)
        {
            if (!IsInside(x, z))
            {
                return false;
            }

            if (_chickenCells[x, z] != null)
            {
                return true;
            }

            var p = _cells[x, z];
            return p != null && p != self;
        }

        private bool IsInside(int x, int z)
        {
            return x >= 0 && x < Width && z >= 0 && z < Height;
        }

        private static void ShufflePiecesList(List<SheepDashPiece> list, System.Random rng)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = rng.Next(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
