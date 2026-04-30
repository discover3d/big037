using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common.units {
	public partial class Scout : Unit, IMissionable {
		private Mission activeMission;
		public Scout() : base("PlayerUnits") {}

		public void StartMission() {
			if (this.Location.Mystery != null) {
				if (this.Location.OnGoingMission != null) {
					this.activeMission = this.Location.OnGoingMission;
					this.Location.OnGoingMission.Continue();
					Global.EventBus.Publish(this, new MissionStartedEvent(this.activeMission));
				} else {
					Mission m = new CharterMission(this.Location);
					this.activeMission = m;
					this.Location.OnGoingMission = m;
					Global.EventBus.Publish(this, new MissionStartedEvent(m));
				}
			}
		}
	}
}
