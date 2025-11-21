using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr_23._102_Homyakov_1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string input = TextBlock.Text;

            if (input.Length != 12 || !long.TryParse(input, out _))
            {
                MessageBox.Show("Число введено неверно");
                TextBlock.Clear();
            }
            else
            {
                int product = 1;
                for (int i = 0; i < 3; i++)
                {
                    product *= int.Parse(input[i].ToString());
                }

                int sum = 0;
                for (int i = 3; i < 12; i++)
                {
                    sum += int.Parse(input[i].ToString());
                }

                Debug.Print(product.ToString());
                Debug.Print(sum.ToString());

                otvet_label.Content = $"Произведение 3: {product} Сумма 9: {sum}";
            }
        }
    }
}
