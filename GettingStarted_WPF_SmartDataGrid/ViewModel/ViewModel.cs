using Syncfusion.UI.Xaml.Chat;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace GettingStarted_WPF_SmartDataGrid
{    
        public class ViewModel : INotifyPropertyChanged
        {
            private Author _currentUser = new Author { Name = "John Doe" };

            public event PropertyChangedEventHandler PropertyChanged;

            public ObservableCollection<OrderInfo> OrderInfoCollection { get; } = new ObservableCollection<OrderInfo>();

            public Author CurrentUser
            {
                get => _currentUser;
                set
                {
                    _currentUser = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentUser)));
                }
            }

            public ObservableCollection<string> AiSuggestions { get; } = new ObservableCollection<string>
        {
            "Which orders have a payment status of Not Paid?",
            "Which customers have placed the most orders?",
            "What are the orders shipped to Brazil?",
            "What is the total quantity of products ordered across all orders?",
        };

            public ViewModel()
            {
                GenerateOrders(200);
            }

            private void GenerateOrders(int count)
            {
                string[] customers = { "Alfreds", "Ana Trujillo", "Berglunds", "Blondel", "Chop-suey", "Ernst Handel", "Folk och fa", "Hanari", "Maison Dewey", "Wolski" };
                string[] products = { "Chai", "Chang", "Aniseed Syrup", "Ikura", "Tofu", "Konbu", "Pavlova", "Gnocchi", "Boston Crab Meat", "Outback Lager" };
                (string Country, string City)[] places =
                {
                ("Germany", "Berlin"), ("Brazil", "Sao Paulo"), ("France", "Lyon"), ("USA", "Seattle"),
                ("UK", "London"), ("Spain", "Madrid"), ("Mexico", "Mexico City"), ("Sweden", "Lulea"),
            };
                string[] payment = { "Paid", "Not Paid", "Pending" };

                var random = new Random(42); // fixed seed keeps the demo data repeatable
                for (int i = 0; i < count; i++)
                {
                    var place = places[random.Next(places.Length)];
                    OrderInfoCollection.Add(new OrderInfo
                    {
                        OrderID = 1001 + i,
                        CustomerName = customers[random.Next(customers.Length)],
                        ProductName = products[random.Next(products.Length)],
                        OrderDate = DateTime.Today.AddDays(-random.Next(0, 365)),
                        Quantity = random.Next(1, 50),
                        Freight = Math.Round(random.NextDouble() * 500, 2),
                        ShipCountry = place.Country,
                        ShipCity = place.City,
                        PaymentStatus = payment[random.Next(payment.Length)],
                    });
                }
            }
        }
    
}
