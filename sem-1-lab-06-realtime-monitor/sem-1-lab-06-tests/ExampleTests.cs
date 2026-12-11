using NUnit.Framework;

public class MonitorTests
{
    [Test]
    public void RenderGraph_HasTwentyColumns()
    {
        Assert.That(Monitor.RenderGraph(new[] { 0, 50, 100 }).Length, Is.EqualTo(20));
    }

    [Test]
    public void RenderGraph_DrawsExpectedBarsForValues()
    {
        Assert.That(Monitor.RenderGraph(new int[0]), Is.EqualTo("...................."));
        Assert.That(Monitor.RenderGraph(new[] { 0 }), Is.EqualTo("...................."));
        Assert.That(Monitor.RenderGraph(new[] { 50 }), Is.EqualTo("##########.........."));
        Assert.That(Monitor.RenderGraph(new[] { 100 }), Is.EqualTo("####################"));
    }

    [Test]
    public void RenderGraph_ClampsOutOfRangeValues()
    {
        Assert.That(Monitor.RenderGraph(new[] { -15 }), Is.EqualTo("...................."));
        Assert.That(Monitor.RenderGraph(new[] { 140 }), Is.EqualTo("####################"));
    }

    [Test]
    public void AddMeasurement_ShiftsOldestValueWhenBufferIsFull()
    {
        int[] history = new int[Monitor.HistorySize];
        int count = 0;

        for (int i = 1; i <= 20; i++)
        {
            count = Monitor.AddMeasurement(history, count, i);
        }

        count = Monitor.AddMeasurement(history, count, 99);

        Assert.That(count, Is.EqualTo(20));
        Assert.That(history[0], Is.EqualTo(2));
        Assert.That(history[19], Is.EqualTo(99));
    }

    [Test]
    public void GetActiveValues_ReturnsOnlyRecordedMeasurements()
    {
        int[] history = new int[Monitor.HistorySize];
        int count = 0;

        count = Monitor.AddMeasurement(history, count, 35);
        count = Monitor.AddMeasurement(history, count, 42);
        count = Monitor.AddMeasurement(history, count, 58);

        int[] active = Monitor.GetActiveValues(history, count);

        Assert.That(active, Is.EqualTo(new[] { 35, 42, 58 }));
    }

    [Test]
    public void Statistics_ComputeMinMaxAndAverageCorrectly()
    {
        int[] values = { 35, 42, 58, 61, 47 };

        Assert.That(Monitor.GetMin(values), Is.EqualTo(35));
        Assert.That(Monitor.GetMax(values), Is.EqualTo(61));
        Assert.That(Monitor.GetAverage(values), Is.EqualTo(49));
    }
}