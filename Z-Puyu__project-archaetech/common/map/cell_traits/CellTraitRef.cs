using System;
using System.Collections.Generic;

namespace ProjectArchaetech.common {
    public class CellTraitRef {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Desc { get; set; }
        public Dictionary<string, double> Effects { get; set; }
        public Dictionary<string, int> TerrainFactors { get; set; }

        public CellTraitRef() {
            this.Id = Guid.NewGuid().ToString();
            this.Name = this.Id;
            this.Desc = "";
            this.Effects = [];
            this.TerrainFactors = [];
        }

        public CellTraitRef(string id, string name, string desc, Dictionary<string, double> effects, Dictionary<string, int> terrainFactors) {
            this.Id = id;
            this.Name = name;
            this.Desc = desc;
            this.Effects = effects;
            this.TerrainFactors = terrainFactors;
        }
    }
}