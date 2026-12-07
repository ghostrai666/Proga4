using Shared;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Laba44
{
    public partial class MainForm : Form, IView
    {
        private BindingList<StudentEventArgs> _students = new BindingList<StudentEventArgs>();

        public event EventHandler<StudentEventArgs> EventStudentAddView = delegate { };
        public event EventHandler<StudentEventArgs> EventStudentDelView = delegate { };

        public MainForm()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            EventStudentAddView(this, new StudentEventArgs()
            {
                Name = txtName.Text,
                Speciality = txtSpeciality.Text,
                Group = txtGroup.Text
            });

            txtName.Clear();
            txtSpeciality.Clear();
            txtGroup.Clear();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtDeleteId.Text, out int id))
            {
                MessageBox.Show("ID должен быть числом");
                return;
            }

            EventStudentDelView(this, new StudentEventArgs() { Id = id });

            txtDeleteId.Clear();
        }

        public void LoadStudents(IList<StudentEventArgs> students)
        {
            _students = new BindingList<StudentEventArgs>(students.ToList());
            dgvStudents.DataSource = _students;

            dgvStudents.Columns["Id"].HeaderText = "ID";
            dgvStudents.Columns["Name"].HeaderText = "Имя";
            dgvStudents.Columns["Speciality"].HeaderText = "Направление";
            dgvStudents.Columns["Group"].HeaderText = "Группа";
        }

        public void AddStudent(StudentEventArgs student)
        {
            _students.Add(student);
        }

        public void DeleteStudent(StudentEventArgs student)
        {
            StudentEventArgs? found = _students.FirstOrDefault(s => s.Id == student.Id);
            if (found != null)
            {
                _students.Remove(found);
            }
        }
    }
}
