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
    public partial class ArithmeticProgressionWindow : Window
    {
        public ArithmeticProgressionWindow()
        {
            InitializeComponent();
        }
        private void CalculateProgressionButton(object sender, RoutedEventArgs e)
        {
            if (!CheckProgression.CheckNumber(FirstElement.Text, out int firstNumber))
            {
                FirstElement.Focus();
                FirstElement.SelectAll();
                return;
            }
            if (!CheckProgression.CheckNumber(Difference.Text, out int differenceNumber))
            {
                Difference.Focus();
                Difference.SelectAll();
                return;
            }
            if (!CheckProgression.CheckNumber(DefiniteElement.Text, out int definiteNumberIndex))
            {
                DefiniteElement.Focus();
                DefiniteElement.SelectAll();
                return;
            }
            if (definiteNumberIndex < 0 || definiteNumberIndex == 0)
            {
                MessageBox.Show("Индекс элемента должен быть положительным числом!",
                                 "Внимание!",
                                 MessageBoxButton.OK,
                                 MessageBoxImage.Error);
                DefiniteElement.Focus();
                DefiniteElement.SelectAll();
                return;
            }
            ArithmeticProgression progression = new ArithmeticProgression(firstNumber, differenceNumber);
            double result = progression.Element_i(definiteNumberIndex);
            double sum = progression.CalculateSum(definiteNumberIndex + 1);
            ResultElement.Text = result.ToString("F2");
            ProgressionSum.Text = result.ToString("F2");
        }

    }
}