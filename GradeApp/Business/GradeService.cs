using System;
using System.Collections.Generic;
using GradeApp.Entities;
using GradeApp.DataAccess;
namespace GradeApp.Business {
 public class GradeService {
  private readonly GradeRepository repo;
  public GradeService(GradeRepository repository) {repo=repository;}
  private void Validate(Grade g,int excludedId) {
   if(g==null) throw new ArgumentNullException("g");
   if(g.StudentId<=0||g.CourseId<=0) throw new InvalidOperationException("Tələbə və fənn seçilməlidir.");
   if(g.Score<0||g.Score>100) throw new InvalidOperationException("Qiymət 0–100 aralığında olmalıdır.");
   if(repo.Exists(g.StudentId,g.CourseId,excludedId)) throw new InvalidOperationException("Bu tələbənin həmin fənn üzrə qiyməti artıq mövcuddur.");
  }
  public List<Student> GetStudents(){return repo.GetStudents();}
  public List<Course> GetCourses(){return repo.GetCourses();}
  public List<GradeDetail> GetAllWithDetails(){return repo.GetAllWithDetails();}
  public decimal? GetAverageByStudent(int studentId){return repo.GetAverageByStudent(studentId);}
  public void Add(Grade g){Validate(g,0);repo.Add(g);}
  public void Update(Grade g){if(g==null||g.Id<=0)throw new InvalidOperationException("Qiymət seçin.");Validate(g,g.Id);if(!repo.Update(g))throw new InvalidOperationException("Qiymət tapılmadı.");}
  public void Delete(int id){if(id<=0||!repo.Delete(id))throw new InvalidOperationException("Qiymət tapılmadı.");}
 }
}
