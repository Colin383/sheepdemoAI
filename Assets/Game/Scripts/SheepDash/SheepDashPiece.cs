namespace Game.SheepDash
{
    /// <summary>
    /// 羊占两格：<see cref="TailX"/>,<see cref="TailZ"/> 为尾格，头格 = 尾格 + Direction 增量。
    /// </summary>
    public sealed class SheepDashPiece
    {
        public int Id { get; }
        public int TailX { get; set; }
        public int TailZ { get; set; }
        public SheepDashGridDirection Direction { get; set; }
        public SheepDashPieceKind Kind { get; }

        public SheepDashPiece(int id, int tailX, int tailZ, SheepDashGridDirection direction, SheepDashPieceKind kind)
        {
            Id = id;
            TailX = tailX;
            TailZ = tailZ;
            Direction = direction;
            Kind = kind;
        }

        public void GetHead(out int hx, out int hz)
        {
            SheepDashGridDirectionUtil.ToDelta(Direction, out var dx, out var dz);
            hx = TailX + dx;
            hz = TailZ + dz;
        }

        public bool Occupies(int x, int z)
        {
            GetHead(out var hx, out var hz);
            return (x == TailX && z == TailZ) || (x == hx && z == hz);
        }
    }
}
