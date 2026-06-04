using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace SimpleTextEditor
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Заповнення списку шрифтів
            cmbFontFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);

            // Заповнення списку розмірів
            cmbFontSize.ItemsSource = new List<double>
            {
                8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72
            };
        }

        // Оновлення стану кнопок і комбобоксів при зміні виділення
        private void rtbEditor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            object temp;

            // Bold
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontWeightProperty);
            btnbold.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(FontWeights.Bold);

            // Italic
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontStyleProperty);
            btnitalic.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(FontStyles.Italic);

            // Underline
            temp = rtbEditor.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            btnunderline.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(TextDecorations.Underline);

            // Font family
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            if (temp != DependencyProperty.UnsetValue)
                cmbFontFamily.SelectedItem = temp;

            // Font size
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontSizeProperty);
            if (temp != DependencyProperty.UnsetValue)
                cmbFontSize.Text = temp.ToString();
        }

        // Зміна шрифту
        private void cmbFontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFontFamily.SelectedItem != null)
                rtbEditor.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, cmbFontFamily.SelectedItem);
        }

        // Зміна розміру шрифту
        private void cmbFontSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(cmbFontSize.Text, out double newSize) && newSize > 0)
                rtbEditor.Selection.ApplyPropertyValue(Inline.FontSizeProperty, newSize);
        }

        // Відкриття файлу .rtf
        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Open))
                {
                    TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);
                    range.Load(fs, DataFormats.Rtf);
                }
            }
        }

        // Збереження файлу .rtf
        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Create))
                {
                    TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);
                    range.Save(fs, DataFormats.Rtf);
                }
            }
        }
    }
}