using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_00
{
    public class Student
    {
        private double _mark;
        public string Id { get; set; } = "";
        public string FullName { get; set; } = "";

        public double Mark
        {
            get => _mark;
            set
            {
                if (value is < 0 or > 10)
                    throw new ArgumentOutOfRangeException(nameof(value), "Điểm phải từ 0 đến 10");
                _mark = value;
            }
        }
        public string Evaluate() => _mark > 5 ? "Đạt" : "Rớt";
        public override string ToString() => $"{Id} - {FullName} - {_mark:F1}";
    }
}
