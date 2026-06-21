using System.Windows;
using WpfApp1.Classes;

namespace WpfApp1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Globals.dataProvider = new DBDataProvider();
        }
    }
}
