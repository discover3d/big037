using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ProjectArchaetech.exceptions;

namespace ProjectArchaetech.common {
    public static class ModifierParser {
        private const string MODIFIER_DATA_PATH = "common/modifiers/modifiers.json";

        public static void Parse() {
            JsonParseException e = new JsonParseException(MODIFIER_DATA_PATH);
            string modifierData = File.ReadAllText(MODIFIER_DATA_PATH);
            List<ModifierRef> refs = JsonSerializer.Deserialize<List<ModifierRef>>(modifierData);
            foreach (ModifierRef @ref in refs) {
                List<ModifierValue> modifierValues = [];
                foreach (KeyValuePair<string, double> pair in @ref.Effects) {
                    if (ModifierValue.Of(pair.Key, pair.Value, out ModifierValue modifierValue)) {
                        modifierValues.Add(modifierValue);
                    } else {
                        e += new JsonParseException(MODIFIER_DATA_PATH, $"{pair.Key} is not a valid modifier value (modifier id: {@ref.Id}).");
                    }
                }
                if (Modifier.All.ContainsKey(@ref.Id)) {
                    e += new JsonParseException(MODIFIER_DATA_PATH, $"Duplicate modifier id {@ref.Id}.");
                } else {
                    Modifier.All[@ref.Id] = Modifier.From(@ref.Scope, @ref.Name, @ref.CustomTooltip, modifierValues);
                }
            }
            if (e.IsAnyError()) {
                throw e;
            }
        }
    }
}