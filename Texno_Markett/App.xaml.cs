using System.Configuration;
using System.Data;
using System.Windows;
using Texno_Markett.Models;

namespace Texno_Markett
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
        
    {
        private static TecnoMarket34Context _context;
    
    public static TecnoMarket34Context GetContext()
        {
            if (_context == null)
            {
                _context = new TecnoMarket34Context();
            }
            return _context;
        }



    }

}
