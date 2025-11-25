using System.Security.Cryptography.X509Certificates;

namespace SSNB4.ConsoleApp2
{
    internal class Program
    {
        static List<Product> Products = new List<Product>();
        static void Main(string[] args)
        {
        Start:
            Console.WriteLine("------ Mini POS ------");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Product List");
            Console.WriteLine("3. Exit");

            Console.Write("Please choose an option: ");

            int option = Convert.ToInt32(Console.ReadLine());
            switch
                (option)
            {
                case 1:
                    AddProduct();
                    goto Start;

                case 2:
                    GetProduct();
                    goto Start;
                case 3:
                default:
                    break;
            }

            
        }
        private static void GetProduct()
        {
            Console.WriteLine("Product List:");
            //Console.WriteLine($"Product Count: {Products.Count}");
            foreach (Product product in Products)
            {
                Console.WriteLine($"P - {product.Name} / P - {product.Price} / Q - {product.Quantity}");
                Console.WriteLine("--------------------------------------");
            }
        }
        private static void AddProduct()
        {
            Console.WriteLine("Please enter product name: ");
            string name= Console.ReadLine();

            Console.WriteLine("Please enter price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Please enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            Product product = new Product(name, price, quantity);
            Products.Add(product);
            Console.WriteLine("Product saved!");
        }

            public class Product
        {
            public Product(string name, decimal price, int quantity)
            {
                Name = name;
                Price = price;
                Quantity = quantity;
            }

            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
    }
}
