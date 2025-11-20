using System.Diagnostics;
using System.Windows.Threading;

public class FPSCounter : IDisposable
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private readonly DispatcherTimer _timer;
    private int _frameCount;
    private double _fps;

    public event Action<double> FPSUpdated;

    public double FPS => _fps;

    public FPSCounter()
    {
        _timer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    public void IncrementFrame() => _frameCount++;

    private void OnTimerTick(object sender, EventArgs e)
    {
        _fps = _frameCount;
        _frameCount = 0;
        FPSUpdated?.Invoke(_fps);
    }

    public void Dispose()
    {
        _timer?.Stop();
        _timer?.Tick -= OnTimerTick;
    }
}