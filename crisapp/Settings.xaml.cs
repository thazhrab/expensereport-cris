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
    /// Interaction logic for Settings.xaml
    /// </summary>
    public partial class Settings : Page
    {
        public Settings()
        {
            InitializeComponent();
            loadSettings();
        }
        private void loadSettings()
        {
            
            this.ltxtPort.Text = App.m_s_port;
            this.ltxtPwd.Password = App.m_s_sec_pwd;
            this.ltxtServer.Text = App.m_s_server;
            this.ltxtUser.Text = App.m_s_sec_user;
            this.ltxtSvcName.Text = App.m_s_admin_svcname;
            this.ltxtSchedule.Text= App.m_s_sch_time;
            this.ltxtFailSchedule.Text= App.m_s_sch_fotime;
            this.ltxtHtURI.Text = App.m_s_svc_uri;
            this.ltxtHtMethod.Text= App.m_s_svc_htMethod;
            this.ltxtCertStore.Text = App.m_s_sec_certstore;
            this.ltxtCertFile.Text = App.m_s_sec_certid;
            this.ltxtClName.Text = App.m_s_clientId;
            this.ltxtClVersion.Text = App.m_s_version;
            this.ltxtBLastState.Text = "";
            this.ltxtInMapDir.Text = App.m_s_appMapIn;
            this.ltxtOutImgDir.Text = App.m_s_appImgOut;
            this.ltxtDataUri.Text = App.m_s_installDataUri;
            this.ltxtDataDir.Text = App.m_s_installDataDir;
            this.ltxtInstallDir.Text = App.m_s_installDir;
            this.ltxtThreadCount.Text = App.m_s_workerThreadCount;
            if (App.m_s_statusFile.Length>0)
            {
                try
                {
                    this.ltxtBLastState.Text = System.IO.File.ReadAllText(App.m_s_installDataDir+App.m_s_statusFile);
                }
                catch(Exception)
                {

                }
                
            }
            setServiceStatus();


        }
        private void installAdminEnable()
        {
            this.labelAdminUser.Visibility = Visibility.Visible;
            this.labelAdmPassword.Visibility = Visibility.Visible;
            this.ltxtAdmin.Visibility = Visibility.Visible;
            this.ltxtAdminPwd.Visibility = Visibility.Visible;
        }
        private int setServiceStatus()
        {
            int iStatus = 0;
            
            iStatus = LibInterface.GetServiceStatus(App.m_s_admin_svcname);
            
            switch(iStatus)
            {
                case -2:
                case -1:
                        this.lsvcStatusBtn.Content = "Install";
                        this.lsvcStatusBtn.Background = Brushes.Red;
                        this.lsvcInstallBtn.Visibility = Visibility.Hidden;
                         installAdminEnable();
                    break;
                case  1:
                        this.lsvcStatusBtn.Content = "Start";
                        this.lsvcStatusBtn.Background = Brushes.LightGray;
                        this.lsvcInstallBtn.Content = "DeInstall";
                        this.lsvcInstallBtn.Visibility = Visibility.Visible;
                        break;
                case 4:
                        this.lsvcStatusBtn.Content = "Stop";
                        this.lsvcStatusBtn.Background = Brushes.Green;
                        this.lsvcInstallBtn.Content = "DeInstall";
                        this.lsvcInstallBtn.Visibility = Visibility.Visible;
                        break;
                case -3 :
                        this.lsvcInstallBtn.Visibility = Visibility.Hidden;
                        this.lsvcStatusBtn.Content = "Not-Admin";
                        break;
            }
            return iStatus;
        }
        private void Button_ClickHome(object sender, RoutedEventArgs e)
        {
            System.Windows.Navigation.NavigationService nav = System.Windows.Navigation.NavigationService.GetNavigationService(this);
            nav.Navigate(new Uri("Home.xaml", UriKind.Relative));
        }
        private long setField(string key,string oldvalue,string newvalue)
        {
            long iret = 0;
            if (oldvalue!=null && newvalue!=null && key!=null)
            {
                if(!oldvalue.Equals(newvalue))
                {
                    iret= LibInterface.WritePrivateProfileString(App.APP_NAME, key, newvalue, App.m_s_appConfig);
                }
            }
            return iret;
        }
        private void Button_ClickSave(object sender, RoutedEventArgs e)
        {
            setField(App.KEY_PORT, App.m_s_port,this.ltxtPort.Text);
            setField(App.KEY_PWD, App.m_s_sec_pwd,this.ltxtPwd.Password);
            setField(App.KEY_SERVER,App.m_s_server,this.ltxtServer.Text);
            setField(App.KEY_USER,App.m_s_sec_user,this.ltxtUser.Text);
            setField(App.KEY_SVCNAME,App.m_s_admin_svcname,this.ltxtSvcName.Text);
            setField(App.KEY_SCHTIME,App.m_s_sch_time,this.ltxtSchedule.Text);
            setField(App.KEY_FOSCHTIME, App.m_s_sch_fotime, this.ltxtFailSchedule.Text);
            setField(App.KEY_SVCURI, App.m_s_svc_uri,this.ltxtHtURI.Text);
            setField(App.KEY_HTMETHOD, App.m_s_svc_htMethod, this.ltxtHtMethod.Text);
            setField(App.KEY_CERTSTOREID, App.m_s_sec_certstore, this.ltxtCertStore.Text);
            setField(App.KEY_CERTID,App.m_s_sec_certid, this.ltxtCertFile.Text);
            setField(App.KEY_CLIENTID,App.m_s_clientId, this.ltxtClName.Text);
            setField(App.KEY_VERSION,App.m_s_version, this.ltxtClVersion.Text);
            setField(App.KEY_APP_IN_MAP, App.m_s_appMapIn, this.ltxtInMapDir.Text);
            setField(App.KEY_APP_OUT_IMG, App.m_s_appImgOut, this.ltxtOutImgDir.Text);
            setField(App.INST_DIR, App.m_s_installDir, this.ltxtInstallDir.Text);
            setField(App.INST_DATA, App.m_s_installDataDir, this.ltxtDataDir.Text);
            setField(App.INST_DATAURI, App.m_s_installDataUri, this.ltxtDataUri.Text);
            setField(App.KEY_MAXTHREADS, App.m_s_workerThreadCount, this.ltxtThreadCount.Text);
            System.Windows.MessageBox.Show("Configuration Saved", "Status", System.Windows.MessageBoxButton.OK);
            App.loadSettings();
            loadSettings();
        }

        private void Button_ClickRefresh(object sender, RoutedEventArgs e)
        {
            App.loadSettings();
            loadSettings();
        }
        private void Button_ClickSvcDeInstall(object sender, RoutedEventArgs e)
        {
            Button lob = (Button)sender;
           
            if (lob.Content.Equals("DeInstall"))
            {
                this.lsvcStatusBtn.Content = "...";
                if (LibInterface.GetServiceStatus(App.m_s_admin_svcname) == 4)
                {
                    lob.Content = "Stopping";
                    LibInterface.CmdStopService(App.m_s_admin_svcname);
                }
                System.Threading.Thread.Sleep(1000);
                lob.Content = "Removing";
                LibInterface.CmdRemoveService(App.m_s_admin_svcname);
                System.Threading.Thread.Sleep(500);
                loadSettings();
            }
        }

        private int openProcess(string args, string filename)
        {
            System.Diagnostics.Process p = new System.Diagnostics.Process();
            int id = -1;
            try
            {

                p.StartInfo.FileName = filename;
                p.StartInfo.Arguments = args;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.UseShellExecute = false;
                p.StartInfo.CreateNoWindow = true;
                p.Start();
                
                if (p.HasExited == false)
                {
                    id = p.Id;
                    p.WaitForExit();
                }
               
            }
            catch (Exception ex)
            {
                    MessageBox.Show(ex.ToString(), "Warning", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            return id;
        }
        public static ProgressNotification InitBoard()
        {
            ProgressNotification m_NotificationBoard;
            m_NotificationBoard = new ProgressNotification();
            m_NotificationBoard.initApp();
            m_NotificationBoard.Left = MainWindow.m_mainWindow.Left + MainWindow.m_mainWindow.Width * 2 / 5;
            m_NotificationBoard.Top = MainWindow.m_mainWindow.Top + MainWindow.m_mainWindow.Height * 2 / 5;
            m_NotificationBoard.Show();
            return m_NotificationBoard;
        }
        public static void CloseBoard(ProgressNotification lob)
        {
            if (lob != null)
            {
                lob.shutDown();
            }
        }
        private void Button_ClickRunOnceTest(object sender, RoutedEventArgs e)
        {
            
            Button lob = (Button)sender;
            if (lob.Content.Equals("RunOnce"))
            {
                ProgressNotification lobProg=InitBoard();
                this.Cursor = Cursors.Wait;
                lob.Content = "Running";
                openProcess("-r unittest -name "+App.m_s_admin_svcname,App.m_s_installDir+"\\bin\\cris.exe");
                this.Cursor = Cursors.Arrow;
                lob.Content = "RunOnce";
                CloseBoard(lobProg);
                App.loadSettings();
                loadSettings();
            }
        }
        private void Button_ClickSvcStatus(object sender, RoutedEventArgs e)
        {
            Button lob = (Button)sender;
            int istatus = 0;
            if (lob.Content.Equals("Start"))
            {
                lob.Content = "Starting";
                istatus = LibInterface.CmdStartService(App.m_s_admin_svcname);
                System.Threading.Thread.Sleep(1500);
            }
            else
            if (lob.Content.Equals("Stop"))
            {
                lob.Content = "Stopping";
                istatus =LibInterface.CmdStopService(App.m_s_admin_svcname);
                System.Threading.Thread.Sleep(1500);
            }
            else
            if (lob.Content.Equals("Install") || lob.Content.Equals("Failed"))
            {
                 istatus=LibInterface.CmdInstallServiceEx(true, App.m_s_installDir + "bin\\cris.exe", App.m_s_admin_svcname, App.m_s_admin_svcname + " " + App.m_s_version, this.ltxtAdmin.Text, this.ltxtAdminPwd.Password, 2);
                if(istatus<0)
                {
                    MessageBox.Show("FAILED:The user does not have permission.");
                }
                else
                    MessageBox.Show("Service created");
            }
            this.loadSettings();

        }

    }
}
