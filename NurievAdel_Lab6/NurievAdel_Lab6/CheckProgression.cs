using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace NurievAdel_Lab6
{
    internal class CheckProgression
    {
        public static bool CheckNumber(string someNumber, out int number)
        {
            number = 0;

            if (string.IsNullOrEmpty(someNumber))
            {
                MessageBox.Show("Обнаружна пустая ячейка, введите число!",
                                "Внимание!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return false;
            }
            if (!int.TryParse(someNumber, out number))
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
