using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GemKingdom.EditorTools
{
    /// <summary>
    /// The "Level Lab": editor tools that let the LevelBot play generated levels thousands of
    /// times and print the results to the Console. This is how you check, with numbers, that
    /// Easy levels are easy and Hard levels are hard.
    ///
    ///   Gem Kingdom → Level Lab → Measure Gems Per Move   (fills LevelGenerator.GemsPerMove)
    ///   Gem Kingdom → Level Lab → Sweep Levels 1-200       (win rate per difficulty tier)
    ///   Gem Kingdom → Level Lab → Print Levels 1-30        (what the first levels look like)
    ///
    /// It can also run without opening the editor (the "batch mode" command line):
    ///   Unity.exe -batchmode -projectPath . -executeMethod GemKingdom.EditorTools.LevelLab.RunAll -quit -logFile -
    /// </summary>
    public static class LevelLab
    {
        /// <summary>The win rates (for the greedy bot) each tier should land in.</summary>
        static readonly Dictionary<LevelDifficulty, Vector2> TargetWinRate = new Dictionary<LevelDifficulty, Vector2>
        {
            { LevelDifficulty.Easy,      new Vector2(0.88f, 1.00f) },
            { LevelDifficulty.Medium,    new Vector2(0.60f, 0.85f) },
            { LevelDifficulty.Hard,      new Vector2(0.30f, 0.55f) },
            { LevelDifficulty.SuperHard, new Vector2(0.15f, 0.35f) },
        };

        [MenuItem("Gem Kingdom/Level Lab/Measure Gems Per Move")]
        public static void MeasureGemsPerMove()
        {
            var report = new StringBuilder("LEVEL LAB: goal gems the bot collects per move (25-move games, 400 games each)\n");
            report.AppendLine("colours | 1 goal | 2 goals | 3 goals");
            for (int colors = 4; colors <= GemTypes.Count; colors++)
            {
                report.Append($"   {colors}    ");
                for (int goals = 1; goals <= 3; goals++)
                {
                    // Goals so big they can never be finished, so the bot plays all 25 moves.
                    var level = new LevelConfig { moves = 25, gemColors = colors };
                    for (int g = 0; g < goals; g++)
                        level.objectives.Add(new GemObjective((GemType)g, 100000));

                    long total = 0;
                    const int games = 400;
                    for (int i = 0; i < games; i++)
                        total += LevelBot.Play(level, SeededRandom.Mix(777, (ulong)i)).GoalGemsCollected;
                    report.Append($"|  {total / (float)(games * level.moves),5:0.00} ");
                }
                report.AppendLine();
            }
            Debug.Log(report.ToString());
        }

        [MenuItem("Gem Kingdom/Level Lab/Sweep Levels 1-200")]
        public static void SweepLevels() => SweepLevels(1, 200, 100);

        public static bool SweepLevels(int first, int last, int gamesPerLevel)
        {
            var timer = Stopwatch.StartNew();
            var perTier = new Dictionary<LevelDifficulty, List<float>>();
            var levelLines = new StringBuilder();
            bool deterministic = true;

            for (int n = first; n <= last; n++)
            {
                LevelConfig level = LevelGenerator.Generate(n);

                // Determinism check: generating the same level twice must give the same result.
                if (Describe(level) != Describe(LevelGenerator.Generate(n)))
                {
                    deterministic = false;
                    Debug.LogError($"Level {n} is not deterministic!");
                }

                float winRate = LevelBot.WinRate(level, gamesPerLevel, seed: (ulong)n);
                if (!perTier.ContainsKey(level.difficulty))
                    perTier[level.difficulty] = new List<float>();
                perTier[level.difficulty].Add(winRate);
                levelLines.AppendLine($"  {Describe(level)}  bot win rate {winRate:P0}");
            }

            var report = new StringBuilder($"LEVEL LAB: levels {first}-{last}, {gamesPerLevel} bot games each ({timer.Elapsed.TotalSeconds:0.0} s)\n");
            report.AppendLine("tier       | levels | avg win | lowest | highest | target     | ok?");
            bool allOk = deterministic;
            foreach (LevelDifficulty tier in System.Enum.GetValues(typeof(LevelDifficulty)))
            {
                if (!perTier.TryGetValue(tier, out List<float> rates))
                    continue;

                float sum = 0f, min = 1f, max = 0f;
                foreach (float r in rates)
                {
                    sum += r;
                    min = Mathf.Min(min, r);
                    max = Mathf.Max(max, r);
                }
                float avg = sum / rates.Count;
                Vector2 target = TargetWinRate[tier];
                bool ok = avg >= target.x && avg <= target.y;
                allOk &= ok;
                report.AppendLine($"{tier,-10} | {rates.Count,6} | {avg,7:P0} | {min,6:P0} | {max,7:P0} | {target.x:P0}-{target.y:P0} | {(ok ? "yes" : "NO")}");
            }
            report.AppendLine($"deterministic: {(deterministic ? "yes" : "NO")}");
            report.AppendLine("Per level:");
            report.Append(levelLines);
            Debug.Log(report.ToString());
            return allOk;
        }

        [MenuItem("Gem Kingdom/Level Lab/Print Levels 1-30")]
        public static void PrintLevels()
        {
            var report = new StringBuilder("LEVEL LAB: the first 30 levels\n");
            for (int n = 1; n <= 30; n++)
                report.AppendLine("  " + Describe(LevelGenerator.Generate(n)));
            Debug.Log(report.ToString());
        }

        /// <summary>Batch-mode entry point: measure, sweep, and exit with code 1 if a tier is off target.</summary>
        public static void RunAll()
        {
            MeasureGemsPerMove();
            bool ok = SweepLevels(1, 200, 100);
            if (Application.isBatchMode)
                EditorApplication.Exit(ok ? 0 : 1);
        }

        static string Describe(LevelConfig level)
        {
            var goals = new StringBuilder();
            foreach (GemObjective objective in level.objectives)
                goals.Append($"{objective.amount} {objective.gemType}, ");
            return $"{level.levelName,-9} {level.difficulty,-9} {level.gemColors} colours, {level.moves} moves: {goals.ToString().TrimEnd(',', ' ')}";
        }
    }
}
