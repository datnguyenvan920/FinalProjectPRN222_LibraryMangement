using SharedDTO.Server_ClientDTO;
using SharedDTO.TransferDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LibraryDesktopApp
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        // Get the shared ClientInit instance from application properties
        private ClientInit clientInit => (ClientInit)Application.Current.Properties["ClientInit"]!;

        public Login()
        {
            InitializeComponent();
        }

        private void btn_Login_Click(object sender, RoutedEventArgs e)
        {
            if (!clientInit.IsConnected)
            {
                MessageBox.Show("Not connected to server. Please restart the application.", "Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;


            this.IsEnabled = false;

            UserDTO user = new UserDTO
            {
                Username = username,
                PasswordHash = password
            };
            RequestDTO requestMessage = new RequestDTO
            {
                Action = RequestAction.DTA_Login.ToString(),
                Payload = JsonSerializer.Serialize(user)
            };

            clientInit.SendRequestAsync(requestMessage).ContinueWith(responseTask =>
            {
                string? response = responseTask.Result;
                if (response != null)
                {
                    try
                    {
                        UserDTO? loggeduser = JsonSerializer.Deserialize<UserDTO>(response);
                        if (loggeduser != null )
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                Application.Current.Properties["LoggedUser"] = loggeduser;
                                Application.Current.Properties["LoginTime"] = DateTime.Now;
                                LibraryMainMenu mainMenu = new LibraryMainMenu();
                                mainMenu.Show();
                                this.Close();
                            });
                        }
                        else
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                this.IsEnabled = true;
                                MessageBox.Show("Login failed. Username Or Password Incorrect.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            this.IsEnabled = true;
                            MessageBox.Show($"Login failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        });
                    }
                }
                else
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        this.IsEnabled = true;
                        MessageBox.Show("Login failed. Please check your credentials and try again.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    });
                }
            });

        }

        private void btn_Register_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_Forgot_Pass_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
