using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Entities;
namespace LibraryApp.DataAccess {
 public class LoanRepository {
  readonly string cs; public LoanRepository(string connectionString){cs=connectionString;}
  public SqlConnection OpenConnection(){var c=new SqlConnection(cs);try{c.Open();return c;}catch{c.Dispose();throw;}}
  private int Scalar(SqlConnection c,SqlTransaction t,string sql,int id){using(var q=new SqlCommand(sql,c,t)){q.Parameters.Add("@id",SqlDbType.Int).Value=id;return Convert.ToInt32(q.ExecuteScalar());}}
  // Lock a member and a book until the business transaction finishes.
  public bool LockMember(SqlConnection c,SqlTransaction t,int id){return Scalar(c,t,"SELECT COUNT(*) FROM Members WITH (UPDLOCK,HOLDLOCK) WHERE Id=@id",id)>0;}
  public bool LockBook(SqlConnection c,SqlTransaction t,int id){return Scalar(c,t,"SELECT COUNT(*) FROM Books WITH (UPDLOCK,HOLDLOCK) WHERE Id=@id",id)>0;}
  public bool IsBookOnLoan(SqlConnection c,SqlTransaction t,int id){return Scalar(c,t,"SELECT COUNT(*) FROM Loans WHERE BookId=@id AND ReturnDate IS NULL",id)>0;}
  public int CountActiveByMember(SqlConnection c,SqlTransaction t,int id){return Scalar(c,t,"SELECT COUNT(*) FROM Loans WHERE MemberId=@id AND ReturnDate IS NULL",id);}
  public void Add(SqlConnection c,SqlTransaction t,int bookId,int memberId){using(var q=new SqlCommand("INSERT INTO Loans(BookId,MemberId,LoanDate,ReturnDate) VALUES(@book,@member,SYSDATETIME(),NULL)",c,t)){q.Parameters.Add("@book",SqlDbType.Int).Value=bookId;q.Parameters.Add("@member",SqlDbType.Int).Value=memberId;q.ExecuteNonQuery();}}
  public bool Return(int id){using(var c=OpenConnection())using(var q=new SqlCommand("UPDATE Loans SET ReturnDate=SYSDATETIME() WHERE Id=@id AND ReturnDate IS NULL",c)){q.Parameters.Add("@id",SqlDbType.Int).Value=id;return q.ExecuteNonQuery()>0;}}
  public List<LoanDetail> GetAll(){var items=new List<LoanDetail>();const string sql="SELECT l.Id,l.BookId,l.MemberId,l.LoanDate,l.ReturnDate,b.Title,m.FullName FROM Loans l INNER JOIN Books b ON b.Id=l.BookId INNER JOIN Members m ON m.Id=l.MemberId ORDER BY CASE WHEN l.ReturnDate IS NULL THEN 0 ELSE 1 END,l.LoanDate DESC,l.Id DESC";
   using(var c=OpenConnection())using(var q=new SqlCommand(sql,c))using(var r=q.ExecuteReader())while(r.Read())items.Add(new LoanDetail{Id=r.GetInt32(0),BookId=r.GetInt32(1),MemberId=r.GetInt32(2),LoanDate=r.GetDateTime(3),ReturnDate=r.IsDBNull(4)?(DateTime?)null:r.GetDateTime(4),BookTitle=r.GetString(5),MemberName=r.GetString(6)});return items;}
 }
}
