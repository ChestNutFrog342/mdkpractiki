using System.Windows;

namespace ToDoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                TasksListBox.Items.Add(TaskInput.Text);
                TaskInput.Clear(); 
            }
        }

      
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem != null)
            {
                TasksListBox.Items.Remove(TasksListBox.SelectedItem); 
            }
            else
            {
                MessageBox.Show("Сначала выберите задачу для удаления.");
            }
        }

      
        private void ClearTasks_Click(object sender, RoutedEventArgs e)
        {
            TasksListBox.Items.Clear(); // Полностью очищаем список
        }
    }
}