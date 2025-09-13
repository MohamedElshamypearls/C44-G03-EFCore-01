using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string   Fname{ get; set; }
        public string   Lname{ get; set; }
        [AllowNull]
        public string Address{ get; set; }
        public int Age { get; set; }
        [NotNull]    
        public int Dep_Id { get; set; }
    }


    [PrimaryKey(nameof(Stud_ID), nameof(Course_Id))]

    public class Stud_Course
    {
        public int Stud_ID { get; set; }
        public int Course_Id { get; set; }
        
        public int  Grade { get; set; }
    }

    public class Course
    {
        [Key]

        public int Id { get; set; }
        [NotNull]

        public int  Duration { get; set; }
        [NotNull]
        public string Name { get; set; }
        public string Description { get; set; }
        [NotNull]

        public int Top_Id { get; set; }
    }

    public class Department
    {
        [Key]

        public int Id { get; set; }
        public string Name { get; set; }
        [NotNull]

        public int Top_Id { get; set; }
        public DateTime HiringDate { get; set; }
    }

    public class Topic
    {
        [Key]

        public int Id { get; set; }
        [NotNull]

        public string Name { get; set; }
    }

    public class Instructor
    {
        [Key]
        public int Id { get; set; }
        [NotNull]

        public string Name { get; set; }
        public double Bouns { get; set; }
        public  decimal Salary { get; set; }
        public  string? Adress{ get; set; }
        public  decimal HourRate{ get; set; }
        public  int Dept_ID{ get; set; }
    }

    [PrimaryKey(nameof(Inst_ID), nameof(Course_ID))]
    public class Course_Inst
    {
        public int Inst_ID { get; set; }

        public int Course_ID { get; set; }
        public int evaluate{ get; set; }
    }
}
