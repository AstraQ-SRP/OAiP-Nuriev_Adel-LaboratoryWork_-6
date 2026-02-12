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
    public partial class MatrixAddition : Window
    {
        Random rnd = new Random();

        public MatrixAddition()
        {
            InitializeComponent();
        }
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int rows = int.Parse(RowsBox.Text);
                int cols = int.Parse(ColsBox.Text);

                if (rows == cols)
                {
                    MessageBox.Show("Матрицы должны быть неквадратными!",
                                  "Внимание!",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

                FirstMatrix.Children.Clear();
                SecondMatrix.Children.Clear();

                StackPanel panelA = new StackPanel();
                StackPanel panelB = new StackPanel();

                for (int i = 0; i < rows; i++)
                {
                    StackPanel rowA = new StackPanel { Orientation = Orientation.Horizontal };
                    StackPanel rowB = new StackPanel { Orientation = Orientation.Horizontal };

                    for (int j = 0; j < cols; j++)
                    {
                        TextBox tbA = new TextBox
                        {
                            Width = 60,
                            Height = 25,
                            Margin = new Thickness(2),
                            TextAlignment = TextAlignment.Center
                        };
                        rowA.Children.Add(tbA);

                        TextBox tbB = new TextBox
                        {
                            Width = 60,
                            Height = 25,
                            Margin = new Thickness(2),
                            TextAlignment = TextAlignment.Center
                        };
                        rowB.Children.Add(tbB);
                    }

                    panelA.Children.Add(rowA);
                    panelB.Children.Add(rowB);
                }

                FirstMatrix.Children.Add(panelA);
                SecondMatrix.Children.Add(panelB);
            }
            catch
            {
                MessageBox.Show("Введите корректные числа!",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }
        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (FirstMatrix.Children.Count == 0)
                {
                    MessageBox.Show("Сначала создайте матрицы!",
                                  "Внимание",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                foreach (StackPanel panelA in FirstMatrix.Children)
                {
                    foreach (StackPanel rowA in panelA.Children)
                    {
                        foreach (TextBox tb in rowA.Children)
                        {
                            tb.Text = (rnd.NextDouble() * 5 - 2.5).ToString("F2");
                        }
                    }
                }

                foreach (StackPanel panelB in SecondMatrix.Children)
                {
                    foreach (StackPanel rowB in panelB.Children)
                    {
                        foreach (TextBox tb in rowB.Children)
                        {
                            tb.Text = (rnd.NextDouble() * 5 - 2.5).ToString("F2");
                        }
                    }
                }
            }
            catch { }
        }
        private void SumButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (FirstMatrix.Children.Count == 0)
                {
                    MessageBox.Show("Сначала создайте матрицы!",
                                  "Внимание",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                int rows = int.Parse(RowsBox.Text);
                int cols = int.Parse(ColsBox.Text);

                if (rows == cols)
                {
                    MessageBox.Show("Матрицы должны быть неквадратными!",
                                  "Внимание!",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

                string result = "";

                StackPanel panelA = (StackPanel)FirstMatrix.Children[0];
                StackPanel panelB = (StackPanel)SecondMatrix.Children[0];

                for (int i = 0; i < rows; i++)
                {
                    StackPanel rowA = (StackPanel)panelA.Children[i];
                    StackPanel rowB = (StackPanel)panelB.Children[i];

                    for (int j = 0; j < cols; j++)
                    {
                        TextBox tbA = (TextBox)rowA.Children[j];
                        TextBox tbB = (TextBox)rowB.Children[j];

                        double numberA = double.Parse(tbA.Text);
                        double nymberB = double.Parse(tbB.Text);
                        double sum = numberA + nymberB;

                        result += sum.ToString("F2") + "\t";
                    }
                    result += "\n";
                }

                ArrayText.Text = result;
            }
            catch
            {
                MessageBox.Show("Заполните все ячейки числами!",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }
    }
}