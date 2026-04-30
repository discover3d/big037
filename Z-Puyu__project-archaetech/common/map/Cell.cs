using System;
using System.Collections.Generic;
using Godot;
using ProjectArchaetech.common.util;

namespace ProjectArchaetech.common {
	[GlobalClass]
	/// <summary>
	/// Encapsulates a cell in the game map. This class serves as a data container for quick access to the following cell information:
	/// <list type="bullet">
	/// <item> <c>pos</c>: The cell's position in map coordinates. </item>
	/// <item> <c>localCoords</c>: The cell's local coordinates relative to the game scene. </item>
	/// <item> <c>id</c>: The cell's unique identifier, mainly used for path-finding. </item>
	/// <item> <c>units</c>: The units stationed at the cell. </item>
	/// <item> <c>building</c>: The building constructed on the cell. </item>
	/// <item> <c>layerId</c>: The ID of the <c>TileMap</c> layer on which this cell is drawn. </item>
	/// <item> <c>pollution</c>: The pollution level of the cell. </item>
	/// <item> <c>cellTraits</c>: The cell traits applied to the cell. </item>
	/// <item> <c>controllers</c>: The settlements whose regions of administration this cell is in. </item>
	/// <item> <c>mystery</c>: The mystery on the cell. </item>
	/// <item> <c>onGoingMission</c>: The mission currently being carried out on the cell. </item>
	/// </list>
	/// </summary>
	public partial class Cell : Node {
		private static readonly Cell NULL_CELL = new Cell(default, default, long.MinValue, -1);

		private readonly Vector2I pos;
		private readonly long id;
		private readonly Vector2 localCoords;
		private readonly HashSet<Unit> units;
		private Building building;
		private readonly int layerId;
		private readonly int pollution;
		private readonly List<Identifier<Modifier>> cellTraits;
		private readonly List<Node2D> controllers;
		private Mystery mystery;
		private Mission onGoingMission;

        public Building Building { get => building; set => building = value; }

        public Vector2 LocalCoords => localCoords;

        public int LayerId => layerId;

        public HashSet<Unit> Units => units;

        public Vector2I Pos => pos;

        public long Id => id;

        public int Pollution => pollution;

        public List<Identifier<Modifier>> CellTraits => cellTraits;

        public List<Node2D> Controllers => controllers;

        public Mystery Mystery { get => mystery; set => mystery = value; }
        public Mission OnGoingMission { get => onGoingMission; set => onGoingMission = value; }

        public static Cell NullCell() {
			return Cell.NULL_CELL;
		}

		/// <summary>
		/// Checks if the cell exists.
		/// </summary>
		/// <returns> <c>true</c> if the cell doesn't exists, and <c>false</c> otherwise. </returns>
		public bool IsNull() {
			return this == Cell.NULL_CELL;
		}

        public Cell(Vector2I pos, Vector2 localCoords, long id, int layerId, double pollution = 0.0) {
			this.pos = pos; 
			this.localCoords = localCoords;
			this.id = id;
			this.units = new HashSet<Unit>();
			this.layerId = layerId;
			this.pollution = (int) Math.Clamp(pollution * 100, 0, 100);
			this.cellTraits = [];
			this.controllers = [];
			this.mystery = null;
		}

		public bool AddUnit(Unit unit) {
			return this.Units.Add(unit);
		}

		/// <summary>
		/// Transfer a unit from this cell to another cell.
		/// </summary>
		/// <param name="unit"> The unit being transferred. </param>
		/// <param name="target"> The destination cell. </param>
		/// <returns> <c>true</c> if the transfer is successful. </returns>
		public bool TransferUnit(Unit unit, Cell target) {
			return this.Units.Remove(unit) && target.Units.Add(unit);
		}

		public void AddTrait(CellTrait trait) { 
			Identifier<Modifier> id = new Identifier<Modifier>(trait);
			this.CellTraits.Add(id);
			foreach (Unit unit in this.Units) {
				unit.AddModifier(id);
			}
		}

        public override string ToString() {
			return $"{(this.building == null ? "the wild" : this.building)}";
		}
	}
}
