using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ProjectArchaetech.exceptions;

namespace ProjectArchaetech.common {
    public static class CellTraitParser {
        private const string CELL_TRAITS_DATA_PATH = "common/map/cell_traits/cell_traits.json";

        private static readonly Dictionary<string, Terrain> terrains = new Dictionary<string, Terrain> {
            {"plains", Terrain.Plains},
            {"desert", Terrain.Desert},
            {"waters", Terrain.Ocean},
            {"mountains", Terrain.Mountains},
            {"forest", Terrain.Forest},
            {"swamp", Terrain.Swamp},
            {"tundra", Terrain.Tundra},
            {"wasteland", Terrain.Wasteland},
            {"snowland", Terrain.Snowland},
            {"hills", Terrain.Hills},
            {"grassland", Terrain.Grassland}
        };

        public static void Parse() {
            JsonParseException e = new JsonParseException(CELL_TRAITS_DATA_PATH);
            string modifierData = File.ReadAllText(CELL_TRAITS_DATA_PATH);
            List<CellTraitRef> refs = JsonSerializer.Deserialize<List<CellTraitRef>>(modifierData);
            foreach (CellTraitRef @ref in refs) {
                List<ModifierValue> modifierValues = [];
                foreach (KeyValuePair<string, double> pair in @ref.Effects) {
                    if (ModifierValue.Of(pair.Key, pair.Value, out ModifierValue modifierValue)) {
                        modifierValues.Add(modifierValue);
                    } else {
                        e += new JsonParseException(CELL_TRAITS_DATA_PATH, $"{pair.Key} is not a valid modifier value (cell trait id: {@ref.Id}).");
                    }
                }
                if (Modifier.All.ContainsKey(@ref.Id)) {
                    e += new JsonParseException(CELL_TRAITS_DATA_PATH, $"Duplicate cell trait id {@ref.Id}.");
                } else {
                    CellTrait trait = CellTrait.From(@ref.Name, @ref.Desc, modifierValues);
                    foreach (KeyValuePair<string, int> factor in @ref.TerrainFactors) {
                        if (terrains.TryGetValue(factor.Key, out Terrain terrain)) {
                            CellTrait.Load(trait, terrain, factor.Value);
                        } else {
                            e += new JsonParseException(CELL_TRAITS_DATA_PATH, $"{terrain} is not a valid terrain type (cell trait id: {@ref.Id}).");
                        }
                    }
                }
            }
            if (e.IsAnyError()) {
                throw e;
            }
        }
    }
}