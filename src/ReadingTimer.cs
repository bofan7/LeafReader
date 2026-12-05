using System;
using System.Globalization;

namespace WRead {
    // Today's reading time, kept in the preferences so it survives restarts.
    // The app decides when the timer runs (a document is open and the window is in front);
    // this class adds up the running time and starts a new day at 2:00, so late-night reading counts for the evening before.
    public sealed class ReadingTimer {
        public const int ResetHour = 2;
        // Longest gap counted at once. Ticks arrive every second, so a longer gap means the PC was asleep.
        public static readonly TimeSpan MaxStep = TimeSpan.FromSeconds(10);
        readonly Preferences pref;
        readonly Func<DateTime> now;
        readonly Func<TimeSpan> clock;
        TimeSpan last;
        bool running;

        // now: wall-clock time for the day boundary. clock: a monotonic clock for measuring.
        public ReadingTimer(Preferences preferences, Func<DateTime> now, Func<TimeSpan> clock) {
            pref = preferences; this.now = now; this.clock = clock; last = clock();
        }
        public bool Running { get { return running; } }
        // Reading time since the last eye break. Ten minutes away from the reader also counts as a break.
        public static readonly TimeSpan BreakReset = TimeSpan.FromMinutes(10);
        public TimeSpan SinceBreak { get; set; }
        TimeSpan idle;
        public static string DayOf(DateTime time) {
            return time.AddHours(-ResetHour).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
        // Counts the time since the last call if the timer was running, then starts or stops it.
        public void Update(bool run) { Flush(); running = run; }
        public void Flush() {
            TimeSpan t = clock(), step = t - last;
            last = t;
            if (step <= TimeSpan.Zero) return;
            if (!running) {
                // Sleep and long gaps count in full here: they are rest for the eyes.
                idle += step;
                if (idle >= BreakReset) SinceBreak = TimeSpan.Zero;
                return;
            }
            idle = TimeSpan.Zero;
            if (step > MaxStep) step = MaxStep;
            // With counting turned off, today's total stays as it is; the eye-rest reminder still measures reading.
            if (pref.CountTime) { Roll(); pref.ReadingSeconds += step.TotalSeconds; }
            SinceBreak += step;
        }
        public TimeSpan Today { get { Roll(); return TimeSpan.FromSeconds(pref.ReadingSeconds); } }
        void Roll() {
            string day = DayOf(now());
            if (pref.ReadingDay != day) { pref.ReadingDay = day; pref.ReadingSeconds = 0; }
        }
        public static string Format(TimeSpan t) {
            int minutes = (int)t.TotalMinutes;
            return minutes < 60 ? minutes + Lang.L(" 分钟", " min") : minutes / 60 + Lang.L(" 小时 ", " h ") + (minutes % 60).ToString("00") + Lang.L(" 分", " min");
        }
    }
}
