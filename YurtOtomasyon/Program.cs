
using System;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FormGiris giris = new FormGiris())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            Application.Run(new FormPanel());
        }
    }
}