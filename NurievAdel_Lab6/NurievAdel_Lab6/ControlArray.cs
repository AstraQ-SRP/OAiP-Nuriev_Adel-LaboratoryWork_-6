using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace NurievAdel_Lab6
{
    internal class ControlArray
    {
        public static bool CheckNumber(string numberArr, out long number)
        {
            number = 0;

            if (string.IsNullOrEmpty(numberArr))
            {
                MessageBox.Show("Обнаружна пустая ячейка, введите число!",
                                "Внимание!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return false;
            }
            if (!long.TryParse(numberArr, out number))
            {
                MessageBox.Show("В каждой ячейке должны быть только числа!",
                                 "Внимание!",
                                 MessageBoxButton.OK,
                                 MessageBoxImage.Error);
                return false;
            }
            return true;
        }
    }
}
