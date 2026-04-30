using System;
using ProjectArchaetech.common;

namespace ProjectArchaetech.util.events {
    public class MissionStartedEvent : EventArgs {
        private readonly Mission mission;

        public MissionStartedEvent(Mission mission) {
            this.mission = mission;
        }

        public Mission Mission => mission;
    }
}