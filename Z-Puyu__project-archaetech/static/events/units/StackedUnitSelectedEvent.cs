using System;
using System.Collections.Generic;
using ProjectArchaetech.common;

namespace ProjectArchaetech.util.events {
    public class StackedUnitSelectedEvent : EventArgs {
        private readonly List<Unit> units;

        public List<Unit> Units => this.units;

        public StackedUnitSelectedEvent(List<Unit> units) {
            this.units = units;
        }
    }
}