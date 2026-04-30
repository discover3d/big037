using Godot;
using ProjectArchaetech;
using ProjectArchaetech.common;
using ProjectArchaetech.common.units;
using ProjectArchaetech.util.events;
using System;
using System.Runtime.CompilerServices;

public partial class CellView : HBoxContainer {
	private const string CHARTER_BUTTON = "./ButtonGroup/CharterButton";

	private TextureButton charter;

	public override void _Ready() {
		this.charter = this.GetNode<TextureButton>(CHARTER_BUTTON);
		this.charter.Pressed += this.OnCharterCell;

		Global.EventBus.Subscribe<UnitSelectedEvent>(this.OnUnitSelected);
		Global.EventBus.Subscribe<CellSelectedEvent>((sender, e) => this.Show());
		Global.EventBus.Subscribe<CellDeselectedEvent>((sender, e) => this.Hide());
		Global.EventBus.Subscribe<UnitDeselectedEvent>(this.OnUnitDeselected);
		Global.EventBus.Subscribe<UnitPositionUpdatedEvent>(this.OnUnitSelected);

		this.Hide();
	}

	private void OnCharterCell() {
		Scout scout = Global.Node.PeekPickUp<Scout>();
		scout?.StartMission();
	}

	private void OnUnitSelected(object sender, EventArgs @event) {
		this.charter.Disabled = !(sender is Scout scout && 
				scout.Location.Mystery != null && 
				Global.Node.PickUp.Count == 1);
	}

	private void OnUnitDeselected(object sender, EventArgs @event) {
		this.charter.Disabled = !(Global.Node.PickUp.Count == 1 &&
				Global.Node.PeekPickUp<Scout>().Location.Mystery != null);
	}
}
