using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace testDemo.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            GeneratePuzzle();
        }
        
        private string connString = "server=localhost;port=3306;database=de_shop_db;user=root;password=2007;";

        private int attempts = 0;
        private int clickCounter = 0;

        private List<int> correctOrder = new List<int> { 1, 2, 3, 4 };
        private Image lastClickImage = null;


        private void GeneratePuzzle()

        {
            ugPuzzle.Children.Clear(); 
            
            Random rnd = new Random();
            List<int> shuffled = correctOrder.OrderBy(x => rnd.Next()).ToList();

            foreach (int id in shuffled)
            {
                Image img = new Image(); 

                img.Source = new BitmapImage(new Uri($"/Resources/{id}.png", UriKind.Relative));
                img.Tag = id; 
                img.Stretch = Stretch.Fill;
                img.Margin = new Thickness(2);
                img.MouseDown += Image_Click;

                ugPuzzle.Children.Add(img);
            }
        }

        private void Image_Click(object sender, MouseButtonEventArgs e)
        {
            clickCounter++;
            Image clicked = sender as Image;
            if (clickCounter % 2 == 0)
            {
                int currentIndex = ugPuzzle.Children.IndexOf(clicked);
                int lastIndex = ugPuzzle.Children.IndexOf(lastClickImage);
                lastClickImage.Effect = null;
                if (currentIndex == lastIndex)
                {
                    return;
                }
                if (currentIndex > lastIndex)
                {
                    ugPuzzle.Children.RemoveAt(currentIndex);
                    ugPuzzle.Children.RemoveAt(lastIndex);
                    ugPuzzle.Children.Insert(lastIndex, clicked);
                    ugPuzzle.Children.Insert(currentIndex, lastClickImage);
                }
                else
                {
                    ugPuzzle.Children.RemoveAt(lastIndex);
                    ugPuzzle.Children.RemoveAt(currentIndex);

                    ugPuzzle.Children.Insert(currentIndex, lastClickImage);
                    ugPuzzle.Children.Insert(lastIndex, clicked);

                }
            } 
            else
            {
                lastClickImage = clicked;
                lastClickImage.Effect = new DropShadowEffect { BlurRadius = 3, Color = Colors.Black, Opacity = 0.6 };
            }
        }

        private bool IsPuzzleSolved()
        {
            for (int i = 0; i < ugPuzzle.Children.Count; i++)
            {
                Image img = (Image)ugPuzzle.Children[i];
                if ((int)img.Tag != correctOrder[i]) return false;
            }
            return true;
        }

        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrEmpty(tbLogin.Text) || string.IsNullOrEmpty(pbPassword.Password))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {

                using (MySqlConnection con = new MySqlConnection(connString))
                {
                    con.Open();

                    string sql = $"select role, is_blocked from user where login = '{tbLogin.Text}' and password = '{pbPassword.Password}'";
                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            bool isBlocked = reader.GetBoolean("is_blocked");

                            if (isBlocked)
                            {
                                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            if (!IsPuzzleSolved())
                            {

                                MessageBox.Show("Вы должны собрать пазл.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                                LoginFailedAction();
                                return;
                            }


                            string role = reader.GetString("role");

                            MessageBox.Show("Вы успешно авторизовались", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            attempts = 0;

                            if (role == "Администратор")
                            {
                                AdminWindow aw = new AdminWindow();
                                aw.Show();
                                this.Close();
                            }
                            MessageBox.Show("У вас нет доступа к панели администратора", "Права доступа", MessageBoxButton.OK, MessageBoxImage.Warning);

                        }
                        else
                        {
                            MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Stop);
                            LoginFailedAction();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoginFailedAction()
        {
            attempts++;
            GeneratePuzzle(); 
            if (attempts >= 3)
            {
                SetUserBlocked(tbLogin.Text);
                attempts = 0;
                MessageBox.Show("Слишком много попыток входа.\nВы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }


        private void SetUserBlocked(string login)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connString))
                {
                    con.Open();
                    string sql = $"update user set is_blocked = 1 where login = '{login}'";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { Console.WriteLine(ex); }
        }


    }
}
