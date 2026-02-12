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

namespace NurievAdel_Lab6
{
    public partial class CalculatingExpression : Window
    {
        public CalculatingExpression()
        {
            InitializeComponent();
        }
        private void ResultCalculateButton(object sender, RoutedEventArgs e)
        {
            CalculateButton.IsEnabled = false;
            ResultNumber.Text = "Вычисляем...";

            Task.Run(() =>
            {
                double sum = 0;
                int total = 50 * 100;
                int done = 0;

                for (int i = 1; i <= 50; i++)
                {
                    for (int j = 1; j <= 100; j++)
                    {
                        sum += (j - i + 1.0) / (i + j);
                        done++;

                        Dispatcher.Invoke(() =>
                        {
                            ProgressBar.Value = (done * 100.0) / total;
                        });
                    }
                }

                Dispatcher.Invoke(() =>
                {
                    ResultNumber.Text = $"Результат: {sum:F6}";
                    CalculateButton.IsEnabled = true;
                    ProgressBar.Value = 100;
                });
            });
        }
    }

}