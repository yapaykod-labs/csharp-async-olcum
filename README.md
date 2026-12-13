# C# async/await benchmark ölçümü

Task ve ValueTask cache-hit performansı ile sıralı ve paralel await süre karşılaştırması (.NET 10, BenchmarkDotNet). Ölçümlerin anlatımı ve yorumları YapayKod'daki makalede:
https://yapaykod.com/t/83

Bu depo, makaledeki her sayıyı kendi bilgisayarında yeniden üretebilmen için var.

## Sonuçlar (.NET 10.0.5, Ryzen 9 7950X, ShortRun profili)

### Task vs ValueTask (cache-hit, senkron dönüş)

| Metot             | Ortalama  | Allocated |
|-------------------|-----------|-----------|
| TaskCacheHit      | 7.28 ns   | 0 B       |
| ValueTaskCacheHit | 6.87 ns   | 0 B       |

İkisinde de allocation sıfır çünkü `Task.FromResult` küçük tam sayılar (-1..8) için cache'lenmiş nesneler döndürüyor. Nanosaniye seviyesindeki farklar çalıştırmadan çalıştırmaya değişebilir; ValueTask'ın asıl avantajı cache-miss senaryosunda heap allocation yapmadan dönebilmesi.

### Sıralı vs Paralel (3×50ms simüle I/O)

| Metot           | Ortalama   | Allocated |
|-----------------|------------|-----------|
| SequentialAwait | 189.42 ms  | 976 B     |
| ParallelWhenAll | 62.58 ms   | 1,136 B   |

Paralel versiyon 3.03 kat daha hızlı. Allocation farkı (160 B) `Task.WhenAll`'ın ek Task nesnesi ve sonuç dizisinden geliyor.

BenchmarkDotNet'in ürettiği ham raporlar: `sonuclar/` klasöründe.

## Çalıştırma

```bash
dotnet restore
dotnet run -c Release
```

İlk çalıştırmada NuGet paketleri indirilir. `Release` modunda çalıştırmak önemli; `Debug` modda JIT optimizasyonları kapalıdır ve sonuçlar farklı çıkar.

## Ölçüm ortamı

- .NET SDK 10.0.201, .NET Runtime 10.0.5
- BenchmarkDotNet 0.15.8, ShortRun profili (3 warmup, 10 iterasyon)
- AMD Ryzen 9 7950X, 32 GB RAM, Windows 11

Farklı donanımda mutlak sayılar değişir ama oranlar benzer kalır. Daha kesin sonuçlar için BenchmarkDotNet'in varsayılan profilini kullanabilirsin (ShortRun yerine `Job.Default`).

## Sınırlar

- ShortRun profili (10 iterasyon) üretim düzeyinde istatistiksel güven vermez; kesin karşılaştırma için varsayılan profili tercih et.
- I/O simülasyonu `Task.Delay` ile yapıldı; gerçek HTTP veya veritabanı çağrılarında ağ gecikmesi, bağlantı havuzu limiti gibi değişkenler sonucu etkiler.
- Cache-hit benchmark'ı yalnızca senkron dönüş yolunu ölçüyor; cache-miss senaryosunda fark farklı olur.

## Lisans

Kod MIT lisansı ile paylaşılıyor (`LICENSE`). Kaynak gösterirsen seviniriz.
