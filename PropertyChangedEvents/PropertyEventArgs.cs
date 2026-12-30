namespace PropertyChangedEvents
{
    public class PropertyEventArgs : EventArgs
    {
        public PropertyEventArgs(string propertyName, object? oldValue, object? newValue)
        {
            PropertyName = propertyName;
            OldValue = oldValue;
            NewValue = newValue;
        }

        public string PropertyName { get; }
        public object? OldValue { get; }    //object? дозволяє передавати значення будь-якого типу
        public object? NewValue { get; }
    }
}
