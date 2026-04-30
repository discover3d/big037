using System;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using Godot;

namespace ProjectArchaetech.common {
    public abstract partial class ModifierValue : Node {
        private readonly Stat.Type typeModified;
        private readonly int baseValue;
        private readonly double multiplierValue;
        private readonly Predicate<object> isValidTarget;
        private readonly string modifiedValueName;

        public Stat.Type TypeModified => typeModified;

        public Predicate<object> IsValidTarget => isValidTarget;

        private ModifierValue(Stat.Type typeModified, int baseValue, double multiplierValue, Predicate<object> isValidTarget, string modifiedValueName) {
            this.typeModified = typeModified;
            this.baseValue = baseValue;
            this.multiplierValue = multiplierValue;
            this.isValidTarget = isValidTarget;
            this.modifiedValueName = modifiedValueName;
        }

        public static ModifierValue Base(Stat.Type typeModified, int baseValue, Predicate<object> isValidTarget, string modifiedValueName) {
            return new BaseValue(typeModified, baseValue, isValidTarget, modifiedValueName);
        }

        public static ModifierValue Multiplier(Stat.Type typeModified, double multiplierValue, Predicate<object> isValidTarget, string modifiedValueName) {
            return new MultiplierValue(typeModified, multiplierValue, isValidTarget, modifiedValueName);
        }

        public static ModifierValue Of(Stat.Type typeModified, int baseValue, double multiplierValue, Predicate<object> isValidTarget, string modifiedValueName) {
            if (baseValue == 0) {
                if (multiplierValue == 0) {
                    throw new ArgumentException("At least one of base value and multiplier value must be non-zero.");
                }
                return new MultiplierValue(typeModified, multiplierValue, isValidTarget, modifiedValueName);
            } 
            return new BaseValue(typeModified, baseValue, isValidTarget, modifiedValueName);
        }

        public abstract void Modify(ref int baseValue, ref double multiplierValue);

        // Call the followings by reflection to instantiate simple modifiers. 
        // This is HARD-CODED.
        public static bool Of(string name, double value, out ModifierValue modifierValue) {
            Type @class = typeof(ModifierValue);
            MethodInfo generator = @class.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
            if (generator == null) {
                modifierValue = null;
                return false;
            }
            modifierValue = (ModifierValue) generator.Invoke(null, [value]);
            return modifierValue != null;
        }

        private static ModifierValue UnitSpeed(double value) {
            return Base(Stat.Type.Speed, (int) value, obj => obj is Unit, "Unit Speed");
        }

        private partial class BaseValue : ModifierValue {
            internal BaseValue(Stat.Type typeModified, int value, Predicate<object> isValidTarget, string modifiedValueName) : base(typeModified, value, 0, isValidTarget, modifiedValueName) {}

            public override void Modify(ref int baseValue, ref double multiplierValue) {
                baseValue += this.baseValue;
            }

            public override string ToString() {
                return $"{this.modifiedValueName}: {(this.baseValue < 0 ? "-" : "+")}{this.baseValue}";
            }
        }

        private partial class MultiplierValue : ModifierValue {
            internal MultiplierValue(Stat.Type typeModified, double value, Predicate<object> isValidTarget, string modifiedValueName) : base(typeModified, 0, value, isValidTarget, modifiedValueName) {}

            public override void Modify(ref int baseValue, ref double multiplierValue) {
                multiplierValue += this.multiplierValue;
            }

            public override string ToString() {
                return $"{this.modifiedValueName}: {(this.multiplierValue < 0 ? "-" : "+")}{(int) Math.Truncate(this.multiplierValue * 100)}%";
            }
        }
    }
}