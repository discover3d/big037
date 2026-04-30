using System;
using System.Collections.Generic;
using System.Linq;
using C5;
using Godot;
using Godot.Collections;
using ProjectArchaetech.common.util;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common {
	[GlobalClass]
	public partial class Map : TileMap {
		private static readonly Vector2I[] neighbourDirections = [
			Vector2I.Up, 
			Vector2I.Down, 
			Vector2I.Left, 
			Vector2I.Right
		];
		private enum Layer {
			Water,
			Land,
			Terrains,
			FOW,
			UI
		}

		private enum Atlas {
			Cells
		}

		private Vector2I highlightedCell;
		private Vector2I selectedCell;
		private readonly Vector2I highlightAtlas = new Vector2I(12, 0);
		private readonly HashDictionary<Vector2I, Cell> validCells;
		private readonly HashDictionary<Vector2I, Cell> waterCells;
		private readonly HashDictionary<Vector2I, Cell> landCells;

		private readonly HashDictionary<Terrain, Vector2I> TerrainAtlas = new HashDictionary<Terrain, Vector2I> {
			{Terrain.Plains, new Vector2I(0, 1)},
			{Terrain.Ocean, new Vector2I(0, 0)},
		};

		private readonly AStarGrid2D pathFinder;
		private readonly AStar2D landPathFinder;
		private readonly AStar2D waterPathFinder;

		public Map() {
			this.validCells = new HashDictionary<Vector2I, Cell>();
			this.waterCells = new HashDictionary<Vector2I, Cell>();
			this.landCells = new HashDictionary<Vector2I, Cell>();
			this.pathFinder = new AStarGrid2D();
			this.landPathFinder = new AStar2D();
			this.waterPathFinder = new AStar2D();
		}

		public override void _Ready() {
			Global.EventBus.Subscribe<CellDeselectedEvent>(this.OnDeselectCell);
			Global.EventBus.Subscribe<UnitMovedEvent>(this.OnUnitMoved);
			Global.EventBus.Subscribe<UnitSpawnedEvent>(this.OnUnitSpawned);
			// Global.EventBus.Subscribe<UnitSelectedEvent>(this.OnUnitSelected);
		}

		private static long CantorPairing(long x, long y) {
			return (x + y) * (x + y + 1) / 2 + y;
		}

		private static long UniqueId(Vector2I pair) {
			static long q(long z) => z >= 0 ? 2 * z : -2 * z - 1; // Z -> N
			return Map.CantorPairing(q(pair.X), q(pair.Y));
		}

		public TerrainData TerrainAt(Vector2I pos) {
			if (this.validCells.Contains(pos)) {
				return (TerrainData) this.GetCellTileData(this.validCells[pos].LayerId, pos).GetCustomData("Terrain");
			}
			return null;
		}

		public void Update() {
			for (Layer layer = Layer.Terrains; layer > Layer.Water; layer -= 1) {
				Array<Vector2I> usedCells = this.GetUsedCells((int) layer);
				foreach (Vector2I cell in usedCells) {
					if (this.landCells.Contains(cell)) {
						continue;
					}
					Vector2 localPos = this.MapToLocal(cell);
					TerrainData terrain = (TerrainData) this.GetCellTileData((int) layer, cell).GetCustomData("Terrain");
					Cell cellData = new Cell(cell, localPos, Map.UniqueId(cell), (int) layer);
					this.landCells.Add(cell, cellData);
					this.landPathFinder.AddPoint(cellData.Id, localPos, terrain.TimeToTraverse);
				}
			}

			Array<Vector2I> waterCells = this.GetUsedCells((int) Layer.Water);
			foreach (Vector2I cell in waterCells) {
				if (this.landCells.Contains(cell)) {
					continue;
				}
				Vector2 localPos = this.MapToLocal(cell);
				Cell cellData = new Cell(cell, localPos, Map.UniqueId(cell), (int) Layer.Water);
				this.waterCells.Add(cell, cellData);
				TerrainData terrain = (TerrainData) this.GetCellTileData((int) Layer.Water, cell).GetCustomData("Terrain");
				this.waterPathFinder.AddPoint(cellData.Id, localPos, terrain.TimeToTraverse);
			}

			foreach (Vector2I cell in this.landCells.Keys) {
				this.validCells.Add(cell, this.landCells[cell]);
				foreach (Vector2I direction in Map.neighbourDirections) {
					Vector2I neighbour = cell + direction;
					if (this.landCells.Contains(neighbour) && !this.validCells.Contains(neighbour)) {
						this.landPathFinder.ConnectPoints(this.landCells[cell].Id, this.landCells[neighbour].Id);
					}
				}
			}
			
			foreach (Vector2I cell in this.waterCells.Keys) {
				this.validCells.Add(cell, this.waterCells[cell]);
				foreach (Vector2I direction in Map.neighbourDirections) {
					Vector2I neighbour = cell + direction;
					if (this.waterCells.Contains(neighbour) && !this.validCells.Contains(neighbour)) {
						this.waterPathFinder.ConnectPoints(this.waterCells[cell].Id, this.waterCells[neighbour].Id);
					}
				}
			}
			
			this.pathFinder.Region = this.GetUsedRect();
			this.pathFinder.CellSize = this.TileSet.TileSize;
			this.pathFinder.DiagonalMode = AStarGrid2D.DiagonalModeEnum.Never;
			this.pathFinder.Update();
		}
		
		/* private void OnUnitSelected(object sender, EventArgs @event) {
			Unit unit = (Unit) sender;
			List<Unit> allUnits = new List<Unit>(this.validCells[unit.Location.Pos].Units);
			foreach (ISelectable item in Global.Node.PickUp) {
				if (item is Unit u && !allUnits.Contains(u)) {
					allUnits.Add(u);
				}
			}
			int idx = allUnits.IndexOf(unit);
			if (idx != 0) {
				// Place the current selected unit to the top of the stack.
				allUnits[idx] = allUnits[0];
				allUnits[0] = unit;
			}
			Global.EventBus.Publish(this, new StackedUnitSelectedEvent(allUnits));
		} */

		private void OnUnitSpawned(object sender, EventArgs @event) {
			Unit unit = (Unit) sender;
			Vector2 localPos = this.ToLocal(unit.GlobalPosition);
			Vector2I pos = this.LocalToMap(localPos);
			if (this.validCells[pos].AddUnit(unit)) {
				unit.UpdatePos(this.GetCellAt(pos), localPos);
			}
		}

		private void OnUnitMoved(object sender, EventArgs @event) {
			Unit unit = (Unit) sender;
			UnitMovedEvent e = (UnitMovedEvent) @event;
			if (this.validCells[unit.Location.Pos].TransferUnit(unit, this.validCells[e.Position])) {
				unit.UpdatePos(this.GetCellAt(e.Position), this.MapToLocal(e.Position));
			}
		}

		private void OnMouseHoverCell(Vector2I pos) {
			if (this.highlightedCell != pos) {
				if (this.highlightedCell != this.selectedCell) {
					this.EraseCell((int) Layer.UI, this.highlightedCell);
				}
				this.highlightedCell = pos;
				this.SetCell((int) Layer.UI, pos, (int) Atlas.Cells, this.highlightAtlas);
			}
		}

		private void OnCommandUnitMovement(Vector2I pos) {
			Array<Node> playerUnits = this.GetTree().GetNodesInGroup("PlayerUnits");
			if (playerUnits.Count == 0) {
				Console.WriteLine("No player unit selected.");
				return;
			}
			if (!this.validCells.Contains(pos)) {
				Console.WriteLine("Not a valid cell.");
				return;
			}
			if (this.selectedCell != pos) {
				this.OnSelectCell(pos);
			}
			foreach (Unit unit in playerUnits.Cast<Unit>()) {
				unit.ClearCurrentPath();
				Vector2I posOnMap = this.LocalToMap(unit.Position);
				if (posOnMap == pos) {
					continue;
				}
				IEnumerable<Vector2I> path = [];
				if (unit.Data.CanTravelLand && unit.Data.CanTravelWater) {
					path = this.pathFinder.GetPointPath(posOnMap, pos)
										  .Select(this.LocalToMap);
					
				} else if (unit.Data.CanTravelLand && !unit.Data.CanTravelWater) {
					if (!this.landCells.Contains(pos)) {
						Console.WriteLine($"This {unit} cannot travel on water.");
						continue;
					}
					path = this.landPathFinder.GetPointPath(
						Map.UniqueId(posOnMap), Map.UniqueId(pos)
					).Select(this.LocalToMap);
				} else if (unit.Data.CanTravelWater && !unit.Data.CanTravelLand) {
					if (!this.waterCells.Contains(pos)) {
						Console.WriteLine($"This {unit} cannot travel on land.");
						continue;
					}
					path = this.waterPathFinder.GetPointPath(
						Map.UniqueId(posOnMap), Map.UniqueId(pos)
					).Select(this.LocalToMap);
				}
				foreach (Vector2I point in path) {
					int cost = (int) this.landPathFinder.GetPointWeightScale(Map.UniqueId(point));
					Cell cell = this.landCells[point];
					TerrainData terrain = this.TerrainAt(pos);
					unit.AddNode(point, cost);
				}
			}
			Global.EventBus.Publish(this, new UnitMovementStartedEvent());
		}

		public override void _UnhandledInput(InputEvent @event) {
			if (@event is InputEventMouse e) {
				e = (InputEventMouse) this.MakeInputLocal(e);
				Vector2I mapCoords = this.LocalToMap(e.Position);
				if (@event is InputEventMouseMotion) {
					this.OnMouseHoverCell(mapCoords);
				} else if (@event is InputEventMouseButton) {
					if (e.IsActionPressed("left_click")) {
						if (Global.GameState != GameMode.BuildRoute) {
							this.OnSelectCell(mapCoords);
						}
					} else if (e.IsActionPressed("right_click")) {
						this.OnCommandUnitMovement(mapCoords);
					}
				}
			}
		}

		public Cell GetCellAt(Vector2I mapPos) {
			if (this.validCells.Contains(mapPos)) {
				return this.validCells[mapPos];
			}
			return Cell.NullCell();
		}

		private void OnDeselectCell(object sender, EventArgs @event) {
			CellDeselectedEvent e = (CellDeselectedEvent) @event;
			if (!e.Cell.IsNull()) {
				this.EraseCell((int) Layer.UI, e.Cell.Pos);
			}
		}

		private void OnSelectCell(Vector2I pos) {
			if (!this.validCells.Contains(pos)) {
				return;
			}
			Cell cell = this.validCells[pos];
			TileData data = this.GetCellTileData((int) cell.LayerId, pos);
			Global.EventBus.Publish(this, new CellSelectedEvent(cell, data));
			if (pos != this.selectedCell) {
				this.EraseCell((int) Layer.UI, this.selectedCell);
				this.SetCell((int) Layer.UI, pos, (int) Atlas.Cells, this.highlightAtlas);
				this.selectedCell = pos;
			}
		}
	}
}
