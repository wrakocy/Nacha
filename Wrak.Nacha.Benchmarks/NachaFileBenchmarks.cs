using System.Text;
using BenchmarkDotNet.Attributes;
using Wrak.Nacha.Building;
using Wrak.Nacha.Validation;

namespace Wrak.Nacha.Benchmarks;

[MemoryDiagnoser]
public class NachaFileBenchmarks
{
    private NachaFileBuilder _builder = null!;
    private NachaFile _file = null!;
    private string _text = null!;
    private byte[] _bytes = null!;
    private NachaFileValidator _validator = null!;

    [Params(1_000, 10_000, 100_000)]
    public int Entries { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _builder = FileGenerator.CreateBuilder(Entries);
        _file = _builder.Build();
        _text = _file.ToNachaString();
        _bytes = Encoding.ASCII.GetBytes(_text);
        _validator = new NachaFileValidator();

        if (_validator.Validate(_file).Count != 0)
        {
            throw new InvalidOperationException("The generated file is not valid.");
        }
    }

    [Benchmark]
    public NachaFile ParseString() => NachaFile.Parse(_text);

    [Benchmark]
    public NachaFile ParseTextReader()
    {
        using var stream = new MemoryStream(_bytes);
        using var reader = new StreamReader(stream, Encoding.ASCII);
        return NachaFile.Parse(reader);
    }

    [Benchmark]
    public int Validate() => _validator.Validate(_file).Count;

    [Benchmark]
    public string ToNachaString() => _file.ToNachaString();

    [Benchmark]
    public NachaFile Build() => _builder.Build();
}
