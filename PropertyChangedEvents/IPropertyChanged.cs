namespace PropertyChangedEvents
{
    public interface IPropertyChanged
    {
        event PropertyEventHandler? PropertyChanged;
    }
}