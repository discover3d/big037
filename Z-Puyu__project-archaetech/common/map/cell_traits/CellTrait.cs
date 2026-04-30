using System.Collections.Generic;
using Godot;

namespace ProjectArchaetech.common {
    /// <summary>
    /// Encapsulate a cell trait, which is a special type of modifiers applied at a local scope, i.e., on all relevant game objects located in a cell.
    /// </summary>
    /// <remarks>
    /// Every cell trait is stored as a singleton instance. A cell trait needs to be wrapped in an <c>Identifier&lt;Modifier&gt;</c> before it can be added to the scene tree.
    /// </remarks>
    public partial class CellTrait : Modifier {
        private static readonly Dictionary<Terrain, RandomSelector<CellTrait>> all = [];

        private CellTrait(string name, string desc, List<ModifierValue> values) : base(Scope.Cellular, name, desc, values) {}
        
        /// <summary>
        /// Factory method to create a new cell trait.
        /// </summary>
        /// <param name="name"> The name of the cell trait. </param>
        /// <param name="desc"> The custom description of the cell trait. </param>
        /// <param name="values"> The modifier values associated to the cell trait. </param>
        /// <returns> A new <c>CellTrait</c> instance. </returns>
        public static CellTrait From(string name, string desc, List<ModifierValue> values) {
            return new CellTrait(name, desc, values);
        }

        /// <summary>
        /// Assign a cell trait to a terrain type.
        /// </summary>
        /// <param name="trait"> The cell trait to be assigned. </param>
        /// <param name="terrain"> The terrain type in which this cell trait is allowed to exist. </param>
        /// <param name="weight"> The probability of the cell trait occurring in the terrain. </param>
        public static void Load(CellTrait trait, Terrain terrain, int weight) {
            if (CellTrait.all.TryGetValue(terrain, out RandomSelector<CellTrait> selector)) {
                selector.Add(weight, trait);
            } else {
                selector = new RandomSelector<CellTrait>();
                selector.Add(weight, trait);
                CellTrait.all.Add(terrain, selector);
            }
        }

        /// <summary>
        /// Get a random cell trait given a terrain.
        /// </summary>
        /// <param name="terrain"> The terrain type. </param>
        public static CellTrait Random(Terrain terrain) {
            return CellTrait.all[terrain].Select();
        }
    }
}