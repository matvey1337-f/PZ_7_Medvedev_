using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;
using _2_wpf_medvedev_.Models;
using _2_wpf_medvedev_.Services;
using Hash = _2_wpf_medvedev_.Services.Hash;

namespace _2_wpf_medvedev_.Pages
{
    public partial class Autho : Page
    {
        int click = 0;
        DispatcherTimer timer;
        int secondsLeft = 0;

        public Autho()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            CheckPersistentLockout();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            if (secondsLeft > 0)
            {
                tblTimer.Text = $"Превышено число попыток. Повторный ввод доступен через: {secondsLeft} сек.";
                tblTimer.Visibility = Visibility.Visible;
            }
            else
            {
                timer.Stop();
                UnlockInterface();
            }
        }

        private void CheckPersistentLockout()
        {
            if (Properties.Settings.Default.LockoutEndTime > DateTime.Now)
            {
                TimeSpan remaining = Properties.Settings.Default.LockoutEndTime - DateTime.Now;
                secondsLeft = (int)Math.Ceiling(remaining.TotalSeconds);
                LockInterface();
                timer.Start();
            }
        }

        private void LockInterface()
        {
            txtLogin.IsEnabled = false;
            txtPassword.IsEnabled = false;
            txtPasswordVisible.IsEnabled = false;
            chkShowPassword.IsEnabled = false;
            btnEnter.IsEnabled = false;
            tblCaptcha.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
        }

        private void UnlockInterface()
        {
            txtLogin.IsEnabled = true;
            txtPassword.IsEnabled = true;
            txtPasswordVisible.IsEnabled = true;
            chkShowPassword.IsEnabled = true;
            btnEnter.IsEnabled = true;
            tblCaptcha.IsEnabled = true;
            tbCaptcha.IsEnabled = true;

            click = 0;
            tblTimer.Visibility = Visibility.Collapsed;

            Properties.Settings.Default.LockoutEndTime = DateTime.MinValue;
            Properties.Settings.Default.Save();
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            NavigationService.Navigate(new Client(null, "Гость"));
        }

        private void GenerateCapctcha()
        {
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;

            string capctchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = capctchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
            tbCaptcha.Clear();
        }

        private void ClearFields()
        {
            txtLogin.Clear();
            txtPassword.Clear();
            txtPasswordVisible.Clear();
            tbCaptcha.Clear();
            tblCaptcha.Text = "Капча:";
            tblCaptcha.Visibility = Visibility.Collapsed;
            tbCaptcha.Visibility = Visibility.Collapsed;
            click = 0;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled) return;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (chkShowPassword.IsChecked == true)
                password = txtPasswordVisible.Text.Trim();

            string passwordHash = Hash.HashPassword(password);

            bool isSuccess = false;
            string failReason = "";
            User currentUser = null;

            using (var context = new RullEntities())
            {
                currentUser = context.Users.FirstOrDefault(x => x.UserLogin == login && x.UserPassword == passwordHash);

                if (currentUser != null && (click == 0 || tbCaptcha.Text == tblCaptcha.Text))
                {
                    isSuccess = true;
                }
                else
                {
                    failReason = (currentUser == null) ? "Неверный логин или пароль" : "Неверно введена капча";
                }

                var history = new LoginHistory
                {
                    UserLogin = login,
                    AttemptTime = DateTime.Now,
                    IsSuccess = isSuccess,
                    FailReason = isSuccess ? null : failReason
                };
                context.LoginHistories.Add(history);
                context.SaveChanges();

                if (isSuccess)
                {
                    MessageBox.Show("Вы вошли под: " + currentUser.RoleName);
                    ClearFields();
                    LoadPage(currentUser.RoleName, currentUser);
                }
                else
                {
                    click++;
                    string attemptsMsg = "";

                    if (click == 1)
                    {
                        GenerateCapctcha();
                        attemptsMsg = "\nОсталось попыток: 2";
                    }
                    else if (click == 2)
                    {
                        GenerateCapctcha();
                        attemptsMsg = "\nОсталось попыток: 1";
                    }
                    else if (click >= 3)
                    {
                        secondsLeft = 30;
                        LockInterface();
                        timer.Start();
                        attemptsMsg = "\nПревышено число попыток. Блокировка на 30 секунд.";

                        Properties.Settings.Default.LockoutEndTime = DateTime.Now.AddSeconds(30);
                        Properties.Settings.Default.Save();
                    }

                    MessageBox.Show($"Ошибка: {failReason}{attemptsMsg}");

                    txtPassword.Clear();
                    txtPasswordVisible.Clear();
                    tbCaptcha.Clear();
                }
            }
        }

        private void LoadPage(string _role, User user)
        {
            if (_role == "Клиент")
            {
                NavigationService.Navigate(new Client(user, _role));
            }
        }

        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            txtPasswordVisible.Text = txtPassword.Password;
            txtPasswordVisible.Visibility = Visibility.Visible;
            txtPassword.Visibility = Visibility.Collapsed;
        }

        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            txtPassword.Password = txtPasswordVisible.Text;
            txtPassword.Visibility = Visibility.Visible;
            txtPasswordVisible.Visibility = Visibility.Collapsed;
        }
    }
}