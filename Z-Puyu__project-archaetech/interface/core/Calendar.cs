using System;
using Godot;
using ProjectArchaetech.common.util;

namespace ProjectArchaetech.ui {
	public partial class Calendar : Panel {
		const string DATE_LABEL = "./Date";
		const string SPEED = "./Speed";
		const string GAME_CLOCK = "/root/Global/GameManager/GameClock";

		private Date date = new Date(0, 0, 1);
		private Label dateLabel;
		private Button speedUp;
		private Button speedDown;
		private int speed;
		private Label speedLabel;

		public override void _Ready(){
			this.dateLabel = this.GetNode<Label>(DATE_LABEL);
			this.speedUp = this.GetNode<Button>($"{SPEED}/SpeedUp");
			this.speedDown = this.GetNode<Button>($"{SPEED}/SpeedDown");
			this.speedLabel = this.GetNode<Label>($"{SPEED}/CurrentSpeed");
			GameClock gameClock = this.GetNode<GameClock>(GAME_CLOCK);
			this.speed = gameClock.SpeedLevel;
			this.speedUp.Pressed += this.OnSpeedUp;	
			gameClock.Timeout += this.OnNextDay;
			this.GetNode<TextureButton>("./PauseButton").Toggled += this.OnTogglePause;
		}

		private void OnTogglePause(bool isToggled) {
			if (isToggled) {
				Global.ResumeTime();
			} else {
				Global.PauseTime();
			}
		}

		private void OnNextDay() {
			this.date += 1;
			this.dateLabel.Text = $"{this.date}\nsince Awakening";
		}

		private void OnSpeedUp(){
			Global.SpeedUpGame();
			this.speed = Math.Min(this.speed + 1, 5);
			this.speedLabel.Text = $"{this.speed}x";
		}

		private void OnSpeedDown(){
			Global.SlowDownGame();
			this.speed = Math.Max(this.speed - 1, 1);
			this.speedLabel.Text = $"{this.speed}x";
		}
	}

}
