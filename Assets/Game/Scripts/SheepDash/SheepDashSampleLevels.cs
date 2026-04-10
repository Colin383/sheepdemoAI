using System.Collections.Generic;

namespace Game.SheepDash
{
    /// <summary>内置关：羊列表 + 小鸡列表（可为空）。</summary>
    public sealed class SheepDashBuiltInLevelData
    {
        public List<SheepDashPieceSpawn> Sheep;
        public List<SheepDashChickenSpawn> Chickens;
    }

    /// <summary>
    /// 示例关卡：14×20 棋盘，与参考图一致。
    /// 坐标：列 TailX 0..13、行 TailZ 0..19（0 为顶行，与参考图一致）。
    /// 箭头：→ East，↓ North（向大行号/屏幕下），↑ South（向小行号/屏幕上）。
    /// </summary>
    public static class SheepDashSampleLevels
    {
        /// <summary>内置示例关数量（0..LevelCount-1）。新增关卡时在 <see cref="GetLevelData"/> 与这里同步 +1。</summary>
        public static int LevelCount => 4;

        /// <summary>完整关卡数据（羊 + 小鸡）。</summary>
        public static SheepDashBuiltInLevelData GetLevelData(int index)
        {
            return index switch
            {
                0 => new SheepDashBuiltInLevelData
                {
                    Sheep = CreateBigJam14x20(),
                    Chickens = new List<SheepDashChickenSpawn>(),
                },
                1 => new SheepDashBuiltInLevelData
                {
                    Sheep = CreateTutorialSmall(),
                    Chickens = new List<SheepDashChickenSpawn>(),
                },
                2 => CreateChickenDemoLevel(),
                3 => CreateReferenceFigure8x19Level(),
                _ => new SheepDashBuiltInLevelData
                {
                    Sheep = CreateBigJam14x20(),
                    Chickens = new List<SheepDashChickenSpawn>(),
                },
            };
        }

        /// <summary>仅羊列表（兼容旧调用）。</summary>
        public static List<SheepDashPieceSpawn> GetLevel(int index)
        {
            return GetLevelData(index).Sheep;
        }

        /// <summary>
        /// 小鸡演示关：底行一排羊留出中间通道，小鸡在 (7,10) 可沿第 7 列走到下边线离场。
        /// </summary>
        public static SheepDashBuiltInLevelData CreateChickenDemoLevel()
        {
            var sheep = new List<SheepDashPieceSpawn>(8);
            var idx = 0;

            void AddSheep(int tailX, int tailZ, SheepDashGridDirection dir)
            {
                var kind = (idx & 1) == 0 ? SheepDashPieceKind.WhiteSheep : SheepDashPieceKind.PinkSheep;
                sheep.Add(new SheepDashPieceSpawn
                {
                    TailX = tailX,
                    TailZ = tailZ,
                    Direction = dir,
                    Kind = kind,
                });
                idx++;
            }

            var bottomRowEastTails = new[] { 0, 2, 4, 8, 10, 12 };
            for (var i = 0; i < bottomRowEastTails.Length; i++)
            {
                AddSheep(bottomRowEastTails[i], 19, SheepDashGridDirection.East);
            }

            var chickens = new List<SheepDashChickenSpawn>
            {
                new SheepDashChickenSpawn { X = 7, Z = 10 },
            };

            return new SheepDashBuiltInLevelData { Sheep = sheep, Chickens = chickens };
        }

        /// <summary>
        /// 参考图「人形/对称」布局：8 列×19 行（1-based）置于 14×20 棋盘水平居中（列 c → TailX = c+2）。
        /// 箭头约定：→ East，↓ North，↑ South。
        /// </summary>
        public static SheepDashBuiltInLevelData CreateReferenceFigure8x19Level()
        {
            var sheep = new List<SheepDashPieceSpawn>(64);
            var idx = 0;

            void Add(int tailX, int tailZ, SheepDashGridDirection dir)
            {
                var kind = (idx & 1) == 0 ? SheepDashPieceKind.WhiteSheep : SheepDashPieceKind.PinkSheep;
                sheep.Add(new SheepDashPieceSpawn
                {
                    TailX = tailX,
                    TailZ = tailZ,
                    Direction = dir,
                    Kind = kind,
                });
                idx++;
            }

            // --- 顶部头区（图行 1–2）---
            Add(6, 0, SheepDashGridDirection.East);
            Add(5, 0, SheepDashGridDirection.North);
            Add(8, 0, SheepDashGridDirection.North);

            // --- 主体左右外柱（图列 1、8，行 3–14）---
            for (var i = 0; i < 6; i++)
            {
                var z = 2 + i * 2;
                Add(3, z, SheepDashGridDirection.North);
            }

            for (var i = 0; i < 6; i++)
            {
                var z = 3 + i * 2;
                Add(10, z, SheepDashGridDirection.South);
            }

            // --- 中间两竖列（图列 4、5）---
            for (var i = 0; i < 6; i++)
            {
                var z = 2 + i * 2;
                Add(6, z, SheepDashGridDirection.North);
            }

            for (var i = 0; i < 6; i++)
            {
                var z = 3 + i * 2;
                Add(7, z, SheepDashGridDirection.South);
            }

            // --- 左带（图列 2–3）横向羊，全朝左 ---
            Add(5, 2, SheepDashGridDirection.West);
            Add(5, 5, SheepDashGridDirection.West);
            Add(5, 7, SheepDashGridDirection.West);
            Add(5, 10, SheepDashGridDirection.West);
            Add(5, 12, SheepDashGridDirection.West);

            // --- 右带（图列 6–7）：顶行朝左，其余四段朝右 ---
            Add(9, 2, SheepDashGridDirection.West);
            Add(8, 5, SheepDashGridDirection.East);
            Add(8, 7, SheepDashGridDirection.East);
            Add(8, 10, SheepDashGridDirection.East);
            Add(8, 12, SheepDashGridDirection.East);

            // --- 底部脚区（图行 15–17）---
            Add(6, 14, SheepDashGridDirection.West);
            Add(8, 14, SheepDashGridDirection.West);
            Add(5, 15, SheepDashGridDirection.North);
            Add(8, 15, SheepDashGridDirection.North);
            Add(6, 16, SheepDashGridDirection.East);

            var chickens = new List<SheepDashChickenSpawn>(32);

            void Ch(int x, int z)
            {
                chickens.Add(new SheepDashChickenSpawn { X = x, Z = z });
            }

            Ch(6, 1);
            Ch(7, 1);

            var bodyChickenRows = new[] { 3, 4, 6, 8, 9, 11 };
            for (var r = 0; r < bodyChickenRows.Length; r++)
            {
                var z = bodyChickenRows[r];
                Ch(4, z);
                Ch(5, z);
                Ch(8, z);
                Ch(9, z);
            }

            Ch(6, 15);
            Ch(7, 15);

            return new SheepDashBuiltInLevelData { Sheep = sheep, Chickens = chickens };
        }

        /// <summary>教学小关：少量羊，便于测试切换。</summary>
        public static List<SheepDashPieceSpawn> CreateTutorialSmall()
        {
            var list = new List<SheepDashPieceSpawn>(8);
            var idx = 0;

            void Add(int tailX, int tailZ, SheepDashGridDirection dir)
            {
                var kind = (idx & 1) == 0 ? SheepDashPieceKind.WhiteSheep : SheepDashPieceKind.PinkSheep;
                list.Add(new SheepDashPieceSpawn
                {
                    TailX = tailX,
                    TailZ = tailZ,
                    Direction = dir,
                    Kind = kind,
                });
                idx++;
            }

            Add(2, 10, SheepDashGridDirection.East);
            Add(5, 10, SheepDashGridDirection.East);
            Add(8, 10, SheepDashGridDirection.East);
            Add(11, 5, SheepDashGridDirection.North);
            Add(3, 5, SheepDashGridDirection.North);
            Add(6, 16, SheepDashGridDirection.South);
            return list;
        }

        public static List<SheepDashPieceSpawn> CreateBigJam14x20()
        {
            var list = new List<SheepDashPieceSpawn>(67);
            var idx = 0;

            void Add(int tailX, int tailZ, SheepDashGridDirection dir)
            {
                var kind = (idx & 1) == 0 ? SheepDashPieceKind.WhiteSheep : SheepDashPieceKind.PinkSheep;
                list.Add(new SheepDashPieceSpawn
                {
                    TailX = tailX,
                    TailZ = tailZ,
                    Direction = dir,
                    Kind = kind,
                });
                idx++;
            }

            foreach (var (x, z) in BigJamEastTails)
            {
                Add(x, z, SheepDashGridDirection.East);
            }

            foreach (var (x, z) in BigJamNorthTails)
            {
                Add(x, z, SheepDashGridDirection.North);
            }

            foreach (var (x, z) in BigJamSouthTails)
            {
                Add(x, z, SheepDashGridDirection.South);
            }

            return list;
        }

        /// <summary>横向 →，尾在左格。</summary>
        private static readonly (int x, int z)[] BigJamEastTails =
        {
            (3, 2), (5, 2), (7, 2), (9, 2),
            (3, 3), (3, 4),
            (6, 5), (6, 6),
            (5, 7), (7, 7), (9, 7),
            (5, 8), (7, 8), (9, 8),
            (5, 9), (7, 9), (9, 9),
            (8, 11), (10, 11),
            (8, 16), (10, 16),
            (2, 18), (6, 18), (8, 18), (10, 18),
            (2, 19), (6, 19), (8, 19), (10, 19),
        };

        /// <summary>纵向 ↓，尾在上一格（较小行号）。</summary>
        private static readonly (int x, int z)[] BigJamNorthTails =
        {
            (2, 2), (11, 2),
            (2, 4), (11, 4),
            (2, 6), (11, 6),
            (2, 8),
            (11, 9),
            (2, 10),
            (2, 12), (3, 12), (11, 12),
            (2, 14), (3, 14), (4, 14), (5, 14), (6, 14), (11, 14),
            (2, 16), (3, 16), (4, 16), (5, 16), (6, 16),
        };

        /// <summary>纵向 ↑，尾在下一格（较大行号）。</summary>
        private static readonly (int x, int z)[] BigJamSouthTails =
        {
            (9, 4), (10, 4),
            (3, 6), (4, 6), (9, 6), (10, 6),
            (3, 8),
            (3, 10),
            (4, 12), (5, 12), (6, 12),
            (8, 13),
            (8, 15),
            (4, 19), (5, 19),
        };
    }
}
