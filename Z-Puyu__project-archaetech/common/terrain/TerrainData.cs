using Godot;
using Godot.Collections;
using MonoCustomResourceRegistry;
using ProjectArchaetech.resources;

namespace ProjectArchaetech.common {
    [GlobalClass, RegisteredType(nameof(TerrainData), "", nameof(Resource))]
    public partial class TerrainData : Resource {
        [Export]
        public Terrain Type { get; set; }
        [Export]
        public string Name { get; set; }
        [Export]
        public Texture2D Texture { get; set; }
        [Export]
        public int TimeToTraverse { get; set; }
        //public Dictionary<ResourceData, double> DiscoverableTraits { get; set; }
    }
}