using Avalonia.Interactivity;

public class IndexedEventArgs<T> : RoutedEventArgs
{
    public int Index { get; }
    public T Value { get; }
    
    public IndexedEventArgs(RoutedEvent routedEvent, int index, T value)
        : base(routedEvent)
    {
        Index = index;
        Value = value;
    }
}