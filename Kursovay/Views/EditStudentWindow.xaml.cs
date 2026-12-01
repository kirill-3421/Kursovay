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
    /// Окно для редактирования ФИО ученика.
    /// </summary>
    public partial class EditStudentWindow : Window
    {
        /// <summary>
        /// Новое ФИО, которое ввел пользователь (будет доступно после закрытия окна).
        /// </summary>
        public string NewFullName { get; private set; }

        public EditStudentWindow(string currentName)
        {
            InitializeComponent();
            TxtNewFullName.Text = currentName;
            TxtNewFullName.Focus();
            TxtNewFullName.SelectAll();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewFullName.Text))
            {
                MessageBox.Show("ФИО не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewFullName = TxtNewFullName.Text.Trim();
            this.DialogResult = true; 
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
