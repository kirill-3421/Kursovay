using Kursovay.Models;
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
using System.Windows.Shapes;

namespace Kursovay.Views
{
    /// <summary>
    /// карточка ученика, отображает личные данные и историю всех экзаменов
    /// </summary>
    public partial class StudentDetailsWindow : Window
    {
        public StudentDetailsWindow(Student student)
        {
            InitializeComponent();

            // заполнение личныч данных
            TxtFullName.Text = student.FullName;
            TxtDateOfBirth.Text = student.DateOfBith.ToShortDateString();
            TxtPhone.Text = student.Phone;
            TxtPassport.Text = student.PasportDetails;
            TxtGroupStatus.Text = $"{student.Group?.GroupNumber ?? "Нет группы"} | Статус: {student.Status}";

            // заполнение оценок
            GridStudentExams.ItemsSource = student.Exams
            .OrderByDescending(e => e.Date)
            .Select(e => new
            {
                Date = e.Date,
                Type = e.Type,
                ResultDisplay = e.Type == "Теория"
                    ? $"{e.Grade} из 20 ({(e.Grade >= 19 ? "Сдан" : "Не сдан")})"
                    : (e.Grade == 1 ? "Сдан" : "Не сдан"),
                InstructorName = e.Instructor?.FullName ?? "Не указан"
            })
            .ToList();
        }
    }
}
