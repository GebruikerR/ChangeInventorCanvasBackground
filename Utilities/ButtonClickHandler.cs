using System;
using System.Timers;

namespace ChangeBackground.Utilities
{
    public class ButtonClickHandler
    {
        private DateTime _lastClickTime = DateTime.MinValue;
        private int _clickCount = 0;
        private System.Timers.Timer _resetTimer;
        private readonly double _clickWindowMs = 2000; // 2 seconds

        public event Action<int> OnClickDetected; // Parameter: number of clicks detected

        public ButtonClickHandler()
        {
            _resetTimer = new System.Timers.Timer(_clickWindowMs);
            _resetTimer.Elapsed += ResetClickCount;
            _resetTimer.AutoReset = false;
        }

        public void HandleClick()
        {
            DateTime now = DateTime.Now;
            double timeSinceLastClick = (now - _lastClickTime).TotalMilliseconds;

            // If more than 2 seconds since last click, reset count
            if (timeSinceLastClick > _clickWindowMs)
            {
                _clickCount = 0;
            }

            _clickCount++;
            _lastClickTime = now;

            LoggingUtility.Log($"Button clicked. Click count: {_clickCount}");

            // Reset timer
            _resetTimer.Stop();
            _resetTimer.Start();

            // If we have 2 clicks, trigger the event immediately
            if (_clickCount == 2)
            {
                _resetTimer.Stop();
                OnClickDetected?.Invoke(2);
                _clickCount = 0;
                _lastClickTime = DateTime.MinValue;
            }
        }

        private void ResetClickCount(object sender, ElapsedEventArgs e)
        {
            // After 2 seconds with no additional clicks, treat it as a single click
            if (_clickCount == 1)
            {
                LoggingUtility.Log("Single click detected (2 second window expired)");
                OnClickDetected?.Invoke(1);
            }

            _clickCount = 0;
            _lastClickTime = DateTime.MinValue;
        }
    }
}
