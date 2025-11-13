using SharedDTO.Server_ClientDTO;
using SharedDTO.TransferDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        private ClientInit clientInit => (ClientInit)Application.Current.Properties["ClientInit"]!;
        public Register()
        {
            InitializeComponent();
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
        private void btn_Register_Click(object sender, RoutedEventArgs e)
        {
            if (!clientInit.IsConnected)
            {
                MessageBox.Show("Not connected to server. Please restart the application.", "Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                clientInit.InitializeConnection();
                return;
            }

            string fullname = FullnameTextBox.Text;
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            string email = EmailTextBox.Text;

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsValidCredentials(fullname, username, password))
            {
                MessageBox.Show("Please enter valid credentials. No null & Password must be at least 6 characters long.", "Invalid Credentials", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            this.IsEnabled = false;

            UserDTO userDTO = new UserDTO
            {
                FullName = fullname,
                Username = username,
                PasswordHash = password,
                Email = email
            };

            RequestDTO requestMessage = new RequestDTO
            {
                Action = RequestAction.DTA_Register.ToString(),
                Payload = System.Text.Json.JsonSerializer.Serialize(userDTO)
            };

            clientInit.SendRequestAsync(requestMessage).ContinueWith(responseTask =>
            {
                string? response = responseTask.Result;
                if (response != null)
                {
                    try
                    {
                        UserDTO? registereduser = JsonSerializer.Deserialize<UserDTO>(response);
                        if (registereduser != null)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                Application.Current.Properties["LoggedUser"] = registereduser;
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
                                MessageBox.Show("Register failed.", "Register Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            this.IsEnabled = true;
                            MessageBox.Show($"Register failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        });
                    }
                }
                else
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        this.IsEnabled = true;
                        MessageBox.Show("Register failed. Please check your credentials and try again.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    });
                }
            });
        }

        private void btn_Back_to_login_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            Login loginWindow = new Login();
            loginWindow.Show();
        }

        private bool IsValidCredentials(string fn, string un, string pw)
        {
            return !string.IsNullOrWhiteSpace(fn) &&
                   !string.IsNullOrWhiteSpace(un) &&
                   !string.IsNullOrWhiteSpace(pw) &&
                   pw.Length >= 6;
        }
    }
}
