using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GradeApp.Entities;
namespace GradeApp.DataAccess {
 public class GradeRepository {
  private readonly string cs;
  public GradeRepository(string connectionString) { cs=connectionString; }
  public List<Student> GetStudents() {
   var result=new List<Student>();
   using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("SELECT Id,FullName FROM Students ORDER BY FullName",c)) {
    c.Open(); using(var r=q.ExecuteReader()) while(r.Read()) result.Add(new Student{Id=r.GetInt32(0),FullName=r.GetString(1)});
   } return result;
  }
  public List<Course> GetCourses() {
   var result=new List<Course>();
   using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("SELECT Id,Name FROM Courses ORDER BY Name",c)) {
    c.Open(); using(var r=q.ExecuteReader()) while(r.Read()) result.Add(new Course{Id=r.GetInt32(0),Name=r.GetString(1)});
   } return result;
  }
  public List<GradeDetail> GetAllWithDetails() {
   var result=new List<GradeDetail>();
   const string sql="SELECT g.Id,g.StudentId,g.CourseId,g.Score,s.FullName,c.Name FROM Grades g INNER JOIN Students s ON s.Id=g.StudentId INNER JOIN Courses c ON c.Id=g.CourseId ORDER BY s.FullName,c.Name";
   using(var cn=new SqlConnection(cs)) using(var q=new SqlCommand(sql,cn)) {
    cn.Open(); using(var r=q.ExecuteReader()) while(r.Read()) result.Add(new GradeDetail{Id=r.GetInt32(0),StudentId=r.GetInt32(1),CourseId=r.GetInt32(2),Score=r.GetInt32(3),StudentName=r.GetString(4),CourseName=r.GetString(5)});
   } return result;
  }
  public decimal? GetAverageByStudent(int studentId) {
   using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("SELECT AVG(Score * 1.0) FROM Grades WHERE StudentId=@student",c)) {
    q.Parameters.Add("@student",SqlDbType.Int).Value=studentId; c.Open(); object v=q.ExecuteScalar(); return v==null||v==DBNull.Value?(decimal?)null:Convert.ToDecimal(v);
   }
  }
  public bool Exists(int studentId,int courseId,int excludedId) {
   using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("SELECT COUNT(*) FROM Grades WHERE StudentId=@student AND CourseId=@course AND Id<>@id",c)) {
    q.Parameters.Add("@student",SqlDbType.Int).Value=studentId; q.Parameters.Add("@course",SqlDbType.Int).Value=courseId; q.Parameters.Add("@id",SqlDbType.Int).Value=excludedId; c.Open(); return (int)q.ExecuteScalar()>0;
   }
  }
  private int Save(string sql,Grade g,bool withId) {
   using(var c=new SqlConnection(cs)) using(var q=new SqlCommand(sql,c)) {
    q.Parameters.Add("@student",SqlDbType.Int).Value=g.StudentId; q.Parameters.Add("@course",SqlDbType.Int).Value=g.CourseId; q.Parameters.Add("@score",SqlDbType.Int).Value=g.Score;
    if(withId) q.Parameters.Add("@id",SqlDbType.Int).Value=g.Id; c.Open(); return q.ExecuteNonQuery();
   }
  }
  public void Add(Grade g) { Save("INSERT INTO Grades(StudentId,CourseId,Score) VALUES(@student,@course,@score)",g,false); }
  public bool Update(Grade g) { return Save("UPDATE Grades SET StudentId=@student,CourseId=@course,Score=@score WHERE Id=@id",g,true)>0; }
  public bool Delete(int id) {
   using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("DELETE FROM Grades WHERE Id=@id",c)) {q.Parameters.Add("@id",SqlDbType.Int).Value=id;c.Open();return q.ExecuteNonQuery()>0;}
  }
 }
}
