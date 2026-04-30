using Godot;
using ProjectArchaetech.common;
using ProjectArchaetech.util.events;
using System;
using System.Collections.Generic;

namespace ProjectArchaetech.ui {
	public partial class UnitList : VBoxContainer {
		private readonly Dictionary<Unit, UnitCard> selectedUnits = [];

		public override void _Ready() {
			Global.EventBus.Subscribe<UnitSelectedEvent>(this.OnUnitSelected);
			Global.EventBus.Subscribe<UnitDeselectedEvent>(this.OnUnitDeselected);
		}

		private void OnUnitDeselected(object sender, EventArgs @event) {
			Unit unit = (Unit) sender;
			if (selectedUnits.TryGetValue(unit, out UnitCard card)) {
				card.QueueFree();
				this.selectedUnits.Remove(unit);
			}
		}


		private void OnUnitSelected(object sender, EventArgs @event) {
			Unit unit = (Unit) sender;
			if (!this.selectedUnits.ContainsKey(unit)) {
				this.selectedUnits.Add(unit, UnitCard.Create(unit, this, this.OnUnitCardClicked));
			}
		}

		private void OnUnitCardClicked(Unit unit) {
			foreach (Unit u in this.selectedUnits.Keys) {
				if (u != unit) {
					u.OnSelectionToggled();
				}
			}
		}
	}
}

