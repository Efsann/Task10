using System;
using System.Configuration;
using System.Windows.Forms;
namespace LibraryApp.UI {
 static class Program {
  [STAThread] static void Main() {
   Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
   Application.Run(new MainForm(ConfigurationManager.ConnectionStrings["AppDb"].ConnectionString));
  }
 }
}
