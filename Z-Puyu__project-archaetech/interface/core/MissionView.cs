using Godot;
using ProjectArchaetech.common;
using ProjectArchaetech.util.events;
using System;

namespace ProjectArchaetech.ui {
	public partial class MissionView : Panel {
		private const string CONTENT = "./MarginContainer/VBoxContainer";
		private const string UPPER_SECTION = $"{CONTENT}/Upper";
		private const string TITLE = $"{UPPER_SECTION}/Title";
		private const string LOWER_SECTION = $"{CONTENT}/Lower";
		private const string LOG = $"{LOWER_SECTION}/ScrollContainer/MissionLog";
		private const string MISSION_INFO = $"{LOWER_SECTION}/MissionInfo/VBoxContainer/HBoxContainer";
		private const string MISSION_INFO_LABEL = $"MarginContainer/HBoxContainer/Label";
		private const string CLUES = $"{MISSION_INFO}/VBoxContainer/Clue/{MISSION_INFO_LABEL}";
		private const string LUCK = $"{MISSION_INFO}/VBoxContainer/Luck/{MISSION_INFO_LABEL}";
		private const string DIFFICULTY = $"{MISSION_INFO}/Difficulty/{MISSION_INFO_LABEL}";
		private const string TIMELINE = $"{LOWER_SECTION}/MissionInfo/VBoxContainer/Timeline";
		private const string EXIT_BUTTON = $"{UPPER_SECTION}/ExitButton";

		private Label title;
		private Label log;
		private Label clues;
		private Label luck;
		private Label difficulty;
		private Label timeline;
		private TextureButton goToButton;
		private Mission mission;

		public override void _Ready() {
			this.title = this.GetNode<Label>(TITLE);
			this.log = this.GetNode<Label>(LOG);
			this.clues = this.GetNode<Label>(CLUES);
			this.luck = this.GetNode<Label>(LUCK);
			this.difficulty = this.GetNode<Label>(DIFFICULTY);
			this.timeline = this.GetNode<Label>(TIMELINE);
			
			this.GetNode<TextureButton>(EXIT_BUTTON).Pressed += this.Hide;
			Global.EventBus.Subscribe<MissionStartedEvent>(this.OnMissionStarted);
			Global.EventBus.Subscribe<MissionProgressEvent>(this.OnMissionProgress);
			Global.EventBus.Subscribe<NewDayEvent>((sender, e) => {
				if (this.mission != null) {
					this.timeline.Text = this.mission.Cd.IsDead ? "The mission has been completed." : $"Next progress in {this.mission.Cd.Time - 1} days.";
				}
			});

			this.Hide();
		}

		private void OnMissionProgress(object sender, EventArgs @event) {
			if (sender is Mission m && m == this.mission) {
				this.log.Text += $"\n{m.Log()}";
				this.clues.Text = m.Clues.ToString();
				this.luck.Text = m.CurrentLuck().ToString();
				this.difficulty.Text = m.Difficulty.ToString();
			}
		}

		private void OnMissionStarted(object sender, EventArgs @event) {
			MissionStartedEvent e = (MissionStartedEvent) @event;
			this.mission = e.Mission;
			this.title.Text = e.Mission.ToString();
			this.log.Text = e.Mission.CompleteLog();
			this.clues.Text = e.Mission.Clues.ToString();
			this.luck.Text = e.Mission.CurrentLuck().ToString();
			this.difficulty.Text = e.Mission.Difficulty.ToString();
			this.timeline.Text = e.Mission.Cd.IsDead ? "The mission has been completed." : $"Next progress in {e.Mission.Cd.Time - 1} days.";

			this.Show();
		}
	}
}

