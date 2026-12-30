namespace PropertyChangedEvents
{
    public class Product : IPropertyChanged
    {
        private string name;
        private double price;
        public event PropertyEventHandler? PropertyChanged;
        public Product(string name, double price)
        {
            this.name = name;
            this.price = price;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (name == value)
                {
                    return;
                }
                string oldValue = name;
                name = value;
                PropertyChanged?.Invoke(this, new PropertyEventArgs(nameof(Name), oldValue, value));
            }
        }
        public double Price
        {
            get { return price; }
            set
            {
                if (price == value)
                {
                    return;
                }
                double oldValue = price;
                price = value;
                PropertyChanged?.Invoke(this, new PropertyEventArgs(nameof(Price), oldValue, value));
            }
        }

        public override string ToString()
        {
            return $"Name: {Name} | Price: {Price}$";
        }
    }
}
