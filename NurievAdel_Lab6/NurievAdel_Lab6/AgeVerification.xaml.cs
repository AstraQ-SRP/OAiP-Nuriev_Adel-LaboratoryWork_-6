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
    public partial class AgeVerification : Window
    {
        public AgeVerification()
        {
            InitializeComponent();
        }


        private void SendStatusButton(object sender, RoutedEventArgs e)
        {
            string ageNumber = AgeBox.Text.Trim();

            if (string.IsNullOrEmpty(ageNumber))
            {
                MessageBox.Show("Пожалуйста, введите возраст!",
                                "Внимание!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(ageNumber, out int age))
            {
                ResultStatus.Text = "Ошибка: введите число!";
                ResultStatus.Foreground = Brushes.Red;
                return;
            }
            if (age < 0)
            {
                ResultStatus.Text = "Ошибка: возраст не может быть отрицательным!";
                ResultStatus.Foreground = Brushes.Red;
                return;
            }
            if (age > 150)
            {
                ResultStatus.Text = "Ошибка: введите реалистичный возраст!";
                ResultStatus.Foreground = Brushes.Red;
                return;
            }

            string status;
            Brush statusColor;
            if (age <= 12)
            {
                status = "РЕБЕНОК";
                statusColor = Brushes.Blue;
            }
            else if (age <= 17)
            {
                status = "ПОДРОСТОК";
                statusColor = Brushes.Green;
            }
            else if (age <= 64)
            {
                status = "ВЗРОСЛЫЙ";
                statusColor = Brushes.DarkGreen;
            }
            else
            {
                status = "ПОЖИЛОЙ";
                statusColor = Brushes.Purple;
            }
            ResultStatus.Text = status;
            ResultStatus.Foreground = statusColor;
        }
    }
}