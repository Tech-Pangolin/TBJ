using System;
using System.Diagnostics;
using System.Threading;
using System.Timers;
using UnityEngine;

namespace BigJoker
{
    public class Timer
    {
        public event Action Elapsed;

        private System.Timers.Timer timer;
        private SynchronizationContext context;
        private bool enabled;

        private Stopwatch stopwatch;
        private int interval;

        public Timer(int interval)
        {
            this.interval = interval;

            context = SynchronizationContext.Current;

            timer = new System.Timers.Timer(interval);
            timer.AutoReset = false;
            timer.Elapsed += OnTimerElapsed;

            stopwatch = new Stopwatch();
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            if (!enabled)
                return;

            try
            {
                context.Post(state => Elapsed?.Invoke(), null);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.Log($"Error occurred in timer event: {ex.Message}");
            }
            finally
            {
                enabled = false;
                stopwatch.Stop();
            }
        }

        public void Start()
        {
            stopwatch.Restart();
            timer.Start();
            enabled = true;
        }

        public void Stop()
        {
            timer.Stop();
            stopwatch.Stop();
            enabled = false;
        }

        public float GetElapsedSeconds()
        {
            return stopwatch.ElapsedMilliseconds / 1000f;
        }

        public float GetRemainingSeconds()
        {
            return (interval - stopwatch.ElapsedMilliseconds) / 1000f;
        }

        public void Dispose()
        {
            timer.Dispose();
        }
    }
}