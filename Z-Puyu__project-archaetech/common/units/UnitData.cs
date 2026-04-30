using Godot;
using Godot.Collections;
using MonoCustomResourceRegistry;
using ProjectArchaetech.resources;

namespace ProjectArchaetech.common {
    [GlobalClass, RegisteredType(nameof(UnitData), "", nameof(Resource))]
    public partial class UnitData : Resource {
        [Export]
        public string Name { set; get; }
        [Export]
        public string Desc { set; get; }
        [Export]
        public Stat Speed { set; get; }
        [Export]
        public bool CanTravelWater { set; get; }
        [Export]
        public bool CanTravelLand { set; get; }
        [Export]
        public Dictionary<ResourceData, int> ProductionCost { set; get; }
    }
}