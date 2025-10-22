using System;
using System.Windows.Forms;
using OfficeOpenXml;
using PdfSharp.Fonts;

namespace SinavSistem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            
            GlobalFontSettings.FontResolver = new PdfFontResolver();

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
