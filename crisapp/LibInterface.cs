using System;

using System.Runtime.InteropServices;
using System.Text;
namespace crisapp

{
    public class LibInterface
    {
        [DllImport("kernel32", SetLastError = true)]
        public static extern long WritePrivateProfileString(string section,
           string key, string val, string filePath);
        [DllImport("kernel32", SetLastError = true)]
        public static extern int GetPrivateProfileString(string section,
                string key, string def, StringBuilder retVal,
           int size, string filePath);
        public LibInterface()
        {

        }

        [DllImport("crislib.dll")]
        public static extern int getVoucherInvoices(string user, string pwd, string startDate, string endDate, StringBuilder lmetaFile);

        [DllImport("crislib.dll")]
        public static extern int getReceipts(string user, string pwd, string reportId, string voucherId, StringBuilder loutreportFile);

        [DllImport("crisadmin.dll")]
        public static extern int GetServiceStatus(string servicename);

        [DllImport("crisadmin.dll")]

        public static extern int CmdStartService(string servicename);

        [DllImport("crisadmin.dll")]

        public static extern int CmdStopService(string servicename);

        [DllImport("crisadmin.dll")]

        public static extern int CmdRemoveService(string servicename);

        [DllImport("crisadmin.dll")]

        public static extern int CmdInstallServiceEx(bool boUser,string programPath,string serviceName,string description,string adminuser,string adminpassword,int startType);




    }
}
