using System;
using ProjectArchaetech.common;

namespace ProjectArchaetech.util.events
{
    public class MysteryRevealedEvent : EventArgs {
        private readonly Cell location;

        public MysteryRevealedEvent(Cell location) {
            this.location = location;
        }

        public Cell Location => location;
    }
}