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
            Interval = TimeSpan.FromSeconds(0.25)
        };
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    public void IncrementFrame() => _frameCount++;

    private void OnTimerTick(object sender, EventArgs e)
    {
        var elapsed = _stopwatch.Elapsed.TotalSeconds;
        if (elapsed > 0)
        {
            _fps = _frameCount / elapsed;
            _frameCount = 0;
            _stopwatch.Restart();
            FPSUpdated?.Invoke(_fps);
        }
    }

    public void Dispose()
    {
        _timer?.Stop();
    }
}