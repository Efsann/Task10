using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;
namespace LibraryApp.DataAccess {
 public class BookRepository {
  readonly string cs; public BookRepository(string connectionString){cs=connectionString;}
  public List<BookDetail> GetAll(){var items=new List<BookDetail>();
   const string sql="SELECT b.Id,b.AuthorId,b.Title,a.FullName,CAST(CASE WHEN EXISTS(SELECT 1 FROM Loans l WHERE l.BookId=b.Id AND l.ReturnDate IS NULL) THEN 1 ELSE 0 END AS bit) FROM Books b INNER JOIN Authors a ON a.Id=b.AuthorId ORDER BY b.Title";
   using(var c=new SqlConnection(cs))using(var q=new SqlCommand(sql,c)){c.Open();using(var r=q.ExecuteReader())while(r.Read())items.Add(new BookDetail{Id=r.GetInt32(0),AuthorId=r.GetInt32(1),Title=r.GetString(2),AuthorName=r.GetString(3),IsOnLoan=r.GetBoolean(4)});}return items;
  }
 }
}
