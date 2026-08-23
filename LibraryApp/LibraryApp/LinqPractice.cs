namespace LibraryApp
{
    public static class LinqPractice
    {
        public static void Ex1(List<Book> books)
        {
            var types = books.Where(t => t.Type == "Story").ToList();
            foreach (Book book in types)
            {
                Console.WriteLine(book.Title);
            }
        }

        public static void Ex2(List<Book> books)
        {
            var titles = books.Select(t => t.Title).ToList();
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        public static void Ex3(List<Book> books)
        {
            var bookByPriceDesc = books.OrderByDescending(t => t.Price).ToList();
            foreach (Book book in bookByPriceDesc)
            {
                Console.WriteLine(book.Price);
            }
        }

        public static void Ex4(List<Book> books)
        {
            var typeBookCount = books
                .GroupBy(t => t.Type)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToList();

            foreach (var typeCount in typeBookCount)
            {
                Console.WriteLine($"Type: {typeCount.Type}, Count: {typeCount.Count}");
            }
        }

        public static void Ex5(List<Book> books)
        {
            var totalPrice = books.Sum(t => t.Price * t.Quantity);
            Console.WriteLine($"Total Price of all books: {totalPrice}");
        }
    }
}
