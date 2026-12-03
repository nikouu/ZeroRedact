```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method              | phoneNumber       | Mean     | Error     | StdDev    | Allocated |
|-------------------- |------------------ |---------:|----------:|----------:|----------:|
| ValidatePhoneNumber | +1 (555) 123-4567 | 6.461 ns | 0.1430 ns | 0.2888 ns |         - |
| ValidatePhoneNumber | +15551234567      | 3.718 ns | 0.0874 ns | 0.0730 ns |         - |
| ValidatePhoneNumber | +81-90-1234-5678  | 6.763 ns | 0.1483 ns | 0.3348 ns |         - |
| ValidatePhoneNumber | 15551234567       | 3.152 ns | 0.0335 ns | 0.0280 ns |         - |
