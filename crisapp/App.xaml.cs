using System.Windows;
namespace crisapp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    ///
   
    public partial class App : Application
    {
        public static  string m_version = "1.1";
        private static System.Threading.Mutex m_mutex = null;
        public static string m_s_port;
        public static string m_s_server;
        public static string m_s_sec_user;
        public static string m_s_sec_pwd;
        public static string m_s_sec_certid;
        public static string m_s_sec_certstore;
        public static string m_s_sch_time;
        public static string m_s_sch_fotime;
        public static string m_s_admin_svcname;
        public static string m_s_svc_uri;
        public static string m_s_svc_htMethod;
        public static string m_s_version;
        public static string m_s_clientId;
        public static string m_s_appConfig;
        public static string m_s_installDir;
        public static string m_s_installDataDir;
        public static string m_s_installDataUri;
        public static string m_s_appMapIn;
        public static string m_s_appImgOut;
        public static string m_s_statusFile;
        public static string m_s_workerThreadCount;
        public const string KEY_STATUSFILE = "admin_svcstatus";
        public const string INST_DIR  = "installDir";
        public const string INST_DATA = "installData";
        public const string INST_DATAURI = "installDataUri";
        public const string KEY_SERVER  = "server";
        public const string KEY_USER    = "sec_user";
        public const string KEY_PORT    = "port";
        public const string KEY_PWD     = "sec_pwd";
        public const string KEY_CERTID  = "sec_certid";
        public const string KEY_CERTSTOREID = "sec_certstore";
        public const string KEY_SCHTIME     = "sch_time";
        public const string KEY_FOSCHTIME     = "sch_failover";
        public const string KEY_SVCNAME     = "admin_svcname";
        public const string KEY_HTMETHOD    = "svc_htMethod";
        public const string KEY_SVCURI      = "svc_uri";
        public const string KEY_VERSION     = "version";
        public const string KEY_CLIENTID    = "clientId";
        public const string APP_NAME        = "cris";
        public const string KEY_APP_IN_MAP = "appInDir";
        public const string KEY_APP_OUT_IMG = "appOutDir";
        public const string KEY_MAXTHREADS="max_workers";
        public const string m_stConfigFile = "..\\data\\cris.ncfg";
        private static System.Collections.Generic.List<string> m_s_obFileDeleteList;
        private static object m_obLock;
        public App()
        {
            m_s_obFileDeleteList = new System.Collections.Generic.List<string>();
            m_obLock = new object();
        }
        public static void addToDeleteList(string lst)
        {
            lock(m_obLock)
            {
                m_s_obFileDeleteList.Add(lst);
            }
        }
        public static void removeFromDeleteList(string lst)
        {
            lock (m_obLock)
            {
                m_s_obFileDeleteList.Remove(lst);
            }
        }
        public static void purgeOpenedFiles()
        {
            lock (m_obLock)
            {
                string[] strList = m_s_obFileDeleteList.ToArray();
                for(int i=0;i< strList.Length;i++)
                {
                    try
                    {
                        if (System.IO.File.Exists(strList[i]))
                        {
                            System.IO.File.Delete(strList[i]);
                        }
                        m_s_obFileDeleteList.RemoveAt(i);

                    }
                    catch(System.Exception)
                    {
                        continue;
                    }
                }
               
            }

        }
        public static int loadSettings()
        {
            int iret = 0;
            System.Text.StringBuilder lob = new System.Text.StringBuilder(512);
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_SERVER, "", lob, 512, m_s_appConfig);
            m_s_server = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_PORT, "", lob, 512, m_s_appConfig);
            m_s_port = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_USER, "", lob, 512, m_s_appConfig);
            m_s_sec_user = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_PWD, "", lob, 512, m_s_appConfig);
            m_s_sec_pwd = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_CERTID, "", lob, 512, m_s_appConfig);
            m_s_sec_certid = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_CERTSTOREID, "", lob, 512, m_s_appConfig);
            m_s_sec_certstore = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_SCHTIME, "", lob, 512, m_s_appConfig);
            m_s_sch_time = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_FOSCHTIME, "", lob, 512, m_s_appConfig);
            m_s_sch_fotime = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_SVCNAME, "", lob, 512, m_s_appConfig);
            m_s_admin_svcname = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_SVCURI, "", lob, 512, m_s_appConfig);
            m_s_svc_uri = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_HTMETHOD, "", lob, 512, m_s_appConfig);
            m_s_svc_htMethod = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_VERSION, "", lob, 512, m_s_appConfig);
            m_s_version = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_CLIENTID, "", lob, 512, m_s_appConfig);
            m_s_clientId = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, INST_DIR, "", lob, 512, m_s_appConfig);
            m_s_installDir = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, INST_DATA, "", lob, 512, m_s_appConfig);
            m_s_installDataDir = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, INST_DATAURI, "", lob, 512, m_s_appConfig);
            m_s_installDataUri = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_STATUSFILE, "", lob, 512, m_s_appConfig);
            m_s_statusFile = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_APP_IN_MAP, "", lob, 512, m_s_appConfig);
            m_s_appMapIn = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_APP_OUT_IMG, "", lob, 512, m_s_appConfig);
            m_s_appImgOut = lob.ToString();
            LibInterface.GetPrivateProfileString(APP_NAME, KEY_MAXTHREADS, "", lob, 6, m_s_appConfig);
            m_s_workerThreadCount= lob.ToString();
            return iret;
        }
        protected override void OnStartup(StartupEventArgs le)
        {
            string lappName = System.AppDomain.CurrentDomain.FriendlyName;
            bool lbocreatedNew;
            m_mutex = new System.Threading.Mutex(true, lappName, out lbocreatedNew);
            if (!lbocreatedNew)
            {
                Application.Current.Shutdown();
            }
            m_s_appConfig = App.m_stConfigFile;
            loadSettings();
        }

        public bool DoHandle { get; set; }
        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            if (this.DoHandle)
            {
                //Handling the exception within the UnhandledExcpeiton handler.
                MessageBox.Show(e.Exception.Message, "Exception Caught", MessageBoxButton.OK, MessageBoxImage.Error);
                e.Handled = true;
            }
            else
            {
                //If you do not set e.Handled to true, the application will close due to crash.
                MessageBox.Show(e.Exception.Message, "Uncaught Exception");
                e.Handled = false;
            }
        }

    }

    
}
