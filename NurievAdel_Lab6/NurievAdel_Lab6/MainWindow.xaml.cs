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
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ClickOpenAgeVerification(object sender, RoutedEventArgs e) => Open(new AgeVerification());
        private void ClickOpenCalculatingExpression(object sender, RoutedEventArgs e) => Open(new CalculatingExpression());
        private void ClickOpenReversedUnidimensionalArray(object sender, RoutedEventArgs e) => Open(new ReversedUnidimensionalArray());
        private void ClickOpenMatrixByColumns(object sender, RoutedEventArgs e) => Open(new MatrixByColumns());
        private void ClickOpenMatrixAddition(object sender, RoutedEventArgs e) => Open(new MatrixAddition());
        private void ClickOpenArithmeticProgressionWindow(object sender, RoutedEventArgs e) => Open(new ArithmeticProgressionWindow());

        private void Open(Window w)
        {
            w.Owner = this;
            w.Closed += (_, _) => Show();
            Hide();
            w.Show();
        }
    }
}