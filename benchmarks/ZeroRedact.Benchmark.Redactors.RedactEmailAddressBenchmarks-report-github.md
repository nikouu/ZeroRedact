```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                          | EmailAddressInput    | Mean       | Error     | StdDev    | Median    | Gen0   | Allocated |
|-------------------------------- |--------------------- |-----------:|----------:|----------:|----------:|-------:|----------:|
| RedactEmailAddress_String       | 101:All              |  36.116 ns | 0.1292 ns | 0.1009 ns |  36.13 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:All              |  37.073 ns | 0.1639 ns | 0.1368 ns |  37.06 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:F(...)rname [21] |  45.178 ns | 0.1969 ns | 0.1842 ns |  45.11 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:F(...)rname [21] |  46.080 ns | 0.1843 ns | 0.1634 ns |  46.06 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:FixedLength      |  25.371 ns | 0.2099 ns | 0.1861 ns |  25.39 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 101:FixedLength      |  26.106 ns | 0.0899 ns | 0.0841 ns |  26.12 ns |      - |         - |
| RedactEmailAddress_String       | 101:Full             |  36.857 ns | 0.7572 ns | 1.0109 ns |  36.33 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:Full             |  41.300 ns | 0.2027 ns | 0.1991 ns |  41.32 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:Middle           |  48.727 ns | 0.9786 ns | 1.4035 ns |  49.44 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:Middle           |  47.359 ns | 0.2268 ns | 0.1894 ns |  47.31 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:MostUsername     |  46.321 ns | 0.7795 ns | 0.7291 ns |  46.52 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:MostUsername     |  46.922 ns | 0.2101 ns | 0.1862 ns |  46.90 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:S(...)cters [23] |  39.455 ns | 0.6685 ns | 1.0006 ns |  38.99 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:S(...)cters [23] |  39.072 ns | 0.3678 ns | 0.3261 ns |  39.05 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:Username         |  39.459 ns | 0.1689 ns | 0.1497 ns |  39.45 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:Username         |  44.141 ns | 0.2834 ns | 0.2367 ns |  44.06 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 17:All               |  13.946 ns | 0.3008 ns | 0.3343 ns |  14.06 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 17:All               |  13.978 ns | 0.0925 ns | 0.0865 ns |  14.00 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:All               |  13.579 ns | 0.2847 ns | 0.4678 ns |  13.30 ns | 0.0036 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:All               |  13.633 ns | 0.0877 ns | 0.0778 ns |  13.65 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 17:FirstHalfUsername |  16.124 ns | 0.0514 ns | 0.0429 ns |  16.11 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:FirstHalfUsername |  16.078 ns | 0.0631 ns | 0.0527 ns |  16.07 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:FirstHalfUsername |  16.987 ns | 0.3454 ns | 0.5274 ns |  16.68 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:FirstHalfUsername |  16.670 ns | 0.0264 ns | 0.0234 ns |  16.68 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:FixedLength       |   9.934 ns | 0.2109 ns | 0.1973 ns |  10.01 ns |      - |         - |
| RedactEmailAddress_String       | 17:FixedLength       |  10.069 ns | 0.1316 ns | 0.1231 ns |  10.03 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 17:FixedLength       |  11.207 ns | 0.2375 ns | 0.3329 ns |  11.42 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 17:FixedLength       |  11.246 ns | 0.0635 ns | 0.0594 ns |  11.25 ns |      - |         - |
| RedactEmailAddress_String       | 17:Full              |  13.886 ns | 0.0673 ns | 0.0597 ns |  13.89 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Full              |  14.183 ns | 0.2733 ns | 0.2423 ns |  14.24 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Full              |  14.919 ns | 0.2965 ns | 0.3173 ns |  15.02 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Full              |  14.319 ns | 0.0515 ns | 0.0402 ns |  14.32 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Middle            |  17.829 ns | 0.0332 ns | 0.0277 ns |  17.82 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Middle            |  17.848 ns | 0.0489 ns | 0.0433 ns |  17.84 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Middle            |  19.212 ns | 0.0670 ns | 0.0523 ns |  19.22 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Middle            |  18.662 ns | 0.2545 ns | 0.2381 ns |  18.56 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:MostUsername      |  14.143 ns | 0.2972 ns | 0.2780 ns |  14.21 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:MostUsername      |  14.462 ns | 0.0650 ns | 0.0577 ns |  14.47 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:MostUsername      |  14.110 ns | 0.0457 ns | 0.0405 ns |  14.10 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:MostUsername      |  14.157 ns | 0.0564 ns | 0.0500 ns |  14.17 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Sh(...)cters [22] |  14.776 ns | 0.3200 ns | 0.3930 ns |  14.95 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Sh(...)cters [22] |  14.270 ns | 0.3076 ns | 0.4312 ns |  14.03 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Sh(...)cters [22] |  15.202 ns | 0.3120 ns | 0.4374 ns |  15.43 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Sh(...)cters [22] |  14.473 ns | 0.0435 ns | 0.0363 ns |  14.48 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Username          |  13.825 ns | 0.0870 ns | 0.0726 ns |  13.80 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Username          |  13.619 ns | 0.0682 ns | 0.0605 ns |  13.61 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Username          |  14.932 ns | 0.0722 ns | 0.0676 ns |  14.94 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Username          |  14.903 ns | 0.0622 ns | 0.0581 ns |  14.90 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 318:All              | 118.536 ns | 0.9296 ns | 0.7763 ns | 118.68 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:All              | 124.193 ns | 0.7709 ns | 0.6834 ns | 124.25 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:F(...)rname [21] | 133.847 ns | 2.3710 ns | 2.2178 ns | 134.17 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:F(...)rname [21] | 132.866 ns | 2.5899 ns | 3.7962 ns | 134.78 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:FixedLength      | 120.633 ns | 1.5813 ns | 1.4791 ns | 121.03 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 318:FixedLength      | 120.973 ns | 0.3991 ns | 0.3116 ns | 121.07 ns |      - |         - |
| RedactEmailAddress_String       | 318:Full             | 102.960 ns | 2.0642 ns | 3.4487 ns | 101.27 ns | 0.0423 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:Full             | 105.674 ns | 2.1354 ns | 2.1929 ns | 106.46 ns | 0.0423 |     664 B |
| RedactEmailAddress_String       | 318:Middle           | 111.019 ns | 0.5982 ns | 0.5596 ns | 110.78 ns | 0.0423 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:Middle           | 127.257 ns | 0.8296 ns | 0.7354 ns | 127.48 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:MostUsername     | 131.555 ns | 1.0589 ns | 0.9905 ns | 131.59 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:MostUsername     | 132.194 ns | 1.7580 ns | 1.6444 ns | 132.50 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:S(...)cters [23] | 126.025 ns | 0.7657 ns | 0.7162 ns | 126.11 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:S(...)cters [23] | 134.011 ns | 1.0035 ns | 0.8896 ns | 134.08 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:Username         | 128.326 ns | 2.5767 ns | 4.3050 ns | 125.92 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:Username         | 125.506 ns | 1.3327 ns | 1.1814 ns | 125.15 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 32:All               |  16.013 ns | 0.0831 ns | 0.0777 ns |  16.03 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:All               |  16.218 ns | 0.1179 ns | 0.1045 ns |  16.18 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:FirstHalfUsername |  24.002 ns | 0.4833 ns | 0.3773 ns |  24.08 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:FirstHalfUsername |  23.590 ns | 0.4853 ns | 0.5589 ns |  23.81 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:FixedLength       |  13.807 ns | 0.2701 ns | 0.2527 ns |  13.86 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 32:FixedLength       |  12.943 ns | 0.2731 ns | 0.3917 ns |  12.99 ns |      - |         - |
| RedactEmailAddress_String       | 32:Full              |  17.480 ns | 0.0491 ns | 0.0436 ns |  17.47 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Full              |  18.458 ns | 0.0826 ns | 0.0773 ns |  18.45 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:Middle            |  24.254 ns | 0.1980 ns | 0.1755 ns |  24.17 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Middle            |  25.943 ns | 0.0872 ns | 0.0728 ns |  25.94 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:MostUsername      |  19.011 ns | 0.0682 ns | 0.0638 ns |  19.02 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:MostUsername      |  18.702 ns | 0.3893 ns | 0.5458 ns |  18.35 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:Sh(...)cters [22] |  19.040 ns | 0.1046 ns | 0.0873 ns |  19.05 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Sh(...)cters [22] |  19.923 ns | 0.3435 ns | 0.3213 ns |  19.98 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:Username          |  17.722 ns | 0.0874 ns | 0.0682 ns |  17.70 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Username          |  18.208 ns | 0.0469 ns | 0.0416 ns |  18.21 ns | 0.0056 |      88 B |
