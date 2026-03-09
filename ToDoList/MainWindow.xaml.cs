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
        public ObservableCollection<ToDoItem> items;
        string connString = "server=localhost;port=3306;Database=TodoList;user=root;password=32Ph@mculang;";
        MySqlConnection conn;

        public MainWindow()
        {
            items = new ObservableCollection<ToDoItem>();
            conn = new MySqlConnection(connString);
            InitializeComponent();
            DisplayItem();
        }

        public void DisplayItem()
        {
            
            try
            {
                conn.Open();
                String query = "Select content From TodoItem";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new ToDoItem(reader.GetString("content")));
                    }
                }
            }catch(Exception e)
            {
                MessageBox.Show("Lỗi: " + e.ToString());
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
            try {
                conn.Open();
                string query = "Insert into TodoItem (content) Values (@content)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@content", s);
                items.Add(new ToDoItem(s));
                int result = cmd.ExecuteNonQuery();

                // Kiểm tra nếu có ít nhất 1 dòng được tác động
                if (result > 0)
                {
                    MessageBox.Show("Thêm dữ liệu thành công!");
                }
            }catch(Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
            

        }
    }
}