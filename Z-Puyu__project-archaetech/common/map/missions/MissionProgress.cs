using System;
using Godot;
using ProjectArchaetech.common.util;

namespace ProjectArchaetech.common {
    /// <summary>
    /// Encapsulates a mission progress, which is an incident that occurs at regular check-points during a mission.
    /// </summary>
    public abstract class MissionProgress {
        private static readonly RandomNumberGenerator rng = new RandomNumberGenerator();
        private readonly Date date;
        private readonly string desc;
        private readonly int luck;
        private readonly Action<Mission> effect;

        public int Luck => luck;

        private MissionProgress(Date date, string desc, Action<Mission> effect, int luck) {
            this.date = date;
            this.desc = desc;
            this.luck = luck;
            this.effect = effect;
        }

        private static double ClueFactor(int dice, double threshold) {
            return Math.Max(1, Math.Abs((dice - threshold) / threshold));
        }

        /// <summary>
        /// Get a random <c>MissionProgress</c> based on the mission's current status.
        /// </summary>
        /// <param name="m"> The mission. </param>
        /// <param name="onBreakthrough"> An action to perform when the mission advances to the next stage. </param>
        /// <returns> A random <c>MissionProgress</c>. </returns>
        public static MissionProgress Get(Mission m, Action<Mission> onBreakthrough) {
            Date date = Global.GameManager.Date;
            int luck = MissionProgress.rng.RandiRange(1 - m.Difficulty, m.Difficulty - 1);
            int dice = luck + m.Clues;
            double clueFactor = MissionProgress.ClueFactor(dice, (double) m.Difficulty / 2);
            if (double.IsNaN(clueFactor)) {
                Console.WriteLine($"Clue factor is NaN: {dice}, {m.Difficulty}");
            }
            if (dice >= m.Difficulty) {
                return new Breakthrough(date, onBreakthrough, luck);
            }
            if (dice >= m.Difficulty / 2) {
                return new Progress(date, m => m.GainClues(clueFactor), luck);
            }
            if (dice < 0) {
                return new Progress(date, m => m.GainClues(-clueFactor), luck);
            }
            return new Stagnation(date, luck);
        }

        public void Fire(Mission m) {
            this.effect?.Invoke(m);
        }

        public override string ToString() {
            return $"--- {this.date.Abbreviation()} ---\n{this.desc}";
        }

        private class Breakthrough : MissionProgress {
            internal Breakthrough(Date date, Action<Mission> effect, int luck) : base(date, "Breakthrough", effect, luck) {}
        }

        private class Progress : MissionProgress {
            internal Progress(Date date, Action<Mission> effect, int luck) : base(date, "Found new clues", effect, luck) {}
        }

        private class Stagnation : MissionProgress {
            internal Stagnation(Date date, int luck) : base(date, "No progress", null, luck) {}
        }

        private class Setback : MissionProgress {
            internal Setback(Date date, Action<Mission> effect, int luck) : base(date, "Setback", effect, luck) {}
        }
    }
}