namespace Catalog.Helpers.Server;

public enum ToastKind { Info, Success, Warning, Error }

public sealed record Toast(string Message, ToastKind Kind, DateTime CreatedUtc);

public interface IToastService
{
    event Action? Changed;
    IReadOnlyList<Toast> Current { get; }
    void Show(string message, ToastKind kind = ToastKind.Info);
    void Dismiss(Toast toast);
    void Clear();
}

public sealed class ToastService : IToastService
{
    private readonly List<Toast> _toasts = new();
    public event Action? Changed;

    public IReadOnlyList<Toast> Current => _toasts.AsReadOnly();

    public void Show(string message, ToastKind kind = ToastKind.Info)
    {
        _toasts.Add(new Toast(message, kind, DateTime.UtcNow));
        Changed?.Invoke();
    }

    public void Dismiss(Toast toast)
    {
        _toasts.Remove(toast);
        Changed?.Invoke();
    }

    public void Clear()
    {
        _toasts.Clear();
        Changed?.Invoke();
    }
}
