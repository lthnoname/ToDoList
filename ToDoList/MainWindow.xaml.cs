using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;

namespace ToDoList
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<ToDoItem> items { get; set; }
        string connString = "server=localhost;port=3306;Database=TodoList;user=root;password=32Ph@mculang;";
        MySqlConnection conn;

        public MainWindow()
        {
            items = new ObservableCollection<ToDoItem>();
            conn = new MySqlConnection(connString);
            InitializeComponent();
            this.DataContext = this;
            DisplayItem();
        }

        public void DisplayItem()
        {

            try
            {
                using (MySqlConnection tempConn = new MySqlConnection(connString)) // Dùng biến cục bộ và using
                {
                    tempConn.Open();
                    string query = "Select content From TodoItem";
                    MySqlCommand cmd = new MySqlCommand(query, tempConn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new ToDoItem(reader.GetString("content")));
                        }
                    }
                } // Tự động đóng kết nối khi kết thúc khối using
            }
            catch (Exception e)
            {
                MessageBox.Show("Lỗi: " + e.Message);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            string s = this.Inputtb.Text;
            if (string.IsNullOrWhiteSpace(s)) return;

            try
            {
                using (MySqlConnection tempConn = new MySqlConnection(connString))
                {
                    tempConn.Open();
                    string query = "Insert into TodoItem (content) Values (@content)";
                    MySqlCommand cmd = new MySqlCommand(query, tempConn);
                    cmd.Parameters.AddWithValue("@content", s);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        items.Add(new ToDoItem(s)); // Cập nhật UI
                        Inputtb.Text = ""; // Xóa nội dung sau khi thêm
                        MessageBox.Show("Thêm dữ liệu thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }
    }
}