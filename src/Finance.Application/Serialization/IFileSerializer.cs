using Finance.Domain.Entities;

namespace Finance.Application.Serialization;

public interface IFileSerializer
{
    Task ImportAsync(string folder, string format);
    Task ExportAsync(string folder, string format);
    Task<(IReadOnlyList<BankAccount>, IReadOnlyList<Category>, IReadOnlyList<Operation>)> SnapshotAsync();
}
