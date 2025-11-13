using SharedDTO.Server_ClientDTO;
using System;
using System.Collections.Generic;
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

namespace LibraryDesktopApp.Controls    
{
    /// <summary>
    /// Interaction logic for Sidebar.xaml
    /// </summary>
    public partial class Sidebar : UserControl
    {
        private UserDTO? currentUser;

        public Sidebar()
        {
            InitializeComponent();
            currentUser = Application.Current.Properties["LoggedUser"] as UserDTO ?? null;
            
            if (currentUser != null)
            {
                txtcurrent_user.Text = currentUser.FullName;
            }
            else
            {
                txtcurrent_user.Text = "Unknown User";
            }
        }
    }
}
