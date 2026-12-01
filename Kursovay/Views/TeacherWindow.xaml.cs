using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Kursovay.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursovay.Views
{
    /// <summary>
    /// окно преподавателя, позволяет просматривать расписание и выставлять оценки
    /// </summary>
    public partial class TeacherWindow : Window
    {
        private readonly DrivingSchoolDbContext _context;
        private readonly int _instructorId;

        public TeacherWindow(int instructorId)
        {
            InitializeComponent();
            _context = new DrivingSchoolDbContext();
            _instructorId = instructorId;
            LoadData();
        }

        /// <summary>
        /// загружает расписание и список студентов из БД
        /// </summary>
        private void LoadData()
        {
            var instructor = _context.Instructors.Find(_instructorId);
            if (instructor != null)
            {
                TxtWelcome.Text = $"Расписание: {instructor.FullName}";
            }

            GridLessons.ItemsSource = _context.Lessons
                .Include(l => l.Group)
                .Include(l => l.Car)
                .Where(l => l.InstructorId == _instructorId)
                .ToList();

            CmbStudent.ItemsSource = _context.Students.ToList();
        }

        /// <summary>
        /// переключает поля ввода в зависимости от выбранного типа экзамена
        /// </summary>
        private void CmbExamType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TxtGrade == null || CmbPracticeResult == null) return;

            if (CmbExamType.SelectedItem is ComboBoxItem item)
            {
                if (item.Content.ToString() == "Теория")
                {
                    TxtGrade.Visibility = Visibility.Visible;
                    CmbPracticeResult.Visibility = Visibility.Collapsed;
                }
                else
                {
                    TxtGrade.Visibility = Visibility.Collapsed;
                    CmbPracticeResult.Visibility = Visibility.Visible;
                    CmbPracticeResult.SelectedIndex = 0; 
                }
            }
        }

        /// <summary>
        /// сохраняет оценку за экзамен в БД
        /// </summary>
        private void BtnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            if (CmbStudent.SelectedItem is not Student student || CmbExamType.SelectedItem is not ComboBoxItem typeItem)
            {
                MessageBox.Show("Выберите студента и тип экзамена!");
                return;
            }

            string examType = typeItem.Content.ToString();
            int gradeToSave = 0;
            string displayResult = "";

            if (examType == "Теория")
            {
                if (!int.TryParse(TxtGrade.Text, out int theoryGrade) || theoryGrade < 0 || theoryGrade > 20)
                {
                    MessageBox.Show("Для теории введите баллы от 0 до 20!");
                    return;
                }

                gradeToSave = theoryGrade;
                displayResult = theoryGrade >= 19 ? "Сдан" : "Не сдан";
            }
            else 
            {
                if (CmbPracticeResult.SelectedItem is not ComboBoxItem resultItem)
                {
                    MessageBox.Show("Выберите результат практики!");
                    return;
                }

                string practiceResult = resultItem.Content.ToString();
                gradeToSave = practiceResult == "Сдал" ? 1 : 0; // В БД пишем 1 или 0
                displayResult = practiceResult;
            }

            try
            {
                var exam = new Exam
                {
                    StudentId = student.Id,
                    InstructorId = _instructorId,
                    Type = examType,
                    Grade = gradeToSave, 
                    Date = DateTime.Now
                };

                _context.Exams.Add(exam);
                _context.SaveChanges();

                MessageBox.Show($"Экзамен сохранен!\nРезультат: {displayResult}");
                TxtGrade.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.InnerException?.Message ?? ex.Message}",
                                "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// возврат на окно авторизации
        /// </summary>
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}