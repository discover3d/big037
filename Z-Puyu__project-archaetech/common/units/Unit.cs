using System;
using C5;
using Godot;
using ProjectArchaetech.common.components;
using ProjectArchaetech.common.util;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common {
	public abstract partial class Unit : Node2D, ISelectable {
		private readonly string id;
		[Export]
		public UnitData Data { get; set; }
		protected MovementFunctionality movementFunctionality;
		private Sprite2D selectionRect;
		private bool selected;
		private readonly string selectionGroup;
		// private Vector2I mapPosition;
		private Cell location;
		private ModifierManager modifierManager;

		// public Vector2I MapPosition { get => mapPosition; set => mapPosition = value; }
		public string Id => id;

		public Cell Location { get => location; set => location = value; }

		public Unit(string selectionGroup) {
			this.id = Guid.NewGuid().ToString();
			this.selectionGroup = selectionGroup;
		}

		public bool IsPlayable() {
			return this.selectionGroup == "PlayerUnits";
		}

		private void OnMove(Vector2I pos) {
			Global.EventBus.Publish(this, new UnitMovedEvent(pos));
		}

		public void UpdatePos(Cell location, Vector2 localPos) {
			this.Location = location;
			this.Position = localPos;
			this.modifierManager.RenewModifiers(location);
			Global.EventBus.Publish(this, new UnitPositionUpdatedEvent());
		}

		public void AddModifier(Identifier<Modifier> modifier) {
			this.modifierManager.AddModifier(modifier);
		}

		public void SpawnTo(Vector2 globalPos, Cell location, Node parent) {
			this.GlobalPosition = globalPos;
			this.location = location;
			parent.AddChild(this);
			Global.EventBus.Publish(this, new UnitSpawnedEvent());
		}
		public override void _Ready() {
			base._Ready();
			this.movementFunctionality = new MovementFunctionality(
					() => this.modifierManager.Modify(this.Data.Speed), this.OnMove);
			this.selectionRect = this.GetNode<Sprite2D>("./Selection");
			this.modifierManager = this.GetNode<ModifierManager>("./ModifierManager");
			Global.EventBus.Subscribe<ToggleObjectSelectionEvent>(this.OnClicked);
		}

		public void AddNode(Vector2I position, int cost) {
			this.movementFunctionality.AddNode(position, cost);
		}

		private void OnClicked(object sender, EventArgs @event) {
			if (sender != this.GetNode<SelectableArea>("./SelectableArea")) {
				return;
			}
			if (Global.GameState != GameMode.MultipleSelection) {
				this.GetTree().CallGroup(this.selectionGroup, "OnSelectionToggled");
			}
			this.OnSelectionToggled();
			if (sender == this.GetNode<SelectableArea>("./SelectableArea")) {
				Global.EventBus.Publish(this, new UnitSelectedEvent());
			}
		}

		public void OnSelectionToggled() {
			if (!this.selected) {
				this.AddToGroup(this.selectionGroup);
				Global.Node.PickUp.Add(this);
			} else {
				this.RemoveFromGroup(this.selectionGroup);
				Global.Node.PickUp.Remove(this);
				Global.EventBus.Publish(this, new UnitDeselectedEvent());
			}
			this.selected = !this.selected;
			this.selectionRect.Visible = this.selected;
		}

		public void ClearCurrentPath() {
			this.movementFunctionality.ClearCurrentPath();
		}

		public override string ToString() {
			return $"{this.Data.Name} in {this.location}";
		}
	}
}
