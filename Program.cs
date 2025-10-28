using System;
using System.Windows.Forms;

namespace Baitaptuan3_cau2
{
    internal static class Program
    {
        /// <summary>
        /// Điểm bắt đầu chương trình
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
