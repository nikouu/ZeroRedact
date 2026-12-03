```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                 | value                | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|----------------------- |--------------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactFirstHalfString0 | abcde(...)vwxyz [26] |  7.168 ns | 0.1736 ns | 0.4543 ns |  6.884 ns | 0.0051 |      80 B |
| RedactFirstHalfString1 | abcde(...)vwxyz [26] | 11.920 ns | 0.0966 ns | 0.0949 ns | 11.900 ns | 0.0112 |     176 B |
| RedactFirstHalfString2 | abcde(...)vwxyz [26] | 12.432 ns | 0.2751 ns | 0.5100 ns | 12.121 ns | 0.0112 |     176 B |
| RedactFirstHalfString3 | abcde(...)vwxyz [26] | 14.884 ns | 0.0563 ns | 0.0470 ns | 14.884 ns | 0.0133 |     208 B |
| RedactFirstHalfString4 | abcde(...)vwxyz [26] | 24.399 ns | 0.3699 ns | 0.2888 ns | 24.328 ns | 0.0173 |     272 B |
| RedactFirstHalfString5 | abcde(...)vwxyz [26] | 62.845 ns | 1.2647 ns | 2.0780 ns | 61.683 ns | 0.0106 |     168 B |
| RedactFirstHalfString6 | abcde(...)vwxyz [26] | 10.041 ns | 0.2307 ns | 0.4763 ns |  9.714 ns | 0.0082 |     128 B |
