using System;
using System.Collections.Generic;
using Godot;
using ProjectArchaetech.common.util;
using ProjectArchaetech.util;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common {
	/// <summary>
	/// Encapsulates a mission which can be completed by some units.
	/// </summary>
	public abstract partial class Mission : Node {
		private readonly Cell location;
		private int difficulty;
		private int clues;
		protected bool paused;
		protected List<MissionProgress> log;
		private readonly CountDown<NewDayEvent> cd;
		private bool isCompleted;
		private readonly Date startDate;

		protected Mission(Cell location, int difficulty) {
			this.location = location;
			this.difficulty = difficulty;
			this.clues = 0;
			this.paused = false;
			this.cd = CountDown<NewDayEvent>.Reusable(10, this.OnProgress);
			this.isCompleted = false;
			this.log = [];
			this.startDate = Global.GameManager.Date;
		}

		public int Clues => clues;
		protected Cell Location => location;
		public int Difficulty { get => difficulty; set => difficulty = value; }

		public CountDown<NewDayEvent> Cd => cd;

		/// <summary>
		/// Called when the mission makes new progress.
		/// </summary>
		protected abstract void OnProgress();

		/// <summary>
		/// Gain 1 to 3 clues at random for the mission.
		/// </summary>
		/// <param name="factor"> A measure for how many clues the mission could gain. </param>
		public void GainClues(double factor) {
			this.clues += Math.Max(0, (int) Math.Truncate(3 * factor));
		}

		public string CompleteLog() {
			return $"### MISSION LOG ###\n--- {this.startDate} ---\nMission started.\n{string.Join('\n', this.log)}";
		}

		public string Log() {
			return this.log.Count > 0 ? this.log[^1].ToString() : "";
		}

		public int CurrentLuck() {
			return this.log.Count > 0 ? this.log[^1].Luck : 0;
		}

		/// <summary>
		/// Called when the mission is completed. This will remove the mission node from the scene tree.
		/// </summary>
		public void Complete() {
			this.cd.Terminate();
			this.isCompleted = true;
		}

		/// <summary>	
		/// Resume the mission.
		/// </summary>
		public void Continue() {
			this.paused = false;
		}
	}
}
