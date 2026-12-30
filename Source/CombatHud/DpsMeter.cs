namespace Disfigure.Mods.CombatHud;

internal sealed class DpsMeter
{
    private const double SampleIntervalSeconds = 0.01;
    private readonly List<Sample> samples = new();
    private int head;
    private bool hasLast;
    private double lastSampleTime;
    private long lastSampleDamage;

    internal void Reset()
    {
        samples.Clear();
        head = 0;
        hasLast = false;
        lastSampleTime = 0;
        lastSampleDamage = 0;
    }

    internal double Update(double now, long totalDamage, double windowSeconds)
    {
        if (hasLast && (now < lastSampleTime || totalDamage < lastSampleDamage))
        {
            Reset();
        }

        if (!hasLast)
        {
            Add(now, totalDamage);
        }
        else if (now == lastSampleTime)
        {
            if (totalDamage != lastSampleDamage)
            {
                samples[^1] = new Sample(lastSampleTime, totalDamage);
                lastSampleDamage = totalDamage;
            }
        }
        else if (now - lastSampleTime >= SampleIntervalSeconds || totalDamage != lastSampleDamage)
        {
            Add(now, totalDamage);
        }

        var cutoff = now - windowSeconds;
        while (samples.Count - head >= 2 && samples[head + 1].Time <= cutoff)
        {
            head++;
        }

        Compact();

        var first = samples[head];
        var span = now - first.Time;
        if (span <= 0.0001)
        {
            return 0;
        }

        var damage = totalDamage - first.Damage;
        return damage <= 0 ? 0 : damage / span;
    }

    private void Add(double now, long totalDamage)
    {
        samples.Add(new Sample(now, totalDamage));
        hasLast = true;
        lastSampleTime = now;
        lastSampleDamage = totalDamage;
    }

    private void Compact()
    {
        if (head < 64 || head * 2 < samples.Count)
        {
            return;
        }

        samples.RemoveRange(0, head);
        head = 0;
    }

    private readonly record struct Sample(double Time, long Damage);
}
