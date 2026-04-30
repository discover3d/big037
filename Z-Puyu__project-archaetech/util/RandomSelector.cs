using C5;
using System;

namespace ProjectArchaetech {
    /// <summary>
    /// A utility data structure which allows us to select an item from a collection at random based on weighted probabilities.
    /// </summary>
    /// <typeparam name="T"> The type of the items stored in the selector. </typeparam>
    public class RandomSelector<T> {
        private readonly TreeDictionary<int, T> items;
        private readonly HashDictionary<T, int> lookUp;
        private int totalWeight;
        private readonly Random rand;

        public int TotalWeight => totalWeight;


        public RandomSelector() {
            this.items = new TreeDictionary<int, T>();
            this.lookUp = new HashDictionary<T, int>();
            this.totalWeight = 0;
            this.rand = new Random(Guid.NewGuid().GetHashCode());
        }

        public bool IsEmpty() {
            return this.items.IsEmpty;
        }

        /// <summary>
        /// Select an item randomly from the collection based on the weighted probabilities.
        /// </summary>
        /// <returns> The selected item. </returns>
        public T Select() {
            double r = this.rand.NextDouble() * this.TotalWeight;
            return this.items.WeakPredecessor((int) r).Value;
        }

        /// <summary>
        /// Add a collection of items to the selector.
        /// </summary>
        /// <param name="items"> The items to be added. </param>
        public void Add(params KeyValuePair<int, T>[] items) {
            foreach (KeyValuePair<int, T> item in items) {
                this.Add(item.Key, item.Value);
            }
        }

        /// <summary>
        /// Add an item to the selector with a given weight.
        /// </summary>
        /// <param name="weight"> The weight of the item being selected. </param>
        /// <param name="item"> The item. </param>
        public void Add(int weight, T item) {
            this.items.Add(this.TotalWeight, item);
            this.lookUp.Add(item, this.TotalWeight);
            this.totalWeight += weight;
        }

        /// <summary>
        /// Removes an item from the selector.
        /// </summary>
        /// <param name="item"> The item to remove. </param>
        /// <remarks>
        /// This method does nothing if the <paramref name="item"/> is not in the selector.
        /// </remarks>
        public void Remove(T item) {
            if (this.lookUp.Contains(item)) {
                int key = this.lookUp[item]; // Get the cumulative weight of this item.
                this.items.Remove(key); // Remove this item.
                this.lookUp.Remove(item);
                if (this.items.TrySuccessor(key, out KeyValuePair<int, T> next)) {
                    // If the item has at least one successor, 
                    // We calculate by how much should the successors be shifted down.
                    int diff = next.Key - key;
                    
                    this.totalWeight -= diff;
                    do {
                        this.items.Remove(next.Key);
                        this.items.Add(next.Key - diff, next.Value);
                        key = next.Key - diff;
                        this.lookUp[next.Value] = key;
                    } while (this.items.TrySuccessor(key, out next));
                } else {
                    this.totalWeight = key;
                }
            }
        }

        public override string ToString() {
            string str = "";
            foreach (KeyValuePair<int, T> pair in this.items) {

                str += pair.Value == null ? $"{pair.Key}: Null\n" : $"{pair.Key}: {pair.Value}\n";
            }
            return str;
        }
    }
}