using System.Diagnostics;

namespace Finance.Application.Commands.Decorators;

public class CommandMetricsDecorator<T> : Finance.Application.Commands.ICommand<T>
{
    private readonly Finance.Application.Commands.ICommand<T> _inner;

    public CommandMetricsDecorator(Finance.Application.Commands.ICommand<T> inner)
        => _inner = inner;

    public async Task<T> ExecuteAsync()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            return await _inner.ExecuteAsync();
        }
        finally
        {
            sw.Stop();
            Console.WriteLine($"[metrics] {_inner.GetType().Name} = {sw.ElapsedMilliseconds} ms");
        }
    }
}
