using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class StudentEventArgs : EventArgs
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Speciality { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
    }
}
