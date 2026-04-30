using System;

namespace ProjectArchaetech.util {
    public class CountDown<E> where E : EventArgs {
        private int time;
        private readonly Action onTimeUp;
        private bool isDead;

        public int Time => time;

        public bool IsDead { get => isDead; set => isDead = value; }

        private CountDown(int time, Action onTimeUp, bool isReusable) {
            this.time = time;
            if (isReusable) {
                this.onTimeUp = onTimeUp + (() => this.time = time);
            } else {
                this.onTimeUp = (() => Global.EventBus.Unsubscribe<E>(this.Tick)) + onTimeUp;
            }
            this.isDead = false;
        }

        public static CountDown<E> OneOff(int time, Action onTimeUp, Action sideEffect = null) {
            CountDown<E> cd = new CountDown<E>(
                time, 
                onTimeUp + sideEffect, 
                false
            );
            Global.EventBus.Subscribe<E>(cd.Tick);
            return cd;
        }

        public static CountDown<E> Reusable(int time, Action onTimeUp, Action sideEffect = null) {
            CountDown<E> cd = new CountDown<E>(
                time, 
                onTimeUp + sideEffect, 
                true
            );
            Global.EventBus.Subscribe<E>(cd.Tick);
            return cd;
        }

        private void Tick(object sender, EventArgs e) {
            this.time -= 1;
            if (this.time == 0) {
                this.onTimeUp.Invoke();
            }
        }

        public void Terminate() {
            Global.EventBus.Unsubscribe<E>(this.Tick);
            this.isDead = true;
        }
    }
}