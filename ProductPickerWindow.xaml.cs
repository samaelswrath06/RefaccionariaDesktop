using System.Collections.Generic;using System.Windows;using RefaccionariaDesktop.Models;
namespace RefaccionariaDesktop;
public partial class ProductPickerWindow:Window{
 public Product? SelectedProduct=>ResultsGrid.SelectedItem as Product;
 public ProductPickerWindow(IEnumerable<Product> products){InitializeComponent();ResultsGrid.ItemsSource=products;}
 void Select_Click(object s,RoutedEventArgs e){if(SelectedProduct==null){MessageBox.Show("Selecciona un producto.");return;}DialogResult=true;}
}