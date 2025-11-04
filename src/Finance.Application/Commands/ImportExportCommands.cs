using Finance.Application.Serialization;

namespace Finance.Application.Commands;

public class ImportDataCommand : ICommand<Guid>
{
    private readonly IFileSerializer _serializer;
    private readonly string _folder;
    private readonly string _format;

    public ImportDataCommand(IFileSerializer serializer, string folder, string format)
    {
        _serializer = serializer;
        _folder = folder;
        _format = format;
    }

    public async Task<Guid> ExecuteAsync()
    {
        await _serializer.ImportAsync(_folder, _format);
        return Guid.Empty;
    }
}

public class ExportDataCommand : ICommand<Guid>
{
    private readonly IFileSerializer _serializer;
    private readonly string _folder;
    private readonly string _format;

    public ExportDataCommand(IFileSerializer serializer, string folder, string format)
    {
        _serializer = serializer;
        _folder = folder;
        _format = format;
    }

    public async Task<Guid> ExecuteAsync()
    {
        await _serializer.ExportAsync(_folder, _format);
        return Guid.Empty;
    }
}
