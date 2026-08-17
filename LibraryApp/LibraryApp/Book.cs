namespace LibraryApp
{
    public class Book
    {
        public Book(int id, string title, int quantity, decimal price, string type, string content)
        {
            BookId = id;
            Title = title;
            Quantity = quantity;
            Price = price;
            Type = type;
            Content = content;
        }

        public int BookId { get; }
        public string Title { get; set; }
        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative");
                _quantity = value;
            }
        }
        public decimal Price { get; set; }
        public string Type { get; set; }
        public string Content { get; set; } = string.Empty;

        public void AddBook(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Quantity to add cannot be negative");
            Quantity += quantity;
        }

        public void UpdateBookDetails(string title, decimal price, string type, string content)
        {
            Title = title;
            Price = price;
            Type = type;
            Content = content;
        }

        public void RemoveBook(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Quantity to remove cannot be negative");
            if (Quantity - quantity < 0)
                throw new InvalidOperationException(
                    "Not enough books in stock to remove the specified quantity"
                );
            Quantity -= quantity;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Price cannot be negative");
            Price = newPrice;
        }

        public override string ToString()
        {
            return $"ID: {BookId}, Title: {Title}, Quantity: {Quantity}, Price: {Price:C}, Type: {Type}, Content: {Content}";
        }
    }
}
