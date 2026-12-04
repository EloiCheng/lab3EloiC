namespace Lab3EloiC
{
    internal class Book
    {

        private static int bookCount = 0;


        private double price;

      
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public bool IsAvailable { get; set; }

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

  
        public Book()
        {
            Title = "Unknown";
            Author = "Unknown";
            Pages = 0;
            Price = 0;
            IsAvailable = true;
            bookCount++;
        }

  
        public Book(string title, string author, int pages, double price)
        {
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            IsAvailable = true;
            bookCount++;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Pages: {Pages}");
            Console.WriteLine($"Price: ${Price}");
            Console.WriteLine($"Available: {IsAvailable}");
            Console.WriteLine();
        }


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

        public void Return()
        {
            IsAvailable = true;
            Console.WriteLine($"{Title} has been returned.");
        }


        public double GetPriceWithDiscount(double percent)
        {
            return Price - (Price * percent / 100);
        }


        public static int GetBookCount()
        {
            return bookCount;
        }
    }
}
