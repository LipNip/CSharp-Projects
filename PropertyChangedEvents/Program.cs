namespace PropertyChangedEvents
{
    internal class Program
    {
        public static void OnPropertyChanged(object? sender, PropertyEventArgs e)
        {
            Console.WriteLine($"Property: {e.PropertyName} changed: {e.OldValue} -> {e.NewValue}");
        }
        static void Main(string[] args)
        {
            Product product = new Product("Grand Theft Auto VI", 79.99);
            Console.WriteLine(product);

            IPropertyChanged propertyChanged = product;
            propertyChanged.PropertyChanged += OnPropertyChanged;

            Console.WriteLine();
            product.Name = "Grand Theft Auto VI Ultimate Edition";
            product.Price = 99.99;
            Console.WriteLine();

            Console.WriteLine(product);
        }
    }
}
