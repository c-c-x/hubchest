namespace App.Business.Data;

/// <summary>
/// 雪花算法ID生成器 — 分布式唯一ID，格式：1bit符号 + 41bit时间戳 + 10bit工作节点 + 12bit序列号
/// </summary>
public class SnowflakeId
{
    private const long Twepoch = 1700000000000L;
    private const int WorkerIdBits = 10;
    private const int SequenceBits = 12;
    private const long MaxWorkerId = -1L ^ (-1L << WorkerIdBits);
    private const int WorkerIdShift = SequenceBits;
    private const int TimestampLeftShift = SequenceBits + WorkerIdBits;
    private const long SequenceMask = -1L ^ (-1L << SequenceBits);

    private long _lastTimestamp = -1L;
    private long _sequence;
    private readonly long _workerId;
    private readonly object _lock = new();

    public SnowflakeId(long workerId = 0)
    {
        if (workerId is < 0 or > MaxWorkerId)
            throw new ArgumentOutOfRangeException(nameof(workerId), $"Worker ID must be between 0 and {MaxWorkerId}");
        _workerId = workerId;
    }

    public long NextId()
    {
        lock (_lock)
        {
            var timestamp = CurrentMillis();
            if (timestamp < _lastTimestamp)
                throw new InvalidOperationException("Clock moved backwards, refusing to generate ID");

            if (timestamp == _lastTimestamp)
            {
                _sequence = (_sequence + 1) & SequenceMask;
                if (_sequence == 0)
                    timestamp = WaitNextMillis(_lastTimestamp);
            }
            else
            {
                _sequence = 0;
            }

            _lastTimestamp = timestamp;
            return ((timestamp - Twepoch) << TimestampLeftShift)
                   | (_workerId << WorkerIdShift)
                   | _sequence;
        }
    }

    private static long CurrentMillis() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    private static long WaitNextMillis(long lastTimestamp)
    {
        var timestamp = CurrentMillis();
        while (timestamp <= lastTimestamp)
            timestamp = CurrentMillis();
        return timestamp;
    }
}
