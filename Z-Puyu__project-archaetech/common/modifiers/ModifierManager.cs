using Godot;
using ProjectArchaetech.common.util;
using System;
using System.Collections.Generic;

namespace ProjectArchaetech.common {
	[GlobalClass]
	public partial class ModifierManager : Node {
		private readonly Dictionary<Stat.Type, HashSet<ModifierValue>> modifierValues = [];
		private readonly Dictionary<Modifier.Scope, HashSet<Identifier<Modifier>>> modifiers = [];
		private Node parent;

		public override void _Ready() {
			base._Ready();
			foreach (Modifier.Scope scope in Enum.GetValues(typeof(Modifier.Scope))) {
				this.modifiers[scope] = [];
			}
			foreach (Stat.Type statType in Enum.GetValues(typeof(Stat.Type))) {	
				this.modifierValues[statType] = [];
			}
			this.parent = this.GetParent();
		}

		public int Modify(Stat stat) {
			int baseChangeValue = 0;
			double multiplierValue = 1;
			foreach (ModifierValue modifier in this.modifierValues[stat.StatType]) {
				modifier.Modify(ref baseChangeValue, ref multiplierValue);
			}
			return (int) Math.Truncate((stat.Value + baseChangeValue) * multiplierValue);
		}

		public void AddModifier(Identifier<Modifier> id) {
			Modifier modifier = id.Ref;
			modifier.AddTo(this, this.modifiers, this.modifierValues, id);
		}

		public void RenewModifiers(Cell cell) {
			foreach (Identifier<Modifier> modifier in this.modifiers[Modifier.Scope.Cellular]) {
				modifier.Ref.RemoveFrom(this.modifierValues);
				this.modifiers[Modifier.Scope.Cellular].Remove(modifier);
			}
			this.modifiers[Modifier.Scope.Cellular].Clear();
			foreach (Identifier<Modifier> trait in cell.CellTraits) {
				this.AddModifier(trait);
			}
		}

		public bool CanUse(ModifierValue modifierValue) {
			return modifierValue.IsValidTarget(this.parent);
		}
	}
}
