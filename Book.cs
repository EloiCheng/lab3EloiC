namespace Lab3EloiC
{
    internal class Book
    {
        // Static field: shared by all Book objects
        private static int bookCount = 0;

        // Private field used by the Price property
        private double price;

        // Auto-implemented properties (short getter/setter)
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public bool IsAvailable { get; set; }

        // Full property with getter and setter
        public double Price
        {
            get
            {
                return price;
            }
            set
            {
                if (value < 0)
                {
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        // Default constructor
        public Book()
        {
            Title = "Unknown";
            Author = "Unknown";
            Pages = 0;
            Price = 0;
            IsAvailable = true;
            bookCount++;
        }

        // Constructor with parameters
        public Book(string title, string author, int pages, double price)
        {
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            IsAvailable = true;
            bookCount++;
        }

        // Method with no parameter and no return value
        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Pages: {Pages}");
            Console.WriteLine($"Price: ${Price}");
            Console.WriteLine($"Available: {IsAvailable}");
            Console.WriteLine();
        }

        // Method with a parameter, no return value
        public void Borrow(string name)
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"{name} borrowed {Title}.");
            }
            else
            {
                Console.WriteLine($"Sorry {name}, {Title} is not available.");
            }
        }

        // Method with no parameter, no return value
        public void Return()
        {
            IsAvailable = true;
            Console.WriteLine($"{Title} has been returned.");
        }

        // Method with a parameter and a return value
        public double GetPriceWithDiscount(double percent)
        {
            return Price - (Price * percent / 100);
        }

        // Static method: called on the class, not on an object
        public static int GetBookCount()
        {
            return bookCount;
        }
    }
}
