using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public interface IModel
    {
        IReadOnlyList<Student> Students { get; }

        void AddStudent(string name, string speciality, string group);
        void DeleteStudent(int id);

        event EventHandler<StudentEventArgs> EventStudentAddModel;
        event EventHandler<StudentEventArgs> EventStudentDelModel;
    }
}
