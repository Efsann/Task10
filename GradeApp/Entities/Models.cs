using System;
namespace GradeApp.Entities {
 public class Student { public int Id {get;set;} public string FullName {get;set;} }
 public class Course { public int Id {get;set;} public string Name {get;set;} }
 public class Grade { public int Id {get;set;} public int StudentId {get;set;} public int CourseId {get;set;} public int Score {get;set;} }
 public class GradeDetail : Grade { public string StudentName {get;set;} public string CourseName {get;set;} }
}
