using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Laba44
{
    public interface IView
    {
        void AddStudent(StudentEventArgs student);
        void DeleteStudent(StudentEventArgs student);
        void LoadStudents(IList<StudentEventArgs> students);

        event EventHandler<StudentEventArgs> EventStudentAddView;
        event EventHandler<StudentEventArgs> EventStudentDelView;
    }
}
