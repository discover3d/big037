using System;
using System.Collections.Generic;

namespace ProjectArchaetech.common {
    public class ModifierRef {
        public int Scope { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string CustomTooltip { get; set; }
        public Dictionary<string, double> Effects { get; set; }

        public ModifierRef() {
            this.Scope = 0;
            this.Id = Guid.NewGuid().ToString();
            this.Name = this.Id;
            this.CustomTooltip = "";
            this.Effects = [];
        }

        public ModifierRef(int scope, string id, string name, string customTooltip, Dictionary<string, double> Effects) {
            this.Scope = scope;
            this.Id = id;
            this.Name = name;
            this.CustomTooltip = customTooltip;
            this.Effects = Effects;
        }
    }
}