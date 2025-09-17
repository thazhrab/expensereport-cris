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

namespace crisapp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow m_mainWindow;
        public MainWindow()
        {
            InitializeComponent();
            initMainMenu();          
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MainWindow.m_mainWindow = this;
            this.lmainGrid.Visibility = Visibility.Visible;
        }
        private void launchApp(string ltagName)
        {
            WebClient lobClient = new WebClient();

            if (ltagName == "Fraud")
            {
                lobClient.Webview.Source = new Uri("http://fraud.bizapps.rtg");
            }
            else
            if (ltagName == "Accounting")
            {
                lobClient.Webview.Source = new Uri("http://accountingsuite.bizapps.rtg");
            }
            else
            if (ltagName == "Advertising")
            {
                lobClient.Webview.Source = new Uri("http://advertising.bizapps.rtg");
            }
            else
            if (ltagName == "ERP")
            {
                lobClient.Webview.Source = new Uri("http://erp.bizapps.rtg");
            }
            lobClient.Title = ltagName;
            lobClient.Show();
        }
        private void btnClick_app(object sender, RoutedEventArgs e)
        {
            Button lbutton = e.Source as Button;
            launchApp(lbutton.Name);
        }
        private void menuItem_Open(object sender, RoutedEventArgs e)
        {
            MenuItem lm = e.Source as MenuItem;
            string ltagName = lm.Tag.ToString();
            launchApp(ltagName);
        }
        private void menuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem lm = e.Source as MenuItem;
            string ltagName = lm.Tag.ToString();
            App.purgeOpenedFiles();
            if (ltagName.Equals("Exit"))
            {
                App.Current.Shutdown();
            }
            else
            {
                string lpageName = ltagName + ".xaml";
                this.lmainGrid.Visibility = Visibility.Hidden;
                this.lmain.Navigate(new Uri(lpageName, UriKind.RelativeOrAbsolute));
                
            }
        }
        private void initMainMenu()
        {
            MenuItem item = new MenuItem();
            item.BorderThickness = new Thickness(5, 8, 15, 14);
            item.Header = "File";
            item.Tag = "File";
            MenuItem itemChild = new MenuItem();
            itemChild = new MenuItem();
            itemChild.Header = "Administration";
            itemChild.Tag = "Settings";
            itemChild.Click += menuItem_Click;
            item.Items.Add(itemChild);
            itemChild = new MenuItem();
            itemChild.Header = "Exit";
            itemChild.Tag = "Exit";
            itemChild.Click += menuItem_Click;
            item.Items.Add(itemChild);
            this.menuMain.Items.Add(item);

            item = new MenuItem();
            item.BorderThickness = new Thickness(5, 8, 15, 14);
            item.Header = "Applications";
            item.Tag = "Applications";
            itemChild = new MenuItem();
            itemChild.Header = "CR Import";
            itemChild.Tag = "CRInput";
            itemChild.Click += menuItem_Click;
            item.Items.Add(itemChild);

            itemChild = new MenuItem();
            itemChild.Header = "Fraud";
            itemChild.Tag = "Fraud";
            itemChild.Click += menuItem_Open;
            item.Items.Add(itemChild);

            itemChild = new MenuItem();
            itemChild.Header = "Accounting";
            itemChild.Tag = "Accounting";
            itemChild.Click += menuItem_Open;
            item.Items.Add(itemChild);

            itemChild = new MenuItem();
            itemChild.Header = "Advertising";
            itemChild.Tag = "Advertising";
            itemChild.Click += menuItem_Open;
            item.Items.Add(itemChild);

            itemChild = new MenuItem();
            itemChild.Header = "ERP";
            itemChild.Tag = "ERP";
            itemChild.Click += menuItem_Open;
            item.Items.Add(itemChild);

            this.menuMain.Items.Add(item);

        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
