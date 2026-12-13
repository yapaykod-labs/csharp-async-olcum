```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 7950X 4.50GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 10.0.201
  [Host]   : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=10  LaunchCount=1  
WarmupCount=3  

```
| Method            | Mean               | Error           | StdDev          | Ratio         | RatioSD   | Allocated | Alloc Ratio |
|------------------ |-------------------:|----------------:|----------------:|--------------:|----------:|----------:|------------:|
| TaskCacheHit      |           7.280 ns |       0.0305 ns |       0.0182 ns |          1.00 |      0.00 |         - |          NA |
| ValueTaskCacheHit |           6.874 ns |       0.0838 ns |       0.0555 ns |          0.94 |      0.01 |         - |          NA |
| SequentialAwait   | 189,415,356.667 ns | 756,040.5547 ns | 500,074.0160 ns | 26,019,810.43 | 89,821.27 |     976 B |          NA |
| ParallelWhenAll   |  62,575,383.333 ns | 605,204.8901 ns | 360,147.7227 ns |  8,595,921.90 | 51,138.48 |    1136 B |          NA |
