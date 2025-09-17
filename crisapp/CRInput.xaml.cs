using System;
using System.Collections.Generic;
using System.IO;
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
    /// Interaction logic for CRInput.xaml
    /// </summary>
    
    public partial class CRInput : Page
    {
        private string m_lastReadFP;
        public CRInput()
        {
            InitializeComponent();
            m_lastReadFP = "";
            loadUI();
           
        }
        private void loadUI()
        {
            htStatusButton.Visibility = Visibility.Hidden;
            this.ltxtUser.Text = App.m_s_sec_user;
            this.ltxtPwd.Password = App.m_s_sec_pwd;
           
        }
        private void Button_ClickHome(object sender, RoutedEventArgs e)
        {
            App.purgeOpenedFiles();
            System.Windows.Navigation.NavigationService nav = System.Windows.Navigation.NavigationService.GetNavigationService(this);
            nav.Navigate(new Uri("Home.xaml", UriKind.Relative));
        }
        private void manageToDelete(string lstr)
        {
            if (lstr.Length > 0)
            {
                if (File.Exists(lstr))
                {
                    File.Delete(lstr);
                }
                App.removeFromDeleteList(lstr);
            }
        }
        private void Button_ClickSubmit(object sender, RoutedEventArgs e)
        {
            System.Text.StringBuilder lstringBuild = new System.Text.StringBuilder(512);
            WaitCursor lobWait = new WaitCursor();
            htStatusButton.Visibility = Visibility.Hidden;
            listRecords.Visibility = Visibility.Hidden;
            lbStatus.Visibility = Visibility.Visible;
            lbtExpo.Visibility = Visibility.Hidden;
            manageToDelete(m_lastReadFP);
            m_lastReadFP = "";
            
            System.Threading.Thread.Sleep(1500);
            int iret=LibInterface.getVoucherInvoices(this.ltxtUser.Text, this.ltxtPwd.Password, ltxtStartDate.Text, ltxtEndDate.Text, lstringBuild);
            m_lastReadFP = lstringBuild.ToString();
          
            if(iret>0 && m_lastReadFP.Length>0)
            {
                htStatusButton.Visibility = Visibility.Visible;
                lbStatus.Content = "Import Succeeded.";
                lbStatus.Foreground = Brushes.Green;
                App.addToDeleteList(m_lastReadFP);
            }
            else
            {
                lbStatus.Content = "Import Failure!";
                lbStatus.Foreground = Brushes.Red;
            }
            lobWait.Dispose();

        }
        private void setRTGId(Item lobItem)
        {
            if(lobItem!=null && lobItem.reportId.Length>10)
            {
                lobItem.rtgId = "0000000"+ lobItem.recordIndex;
            }
        }
        private void Button_ClickView(object sender, RoutedEventArgs e)
        {
            lbStatus.Visibility = Visibility.Hidden;
            if (m_lastReadFP.Length>0)
            {
                List<Item> lobItemList = new List<Item>();
                Item lobItem=null;
                int iindex = 0;
                try
                {
                    XInterface lobXInterface = new XInterface(m_lastReadFP);

                    System.Xml.XmlNode lobHead = lobXInterface.getNodeHead();
                   
                    if (lobHead != null)
                    {
                      
                        System.Xml.XmlNode lobNode;
                        if (lobHead.Name.Equals("xml"))
                        {
                            lobNode = lobHead.NextSibling;
                        }
                        else
                             lobNode = lobHead.FirstChild;
                         System.Xml.XmlNode lobChildNode;
                        if(lobNode != null)
                        {
                            lobNode = lobNode.FirstChild;
                        }
                        while (lobNode != null)
                            {
                              
                                iindex = iindex + 1;
                                lobChildNode = lobNode.FirstChild;
                                lobItem = new Item();
                                lobItem.recordIndex = "" + iindex;
                                while (lobChildNode != null)
                                {
                              
                                    if (String.Compare(lobChildNode.Name,"reportID")==0)
                                    {
                                        if (lobChildNode.FirstChild != null)
                                            lobItem.reportId = lobChildNode.FirstChild.Value;
                                      
                                    }
                                    else
                                    if (String.Compare(lobChildNode.Name, "voucherInvoice")==0)
                                    {
                                        if (lobChildNode.FirstChild != null)
                                            lobItem.voucherInvoice = lobChildNode.FirstChild.Value;
                                   
                                    }
                                    else
                                    if (String.Compare(lobChildNode.Name, "invoiceDateString")==0)
                                    {
                                        if (lobChildNode.FirstChild != null)
                                            lobItem.invoiceDateString = lobChildNode.FirstChild.Value;
                                    }
                                    else
                                    if (String.Compare(lobChildNode.Name ,"vendorNumber")==0)
                                    {
                                        if(lobChildNode.FirstChild!=null)
                                         lobItem.vendorNumber = lobChildNode.FirstChild.Value;
                                    }
                                    lobChildNode = lobChildNode.NextSibling;
                               
                                }
                              
                                lobItem.recordKey = lobItem.reportId + "," + lobItem.voucherInvoice;
                              
                                //setRTGId(lobItem);
                                lobItemList.Add(lobItem);
                                lobNode = lobNode.NextSibling;
                            }

                    }
                         
                }
                
                catch(Exception le)
                {
                    MessageBox.Show(" Error "+le.ToString());
                }
                listRecords.Visibility = Visibility.Visible;
                lbtExpo.Visibility = Visibility.Visible;
                listRecords.ItemsSource = lobItemList;


            }
        }

        

        private void Button_Click_Item(object sender, RoutedEventArgs e)
        {
            var lidkey = (e.Source as Button).DataContext.ToString();
            string[] lkeys = lidkey.Split(',');
            this.Cursor = Cursors.Wait;
            System.Text.StringBuilder lstringBuild = new System.Text.StringBuilder(512);
            try
            {

                ProgressNotification lobBoard = Settings.InitBoard();
                int iret = LibInterface.getReceipts(this.ltxtUser.Text, this.ltxtPwd.Password, lkeys[0], lkeys[1], lstringBuild);
              
                string url = "file:///" + lstringBuild.ToString();
                App.addToDeleteList(lstringBuild.ToString());
                Settings.CloseBoard(lobBoard);
                WBControl lobBrowse = new WBControl();
                lobBrowse.navUri(url);
            }
            catch(Exception)
            {
                
            }
            this.Cursor = Cursors.Arrow;
        }

        private void Button_ClickExport(object sender, RoutedEventArgs e)
        {

        }
    }

    public class Item
    {
        public string reportId { get; set; }
        public string voucherInvoice { get; set; }
        public string invoiceDateString { get; set; }
        public string vendorNumber { get; set; }
        public string recordIndex { get; set; }
        public string recordKey { get; set; }
        public string rtgId { get; set; }



    }
    public class WaitCursor : IDisposable
    {
        private Cursor _previousCursor;

        public WaitCursor()
        {
            _previousCursor = Mouse.OverrideCursor;

            Mouse.OverrideCursor = Cursors.Wait;
        }

        #region IDisposable Members

        public void Dispose()
        {
            Mouse.OverrideCursor = _previousCursor;
        }

        #endregion
    }
}
