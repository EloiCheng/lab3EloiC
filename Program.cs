namespace Lab3EloiC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lab 3 - Book Class ===\n");

            // Create objects with the constructor with parameters
            Book book1 = new Book("Harry Potter", "J.K. Rowling", 320, 25.99);
            Book book2 = new Book("The Hobbit", "J.R.R. Tolkien", 310, 19.50);

            // Create an object with the default constructor, then set the properties
            Book book3 = new Book();
            book3.Title = "Clean Code";
            book3.Author = "Robert C. Martin";
            book3.Pages = 464;
            book3.Price = 39.99;

            // Display the books
            book1.DisplayInfo();
            book2.DisplayInfo();
            book3.DisplayInfo();

            // Borrow and return
            book1.Borrow("Eloi");
            book1.Borrow("Alice");
            book1.Return();
            Console.WriteLine();

            // Method with a return value
            double newPrice = book2.GetPriceWithDiscount(10);
            Console.WriteLine($"{book2.Title} with 10% off: ${newPrice}");
            Console.WriteLine();

            // Static method
            Console.WriteLine($"Total books created: {Book.GetBookCount()}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
