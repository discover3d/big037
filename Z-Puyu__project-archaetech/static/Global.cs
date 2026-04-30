using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;
using ProjectArchaetech.common;
using ProjectArchaetech.common.util;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech {
	public partial class Global : Node {
		private static Global node;
		
		private Vector2 globalMousePos;
		private ValueTuple<Cell, TileData> selectedCell = (Cell.NullCell(), null);
		private readonly HashSet<ISelectable> pickUp = [];

		private static Queue<Node> grave;
		private static GameManager gameManager;
		private static ResourceManager resManager;
		private static PopManager popManager;
		private static BuildingManager buildManager;
		private static EventBus eventBus;
		private static TechManager techTree;
		private static GameEventManager gameEventManager;
		private static GameMode gameState;
		private static bool gameClockWasPaused;

		public static GameManager GameManager => gameManager;
		public static ResourceManager ResManager => resManager;
		public static PopManager PopManager => popManager;
		public static BuildingManager BuildManager => buildManager;
		public static EventBus EventBus => eventBus;
		public static TechManager TechTree => techTree;
		public static GameMode GameState { get => gameState; set => gameState = value; }
		public static Queue<Node> Grave { get => grave; set => grave = value; }
		public HashSet<ISelectable> PickUp => pickUp;
		public static bool GameClockWasPaused { get => gameClockWasPaused; set => gameClockWasPaused = value; }
		public static GameEventManager GameEventManager => gameEventManager;

		public Vector2 GlobalMousePos { get => globalMousePos; set => this.globalMousePos = value; }
		public static Global Node => node;

		// We define the following signals to communicate between GDscript and C#
		// Modal-related

		[Signal]
		public delegate void OpeningModalUIEventHandler(string windowName, Godot.Collections.Dictionary<string, Variant> optionalArgs);
		[Signal]
		public delegate void ClosingModalUIEventHandler();
		[Signal]
		public delegate void OpeningBuildingMenuEventHandler();
		[Signal]
		public delegate void TransportRouteAddedEventHandler(TransportRoute route);
		[Signal]
		public delegate void TransportRouteRemovedEventHandler(TransportRoute route);

		// GameMode-related
		[Signal]
		public delegate void EnteringRouteConstructionModeEventHandler();
		[Signal]
		public delegate void RestoringNormalModeEventHandler();

		[Signal]
		public delegate void NewMonthEventHandler();

		// General
		[Signal]
		public delegate void PickingUpObjEventHandler(Node gameObj);
		[Signal]
		public delegate void DeletedGameObjEventHandler(Node node);
		[Signal]
		public delegate void AddingBuildingEventHandler(string buildingId);
		[Signal]
		public delegate void CellSelectedEventHandler(Cell cell = null, TileData tileData = null, Array<Unit> selectedUnits = null);
		[Signal]
		public delegate void GameForcePausedEventHandler();
		[Signal]
		public delegate void GameForceResumedEventHandler();

		public Global() {
			this.pickUp = [];
			eventBus = new EventBus();
		}

		private void LoadModifiers() {
			try {
				ModifierParser.Parse();
			} catch (Exception e) {
				GD.PrintErr(e.Message);
				this.GetTree().Quit();
			}
		}

		private void LoadCellTraits() {
			try {
				CellTraitParser.Parse();
			} catch (Exception e) {
				GD.PrintErr(e.Message);
				this.GetTree().Quit();
			}
		}

		public override void _Ready() {
			this.LoadModifiers();
			this.LoadCellTraits();

			// Get static references to the singletons.
			this.AddChild(eventBus);
			node = this.GetNode<Global>("/root/Global");
			grave = new Queue<Node>();
			gameManager = this.GetNode<GameManager>("GameManager");
			resManager = this.GetNode<ResourceManager>("ResourceManager");
			popManager = this.GetNode<PopManager>("PopManager");
			buildManager = this.GetNode<BuildingManager>("BuildingManager");
			techTree = this.GetNode<TechManager>("TechManager");
			gameEventManager = this.GetNode<GameEventManager>("GameEventManager");

			// Connect events.
			Global.EventBus.Subscribe<CellSelectedEvent>((sender, e) => {
				CellSelectedEvent @event = (CellSelectedEvent) e;
				this.selectedCell.Item1 = @event.Cell;
				this.selectedCell.Item2 = @event.Data;
			});

			EventBus.Subscribe<NewMonthEvent>((sender, e) => ClearDeadObjects());
			EventBus.Subscribe<TransportRouteAddedEvent>((sender, e) => this.EmitSignal(
				SignalName.TransportRouteAdded, ((TransportRouteAddedEvent) e).Route
			));
			
			this.CellSelected += (cell, data, unit) => BuildManager.SetCell(cell, data);
			//this.PickingUpObj += gameObj => PickUp = gameObj;
			this.AddingBuilding += BuildManager.AddBuilding;
			this.DeletedGameObj += Grave.Enqueue;
			// this.OpeningBuildingMenu += OnOpeningConstructionMenu;
			this.EnteringRouteConstructionMode += () => GameState = GameMode.BuildRoute;
			this.RestoringNormalMode += () => GameState = GameMode.Normal;
			this.TransportRouteRemoved += route => EventBus
				.Publish(this, new TransportRouteRemovedEvent(route));
		}

		public override void _UnhandledInput(InputEvent @event) {
			if (@event is InputEventMouse e) {
				this.globalMousePos = e.Position;
			}
		}

		public Node PeekPickUp() {
			ISelectable item = pickUp.FirstOrDefault();
			return item is Node node ? node : null;
		}

		public T PeekPickUp<T>() {
			ISelectable item = pickUp.FirstOrDefault();
			return item is T node ? node : default;
		}

		/* private static void OnOpeningConstructionMenu() {
			if (CallConvThiscall. is Cell) {
				GameState = GameMode.Build;
			}
		} */
		public bool IsGamePaused() => GameState == GameMode.Paused;

		public void PauseGame() {
			GameClockWasPaused = GameManager.GameClock.Paused;
			GameManager.GameClock.Paused = true;
			GameState = GameMode.Paused;
		}

		public void ResumeGame() {
			GameManager.GameClock.Paused = GameManager.GameClock.Paused;
			GameState = GameMode.Normal;
		}

		public void ForcePause() {
			if (!GameManager.GameClock.Paused) {
				this.EmitSignal(SignalName.GameForcePaused);
				GameState = GameMode.ForcePaused;
			}
		}

		public void ForceResume() {
			if (WasForcePaused()) {
				this.EmitSignal(SignalName.GameForceResumed);
				GameState = GameMode.Normal;
			}
		}

		public static bool WasForcePaused() {
			return GameState == GameMode.ForcePaused;
		}
		
		public static void PauseTime() {
			GameManager.GameClock.Paused = true;
		}
		
		public static void ResumeTime() {
			GameManager.GameClock.Paused = false;
		}
		
		public static void SpeedUpGame() {
			Global.GameManager.GameClock.SpeedUp();
		}
		
		public static void SlowDownGame() {
			Global.GameManager.GameClock.SlowDown();
		}

		public static void ClearDeadObjects() {
			while (Grave.TryDequeue(out Node obj)) {
				obj.QueueFree();
			}
		}

		// The following methods should only be used by GDScript classes.

		public bool IsBuildingTransportRoutes() {
			return GameState == GameMode.BuildRoute;
		}

		public bool HasSelection() {
			return this.pickUp.Count > 0 || !this.selectedCell.Item1.IsNull();
		}

		public void ClearSelection() {
			if (!this.selectedCell.Item1.IsNull()) {
				Global.EventBus.Publish(this, new CellDeselectedEvent(
						this.selectedCell.Item1, this.selectedCell.Item2));
			}
			this.selectedCell.Item1 = Cell.NullCell();
			this.selectedCell.Item2 = null;
			List<ISelectable> pickUps = [.. this.pickUp];
			foreach (ISelectable obj in pickUps) {
				obj.OnSelectionToggled();
			}
			this.pickUp.Clear();
		}

		public override void _UnhandledKeyInput(InputEvent @event) {
			base._UnhandledKeyInput(@event);
			if (@event is InputEventKey e) {
				if (e.IsActionPressed("multiple_selection")) {
					Global.GameState = GameMode.MultipleSelection;
				} else if (e.IsActionReleased("multiple_selection")) {
					Global.GameState = GameMode.Normal;
				}
			}
		}
	}
}
