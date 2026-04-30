using System;
using System.Collections.Generic;
using Godot;
using ProjectArchaetech.interfaces;
using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common.components {
    /// <summary>
    /// Encapsulates the movement functionality of a unit.
    /// </summary>
    public partial class MovementFunctionality : IFunctionable {
        public event IFunctionable.ObjectUIDataUpdatedEventHandler ObjectUIDataUpdatedEvent;

        private readonly Func<int> getSpeed;
        private readonly Action<Vector2I> moveAction;
        private double movedDistance;

        private class Node {
            private Vector2I position;
            private int cost;

            public Node(Vector2I position, int cost) {
                this.position = position;
                this.cost = cost;
            }

            public Vector2I Position { get => position; set => position = value; }
            public int Cost { get => cost; set => cost = value; }
        }

        private readonly Queue<Node> path;

        public MovementFunctionality(Func<int> getSpeed, Action<Vector2I> moveAction) : base() {
            this.getSpeed = getSpeed;
            this.path = [];
            Global.EventBus.Subscribe<NewDayEvent>((sender, e) => this.Execute());
            this.moveAction = moveAction;
            this.movedDistance = 0;
        }  

        /// <summary>
        /// Add a weighted position (<paramref name="position"/>, <paramref name="cost"/>) as a traversable node in the component.
        /// </summary>
        /// <param name="position"> A position from a certain path. </param>
        /// <param name="cost"> The cost defined at the position. </param>
        public void AddNode(Vector2I position, int cost) {
            this.path.Enqueue(new Node(position, cost));
        }

        /// <summary>
        /// Instruct the component's parent to make a movement.
        /// </summary>
        public void Execute() {
            if (this.path.Count > 1) {
                // Get the distance traversable within this day.
                this.movedDistance += this.getSpeed();
                // Next cell to traverse, i.e., the unit's current location.
                Node next = this.path.Peek();
                while (this.movedDistance >= next.Cost) {
                    this.movedDistance -= next.Cost;
                    this.path.Dequeue();
                    next = this.path.Peek();
                    this.moveAction.Invoke(next.Position);
                    this.movedDistance = 0;
                    if (this.path.Count == 1) {
                        // The next cell is the destination.
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Remove all nodes from the component. Use this method before resetting the path.
        /// </summary>
        public void ClearCurrentPath() {
            this.path.Clear();
        }
    }
}