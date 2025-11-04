using Finance.Infrastructure.Files.Dto;
using System.Text.Json;
using Finance.Domain.Repositories;

namespace Finance.Infrastructure.Files.Serialization;

public sealed class JsonSerializerImpl : BaseSerializer
{
    public JsonSerializerImpl(
        IBankAccountRepository a,
        ICategoryRepository c,
        IOperationRepository o,
        IUnitOfWork u) : base(a, c, o, u) { }

    protected override async Task<DataBundle> ReadAsync(string folder, string format)
    {
        var path = Path.Combine(folder, "data.json");
        using var fs = File.OpenRead(path);
        var d = await System.Text.Json.JsonSerializer.DeserializeAsync<DataBundle>(fs, JsonOptions);
        return d ?? new DataBundle(new(), new(), new());
    }

    protected override async Task WriteAsync(string folder, string format, DataBundle data)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "data.json");
        using var fs = File.Create(path);
        await System.Text.Json.JsonSerializer.SerializeAsync(fs, data, JsonOptions);
    }
}
