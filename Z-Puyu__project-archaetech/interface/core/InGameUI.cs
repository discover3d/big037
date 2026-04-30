using Godot;

namespace ProjectArchaetech.ui {
	public partial class InGameUI : Control {
		public override void _Ready() {
			base._Ready();
			this.GetNode<TextureButton>("./Calendar/PauseButton").Toggled += this.OnPauseButtonToggled;
		}

		private void OnPauseButtonToggled(bool toggled) {
			if (toggled) {
				Global.ResumeTime();
			} else {
				Global.PauseTime();
			}
		}
	}
}
