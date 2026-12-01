using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.DataAccess;
using LibraryApp.Entities;
namespace LibraryApp.UI {
 public class MainForm : Form {
  readonly LoanService service;readonly DataGridView books=new DataGridView(),loans=new DataGridView();readonly ComboBox members=new ComboBox();readonly Label status=new Label();
  public MainForm(string cs){
   service=new LoanService(new BookRepository(cs),new MemberRepository(cs),new LoanRepository(cs));Text="LibraryApp — Kitabxana idarəetməsi";ClientSize=new Size(980,680);MinimumSize=new Size(850,580);StartPosition=FormStartPosition.CenterScreen;Font=new Font("Segoe UI",10);
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(20),ColumnCount=1,RowCount=7};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
   layout.RowStyles.Add(new RowStyle(SizeType.Absolute,48));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,52));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));layout.RowStyles.Add(new RowStyle(SizeType.Percent,48));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));layout.RowStyles.Add(new RowStyle(SizeType.Percent,52));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,34));Controls.Add(layout);
   layout.Controls.Add(new Label{Text="Kitabxana idarəetməsi",Font=new Font("Segoe UI",20,FontStyle.Bold),Dock=DockStyle.Fill},0,0);
   var bar=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};bar.Controls.Add(new Label{Text="Üzv:",AutoSize=true,Margin=new Padding(0,10,6,0)});members.Width=225;members.DropDownStyle=ComboBoxStyle.DropDownList;members.Margin=new Padding(0,6,10,0);bar.Controls.Add(members);
   ButtonAt(bar,"İcarəyə ver",()=>{var b=Selected<BookDetail>(books);if(b==null)throw new InvalidOperationException("Kitab siyahısından kitab seçin.");service.Borrow(b.Id,members.SelectedValue is int?(int)members.SelectedValue:0);RefreshLists();status.Text="Kitab icarəyə verildi.";});
   ButtonAt(bar,"Qaytar",()=>{var l=Selected<LoanDetail>(loans);if(l==null)throw new InvalidOperationException("İcarələr siyahısından qeyd seçin.");service.Return(l.Id);RefreshLists();status.Text="Kitab qaytarıldı.";});
   ButtonAt(bar,"Yenilə",()=>{RefreshLists();status.Text="Siyahılar yeniləndi.";});layout.Controls.Add(bar,0,1);
   layout.Controls.Add(new Label{Text="Kitablar — icarəyə vermək üçün kitab seçin",Dock=DockStyle.Fill},0,2);Configure(books);Col(books,"Title","Kitab");Col(books,"AuthorName","Müəllif");Col(books,"Status","Vəziyyət");layout.Controls.Add(books,0,3);
   layout.Controls.Add(new Label{Text="İcarələr — qaytarmaq üçün aktiv icarəni seçin",Dock=DockStyle.Fill},0,4);Configure(loans);Col(loans,"BookTitle","Kitab");Col(loans,"MemberName","Üzv");Col(loans,"LoanDate","Verilmə tarixi",true);Col(loans,"ReturnDate","Qaytarılma tarixi",true);layout.Controls.Add(loans,0,5);status.Dock=DockStyle.Fill;layout.Controls.Add(status,0,6);
   Shown+=(s,e)=>Run(()=>{members.DisplayMember="FullName";members.ValueMember="Id";members.DataSource=service.GetMembers();RefreshLists();});
  }
  static T Selected<T>(DataGridView g) where T:class {return g.SelectedRows.Count==0?null:g.SelectedRows[0].DataBoundItem as T;}
  static void Configure(DataGridView g){g.Dock=DockStyle.Fill;g.ReadOnly=true;g.AllowUserToAddRows=false;g.AllowUserToDeleteRows=false;g.MultiSelect=false;g.SelectionMode=DataGridViewSelectionMode.FullRowSelect;g.AutoGenerateColumns=false;g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;}
  static void Col(DataGridView g,string property,string title,bool date=false){var c=new DataGridViewTextBoxColumn{DataPropertyName=property,HeaderText=title};if(date){c.DefaultCellStyle.Format="dd.MM.yyyy HH:mm";c.DefaultCellStyle.NullValue="Aktiv";}g.Columns.Add(c);}
  void ButtonAt(FlowLayoutPanel bar,string label,Action a){var b=new Button{Text=label,Width=115,Height=35,Margin=new Padding(4,2,4,0)};b.Click+=(s,e)=>Run(a);bar.Controls.Add(b);}
  void Run(Action a){try{a();}catch(Exception ex){MessageBox.Show(ex.Message,"Xəta",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
  void RefreshLists(){books.DataSource=service.GetBooks();loans.DataSource=service.GetLoans();books.ClearSelection();loans.ClearSelection();books.CurrentCell=null;loans.CurrentCell=null;}
 }
}
