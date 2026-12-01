using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;
namespace LibraryApp.DataAccess {
 public class MemberRepository {
  readonly string cs; public MemberRepository(string connectionString){cs=connectionString;}
  public List<Member> GetAll(){var items=new List<Member>();using(var c=new SqlConnection(cs))using(var q=new SqlCommand("SELECT Id,FullName,Email FROM Members ORDER BY FullName",c)){c.Open();using(var r=q.ExecuteReader())while(r.Read())items.Add(new Member{Id=r.GetInt32(0),FullName=r.GetString(1),Email=r.GetString(2)});}return items;}
 }
}
