using System;
using System.Collections.Generic;
using System.Data;
using LibraryApp.Entities;
using LibraryApp.DataAccess;
namespace LibraryApp.Business {
 public class LoanService {
  readonly BookRepository books;readonly MemberRepository members;readonly LoanRepository loans;
  public LoanService(BookRepository b,MemberRepository m,LoanRepository l){books=b;members=m;loans=l;}
  public List<BookDetail> GetBooks(){return books.GetAll();}
  public List<Member> GetMembers(){return members.GetAll();}
  public List<LoanDetail> GetLoans(){return loans.GetAll();}
  public void Borrow(int bookId,int memberId){
   if(bookId<=0||memberId<=0)throw new InvalidOperationException("Kitab və üzv seçilməlidir.");
   using(var c=loans.OpenConnection())using(var t=c.BeginTransaction(IsolationLevel.ReadCommitted)){
    // Acquire locks consistently (member, then book) to serialize competing loans.
    if(!loans.LockMember(c,t,memberId))throw new InvalidOperationException("Üzv tapılmadı.");
    if(!loans.LockBook(c,t,bookId))throw new InvalidOperationException("Kitab tapılmadı.");
    if(loans.IsBookOnLoan(c,t,bookId))throw new InvalidOperationException("Kitab artıq icarədədir.");
    if(loans.CountActiveByMember(c,t,memberId)>=3)throw new InvalidOperationException("Üzv eyni anda maksimum 3 kitab götürə bilər.");
    loans.Add(c,t,bookId,memberId);t.Commit();
   } // Disposal rolls back an uncommitted transaction on failure.
  }
  public void Return(int loanId){if(loanId<=0||!loans.Return(loanId))throw new InvalidOperationException("Aktiv icarə tapılmadı və ya kitab artıq qaytarılıb.");}
 }
}
