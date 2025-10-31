using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpfapp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            SetTheme("Light");
        }

        private void ThemeRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radio && radio.Tag is string themeName)
            {
                SetTheme(themeName);
            }
        }

        private void SetTheme(string themeName)
        {

            var uri = new Uri($"/Themes/{themeName}.xaml", UriKind.Relative);
            ResourceDictionary newTheme = new ResourceDictionary() { Source = uri };

            var applicationResources = Application.Current.Resources.MergedDictionaries;


            for (int i = 0; i < applicationResources.Count; i++)
            {
                var dict = applicationResources[i];

                if (dict.Source != null && dict.Source.OriginalString.Contains("Themes/"))
                {
              
                    applicationResources.RemoveAt(i);
                    applicationResources.Insert(i, newTheme);
                    return;
                }
            }
       
            applicationResources.Add(newTheme);
        }

        private void btnCalc_Click(object sender, RoutedEventArgs e)
        {
            
            try
            {
         
                if (string.IsNullOrEmpty(txtX.Text) || string.IsNullOrEmpty(txtY.Text) ||
                    string.IsNullOrEmpty(txtN.Text) || string.IsNullOrEmpty(txtK.Text))
                {
                    MessageBox.Show("Ошибка: все поля должны быть заполнены.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double x = double.Parse(txtX.Text);
                double y = double.Parse(txtY.Text);
                int N = int.Parse(txtN.Text);
                int K = int.Parse(txtK.Text);

                double Z = 0;

                for (int i = 1; i <= N; i++)
                {

                    for (int j = 1; j <= K; j++)
                    {
                        Z += (i * Math.Pow(x, i) + j * Math.Pow(y, j)) / (i * j);
                    }
                }

                txtResult.Text = $"Z = {Z:F6}";
                Title = $"Результат: Z = {Z:F6}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: проверьте правильность ввода чисел.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}