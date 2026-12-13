using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;

BenchmarkRunner.Run<AsyncBenchmarks>(
    DefaultConfig.Instance
        .AddJob(Job.ShortRun.WithWarmupCount(3).WithIterationCount(10))
);

[MemoryDiagnoser]
public class AsyncBenchmarks
{
    private readonly Dictionary<string, int> _cache = new()
    {
        ["a"] = 1, ["b"] = 2, ["c"] = 3
    };

    [Benchmark(Baseline = true)]
    public async Task<int> TaskCacheHit()
    {
        return await GetFromCacheTask("a");
    }

    [Benchmark]
    public async ValueTask<int> ValueTaskCacheHit()
    {
        return await GetFromCacheValueTask("a");
    }

    private Task<int> GetFromCacheTask(string key)
    {
        if (_cache.TryGetValue(key, out var value))
            return Task.FromResult(value);
        return SlowLookupAsync(key);
    }

    private ValueTask<int> GetFromCacheValueTask(string key)
    {
        if (_cache.TryGetValue(key, out var value))
            return new ValueTask<int>(value);
        return new ValueTask<int>(SlowLookupAsync(key));
    }

    private async Task<int> SlowLookupAsync(string key)
    {
        await Task.Delay(1);
        return key.GetHashCode();
    }

    [Benchmark]
    public async Task<int> SequentialAwait()
    {
        var a = await SimulateIOAsync(50);
        var b = await SimulateIOAsync(50);
        var c = await SimulateIOAsync(50);
        return a + b + c;
    }

    [Benchmark]
    public async Task<int> ParallelWhenAll()
    {
        var t1 = SimulateIOAsync(50);
        var t2 = SimulateIOAsync(50);
        var t3 = SimulateIOAsync(50);
        var results = await Task.WhenAll(t1, t2, t3);
        return results[0] + results[1] + results[2];
    }

    private async Task<int> SimulateIOAsync(int ms)
    {
        await Task.Delay(ms);
        return ms;
    }
}
