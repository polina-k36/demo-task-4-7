using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace testDemo.Views
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            RefreshData();
        }
        private string connString = "server=localhost;port=3306;database=de_shop_db;user=root;password=2007;";

        private int selectedId = -1;

        private void RefreshData()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connString))
                {
                    con.Open();
                    string sql = "select * from user;";

                     
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);


                    dgUsers.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is DataRowView row)
            {
                selectedId = Convert.ToInt32(row["id_user"]);
                tbUserLogin.Text = row["login"].ToString();
                tbUserPassword.Text = row["password"].ToString();
                cbUserRole.Text = row["role"].ToString();
                chbIsBlocked.IsChecked = Convert.ToBoolean(row["is_blocked"]);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbUserLogin.Text))
            {
                MessageBox.Show("Введите логин!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connString))
                {
                    con.Open();


                    string checkSql = $"select count(*) from user where login = '{tbUserLogin.Text}'";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, con);

                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Пользователь с указанным логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    int blocked = chbIsBlocked.IsChecked == true ? 1 : 0;
                    string sql = $"insert into user (login, password, role, is_blocked) VALUES ('{tbUserLogin.Text}', '{tbUserPassword.Text}', '{cbUserRole.Text}', {blocked})";
                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Пользователь успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }

        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите пользователя в таблице!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connString))
                {
                    con.Open();
                    int blocked = chbIsBlocked.IsChecked == true ? 1 : 0;
                    string sql = $"update user set login='{tbUserLogin.Text}', password='{tbUserPassword.Text}', role='{cbUserRole.Text}', is_blocked={blocked} where id_user={selectedId}";
                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные пользователя обновлены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshData();
            tbUserLogin.Clear();
            tbUserPassword.Clear();
            selectedId = -1;
        }
    }
}
