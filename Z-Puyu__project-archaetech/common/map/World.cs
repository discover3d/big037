using System;
using System.Linq;
using Godot;
using System.Collections.Generic;
using ProjectArchaetech.common.units;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common.map {
	public partial class World : Node2D {
		private const int WATER_LAYER = 0;
		private const int LAND_LAYER = 1;
		private const int TERRAINS_LAYER = 2;
		private const int FOW_LAYER = 3;
		private static readonly RandomNumberGenerator rng = new RandomNumberGenerator();
		private static BetterTerrain bt;

		private readonly Dictionary<Terrain, int> terrainLabels = new Dictionary<Terrain, int> {
			{Terrain.Plains, 0},
			{Terrain.Desert, 1},
			{Terrain.Forest, 2},
			{Terrain.Swamp, 3},
			{Terrain.Grassland, 4},
			{Terrain.Mountains, 5},
			{Terrain.Hills, 6},
			{Terrain.Wasteland, 7},
			{Terrain.Tundra, 8},
			{Terrain.Snowland, 9},
			{Terrain.FOW, 10}
		};
		private readonly Vector2I waterAtlas = new Vector2I(0, 44);

		[Export]
		private int Width { set; get; } = 100;
		[Export]
		private int Height { set; get; } = 100;

		private readonly FastNoiseLite heightMap = new FastNoiseLite();
		private readonly Dictionary<Vector2I, double> altitudes = new Dictionary<Vector2I, double>();
		private readonly Dictionary<Vector2I, double> precipitations = new Dictionary<Vector2I, double>();
		private readonly Dictionary<Vector2I, double> temperatures = new Dictionary<Vector2I, double>();

		private Map map;

		private void GenerateWorld(Dictionary<Vector2I, double> map) {
			this.heightMap.Seed = (int) World.rng.Randi(); 
			for (int x = -this.Width / 2; x < this.Width / 2; x += 1) {
				for (int y = -this.Height / 2; y < this.Height / 2; y += 1) {
					map[new Vector2I(x, y)] = this.heightMap.GetNoise2D(x, y);
				}
			}
		}

		private HashSet<Vector2I> PlaceTiles() {
			HashSet<Vector2I> landCells = [];	
			HashSet<Vector2I> fogCells = [];
			Dictionary<Terrain, Godot.Collections.Array<Vector2I>> terrainCells = new Dictionary<Terrain, Godot.Collections.Array<Vector2I>>() {
				{Terrain.Desert, []},
				{Terrain.Forest, []},
				{Terrain.Swamp, []},
				{Terrain.Grassland, []},
				{Terrain.Mountains, []},
				{Terrain.Hills, []},
				{Terrain.Wasteland, []},
				{Terrain.Tundra, []},
				{Terrain.Snowland, []}
			};
			for (int x = -this.Width / 2; x < this.Width / 2; x += 1) {
				for (int y = -this.Height / 2; y < this.Height / 2; y += 1) {
					Vector2I pos = new Vector2I(x, y);
					fogCells.Add(pos);
					double altitude = this.altitudes[pos];
					double precipitation = this.precipitations[pos];
					double temperature = this.temperatures[pos];

					if (altitude < 0.1 || precipitation >= 0.5) {
						this.map.SetCell(WATER_LAYER, pos, 0, this.waterAtlas);
					} 
					
					if (altitude > 0) {
						landCells.Add(pos);
						if ((precipitation < -0.15 && temperature > -0.33) || (precipitation < 0 && temperature > 0.25)) {
							terrainCells[Terrain.Desert].Add(pos);
						} else if (altitude > 0.33) {
							int dice = World.rng.RandiRange(1, 100);
							if (precipitation >= 0) {
								if (dice >= 80 / (1 - temperature)) {
									terrainCells[Terrain.Mountains].Add(pos);
								}
							} else if (dice >= 90 / (1 - temperature)) {
								terrainCells[Terrain.Mountains].Add(pos);
							}
						} else if (altitude > 0.2) {
							int dice = World.rng.RandiRange(1, 100);
							if (precipitation > 0) {
								if (dice >= 80 / (1 - temperature)) {
									terrainCells[Terrain.Hills].Add(pos);
								}
							} else if (dice >= 90 / (1 - temperature)) {
								terrainCells[Terrain.Hills].Add(pos);
							}
						} else if (precipitation > 0.33) {
							terrainCells[Terrain.Forest].Add(pos);
						} else if (precipitation > 0.15) {
							int dice = World.rng.RandiRange(1, 100);
							if (dice >= 70 / (1 + temperature + precipitation)) {
								terrainCells[Terrain.Forest].Add(pos);
							}
						}
					}
				}
			}
			World.bt = new BetterTerrain(this.map);
			World.SetTerrainCells(LAND_LAYER, new Godot.Collections.Array<Vector2I>(landCells), this.terrainLabels[Terrain.Plains]);
			World.SetTerrainCells(FOW_LAYER, new Godot.Collections.Array<Vector2I>(fogCells), this.terrainLabels[Terrain.FOW]);
			foreach (Terrain terrain in terrainCells.Keys) {
				World.SetTerrainCells(TERRAINS_LAYER, terrainCells[terrain], this.terrainLabels[terrain]);
			}
			this.map.Update();
			return landCells;
		}

		private static void SetTerrainCells(int layer, Godot.Collections.Array<Vector2I> cells, int terrain) {
			World.bt.SetCells(layer, cells, terrain);
			World.bt.UpdateTerrainCells(layer, cells);
		}

		public override void _Ready() {
			base._Ready();

			this.map = this.GetNode<Map>("./Map");
			this.heightMap.NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin;
			this.heightMap.Frequency = 0.05f;
			this.heightMap.FractalOctaves = 10;

			this.GenerateWorld(this.altitudes);
			this.GenerateWorld(this.precipitations);
			this.GenerateWorld(this.temperatures);

			HashSet<Vector2I> landCells = this.PlaceTiles();
			Vector2I spawnPoint = landCells.ToList()[World.rng.RandiRange(0, landCells.Count - 1)];
			Vector2 localCellPos = this.map.MapToLocal(spawnPoint);
			Vector2 globalCellPos = this.ToGlobal(localCellPos);
			PackedScene ps = GD.Load<PackedScene>("res://assets/units/Scout.tscn");
			Scout testScout = ps.Instantiate<Scout>();
			Scout testScout2 = ps.Instantiate<Scout>();
			testScout.SpawnTo(globalCellPos, this.map.GetCellAt(spawnPoint), this);
			testScout2.SpawnTo(globalCellPos, this.map.GetCellAt(spawnPoint), this);
			this.Reveal(spawnPoint);
			this.GetNode<Camera2D>("./MainCamera").Position = globalCellPos;

			Global.EventBus.Subscribe<UnitMovedEvent>(this.OnUnitMoved);
			Global.EventBus.Subscribe<MissionStartedEvent>(this.OnMissionStarted);
		}

		private void OnMissionStarted(object sender, EventArgs @event) {
			if (sender is IMissionable) {
				MissionStartedEvent e = (MissionStartedEvent) @event;
				this.AddChild(e.Mission);
			}
		}

		private void OnUnitMoved(object sender, EventArgs @event) {
			UnitMovedEvent e = (UnitMovedEvent) @event;
			this.Reveal(e.Position);
		}

		private void Reveal(Vector2I pos) {
			Godot.Collections.Array<Vector2I> positions = [];
			for (int yOffset = -5; yOffset <= 5; yOffset += 1) {
				for (int xOffset = -5; xOffset <= 5; xOffset += 1) {
					Vector2I offset = new Vector2I(xOffset, yOffset);
					if (offset.Length() >= 6) {
						continue;
					}
					// Clear the FOW at this cell.
					Vector2I newPos = pos + offset;
					if (this.map.GetCellTileData(FOW_LAYER, newPos) != null) {
						positions.Add(newPos);
						this.map.EraseCell(FOW_LAYER, newPos);
						// Randomly set some cell traits.
						int nTraits = World.rng.RandiRange(0, 3);
						Terrain terrain = this.map.TerrainAt(pos).Type;
						Cell cell = this.map.GetCellAt(newPos);
						Mystery mystery = Mystery.At(cell);
						while (nTraits > 0) {
							mystery.AddDiscoverable<CellTrait>(CellTrait.Random(terrain), cell.AddTrait);
							nTraits -= 1;
						}
						if (mystery.IsMysterious()) {
							cell.Mystery = mystery;
							this.map.AddChild(mystery);
						} else {
							mystery.QueueFree();
						}
					}
				}
			}
			World.bt.UpdateTerrainCells(FOW_LAYER, positions);
		}
	}
}
