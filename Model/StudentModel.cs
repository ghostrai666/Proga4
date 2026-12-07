using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class StudentModel : IModel
    {
        private readonly List<Student> _students = new List<Student>();
        private int _nextId = 1;

        public IReadOnlyList<Student> Students
        {
            get { return _students.ToList(); }
        }

        public event EventHandler<StudentEventArgs> EventStudentAddModel = delegate { };
        public event EventHandler<StudentEventArgs> EventStudentDelModel = delegate { };

        public void AddStudent(string name, string speciality, string group)
        {
            Student student = new Student()
            {
                Id = _nextId++,
                Name = name,
                Speciality = speciality,
                Group = group
            };
            _students.Add(student);

            EventStudentAddModel(this, ToArgs(student));
        }

        public void DeleteStudent(int id)
        {
            Student? student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return;
            }

            _students.Remove(student);

            EventStudentDelModel(this, ToArgs(student));
        }

        private static StudentEventArgs ToArgs(Student s)
        {
            return new StudentEventArgs()
            {
                Id = s.Id,
                Name = s.Name,
                Speciality = s.Speciality,
                Group = s.Group
            };
        }
    }
}
