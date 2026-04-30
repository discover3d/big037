using System;
using Godot;
using ProjectArchaetech.common;

namespace ProjectArchaetech.util.events {
    public class CellSelectedEvent : EventArgs {
        private readonly Cell cell;
        private readonly TileData data;

        public Cell Cell => cell;
        public TileData Data => data;

        public CellSelectedEvent(Cell cell, TileData data) {
            this.cell = cell;
            this.data = data;
        }
    }
}