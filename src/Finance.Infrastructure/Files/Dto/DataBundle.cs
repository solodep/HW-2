using Finance.Domain.Entities;

namespace Finance.Infrastructure.Files.Dto;

public record DataBundle(
    List<BankAccount> Accounts,
    List<Category> Categories,
    List<Operation> Operations
);
