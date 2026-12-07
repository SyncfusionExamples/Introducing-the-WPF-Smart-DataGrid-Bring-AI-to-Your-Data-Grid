using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GettingStarted_WPF_SmartDataGrid
{
        public class OrderInfo : INotifyPropertyChanged
        {
            private int _orderID;
            private string _customerName = string.Empty;
            private string _productName = string.Empty;
            private DateTime _orderDate;
            private int _quantity;
            private double _freight;
            private string _shipCountry = string.Empty;
            private string _shipCity = string.Empty;
            private string _paymentStatus = string.Empty;

            public event PropertyChangedEventHandler PropertyChanged;

            private bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
            {
                if (Equals(storage, value)) return false;
                storage = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                return true;
            }

            public int OrderID { get => _orderID; set => SetProperty(ref _orderID, value); }
            public string CustomerName { get => _customerName; set => SetProperty(ref _customerName, value); }
            public string ProductName { get => _productName; set => SetProperty(ref _productName, value); }
            public DateTime OrderDate { get => _orderDate; set => SetProperty(ref _orderDate, value); }
            public int Quantity { get => _quantity; set => SetProperty(ref _quantity, value); }
            public double Freight { get => _freight; set => SetProperty(ref _freight, value); }
            public string ShipCountry { get => _shipCountry; set => SetProperty(ref _shipCountry, value); }
            public string ShipCity { get => _shipCity; set => SetProperty(ref _shipCity, value); }
            public string PaymentStatus { get => _paymentStatus; set => SetProperty(ref _paymentStatus, value); }
        }
    
}
