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

namespace Сonvector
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
            double rateDollar = Convert.ToDouble(rate.Text);
            double sumDollar = Convert.ToDouble(sum.Text);
            double resDollar = rateDollar * sumDollar;
            resSum.Text = resDollar.ToString();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            double rateEuro = Convert.ToDouble(rate1.Text);
            double sumEuro = Convert.ToDouble(sum1.Text);
            double resEuro = rateEuro * sumEuro;
            resSum1.Text = resEuro.ToString();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            double rateHryvnia = Convert.ToDouble(rate2.Text);
            double sumHryvnia = Convert.ToDouble(sum2.Text);
            double resHryvnia = rateHryvnia * sumHryvnia;
            resSum2.Text = resHryvnia.ToString();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            double rateArmenianDdramas = Convert.ToDouble(rate3.Text);
            double sumArmenianDdramas = Convert.ToDouble(sum3.Text);
            double resArmenianDdramas = rateArmenianDdramas * sumArmenianDdramas;
            resSum3.Text = resArmenianDdramas.ToString();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            double sumInch = Convert.ToDouble(inch.Text);
            double resInch = sumInch * 0.0254;
            resMetr.Text = resInch.ToString();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            double sumFoot = Convert.ToDouble(foot.Text);
            double resFoot = sumFoot * 0.3048;
            resMetr1.Text = resFoot.ToString();
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            double sumMile = Convert.ToDouble(mile.Text);
            double resMile = sumMile * 1609.34;
            resMetr2.Text = resMile.ToString();
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            double sumVerst = Convert.ToDouble(verst.Text);
            double resVerst = sumVerst * 1066.8;
            resMetr3.Text = resVerst.ToString();
        }
    }
}
