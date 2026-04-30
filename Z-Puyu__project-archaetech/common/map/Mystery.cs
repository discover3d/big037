using System;
using System.Collections.Generic;
using Godot;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common {
	/// <summary>
	/// Encapsulates a mystery on the map. Every <c>Mystery</c> object consists of a sequence of <c>Discoverable</c> items.
	/// </summary>
	public partial class Mystery : Node2D {
		private const string PACKED_SCENE = "res://common/map/Mystery.tscn";

		private static readonly PackedScene scene = GD.Load<PackedScene>(PACKED_SCENE);
		private static readonly RandomNumberGenerator rng = new RandomNumberGenerator();

		private readonly Queue<Discoverable<Node>> discoverable = [];
		private Cell location;
		private readonly Queue<int> difficulties = [];

		/// <summary>
		/// Spawn a <c>Mystery</c> to a location on the map.
		/// </summary>
		/// <param name="location"> The <c>Cell</c> to which the <c>Mystery</c> is spawned. </param>
		/// <returns> The <c>Mystery</c> created. </returns>
		public static Mystery At(Cell location) {
			Mystery mystery = Mystery.scene.Instantiate<Mystery>();
			mystery.location = location;
			mystery.Translate(location.LocalCoords);
			return mystery;
		}

		/// <summary>
		/// Get the difficulty of the next <c>Discoverable</c> item in the mystery.
		/// </summary>
		/// <returns> The difficulty level. </returns>
		public int PeekDifficulty() {
			return this.difficulties.Peek();
		}

		public void AddDiscoverable(Discoverable<Node> discoverableItem) {
			this.discoverable.Enqueue(discoverableItem);
			this.difficulties.Enqueue(Mystery.rng.RandiRange(1, 3));
		}

		public void AddDiscoverable<T>(T item, Action<T> onDiscovered) where T : Node {
			this.discoverable.Enqueue(new Discoverable<Node>(item, node => onDiscovered((T) node)));
			this.difficulties.Enqueue(Mystery.rng.RandiRange(1, 3));
		}

		/// <summary>
		/// Reveal the next <c>Discoverable</c> item in the mystery.
		/// </summary>
		/// <param name="m"> The <c>Mission</c> through which this mystery is being investigated. </param>
		public void Reveal(Mission m) {
			this.discoverable.Dequeue().Discover();
			this.difficulties.Dequeue();
			Global.EventBus.Publish(this, new MysteryRevealedEvent(this.location));
			if (this.discoverable.Count == 0) {
				this.location.Mystery = null;
				m.Complete();
				this.QueueFree();
			} else if (m is CharterMission mission) {
				mission.Difficulty = this.PeekDifficulty();
			}
		}

		/// <summary>
		/// Checks if the <c>Mystery</c> object truly contains any <c>Discoverable</c> item.
		/// </summary>
		/// <returns><c>true</c> if the mystery contains at least one <c>Discoverable</c> item, and <c>false</c> otherwise. </returns>
		public bool IsMysterious() {
			return this.discoverable.Count > 0;
		}
	}
}
