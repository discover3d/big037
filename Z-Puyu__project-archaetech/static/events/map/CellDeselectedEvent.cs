using System;
using Godot;
using ProjectArchaetech.common;

namespace ProjectArchaetech.util.events {
    public class CellDeselectedEvent : EventArgs {
        private readonly Cell cell;
        private readonly TileData data;

        public Cell Cell => cell;
        public TileData Data => data;

        public CellDeselectedEvent(Cell cell, TileData data) {
            this.cell = cell;
            this.data = data;
        }
    }
}