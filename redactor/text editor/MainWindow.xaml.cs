using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TextEditorApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            FontFamilyCB.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            FontSizeCB.ItemsSource = new double[] { 10, 12, 14, 16, 18, 20, 24, 32, 128 };

            FontFamilyCB.SelectedIndex = 0;
            FontSizeCB.SelectedItem = 16.0;
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Текстовые файлы (*.txt)|*.txt" };
            if (dlg.ShowDialog() == true)
            {
                MainTextBox.Text = File.ReadAllText(dlg.FileName);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "Текстовые файлы (*.txt)|*.txt" };
            if (dlg.ShowDialog() == true)
            {
                File.WriteAllText(dlg.FileName, MainTextBox.Text);
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            MainTextBox.Clear();
        }

        private void UpdateTextFormat(object sender, SelectionChangedEventArgs e)
        {
            if (MainTextBox == null) return;

            if (FontFamilyCB.SelectedItem is FontFamily font)
            {
                MainTextBox.FontFamily = font;
            }
            if (FontSizeCB.SelectedItem is double size)
            {
                MainTextBox.FontSize = size;
            }
        }
    }
}