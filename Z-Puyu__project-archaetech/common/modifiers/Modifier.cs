using System;
using System.Collections.Generic;
using Godot;
using ProjectArchaetech.common.util;

namespace ProjectArchaetech.common {
    public partial class Modifier : Node {
        private static readonly Dictionary<string, Modifier> all = [];

        public enum Scope {
            Global,
            Local,
            Cellular,
            Object
        }
        // A modifier is a composition of simple modifier values, 
        // each of which deals with a single stat.
        private readonly Scope scope;
        private readonly string name;
        private readonly string desc;
        private readonly List<ModifierValue> values;

        public static Dictionary<string, Modifier> All => all;

        protected Modifier(Scope scope, string name, string desc, List<ModifierValue> values) {
            this.scope = scope;
            this.name = name;
            this.desc = desc;
            this.values = values;
        }

        public string GetName() {
            return this.name;
        }

        public static Modifier From(int scope, string name, string desc, List<ModifierValue> modifiers) {
            return new Modifier((Scope) scope, name, desc, modifiers);
        }

        public void AddTo(
            ModifierManager manager, 
            Dictionary<Scope, HashSet<Identifier<Modifier>>> modifiers, 
            Dictionary<Stat.Type, HashSet<ModifierValue>> modifierValues, Identifier<Modifier> id
        ) {
            //manager.AddChild(this);
            if (modifiers[this.scope].Add(id)) {
                // For the modifier to actually take effect, we need to collect the modifier values.
                foreach (ModifierValue modifierValue in this.values) {
                    if (manager.CanUse(modifierValue)) {
                        modifierValues[modifierValue.TypeModified].Add(modifierValue);
                    }
                }
            };
        }

        public void RemoveFrom(Dictionary<Stat.Type, HashSet<ModifierValue>> modifierValues) {
            foreach (ModifierValue modifierValue in this.values) {
                modifierValues[modifierValue.TypeModified].Remove(modifierValue);
            }
        }

        public override string ToString() {
            if (this.values.Count == 0) {
                if (this.desc == "") {
                    return this.name;
                }
                return $"{this.name}:\n{this.desc}";
            }
            if (this.desc == "") {
                return $"{this.name}:\n{string.Join('\n', this.values)}";
            }
            return $"{this.name}:\n{this.desc}\n\n{string.Join('\n', this.values)}";
        }
    }
}