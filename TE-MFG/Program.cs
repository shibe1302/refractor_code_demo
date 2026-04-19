using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TE_MFG.Infrastructure;

namespace TE_MFG
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ConfigProviderFactory.Mode = ConfigMode.Json;
            Application.Run(new TE_MFG());
            //Application.Run(new TE_DialogWindow());
        }
    }
}
