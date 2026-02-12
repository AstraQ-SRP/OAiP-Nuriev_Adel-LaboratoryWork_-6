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
    public partial class ReversedUnidimensionalArray : Window
    {
        public ReversedUnidimensionalArray()
        {
            InitializeComponent();
        }
        private List<long> numbersList = new List<long>();
        private void UpdateDefaultArrayDisplay()
        {
            if (numbersList.Count == 0)
            {
                DefaultArray.Text = "Пусто";
                return;
            }
            DefaultArray.Text = string.Join(", ", numbersList);
        }
        private void SendArrayButton(object sender, RoutedEventArgs e)
        {
            if (ControlArray.CheckNumber(arrayNumber.Text, out long number))
            {
                numbersList.Add(number);
                UpdateDefaultArrayDisplay();
                arrayNumber.Text = "";
                arrayNumber.Focus();
            }
        }
        private void ResetArrayButton(object sender, RoutedEventArgs e)
        {
            numbersList.Clear();
            arrayNumber.Text = "";
            DefaultArray.Text = "Пусто";
            ReverseArray.Text = "Пусто";
            arrayNumber.Focus();
        }
        private void ResultArrayButton(object sender, RoutedEventArgs e)
        {
            if (numbersList.Count == 0)
            {
                MessageBox.Show("Массив пустой! Добавьте числа перед завершением.",
                                "Внимание!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            List<long> reversedSquaredArray = new List<long>();
            for (int i = numbersList.Count - 1; i >= 0; i--)
            {
                long squaredValue = numbersList[i] * numbersList[i];
                reversedSquaredArray.Add(squaredValue);
            }
            UpdateReverseArrayDisplay(reversedSquaredArray);
        }
        private void UpdateReverseArrayDisplay(List<long> reversedArray)
        {
            if (reversedArray.Count == 0)
            {
                ReverseArray.Text = "Пусто";
                return;
            }
            ReverseArray.Text = string.Join(", ", reversedArray);
        }
    }
}