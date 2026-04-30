using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using ProjectArchaetech.common;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.ui {
	public partial class UnitCard : TextureButton {
		private static readonly PackedScene scene = GD.Load<PackedScene>("res://interface/units/UnitCard.tscn");

		private Label label;
		private Unit unit;

		public Unit Unit => unit;

		public override void _Ready() {
			this.label = this.GetNode<Label>("./UnitInfo");
		}

		public static UnitCard Create(Unit unit, UnitList parent, Action<Unit> onClick) {
			UnitCard node = UnitCard.scene.Instantiate<UnitCard>();
			parent.AddChild(node);
			node.unit = unit;
			node.label.Text = $"{unit}";
			node.Pressed += () => onClick(unit);
			return node;
		}
	}
}
