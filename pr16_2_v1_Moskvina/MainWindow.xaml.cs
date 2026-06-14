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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace pr16_v1_Moskvina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        private StudentView studentBeingEdited = null;
        public List<StudentView> students = new List<StudentView>();
        public MainWindow()
        {
            InitializeComponent();
            UpdateDataGrid();
        }
        public class StudentView
        {
            public string LastName { get; set; }
            public string Group { get; set; }
            public string Specialty { get; set; }
            public string Pred { get; set; }
            public string Grade { get; set; }
        }
        private void UpdateDataGrid()
        {
            List<StudentView> displayList = new List<StudentView>(students);

            
            if (cmbFilter.SelectedIndex == 1)
                displayList = displayList.Where(s => s.Group == "ПР-21").ToList();
            else if (cmbFilter.SelectedIndex == 2)
                displayList = displayList.Where(s => s.Group == "ПР-22").ToList();
            else if (cmbFilter.SelectedIndex == 3)
                displayList = displayList.Where(s => s.Group == "ПР-23").ToList();

            
            if (cmbSort.SelectedIndex == 1)
                displayList = displayList.OrderBy(s => s.LastName).ToList();
            else if (cmbSort.SelectedIndex == 2)
                displayList = displayList.OrderBy(s => s.Group).ToList();

            
            dgStudents.ItemsSource = displayList;
            txtStatus.Text = $"Всего студентов: {displayList.Count}";
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtinput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Введите фамилию студента!");
                return;
            }

            if (!char.IsUpper(input[0]))
            {
                MessageBox.Show("Фамилия должна начинаться с заглавной буквы!");
                txtinput.Clear();
                return;
            }

            if (students.Any(s => s.LastName == input))
            {
                MessageBox.Show($"Фамилия '{input}' уже существует в списке!");
                txtinput.Clear();
                return;
            }

            string group = (cmbGroup.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ПР-21";
            string specialty = (cmbSpecialty.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Программирование";
            string pred = (cmbPred.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ПТПМ";
            string grade = (cmbGrade.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "5";

            students.Add(new StudentView
            {
                LastName = input,
                Group = group,
                Specialty = specialty,
                Pred = pred,
                Grade = grade
            });

            UpdateDataGrid();
            txtinput.Clear();

            MessageBox.Show($"Студент {input} успешно добавлен!");
        }
        private void Delete_lst(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem is StudentView selectedStudent)
            {
                MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить студента {selectedStudent.LastName}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    students.Remove(selectedStudent);
                    UpdateDataGrid();
                    MessageBox.Show($"Студент {selectedStudent.LastName} удален!");

                    if (studentBeingEdited == selectedStudent)
                    {
                        studentBeingEdited = null;
                        editStatusLabel.Content = "Выберите студента из таблицы для редактирования";
                        editStatusLabel.Foreground = Brushes.Gray;
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления!");
            }
        }
        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }
        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgStudents.SelectedItem is StudentView selectedStudent)
            {
                studentBeingEdited = selectedStudent;
                editNameBox.Text = selectedStudent.LastName;

                var groupItem = editGroupBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == selectedStudent.Group);
                if (groupItem != null)
                    editGroupBox.SelectedItem = groupItem;

                var specialtyItem = editSpecialtyBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == selectedStudent.Specialty);
                if (specialtyItem != null)
                    editSpecialtyBox.SelectedItem = specialtyItem;

                var predItem = editItemBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == selectedStudent.Pred);
                if (predItem != null)
                    editItemBox.SelectedItem = predItem;

                var gradeItem = editGradeBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == selectedStudent.Grade);
                if (gradeItem != null)
                    editGradeBox.SelectedItem = gradeItem;

                editStatusLabel.Content = "Редактирование студента: " + selectedStudent.LastName;
                editStatusLabel.Foreground = Brushes.Blue;
            }
            else
            {
                if (studentBeingEdited == null)
                {
                    editStatusLabel.Content = "Выберите студента из таблицы для редактирования";
                    editStatusLabel.Foreground = Brushes.Gray;
                }
            }
        }
        private void saveEdit_Click(object sender, RoutedEventArgs e)
        {
            if (studentBeingEdited == null)
            {
                MessageBox.Show("Сначала выберите студента для редактирования!");
                return;
            }

            string newName = editNameBox.Text.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Фамилия не может быть пустой!");
                return;
            }

            if (!char.IsUpper(newName[0]))
            {
                MessageBox.Show("Фамилия должна начинаться с заглавной буквы!");
                return;
            }

            if (students.Any(s => s.LastName == newName) && studentBeingEdited.LastName != newName)
            {
                MessageBox.Show($"Фамилия '{newName}' уже существует в списке!");
                return;
            }

            string newGroup = (editGroupBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ПР21";
            string newSpecialty = (editSpecialtyBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Программирование";
            string newItem = (editItemBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ПТПМ";
            string newGrade = (editGradeBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "5";
            
            studentBeingEdited.LastName = newName;
            studentBeingEdited.Group = newGroup;
            studentBeingEdited.Specialty = newSpecialty;
            studentBeingEdited.Pred = newItem;
            studentBeingEdited.Grade = newGrade;

            UpdateDataGrid();

            editStatusLabel.Content = "Изменения сохранены для студента: " + newName;
            editStatusLabel.Foreground = Brushes.Green;

            MessageBox.Show($"Изменения для студента {newName} успешно сохранены!");
        }
        private void cancelEdit_Click(object sender, RoutedEventArgs e)
        {
            if (studentBeingEdited != null)
            {
                editNameBox.Text = studentBeingEdited.LastName;

                var groupItem = editGroupBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == studentBeingEdited.Group);
                if (groupItem != null) editGroupBox.SelectedItem = groupItem;

                var specialtyItem = editSpecialtyBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == studentBeingEdited.Specialty);
                if (specialtyItem != null) editSpecialtyBox.SelectedItem = specialtyItem;

                var predItem = editItemBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == studentBeingEdited.Pred);
                if (predItem != null) editItemBox.SelectedItem = predItem;

                var gradeItem = editGradeBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => item.Content.ToString() == studentBeingEdited.Grade);
                if (gradeItem != null) editGradeBox.SelectedItem = gradeItem;

                editStatusLabel.Content = "Редактирование отменено для студента: " + studentBeingEdited.LastName;
                editStatusLabel.Foreground = Brushes.Orange;

                MessageBox.Show("Редактирование отменено");
            }
            else
            {
                editNameBox.Text = "";
                editGroupBox.SelectedIndex = 0;
                editSpecialtyBox.SelectedIndex = 0;
                editItemBox.SelectedIndex = 0;
                editGradeBox.SelectedIndex = 0;
                editStatusLabel.Content = "Редактирование отменено";
                editStatusLabel.Foreground = Brushes.Gray;
            }
        }
    }
}
