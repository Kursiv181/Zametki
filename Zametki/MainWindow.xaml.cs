using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ToDoList
{
    // Реализуем INotifyPropertyChanged для отслеживания изменений свойств
    public class TaskItem : INotifyPropertyChanged
    {
        private string _taskName;
        private bool _isDone;

        public string TaskName
        {
            get => _taskName;
            set { _taskName = value; OnPropertyChanged("TaskName"); }
        }

        public bool IsDone
        {
            get => _isDone;
            set { _isDone = value; OnPropertyChanged("IsDone"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TaskItem(string name)
        {
            TaskName = name;
            IsDone = false;
        }
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> _tasks;

        public MainWindow()
        {
            InitializeComponent();

            _tasks = new ObservableCollection<TaskItem>
            {
                new TaskItem("Item 1"),
                new TaskItem("Item 2"),
                new TaskItem("Item 3"),
                new TaskItem("Item 4"),
            };

            TaskListBox.ItemsSource = _tasks;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            string text = TaskInput.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Введите название задачи.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _tasks.Add(new TaskItem(text));
            TaskInput.Clear();
            TaskInput.Focus();
        }

        private void TaskInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AddTask_Click(sender, e);
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is TaskItem selected)
            {
                _tasks.Remove(selected);
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ClearList_Click(object sender, RoutedEventArgs e)
        {
            if (_tasks.Count == 0) return;

            var result = MessageBox.Show("Вы уверены, что хотите очистить весь список?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                _tasks.Clear();
        }

        private void MarkDone_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is TaskItem selected)
            {
                // Теперь INotifyPropertyChanged автоматически обновит UI
                selected.IsDone = !selected.IsDone;
            }
            else
            {
                MessageBox.Show("Выберите задачу для отметки.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SortTasks_Click(object sender, RoutedEventArgs e)
        {
            var sorted = _tasks.OrderBy(t => t.TaskName).ToList();
            _tasks.Clear();
            foreach (var task in sorted)
                _tasks.Add(task);
        }
    }
}