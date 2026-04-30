using ProjectArchaetech.util.events;

namespace ProjectArchaetech.common {
	public partial class CharterMission : Mission {
		public CharterMission(Cell location) : base(location, location.Mystery.PeekDifficulty()) {}

		protected override void OnProgress() {
			if (this.paused) {
				return;
			}
			MissionProgress progress = MissionProgress.Get(this, this.Location.Mystery.Reveal);
			progress.Fire(this);
			this.log.Add(progress);
			Global.EventBus.Publish(this, new MissionProgressEvent());
		}

		public override string ToString() {
			return $"Chartering Mission at {this.Location.Pos}";
		}
	}
}
