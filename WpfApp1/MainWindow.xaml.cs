using System;
using System.Collections.Generic;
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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public double? findVolume( double h, double r )
        {

            bool isH = false, isR = false;
                    
            if (h > 1000 || h <= 0)
            {
                return null;
            }
            isH = true;
 
                    if (r > 1000 || r <= 0)
                    {
                        return null;
                    }

                
                isR = true;
            

            if (isH && isR)
            {
                return Math.Round(h * r * r * Math.PI, 2);
            }
            else
            {
                return null;
            }

        }

        

        public MainWindow()
        {
            InitializeComponent();
            findVolume(1,1);
        }

        private void some_TextChanged(object sender, TextChangedEventArgs e)
        {
            double h = 0;
            double r = 0;
            bool isH = false, isR = false;
            

            if ( !String.IsNullOrWhiteSpace(height.Text.ToString()) )
            {
                try
                {
                h = Convert.ToDouble(height.Text.ToString());
                    if (h > 1000)
                    {
                        resultText.Text = "введите высоту не более 1000";
                        return;
                    }
                }
                catch
                {
                    resultText.Text = "введите положительное численное значение";
                    height.Text = "";
                }
                isH = true;
            }

            if (!String.IsNullOrWhiteSpace(radius.Text.ToString()))
            {
                try
                {
                r = Convert.ToDouble(radius.Text.ToString());
                    if (r > 1000)
                    {
                        resultText.Text = "введите радиус не более 1000";
                        return;
                    }

                }
                catch
                {
                    resultText.Text = "введите положительное численное значение";
                    radius.Text = "";
                }
                isR = true;
            }

            if (isH && isR)
                resultText.Text = "Объем цилиндра равен: " + (h * r * r * Math.PI).ToString();

        }

    }
}
