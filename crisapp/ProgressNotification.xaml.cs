using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Shapes;

namespace crisapp
{
    /// <summary>
    /// Interaction logic for ProgressNotification.xaml
    /// </summary>
    public partial class ProgressNotification : Window
    {
        int m_value = 0;
        int m_var = 0;
        System.Windows.Threading.DispatcherTimer m_dispatcher;
        Object m_lock = new object();
        public ProgressNotification()
        {
            InitializeComponent();
            m_dispatcher = new System.Windows.Threading.DispatcherTimer();
           
        }
        public void initApp()
        {
            m_dispatcher.Interval = new TimeSpan(0, 0, 0, 0, 200);
            m_dispatcher.Tick += timer_Action;
            m_dispatcher.Start();
            tbStatus.Text = "Downloading & Processing... ";
          
        }
        private void timer_Action(object sender, EventArgs e)
        {
            tbStatus.Text = "Loaded ";
            lock (m_lock)
            {
                pbLoad.Value = m_var * 10 ;
                if (pbLoad.Value >= 100)
                {
                    m_var = 0;
                    m_dispatcher.Stop();
                    Close();
                }
                else
                    m_var+=4;
            }
          
        }
        public void UpdateProgress(int percentage)
        {
            lock (m_lock)
            {
                m_value = percentage;

            }
        }
        public void shutDown()
        {
           
        }

        public void Window_ContentRendered(object sender, EventArgs e)
        {
          

        }

    }
}
