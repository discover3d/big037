using Godot;
using ProjectArchaetech.util.events;
using System;

namespace ProjectArchaetech.ui {
	[GlobalClass]
	public partial class ClickableBackDrop : Control {
		public override void _Ready() {
			base._Ready();
			this.Show();
		}

		public override void _UnhandledInput(InputEvent @event) {
			base._UnhandledInput(@event);
			if (@event is InputEventMouseButton e) {
				if (e.IsActionPressed("left_click") && Global.Node.HasSelection()) {
					// If the player clicks anywhere on the screen while some game object is selected, remove all selection.
					if (Global.GameState == GameMode.MultipleSelection) {
						return;
					}
					Console.WriteLine("Clicked on the backdrop");
					this.GetViewport().SetInputAsHandled();
					Global.Node.ClearSelection();
				}
			}
		}
	}
}
