using System;
using System.Collections.Generic;

namespace ProjectArchaetech.common {
    public static class ScriptedEffects {
        public static void TestEffect(Dictionary<string, dynamic> arg) {
            Console.WriteLine("Test Effect fired with arguments:\n" + arg);
        }
    }
}