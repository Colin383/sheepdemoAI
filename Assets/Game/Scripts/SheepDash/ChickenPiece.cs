namespace Game.SheepDash
{
    /// <summary>
    /// 小鸡：占一格，无朝向，离场由寻路决定。
    /// </summary>
    public sealed class ChickenPiece
    {
        public int Id { get; }
        public int X { get; set; }
        public int Z { get; set; }

        public ChickenPiece(int id, int x, int z)
        {
            Id = id;
            X = x;
            Z = z;
        }
    }
}
