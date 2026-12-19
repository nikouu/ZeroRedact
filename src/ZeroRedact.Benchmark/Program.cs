using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Running;
using ZeroRedact;
using ZeroRedact.Benchmark;

Console.WriteLine("Hello, World!");

var redactor = new Redactor(new RedactorOptions { CreditCardRedactorOptions = new CreditCardRedactorOptions { RedactionCharacter = 'd' } });

var u = redactor.RedactString("abcdefghijklmnopqrstuvwxyz", new StringRedactorOptions { RedactorType = StringRedaction.FirstHalf });

Console.WriteLine(u);

#if !DEBUG
var config = DefaultConfig.Instance
    .AddDiagnoser(MemoryDiagnoser.Default)
    .AddExporter(BenchmarkDotNet.Exporters.Json.JsonExporter.Brief);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
#endif