using Finance.Domain.Entities;
using Finance.Infrastructure.Files.Dto;
using System.Globalization;
using System.Linq;

namespace Finance.Infrastructure.Files.Serialization;

public sealed class CsvSerializerImpl : BaseSerializer
{
    public CsvSerializerImpl(
        Finance.Domain.Repositories.IBankAccountRepository a,
        Finance.Domain.Repositories.ICategoryRepository c,
        Finance.Domain.Repositories.IOperationRepository o,
        Finance.Domain.Repositories.IUnitOfWork u) : base(a, c, o, u) { }

    protected override async Task<DataBundle> ReadAsync(string folder, string format)
    {
        var accs = new List<BankAccount>();
        var cats = new List<Category>();
        var ops = new List<Operation>();

        foreach (var line in ReadLines(Path.Combine(folder, "accounts.csv")).Skip(1))
        {
            var p = line.Split(';');
            accs.Add(new BankAccount(Guid.Parse(p[0]), p[1], decimal.Parse(p[2], CultureInfo.InvariantCulture)));
        }

        foreach (var line in ReadLines(Path.Combine(folder, "categories.csv")).Skip(1))
        {
            var p = line.Split(';');
            cats.Add(new Category(Guid.Parse(p[0]), Enum.Parse<CategoryType>(p[1]), p[2]));
        }

        foreach (var line in ReadLines(Path.Combine(folder, "operations.csv")).Skip(1))
        {
            var p = line.Split(';');
            var cat = string.IsNullOrWhiteSpace(p[3]) ? (Guid?)null : Guid.Parse(p[3]);
            ops.Add(new Operation(
                Guid.Parse(p[0]),
                Enum.Parse<OperationType>(p[1]),
                Guid.Parse(p[2]),
                cat,
                decimal.Parse(p[4], CultureInfo.InvariantCulture),
                DateTime.Parse(p[5], null, DateTimeStyles.RoundtripKind),
                p.Length > 6 ? p[6] : null));
        }

        return await Task.FromResult(new DataBundle(accs, cats, ops));
    }

    protected override async Task WriteAsync(string folder, string format, DataBundle d)
    {
        Directory.CreateDirectory(folder);

        // accounts.csv
        var accHeader = "id;name;balance";
        var accLines = d.Accounts.Select(a =>
            $"{a.Id};{a.Name};{a.Balance.ToString(CultureInfo.InvariantCulture)}");
        await File.WriteAllLinesAsync(Path.Combine(folder, "accounts.csv"),
            new[] { accHeader }.Concat(accLines));

        // categories.csv
        var catHeader = "id;type;name";
        var catLines = d.Categories.Select(c => $"{c.Id};{c.Type};{c.Name}");
        await File.WriteAllLinesAsync(Path.Combine(folder, "categories.csv"),
            new[] { catHeader }.Concat(catLines));

        // operations.csv
        var opHeader = "id;type;accountId;categoryId;amount;date;description";
        var opLines = d.Operations.Select(o =>
            $"{o.Id};{o.Type};{o.BankAccountId};{(o.CategoryId.HasValue ? o.CategoryId.Value.ToString() : string.Empty)};{o.Amount.ToString(CultureInfo.InvariantCulture)};{o.Date:O};{o.Description}");
        await File.WriteAllLinesAsync(Path.Combine(folder, "operations.csv"),
            new[] { opHeader }.Concat(opLines));
    }

    private static IEnumerable<string> ReadLines(string path) =>
        File.ReadAllLines(path, System.Text.Encoding.UTF8).Where(l => !string.IsNullOrWhiteSpace(l));
}
