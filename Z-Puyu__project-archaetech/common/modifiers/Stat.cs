using System;
using C5;
using Godot;
using MonoCustomResourceRegistry;

namespace ProjectArchaetech.common {
    [GlobalClass, RegisteredType(nameof(Stat), "", nameof(Resource))]
    public partial class Stat : Resource {
        public enum Type {
            Speed,
            Attack,
            Defence,
            Hp
        }

        [Export]
        public Type StatType { set; get; }
        [Export] 
        public int Value { set; get; }
    }
}