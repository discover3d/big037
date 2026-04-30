using System;
using Godot;

namespace ProjectArchaetech.util.events {
    public class UnitMovedEvent : EventArgs { 
        private readonly Vector2I position;

        public Vector2I Position => position;

        public UnitMovedEvent(Vector2I position) {
            this.position = position;
        }
    }
}