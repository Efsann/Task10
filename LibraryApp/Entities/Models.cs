using System;
namespace LibraryApp.Entities {
 public class Author { public int Id{get;set;} public string FullName{get;set;} }
 public class Book { public int Id{get;set;} public int AuthorId{get;set;} public string Title{get;set;} }
 public class BookDetail : Book { public string AuthorName{get;set;} public bool IsOnLoan{get;set;} public string Status {get{return IsOnLoan?"İcarədə":"Mövcuddur";}} }
 public class Member { public int Id{get;set;} public string FullName{get;set;} public string Email{get;set;} }
 public class Loan { public int Id{get;set;} public int BookId{get;set;} public int MemberId{get;set;} public DateTime LoanDate{get;set;} public DateTime? ReturnDate{get;set;} }
 public class LoanDetail : Loan { public string BookTitle{get;set;} public string MemberName{get;set;} }
}
