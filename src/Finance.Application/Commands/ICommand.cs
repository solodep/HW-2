namespace Finance.Application.Commands;

public interface ICommand<T>
{
    Task<T> ExecuteAsync();
}
