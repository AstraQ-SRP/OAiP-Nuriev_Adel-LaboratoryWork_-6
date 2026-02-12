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
    public partial class MatrixByColumns : Window
    {
        private TextBox[,] matrixBoxes = new TextBox[0, 0];
        private int rows = 3;
        private int cols = 4;
        public MatrixByColumns()
        {
            InitializeComponent();
        }
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                rows = int.Parse(RowsBox.Text);
                cols = int.Parse(ColsBox.Text);

                if (rows <= 0 || cols <= 0)
                {
                    MessageBox.Show("Размеры должны быть больше 0!");
                    return;
                }

                CreateMatrix();
            }
            catch
            {
                MessageBox.Show("Введите числа!");
            }
        }
        private void CreateMatrix()
        {
            MatrixPanel.Children.Clear();
            ResultText.Text = "";
            ArrayText.Text = "";

            matrixBoxes = new TextBox[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                StackPanel rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 2, 0, 2)
                };

                for (int j = 0; j < cols; j++)
                {
                    TextBox textBox = new TextBox
                    {
                        Width = 50,
                        Height = 25,
                        Margin = new Thickness(2),
                        Tag = $"{i},{j}"
                    };

                    rowPanel.Children.Add(textBox);
                    matrixBoxes[i, j] = textBox;
                }

                MatrixPanel.Children.Add(rowPanel);
            }

            ResultText.Text = $"Создана матрица {rows}×{cols}. Введите числа.";
        }
        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[,] matrix = new double[rows, cols];

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        string text = matrixBoxes[i, j].Text.Trim();

                        if (string.IsNullOrEmpty(text))
                        {
                            MessageBox.Show("Обнаружена пустая ячейка, введите число!",
                                          "Внимание!",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Error);
                            return;
                        }

                        if (!double.TryParse(text, out double value))
                        {
                            MessageBox.Show("В каждой ячейке должны быть только числа!",
                                          "Внимание!",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Error);
                            return;
                        }

                        matrix[i, j] = value;
                    }
                }

                double[] result = new double[rows * cols];
                int index = 0;

                for (int j = 0; j < cols; j++)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        result[index] = matrix[i, j];
                        index++;
                    }
                }
                ShowResult(matrix, result);
            }
            catch
            {
                MessageBox.Show("Сначала создайте матрицу!");
            }
        }
        private void ShowResult(double[,] matrix, double[] array)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Исходная матрица:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(matrix[i, j].ToString().PadLeft(8));
                }
                sb.AppendLine();
            }

            sb.AppendLine("\nМассив по столбцам:");
            sb.Append("[");
            for (int i = 0; i < array.Length; i++)
            {
                sb.Append(array[i]);
                if (i < array.Length - 1)
                    sb.Append(", ");
            }
            sb.Append("]");

            ArrayText.Text = sb.ToString();
        }
    }
}