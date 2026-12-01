using System;
using System.Drawing;
using System.Windows.Forms;
using GradeApp.Entities;
using GradeApp.Business;
using GradeApp.DataAccess;
namespace GradeApp.UI {
 public class MainForm : Form {
  readonly GradeService service;
  readonly ComboBox students=new ComboBox(), courses=new ComboBox();
  readonly NumericUpDown score=new NumericUpDown();
  readonly DataGridView grid=new DataGridView();
  readonly Label average=new Label(), status=new Label();
  int selectedId; bool loading;
  public MainForm(string cs) {
   service=new GradeService(new GradeRepository(cs)); Text="Tələbə qiymətlərinin idarə edilməsi"; ClientSize=new Size(920,570); MinimumSize=new Size(850,520); StartPosition=FormStartPosition.CenterScreen; Font=new Font("Segoe UI",10);
   var title=new Label{Text="Qiymət idarəetməsi",Font=new Font("Segoe UI",20,FontStyle.Bold),AutoSize=true,Location=new Point(20,16)};Controls.Add(title);
   Place("Tələbə",students,20,76,260); Place("Fənn",courses,300,76,250); Place("Qiymət (0–100)",score,570,76,130);
   students.DropDownStyle=ComboBoxStyle.DropDownList;courses.DropDownStyle=ComboBoxStyle.DropDownList;score.Minimum=0;score.Maximum=100;
   AddButton("Əlavə et",20,150,()=>{service.Add(ReadGrade());RefreshGrid();status.Text="Qiymət əlavə olundu.";});
   AddButton("Yenilə",150,150,()=>{service.Update(ReadGrade());RefreshGrid();status.Text="Qiymət yeniləndi.";});
   AddButton("Sil",280,150,()=>{if(selectedId<=0)throw new InvalidOperationException("Cədvəldən qiymət seçin.");if(MessageBox.Show("Qiymət silinsin?","Təsdiq",MessageBoxButtons.YesNo)==DialogResult.Yes){service.Delete(selectedId);RefreshGrid();status.Text="Qiymət silindi.";}});
   AddButton("Təmizlə",410,150,()=>{grid.ClearSelection();selectedId=0;score.Value=0;status.Text="Yeni qiymət seçin.";});
   average.SetBounds(20,198,850,30);average.Font=new Font("Segoe UI",12,FontStyle.Bold);Controls.Add(average);
   grid.SetBounds(20,235,880,280);grid.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;grid.MultiSelect=false;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.AutoGenerateColumns=false;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
   grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName="StudentName",HeaderText="Tələbə"});grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName="CourseName",HeaderText="Fənn"});grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName="Score",HeaderText="Qiymət"});Controls.Add(grid);
   status.SetBounds(20,532,880,28);status.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;Controls.Add(status);
   grid.SelectionChanged+=(s,e)=>{if(loading)return;var g=grid.CurrentRow==null?null:grid.CurrentRow.DataBoundItem as GradeDetail;if(g==null||grid.SelectedRows.Count==0){selectedId=0;return;}loading=true;try{selectedId=g.Id;students.SelectedValue=g.StudentId;courses.SelectedValue=g.CourseId;score.Value=g.Score;}finally{loading=false;}Run(RefreshAverage);};
   students.SelectedIndexChanged+=(s,e)=>{if(!loading)Run(RefreshAverage);};
   Shown+=(s,e)=>Run(LoadData);
  }
  void Place(string text,Control c,int x,int y,int w){Controls.Add(new Label{Text=text,AutoSize=true,Location=new Point(x,y)});c.SetBounds(x,y+25,w,30);Controls.Add(c);}
  void AddButton(string text,int x,int y,Action action){var b=new Button{Text=text,Location=new Point(x,y),Size=new Size(120,36)};b.Click+=(s,e)=>Run(action);Controls.Add(b);}
  void Run(Action a){try{a();}catch(Exception ex){MessageBox.Show(ex.Message,"Xəta",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
  void LoadData(){loading=true;try{students.DisplayMember="FullName";students.ValueMember="Id";students.DataSource=service.GetStudents();courses.DisplayMember="Name";courses.ValueMember="Id";courses.DataSource=service.GetCourses();}finally{loading=false;}RefreshGrid();}
  Grade ReadGrade(){return new Grade{Id=selectedId,StudentId=students.SelectedValue is int?(int)students.SelectedValue:0,CourseId=courses.SelectedValue is int?(int)courses.SelectedValue:0,Score=(int)score.Value};}
  void RefreshGrid(){loading=true;try{grid.DataSource=service.GetAllWithDetails();grid.ClearSelection();grid.CurrentCell=null;selectedId=0;}finally{loading=false;}RefreshAverage();}
  void RefreshAverage(){var v=students.SelectedValue is int?service.GetAverageByStudent((int)students.SelectedValue):null;average.Text="Tələbənin orta balı: "+(v.HasValue?v.Value.ToString("0.##"):"Qiymət yoxdur");}
 }
}
