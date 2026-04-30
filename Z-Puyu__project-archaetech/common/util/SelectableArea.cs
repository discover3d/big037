using System;
using Godot;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common.util {
	public partial class SelectableArea : Area2D {
		public override void _Ready() {
			base._Ready();
		}

		public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx) {
			if (@event.IsActionPressed("left_click")) {
				this.GetViewport().SetInputAsHandled();
				Global.EventBus.Publish(this, new ToggleObjectSelectionEvent());
			}
		}
	}
}
