using System;
using Godot;

namespace ProjectArchaetech.common {
    /// <summary>
    /// Encapsulates a discoverable item of type <c>T</c>. An <c>Action;ltT;gt</c> is invoked when the item is discovered.
    /// </summary>
    public partial class Discoverable<T> {
        private readonly T item;
        private readonly Action<T> onDiscovered;

        public Discoverable(T item, Action<T> onDiscovered) {
            this.item = item;
            this.onDiscovered = onDiscovered;
        }

        public void Discover() {
            this.onDiscovered(this.item);
        }
    }
}