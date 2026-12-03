```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                          | EmailAddressInput    | Mean       | Error     | StdDev    | Median     | Gen0   | Allocated |
|-------------------------------- |--------------------- |-----------:|----------:|----------:|-----------:|-------:|----------:|
| RedactEmailAddress_String       | 101:All              |  36.524 ns | 0.7467 ns | 1.1626 ns |  35.720 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:All              |  37.769 ns | 0.7593 ns | 1.2262 ns |  36.990 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:F(...)rname [21] |  48.362 ns | 0.2117 ns | 0.1653 ns |  48.387 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:F(...)rname [21] |  49.294 ns | 0.1488 ns | 0.1243 ns |  49.264 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:FixedLength      |  26.778 ns | 0.1764 ns | 0.1377 ns |  26.781 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 101:FixedLength      |  26.519 ns | 0.5384 ns | 0.7001 ns |  26.121 ns |      - |         - |
| RedactEmailAddress_String       | 101:Full             |  37.044 ns | 0.7623 ns | 1.1868 ns |  36.330 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:Full             |  44.295 ns | 0.9657 ns | 2.8473 ns |  42.733 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:Middle           |  45.539 ns | 0.4895 ns | 0.3822 ns |  45.442 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:Middle           |  47.075 ns | 0.9613 ns | 1.5795 ns |  45.948 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:MostUsername     |  43.385 ns | 0.8943 ns | 1.4185 ns |  42.528 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:MostUsername     |  44.001 ns | 0.8993 ns | 1.4775 ns |  43.058 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:S(...)cters [23] |  43.222 ns | 0.8868 ns | 1.3543 ns |  42.316 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:S(...)cters [23] |  43.634 ns | 0.8881 ns | 1.4592 ns |  42.559 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 101:Username         |  38.691 ns | 0.8009 ns | 1.2230 ns |  38.017 ns | 0.0142 |     224 B |
| RedactEmailAddress_ReadOnlySpan | 101:Username         |  44.519 ns | 0.8968 ns | 1.5228 ns |  43.351 ns | 0.0142 |     224 B |
| RedactEmailAddress_String       | 17:All               |  13.479 ns | 0.2973 ns | 0.5128 ns |  13.081 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 17:All               |  13.264 ns | 0.2936 ns | 0.4825 ns |  13.018 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:All               |  13.489 ns | 0.2803 ns | 0.4760 ns |  13.211 ns | 0.0036 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:All               |  13.867 ns | 0.2865 ns | 0.4626 ns |  13.597 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 17:FirstHalfUsername |  17.236 ns | 0.3673 ns | 0.5498 ns |  16.927 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:FirstHalfUsername |  17.302 ns | 0.3700 ns | 0.6079 ns |  16.883 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:FirstHalfUsername |  17.496 ns | 0.3614 ns | 0.6137 ns |  17.103 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:FirstHalfUsername |  17.471 ns | 0.3610 ns | 0.5830 ns |  17.072 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:FixedLength       |   9.753 ns | 0.2238 ns | 0.3614 ns |   9.589 ns |      - |         - |
| RedactEmailAddress_String       | 17:FixedLength       |  10.103 ns | 0.2312 ns | 0.3667 ns |   9.936 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 17:FixedLength       |  10.758 ns | 0.0475 ns | 0.0371 ns |  10.759 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 17:FixedLength       |  10.986 ns | 0.2275 ns | 0.3334 ns |  10.786 ns |      - |         - |
| RedactEmailAddress_String       | 17:Full              |  13.815 ns | 0.2997 ns | 0.4754 ns |  13.534 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Full              |  13.497 ns | 0.1758 ns | 0.1468 ns |  13.438 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Full              |  14.506 ns | 0.3015 ns | 0.5120 ns |  14.160 ns | 0.0036 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Full              |  14.452 ns | 0.3036 ns | 0.4902 ns |  14.122 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 17:Middle            |  19.195 ns | 0.4114 ns | 0.6405 ns |  18.769 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Middle            |  18.617 ns | 0.0810 ns | 0.0677 ns |  18.620 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Middle            |  19.276 ns | 0.4014 ns | 0.7829 ns |  19.205 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Middle            |  19.220 ns | 0.3562 ns | 0.6777 ns |  18.971 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:MostUsername      |  14.050 ns | 0.3100 ns | 0.5429 ns |  13.709 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:MostUsername      |  14.043 ns | 0.3098 ns | 0.5090 ns |  13.749 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:MostUsername      |  14.461 ns | 0.2999 ns | 0.5093 ns |  14.157 ns | 0.0036 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:MostUsername      |  14.338 ns | 0.2946 ns | 0.4840 ns |  14.036 ns | 0.0036 |      56 B |
| RedactEmailAddress_String       | 17:Sh(...)cters [22] |  13.917 ns | 0.0624 ns | 0.0488 ns |  13.922 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Sh(...)cters [22] |  14.609 ns | 0.3212 ns | 0.5454 ns |  14.243 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Sh(...)cters [22] |  14.733 ns | 0.3098 ns | 0.5002 ns |  14.438 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Sh(...)cters [22] |  14.865 ns | 0.3121 ns | 0.4950 ns |  14.538 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Username          |  14.174 ns | 0.3067 ns | 0.5124 ns |  13.844 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 17:Username          |  13.750 ns | 0.1606 ns | 0.1254 ns |  13.703 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Username          |  14.595 ns | 0.3025 ns | 0.5756 ns |  14.237 ns | 0.0035 |      56 B |
| RedactEmailAddress_ReadOnlySpan | 17:Username          |  14.474 ns | 0.3000 ns | 0.5013 ns |  14.160 ns | 0.0035 |      56 B |
| RedactEmailAddress_String       | 318:All              | 128.924 ns | 0.5947 ns | 0.7303 ns | 128.807 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:All              | 129.699 ns | 2.6132 ns | 4.4375 ns | 126.745 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:F(...)rname [21] | 128.177 ns | 2.5721 ns | 4.5048 ns | 125.357 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:F(...)rname [21] | 128.910 ns | 2.5925 ns | 4.3315 ns | 126.216 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:FixedLength      | 117.304 ns | 2.3749 ns | 3.4060 ns | 114.578 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 318:FixedLength      | 102.297 ns | 2.0510 ns | 3.1931 ns | 100.183 ns |      - |         - |
| RedactEmailAddress_String       | 318:Full             |  99.826 ns | 0.7465 ns | 0.5828 ns |  99.648 ns | 0.0423 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:Full             | 100.724 ns | 0.2766 ns | 0.4224 ns | 100.706 ns | 0.0423 |     664 B |
| RedactEmailAddress_String       | 318:Middle           | 111.189 ns | 0.7570 ns | 0.6321 ns | 111.278 ns | 0.0423 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:Middle           | 110.589 ns | 0.3984 ns | 0.3532 ns | 110.490 ns | 0.0423 |     664 B |
| RedactEmailAddress_String       | 318:MostUsername     | 130.085 ns | 2.5979 ns | 4.6846 ns | 127.418 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:MostUsername     | 122.570 ns | 0.5049 ns | 0.4959 ns | 122.626 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:S(...)cters [23] | 119.110 ns | 0.6926 ns | 0.5407 ns | 119.170 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:S(...)cters [23] | 119.233 ns | 1.8352 ns | 1.6269 ns | 119.123 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 318:Username         | 123.808 ns | 2.4436 ns | 4.0150 ns | 122.053 ns | 0.0422 |     664 B |
| RedactEmailAddress_ReadOnlySpan | 318:Username         | 125.629 ns | 2.5236 ns | 4.2852 ns | 122.996 ns | 0.0422 |     664 B |
| RedactEmailAddress_String       | 32:All               |  16.259 ns | 0.3519 ns | 0.5682 ns |  15.951 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:All               |  15.956 ns | 0.0421 ns | 0.0328 ns |  15.955 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:FirstHalfUsername |  21.469 ns | 0.3864 ns | 0.3017 ns |  21.384 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:FirstHalfUsername |  21.974 ns | 0.4475 ns | 0.7719 ns |  21.467 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:FixedLength       |  13.193 ns | 0.2926 ns | 0.3701 ns |  13.006 ns |      - |         - |
| RedactEmailAddress_ReadOnlySpan | 32:FixedLength       |  12.617 ns | 0.0475 ns | 0.0566 ns |  12.626 ns |      - |         - |
| RedactEmailAddress_String       | 32:Full              |  17.327 ns | 0.0696 ns | 0.0581 ns |  17.312 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Full              |  17.230 ns | 0.3521 ns | 0.5882 ns |  16.844 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:Middle            |  24.143 ns | 0.5058 ns | 0.8023 ns |  23.583 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Middle            |  23.742 ns | 0.0593 ns | 0.0495 ns |  23.748 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:MostUsername      |  17.268 ns | 0.0785 ns | 0.0613 ns |  17.252 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:MostUsername      |  17.945 ns | 0.3698 ns | 0.6178 ns |  17.520 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:Sh(...)cters [22] |  18.566 ns | 0.4013 ns | 0.6705 ns |  18.086 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Sh(...)cters [22] |  18.525 ns | 0.3785 ns | 0.6219 ns |  18.142 ns | 0.0056 |      88 B |
| RedactEmailAddress_String       | 32:Username          |  16.733 ns | 0.0719 ns | 0.0600 ns |  16.721 ns | 0.0056 |      88 B |
| RedactEmailAddress_ReadOnlySpan | 32:Username          |  18.146 ns | 0.3741 ns | 0.6040 ns |  17.754 ns | 0.0056 |      88 B |
