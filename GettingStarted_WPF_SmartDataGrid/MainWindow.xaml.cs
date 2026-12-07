using Syncfusion.UI.Xaml.SmartComponents;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GettingStarted_WPF_SmartDataGrid
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Block requests that ask the assistant to delete data.
        private void OnAssistRequest(object sender, AssistViewRequestEventArgs e)
        {
            if (e.Prompt.Contains("delete", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
                MessageBox.Show("Delete requests are blocked in this demo.");
            }
        }
    }
}
