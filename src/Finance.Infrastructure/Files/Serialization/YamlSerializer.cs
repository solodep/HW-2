using Finance.Infrastructure.Files.Dto;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using Finance.Domain.Repositories;

namespace Finance.Infrastructure.Files.Serialization;

public sealed class YamlSerializerImpl : BaseSerializer
{
    public YamlSerializerImpl(
        IBankAccountRepository a,
        ICategoryRepository c,
        IOperationRepository o,
        IUnitOfWork u) : base(a, c, o, u) { }

    protected override async Task<DataBundle> ReadAsync(string folder, string format)
    {
        var path = Path.Combine(folder, "data.yaml");
        var text = await File.ReadAllTextAsync(path);
        var d = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build()
            .Deserialize<DataBundle>(text);

        return d ?? new DataBundle(new(), new(), new());
    }

    protected override async Task WriteAsync(string folder, string format, DataBundle data)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "data.yaml");

        var s = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build()
            .Serialize(data);

        await File.WriteAllTextAsync(path, s);
    }
}
