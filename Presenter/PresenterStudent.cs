using Model;
using Shared;
using Laba44;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presenter
{
    public class PresenterStudent
    {
        private readonly IView _view;
        private readonly IModel _model;

        public PresenterStudent(IView view, IModel model)
        {
            _view = view;
            _view.EventStudentAddView += view_StudentAdd;
            _view.EventStudentDelView += view_StudentDel;

            _model = model;
            _model.EventStudentAddModel += model_StudentAdd;
            _model.EventStudentDelModel += model_StudentDel;

            _view.LoadStudents(_model.Students
                .Select(s => new StudentEventArgs()
                {
                    Id = s.Id,
                    Name = s.Name,
                    Speciality = s.Speciality,
                    Group = s.Group
                })
                .ToList());
        }

        private void view_StudentAdd(object? sender, StudentEventArgs e)
        {
            _model.AddStudent(e.Name, e.Speciality, e.Group);
        }

        private void view_StudentDel(object? sender, StudentEventArgs e)
        {
            _model.DeleteStudent(e.Id);
        }

        private void model_StudentAdd(object? sender, StudentEventArgs e)
        {
            _view.AddStudent(e);
        }

        private void model_StudentDel(object? sender, StudentEventArgs e)
        {
            _view.DeleteStudent(e);
        }
    }
}
