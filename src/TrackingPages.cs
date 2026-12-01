using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace LucyDesktop {
 public static partial class UI {
  public static string AccentColor=OliveColor,SoftColor=StoneColor;
 }
 public partial class SettingsWindow {
  public DateTime ViewDate=DateTime.Today;
  Button reportsMenu;
  DataGrid activeMeasurementGrid; public void CommitMeasurementGrid(){if(activeMeasurementGrid!=null){activeMeasurementGrid.CommitEdit(DataGridEditingUnit.Cell,true);activeMeasurementGrid.CommitEdit(DataGridEditingUnit.Row,true);pet.Save();}} int measurementYear=DateTime.Today.Year;
  DateTime reportPeriod=DateTime.Today;
  bool lastEditable=true;
  public void RefreshEditWindow(){bool editable=Tracking.CanEdit(ViewDate,DateTime.Now);if(editable!=lastEditable){lastEditable=editable;RefreshToday();}}
  void SetTaskCheck(Reminder task,bool done){if(!SectionNames.IsTaskList(pet.P,task.Group)&&!Tracking.CanEdit(ViewDate,DateTime.Now)){status.Text="Dünkü kayıtlar saat 12.00'de kapandı.";RefreshToday();return;}Tracking.SetDone(pet.P,task,done,ViewDate,DateTime.Now);pet.Save();RefreshToday();}
  public void NavigateAt(string key,DateTime date){ViewDate=date.Date;if(key=="weekly"||key=="monthly")reportPeriod=date.Date;Navigate(key);}
  void ApplyPagePalette(string key){
   key=SectionNames.Root(pet.P,key);UI.AccentColor=UI.OliveColor;UI.SoftColor=UI.StoneColor;UI.PageBackground=UI.PaperColor;PaletteControlStyles();Background=UI.B(UI.PaperColor);if(new[]{"home","general"}.Contains(key))ViewDate=DateTime.Today;
  }
  void AddReportMenu(DockPanel header){reportsMenu=UI.Button("☰",ShowReportMenu);reportsMenu.Width=45;reportsMenu.Height=45;reportsMenu.FontSize=22;reportsMenu.FontFamily=new FontFamily("Segoe UI Symbol");reportsMenu.Padding=new Thickness(3);reportsMenu.ToolTip="Raporlar ve tablolar";reportsMenu.Margin=new Thickness(0,0,8,0);System.Windows.Automation.AutomationProperties.SetName(reportsMenu,"Raporlar ve tablolar");DockPanel.SetDock(reportsMenu,Dock.Right);header.Children.Add(reportsMenu);}
  void UpdateReportMenu(){reportsMenu.Visibility=SectionNames.Root(pet.P,currentPage)=="care"?Visibility.Visible:Visibility.Collapsed;}
  void ShowReportMenu(){var menu=new ContextMenu{FontFamily=UI.AppFont,FontSize=16};Action<string,string> add=(label,key)=>{var item=new MenuItem{Header=label};item.Click+=(s,e)=>Navigate(key);menu.Items.Add(item);};if(currentPage=="sport"||currentPage=="measurements")add("Aylık ölçülerim","measurements");else{add("Haftalık rapor","weekly");add("Aylık ilerleme raporu","monthly");menu.Items.Add(new Separator());add("Ürünlerim","products");}menu.PlacementTarget=reportsMenu;menu.IsOpen=true;}
  void AddDateAndRoutineRecord(string group){
   if(group=="general")return;
   var row=new DockPanel{Margin=new Thickness(0,0,0,13)};var combo=new ComboBox{FontSize=15,Padding=new Thickness(8),Width=225,HorizontalAlignment=HorizontalAlignment.Left};combo.Items.Add("Bugün · "+DateTime.Today.ToString("dd MMMM",CultureInfo.GetCultureInfo("tr-TR")));combo.Items.Add("Dün · "+DateTime.Today.AddDays(-1).ToString("dd MMMM",CultureInfo.GetCultureInfo("tr-TR")));combo.SelectedIndex=ViewDate==DateTime.Today?0:1;combo.SelectionChanged+=(s,e)=>{ViewDate=combo.SelectedIndex==0?DateTime.Today:DateTime.Today.AddDays(-1);RefreshToday();};DockPanel.SetDock(combo,Dock.Left);row.Children.Add(combo);
   if(SectionNames.Parent(pet.P,group)=="care"){var button=UI.Button(group=="sport"?"Spor notumu kaydet":"Rutin notumu kaydet",()=>{var editor=new RoutineRecordEditor(this,pet.P,group,ViewDate);if(editor.ShowDialog()==true){Tracking.SaveRoutine(pet.P,editor.Value,DateTime.Now);pet.Save();RefreshToday();}},true);button.IsEnabled=Tracking.CanEdit(ViewDate,DateTime.Now);button.HorizontalAlignment=HorizontalAlignment.Right;row.Children.Add(button);}
   page.Children.Add(row);var cutoff=UI.Text(Tracking.CanEdit(ViewDate,DateTime.Now)?"Bu günün kayıtlarını "+ViewDate.AddDays(1).ToString("dd MMMM",CultureInfo.GetCultureInfo("tr-TR"))+" saat 12.00'ye kadar güncelleyebilirsin.":"Bu günün kayıt penceresi kapandı. Kayıtlar görüntülenebilir.",12,UI.Muted);cutoff.Margin=new Thickness(0,0,0,14);page.Children.Add(cutoff);
   var record=pet.P.RoutineRecords.LastOrDefault(r=>r.Date==Tracking.Key(ViewDate)&&r.Group==group);if(record!=null){string products=SectionNames.IsCare(pet.P,group)?string.Join(", ",pet.P.Products.Where(p=>record.ProductIds!=null&&record.ProductIds.Contains(p.Id)).Select(p=>p.Name)):"";string text=(record.Status??"Kaydedildi")+(string.IsNullOrWhiteSpace(record.Note)?"":" · "+record.Note)+(products.Length>0?"\nÜrünler: "+products:"");page.Children.Add(UI.Card(UI.Text(text,14)));}
  }
  void AttachTaskDrag(Border card,Reminder task,bool compact=false){
   var row=card.Child as DockPanel;if(row==null)return;var grip=UI.Text("⠿",22,UI.Muted);grip.Cursor=Cursors.SizeAll;grip.Margin=new Thickness(0,8,compact?5:10,0);grip.ToolTip="Sürükleyerek sırala";DockPanel.SetDock(grip,Dock.Left);row.Children.Insert(0,grip);Point start=new Point();grip.PreviewMouseLeftButtonDown+=(s,e)=>{start=e.GetPosition(grip);grip.CaptureMouse();e.Handled=true;};
   grip.MouseMove+=(s,e)=>{if(e.LeftButton==MouseButtonState.Pressed&&(e.GetPosition(grip)-start).Length>5){grip.ReleaseMouseCapture();var data=new DataObject("Lucy.Task",task.Id);DragDrop.DoDragDrop(grip,data,DragDropEffects.Move);}};
   grip.MouseLeftButtonUp+=(s,e)=>grip.ReleaseMouseCapture();card.AllowDrop=true;card.DragOver+=(s,e)=>{string id=e.Data.GetData("Lucy.Task") as string;var from=pet.P.Reminders.FirstOrDefault(r=>r.Id==id);e.Effects=from!=null&&from.Group==task.Group?DragDropEffects.Move:DragDropEffects.None;card.BorderBrush=UI.B(UI.AccentColor);card.BorderThickness=new Thickness(2);e.Handled=true;};card.DragLeave+=(s,e)=>{card.BorderBrush=UI.B(UI.BorderColor);card.BorderThickness=new Thickness(1);};card.Drop+=(s,e)=>{var id=e.Data.GetData("Lucy.Task") as string;TaskOrder.Move(pet.P,id,task.Id,e.GetPosition(card).Y>card.ActualHeight/2);pet.Save();RefreshToday();e.Handled=true;};
  }
  void DrinksPage(){
   Heading("Su ve kahve günlüğü","Miktarları not et; günün toplamı kendiliğinden hesaplansın.","water");AddDateAndRoutineRecord("drinks");page.Children.Add(UI.Card(UI.Text(Tracking.DrinkSummary(pet.P,ViewDate),18)));
   var form=new StackPanel();form.Children.Add(UI.Text("İçecek ekle",18));var type=new ComboBox{Name="DrinkType",FontSize=15,Padding=new Thickness(8),Margin=new Thickness(0,8,0,10)};foreach(string name in new[]{"Su","Filtre kahve · 200 ml / yaklaşık 90 mg","Espresso · 60 ml / yaklaşık 80 mg","Siyah çay · 220 ml / yaklaşık 50 mg","Granül kahve · 2 g için yaklaşık 70 mg","Türk kahvesi · 60 ml fincanda 60 mg","Diğer içecek · kafeini elle gir"})type.Items.Add(name);type.SelectedIndex=0;form.Children.Add(type);
   var fields=new Grid();foreach(double width in new[]{1.0,1.0,1.0,1.0})fields.ColumnDefinitions.Add(new ColumnDefinition());Func<string,string,int,TextBox> input=(label,value,column)=>{var p=new StackPanel{Margin=new Thickness(0,0,10,0)};p.Children.Add(UI.Text(label,12,UI.Muted));var box=UI.Input(value,12);p.Children.Add(box);Grid.SetColumn(p,column);fields.Children.Add(p);return box;};var ml=input("Bir porsiyon ml",pet.P.DefaultWaterMl.ToString(),0);var count=input("Adet","1",1);var caffeine=input("Kafein mg isteğe bağlı","",2);var time=new ClockPicker(DateTime.Now);var timeField=new StackPanel{Margin=new Thickness(0,0,10,0)};timeField.Children.Add(UI.Text("İçtiğin saati seç",12,UI.Muted));timeField.Children.Add(time);Grid.SetColumn(timeField,3);fields.Children.Add(timeField);form.Children.Add(fields);var powderPanel=new StackPanel{Visibility=Visibility.Collapsed};powderPanel.Children.Add(UI.Text("Bir porsiyonda kullandığın granül kahve g",13,UI.Muted));var powder=UI.Input("2",6);powder.Width=120;powder.HorizontalAlignment=HorizontalAlignment.Left;powderPanel.Children.Add(powder);form.Children.Add(powderPanel);var hint=UI.Text("Su için kafein 0 mg. Kahvede mg alanını boş bırakırsan referans porsiyona göre hesaplanır; diğer içeceklerde bilinmiyor olarak saklanır.",12,UI.Muted);form.Children.Add(hint);type.SelectionChanged+=(s,e)=>{ml.Text=new[]{pet.P.DefaultWaterMl.ToString(),"200","60","220","200","60","200"}[type.SelectedIndex];caffeine.Text="";powderPanel.Visibility=type.SelectedIndex==4?Visibility.Visible:Visibility.Collapsed;hint.Text=type.SelectedIndex==5?"Türk kahvesi için senin belirlediğin referans 60 ml fincanda 60 mg kafeindir. Fincan miktarı ve adede göre hesaplanır; mg alanını boş bırakabilirsin.":type.SelectedIndex==4?"Granül kahve tahmini, 2 g için 50–90 mg üretici referansının orta değeri olan 70 mg kullanır. Su miktarı kafeini artırmaz; kahve gramını yaz. Ürünün gerçek mg değerini biliyorsan ayrıca girebilirsin.":"Kafein alanını boş bırakırsan referans porsiyona göre hesaplanır. Diğer içecekler için mg belirtilmezse bilinmiyor olarak saklanır.";};var error=UI.Text("",13,UI.B(UI.ClayColor));form.Children.Add(error);
   var add=UI.Button("İçeceği kaydet",()=>{double volume,mg;int servings;if(!Tracking.CanEdit(ViewDate,DateTime.Now)){error.Text="Bu günün kayıt penceresi kapandı.";return;}if(!Number(ml.Text,out volume)||volume<=0||volume>5000||!int.TryParse(count.Text,out servings)||servings<1||servings>20||!Scheduler.ValidTime(time.SelectedTime)){error.Text="Miktarı, adedi ve saati kontrol et.";return;}double grams=2;if(type.SelectedIndex==4&&(!Number(powder.Text,out grams)||grams<=0||grams>100)){error.Text="Granül kahve miktarını gram olarak kontrol et.";return;}double? supplied=null;if(!string.IsNullOrWhiteSpace(caffeine.Text)){if(!Number(caffeine.Text,out mg)||mg<0||mg>3000){error.Text="Kafeini mg olarak yaz.";return;}supplied=mg;}double? total=CaffeineCalculator.Estimate(type.SelectedIndex,volume,servings,supplied,grams);pet.P.Drinks.Add(new DrinkEntry{Date=Tracking.Key(ViewDate),Time=time.SelectedTime,Name=((string)type.SelectedItem).Split('·')[0].Trim(),Type=type.SelectedIndex==0?"water":"coffee",Ml=volume*servings,CaffeineMg=total,DryGrams=type.SelectedIndex==4?(double?)(grams*servings):null,Servings=servings});pet.Save();RefreshToday();},true);add.IsEnabled=Tracking.CanEdit(ViewDate,DateTime.Now);add.HorizontalAlignment=HorizontalAlignment.Left;add.Margin=new Thickness(0,10,0,0);form.Children.Add(add);page.Children.Add(UI.Card(form));
   var glass=new DockPanel();var save=UI.Button("Bardak hacmini kaydet",()=>{int value;if(int.TryParse(defaultGlass.Text,out value)&&value>=20&&value<=2000){pet.P.DefaultWaterMl=value;pet.Save();status.Text="Su bardağın "+value+" ml olarak kaydedildi.";}else status.Text="20–2000 ml arasında bir hacim yaz.";});DockPanel.SetDock(save,Dock.Right);glass.Children.Add(save);defaultGlass=UI.Input(pet.P.DefaultWaterMl.ToString(),4);defaultGlass.Width=100;defaultGlass.HorizontalAlignment=HorizontalAlignment.Left;glass.Children.Add(defaultGlass);var glabel=UI.Text("Hızlı su düğmesinin bardak hacmi ml",13,UI.Muted);glabel.VerticalAlignment=VerticalAlignment.Center;glass.Children.Add(glabel);page.Children.Add(UI.Card(glass));
   var source=UI.Button("Kafein referansı · EFSA ↗",()=>UI.OpenUrl("https://www.efsa.europa.eu/en/topics/topic/caffeine"));source.HorizontalAlignment=HorizontalAlignment.Left;source.Margin=new Thickness(0,0,0,12);page.Children.Add(source);var instantSource=UI.Button("Granül kahve referansı · NESCAFÉ ↗",()=>UI.OpenUrl("https://www.nescafe.com/faq"));instantSource.HorizontalAlignment=HorizontalAlignment.Left;instantSource.Margin=new Thickness(0,0,0,12);page.Children.Add(instantSource);page.Children.Add(UI.Text("Kafein miktarı çekirdeğe, demlemeye ve ürüne göre değişir. Etiket değerini biliyorsan mg alanına yazabilirsin. Toplam yalnızca kaydettiğin içecekleri kapsar.",12,UI.Muted));
   foreach(var drink in pet.P.Drinks.Where(d=>d.Date==Tracking.Key(ViewDate)).OrderByDescending(d=>d.Time).ToList()){var row=new DockPanel();var remove=UI.Button("×",()=>{pet.P.Drinks.Remove(drink);pet.Save();RefreshToday();});remove.IsEnabled=Tracking.CanEdit(ViewDate,DateTime.Now);remove.ToolTip="İçecek kaydını sil";DockPanel.SetDock(remove,Dock.Right);row.Children.Add(remove);row.Children.Add(UI.Text((drink.Time??"")+"  "+drink.Name+(drink.DryGrams.HasValue?" · "+drink.DryGrams.Value.ToString("0.#")+" g granül":"")+" · "+(drink.Ml.HasValue?drink.Ml.Value.ToString("0")+" ml":"hacim bilinmiyor")+" · "+(drink.CaffeineMg.HasValue?drink.CaffeineMg.Value.ToString("0.#")+" mg":"kafein bilinmiyor"),14));page.Children.Add(UI.Card(row));}
  }
  TextBox defaultGlass;
  static bool Number(string text,out double value){return double.TryParse((text??"").Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out value)&&!double.IsNaN(value)&&!double.IsInfinity(value);}
  void ProductsPage(){
   Heading("Ürünlerim","Yalnızca senin eklediğin güncel ürünler raporuna girer.","skincare");var add=UI.Button("+ Ürün ekle",()=>EditProduct(null),true);add.HorizontalAlignment=HorizontalAlignment.Left;add.Margin=new Thickness(0,0,0,15);page.Children.Add(add);if(pet.P.Products.Count==0)Empty("Bu köşe güncel ürünlerini bekliyor.","Ürün adını ve bildiğin içerikleri ekle. Rutin notunda o gün gerçekten kullandıklarını seçebilirsin.","skincare");foreach(var product in pet.P.Products){var row=new DockPanel();var edit=UI.Button("Düzenle",()=>EditProduct(product));DockPanel.SetDock(edit,Dock.Right);row.Children.Add(edit);var labels=new StackPanel();labels.Children.Add(UI.Text(product.Name+(product.Active?"":" · kullanımda değil"),17));labels.Children.Add(UI.Text(product.Category+" · "+product.Ingredients,13,UI.Muted));row.Children.Add(labels);page.Children.Add(UI.Card(row));}page.Children.Add(UI.Card(UI.Text("Ürünlere ait genel bilgiler kişisel sonuç garantisi vermez. Kendi kızarıklık, kuruluk ve sivilce gözlemlerini rutin notuna ekleyebilirsin; rapor bunları ürün etkisi olarak yorumlamaz.",13,UI.Muted)));
  }
  void EditProduct(SkinProduct product){var dialog=new ProductEditor(this,product);if(dialog.ShowDialog()==true){if(product==null)pet.P.Products.Add(dialog.Value);else{product.Name=dialog.Value.Name;product.Category=dialog.Value.Category;product.Ingredients=dialog.Value.Ingredients;product.Started=dialog.Value.Started;product.Active=dialog.Value.Active;}pet.Save();RefreshToday();}}
  void MeasurementsPage(){
   Heading("Vücut ölçülerim","Ay ve ölçüm günü ayrı tutulur. Ölçüm yapılmayan aylar boş kalır.","dumbbell");var toolbar=new DockPanel{Margin=new Thickness(0,0,0,14)};var add=UI.Button("+ Ölçüm ekle",()=>{var dialog=new MeasurementEditor(this);if(dialog.ShowDialog()==true){MeasurementDates.Add(pet.P,dialog.Value);measurementYear=DateTime.Parse(dialog.Value.Date).Year;pet.Save();RefreshToday();}},true);DockPanel.SetDock(add,Dock.Right);toolbar.Children.Add(add);var year=new ComboBox{Width=120,FontSize=16,Padding=new Thickness(8)};for(int y=2025;y<=DateTime.Now.Year+1;y++)year.Items.Add(y);year.SelectedItem=measurementYear;year.SelectionChanged+=(s,e)=>{measurementYear=(int)year.SelectedItem;Tracking.EnsureMeasurementYear(pet.P,measurementYear);RefreshToday();};toolbar.Children.Add(year);page.Children.Add(toolbar);
   var grid=new DataGrid{AutoGenerateColumns=false,CanUserAddRows=false,CanUserDeleteRows=false,Height=390,FontFamily=UI.AppFont,FontSize=15,RowHeight=36,ColumnHeaderHeight=38,Background=UI.B(UI.SurfaceColor),AlternatingRowBackground=UI.B(UI.TintColor(.10)),GridLinesVisibility=DataGridGridLinesVisibility.All,HorizontalGridLinesBrush=UI.B(UI.BorderColor),VerticalGridLinesBrush=UI.B(UI.BorderColor),HeadersVisibility=DataGridHeadersVisibility.Column,ItemsSource=pet.P.Measurements.Where(m=>(m.Date??"").StartsWith(measurementYear.ToString()+"-",StringComparison.Ordinal)).OrderBy(m=>m.Date).ToList()};
   grid.Columns.Add(new DataGridTextColumn{Header="Dönem",Binding=new Binding("PeriodLabel"),Width=new DataGridLength(125),IsReadOnly=true});var dateColumn=new DataGridTemplateColumn{Header="Ölçüm günü",Width=new DataGridLength(135),SortMemberPath="Date",CellTemplate=(DataTemplate)System.Windows.Markup.XamlReader.Parse("<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><TextBlock Text='{Binding MeasurementDateLabel}' Margin='5,3'/></DataTemplate>"),CellEditingTemplate=(DataTemplate)System.Windows.Markup.XamlReader.Parse("<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><DatePicker SelectedDate='{Binding MeasurementDay, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}' DisplayDate='{Binding MonthStart}' DisplayDateStart='{Binding MonthStart}' DisplayDateEnd='{Binding MonthEnd}'/></DataTemplate>")};grid.Columns.Add(dateColumn);string[,] columns={{"Omuz","Shoulder"},{"Göğüs","Chest"},{"Bel karın","Waist"},{"Basen","Hip"},{"Kilo","Weight"},{"Yağ %","Fat"},{"VKİ","Bmi"},{"Kol","Arm"},{"Bacak","Leg"},{"Not","Notes"}};for(int i=0;i<columns.GetLength(0);i++)grid.Columns.Add(new DataGridTextColumn{Header=columns[i,0],Binding=new Binding(columns[i,1]){UpdateSourceTrigger=UpdateSourceTrigger.LostFocus},Width=new DataGridLength(i==9?220:85)});grid.CellEditEnding+=(s,e)=>Dispatcher.BeginInvoke(new Action(()=>pet.Save()),DispatcherPriority.Background);
   activeMeasurementGrid=grid;page.Children.Add(grid);var remove=UI.Button("Seçili ölçümü sil",()=>{var selected=grid.SelectedItem as Measurement;if(selected==null)return;pet.P.Measurements.Remove(selected);pet.Save();RefreshToday();});remove.Margin=new Thickness(0,12,0,12);remove.HorizontalAlignment=HorizontalAlignment.Left;page.Children.Add(remove);page.Children.Add(UI.Text("Hücrelere çift tıklayıp değerleri değiştirebilirsin. Ölçüm günü hücresinde takvimden o ayın gününü seç. Boş aylara tarih uydurulmaz. Boş aylar sıfır anlamına gelmez.",13,UI.Muted));
  }
  void ReportPage(bool monthly){
   Heading(monthly?"Aylık ilerleme raporu":"Haftalık kişisel bakım raporu","Rutin kayıtların, kullandığın ürünler ve kendi gözlemlerin.","book");
   DateTime start=monthly?new DateTime(reportPeriod.Year,reportPeriod.Month,1):Reports.WeekStart(reportPeriod);
   DateTime end=monthly?start.AddMonths(1).AddDays(-1):start.AddDays(6);
   var period=new DatePicker{SelectedDate=reportPeriod,FontFamily=UI.AppFont,FontSize=15,Margin=new Thickness(0,0,0,12),HorizontalAlignment=HorizontalAlignment.Left};
   period.SelectedDateChanged+=(s,e)=>{if(period.SelectedDate.HasValue){reportPeriod=period.SelectedDate.Value;RefreshToday();}};
   if(!monthly){
    var weeks=new WrapPanel{Margin=new Thickness(0,0,0,4)};
    weeks.Children.Add(UI.Button("← Önceki hafta",()=>NavigateAt("weekly",start.AddDays(-7))));
    weeks.Children.Add(UI.Button("Bu hafta",()=>NavigateAt("weekly",DateTime.Today)));
    weeks.Children.Add(UI.Button("Sonraki hafta →",()=>NavigateAt("weekly",start.AddDays(7))));
    period.VerticalAlignment=VerticalAlignment.Center;
    period.Margin=new Thickness(4,0,0,8);
    weeks.Children.Add(period);
    page.Children.Add(weeks);
   }else page.Children.Add(period);
   var report=Reports.Build(pet.P,start,end,monthly);
   if(!monthly){
    page.Children.Add(UI.Text(start.ToString("d MMMM",CultureInfo.GetCultureInfo("tr-TR"))+" – "+end.ToString("d MMMM yyyy",CultureInfo.GetCultureInfo("tr-TR")),17));
    var hint=UI.Text("Tikler kişisel bakım rutinindeki kayıtlarından gelir.",13,UI.Muted);
    hint.Margin=new Thickness(0,4,0,0);
    page.Children.Add(hint);
   }
   if(monthly){
    page.Children.Add(UI.Card(UI.Text(report.Intro,16)));
    var actions=new WrapPanel{Margin=new Thickness(0,0,0,15)};
    actions.Children.Add(UI.Button("Word belgesi oluştur",()=>{string path=Reports.Export(pet.P,start,end,true);status.Text="Rapor Raporlar klasörüne kaydedildi.";Reports.Open(path);},true));
    actions.Children.Add(UI.Button("Yazdırılabilir raporu aç",()=>{string path=Reports.Export(pet.P,start,end,true);Reports.Open(System.IO.Path.ChangeExtension(path,"html"));}));
    page.Children.Add(actions);
   }
   foreach(var section in report.Sections)AddReportSection(section,start);
  }
  void AddReportSection(ReportSection section,DateTime start){
   var h=UI.Text(section.Title,19);h.FontWeight=FontWeights.SemiBold;h.Margin=new Thickness(0,8,0,10);page.Children.Add(h);
   if(section.IsWeeklyRoutineTable||section.IsWeeklyDrinksTable){
    AddWeeklyReportTable(section,start);
    foreach(var paragraph in section.Paragraphs){
     var note=UI.Text(paragraph,13,UI.Muted);note.Margin=new Thickness(0,0,0,5);page.Children.Add(note);
    }
    return;
   }
   foreach(var paragraph in section.Paragraphs)page.Children.Add(UI.Card(UI.Text(paragraph,14)));
   foreach(var row in section.Rows)page.Children.Add(UI.Card(UI.Text(string.Join("  ·  ",row.Select((cell,index)=>section.Headers[index]+": "+cell)),14)));
  }
  void AddWeeklyReportTable(ReportSection section,DateTime start){
   bool routine=section.IsWeeklyRoutineTable;
   var table=new Grid{MinWidth=routine?600:0,Margin=new Thickness(0,0,0,12)};
   table.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star),MinWidth=routine?194:0});
   for(int col=1;col<section.Headers.Length;col++)
    table.ColumnDefinitions.Add(new ColumnDefinition{Width=routine?new GridLength(58):new GridLength(1,GridUnitType.Star)});

   for(int row=0;row<=section.Rows.Count;row++){
    table.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    var values=row==0?section.Headers:section.Rows[row-1];
    for(int col=0;col<values.Length;col++){
     UIElement content;
     if(!routine||row==0||col==0){
      var label=UI.Text(routine&&row==0&&col>0?values[col].Replace(" ","\n"):values[col],14);
      if(col>0)label.TextAlignment=TextAlignment.Center;
      if(row==0)label.FontWeight=FontWeights.SemiBold;
      label.VerticalAlignment=VerticalAlignment.Center;
      content=label;
     }else{
      DateTime day=start.AddDays(col-1);
      bool done=values[col]=="✓";
      var mark=UI.Text(values[col],14,done?UI.B(UI.OliveColor):UI.Muted);
      mark.TextAlignment=TextAlignment.Center;
      mark.VerticalAlignment=VerticalAlignment.Center;
      if(done)mark.FontWeight=FontWeights.SemiBold;
      string description=values[0]+" · "+day.ToString("d MMMM yyyy",CultureInfo.GetCultureInfo("tr-TR"))+(done?" · Kayıtlı tik var":" · Kayıtlı tik yok");
      mark.ToolTip=description;
      System.Windows.Automation.AutomationProperties.SetName(mark,description);
      content=mark;
     }
     var cell=new Border{Child=content,Padding=new Thickness(7,6,7,6),Background=UI.B(row==0?UI.SoftColor:row%2==0?UI.SurfaceColor:UI.PaperColor),BorderBrush=UI.B(UI.BorderColor),BorderThickness=new Thickness(0,0,1,1)};
     Grid.SetRow(cell,row);Grid.SetColumn(cell,col);table.Children.Add(cell);
    }
   }
   page.Children.Add(new ScrollViewer{Content=table,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled});
  }
 }
 public class RoutineRecordEditor:Window {
  public RoutineRecord Value;
  public RoutineRecordEditor(Window owner,Preferences p,string group,DateTime date){
   bool skin=SectionNames.IsCare(p,group),sport=group=="sport";
   Owner=owner;Title=sport?"Spor notum":skin?"Cilt bakımı notum":"Rutin notum";Width=500;Height=Math.Min(skin?760:550,SystemParameters.WorkArea.Height-40);WindowStartupLocation=WindowStartupLocation.CenterOwner;Background=UI.B(UI.PageBackground);FontFamily=UI.AppFont;
   var panel=new StackPanel{Margin=new Thickness(24)};Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
   var previous=p.RoutineRecords.LastOrDefault(r=>r.Date==Tracking.Key(date)&&r.Group==group);
   panel.Children.Add(UI.Text(SectionNames.Title(p,group),23));panel.Children.Add(UI.Text(date.ToString("dd MMMM yyyy",CultureInfo.GetCultureInfo("tr-TR")),14,UI.Muted));
   var state=new ComboBox{Name="RoutineStatus",Padding=new Thickness(8),Margin=new Thickness(0,10,0,12),FontSize=16};foreach(string value in new[]{"Kaydettim","Yaptım","Bugün atladım"})state.Items.Add(value);state.SelectedItem=previous==null?"Kaydettim":previous.Status;if(state.SelectedIndex<0)state.SelectedIndex=0;panel.Children.Add(state);
   panel.Children.Add(UI.Text(sport?"Antrenman notum · isteğe bağlı":"Günün notu · isteğe bağlı",13,UI.Muted));
   if(sport)panel.Children.Add(UI.Text("Yaptığın egzersizleri, süreyi ve nasıl hissettiğini buraya yazabilirsin.",13,UI.Muted));
   var note=UI.Input(previous==null?"":previous.Note,1500);note.Name="RoutineNote";note.Height=skin?90:140;note.TextWrapping=TextWrapping.Wrap;note.AcceptsReturn=true;panel.Children.Add(note);
   var checks=new Dictionary<SkinProduct,CheckBox>();TextBox dryness=null,redness=null,blemishes=null;
   if(skin){
    panel.Children.Add(UI.Text("Bugün kullandığım ürünler",16));
    foreach(var product in p.Products.Where(x=>x.Active||previous!=null&&previous.ProductIds!=null&&previous.ProductIds.Contains(x.Id))){var check=UI.Check(product.Name,previous!=null&&previous.ProductIds!=null&&previous.ProductIds.Contains(product.Id));checks[product]=check;panel.Children.Add(check);}
    if(checks.Count==0)panel.Children.Add(UI.Text("Ürünlerini üç çizgi menüsündeki Ürünlerim sayfasından ekleyebilirsin.",13,UI.Muted));
    panel.Children.Add(UI.Text("Kendi cilt gözlemim · 0 yok, 5 çok · isteğe bağlı",15));
    Func<string,string,int?,TextBox> score=(label,key,value)=>{panel.Children.Add(UI.Text(label,13,UI.Muted));var box=UI.Input(value.HasValue?value.Value.ToString():"",1);box.Name=key;panel.Children.Add(box);return box;};
    dryness=score("Kuruluk","SkinDryness",previous==null?null:previous.Dryness);redness=score("Kızarıklık","SkinRedness",previous==null?null:previous.Redness);blemishes=score("Sivilce görünümü","SkinBlemishes",previous==null?null:previous.Blemishes);
   }
   var error=UI.Text("",13,UI.B(UI.ClayColor));panel.Children.Add(error);
   var save=UI.Button(sport?"Spor notunu kaydet":"Rutin notunu kaydet",()=>{
    int? dry=null,red=null,blem=null;if(!Tracking.CanEdit(date,DateTime.Now)){error.Text="Bu günün kayıt penceresi kapandı.";return;}
    if(skin&&(!Score(dryness.Text,out dry)||!Score(redness.Text,out red)||!Score(blemishes.Text,out blem))){error.Text="Puanları boş bırak veya 0–5 arasında yaz.";return;}
    Value=new RoutineRecord{Date=Tracking.Key(date),Group=group,Status=(string)state.SelectedItem,Note=note.Text.Trim(),ProductIds=checks.Where(c=>c.Value.IsChecked==true).Select(c=>c.Key.Id).ToList(),Dryness=dry,Redness=red,Blemishes=blem};DialogResult=true;
   },true);save.Name="SaveRoutineRecord";panel.Children.Add(save);
  }
  static bool Score(string text,out int? value){value=null;if(string.IsNullOrWhiteSpace(text))return true;int x;if(!int.TryParse(text,out x)||x<0||x>5)return false;value=x;return true;}
 }
 public class ProductEditor:Window {
  public SkinProduct Value;
  public ProductEditor(Window owner,SkinProduct product){Owner=owner;Title="Ürün kaydı";Width=460;Height=570;WindowStartupLocation=WindowStartupLocation.CenterOwner;Background=UI.B(UI.PageBackground);FontFamily=UI.AppFont;var panel=new StackPanel{Margin=new Thickness(24)};Content=panel;panel.Children.Add(UI.Text("Güncel ürünüm",24));panel.Children.Add(UI.Text("Ürün adı",13,UI.Muted));var name=UI.Input(product==null?"":product.Name,160);panel.Children.Add(name);panel.Children.Add(UI.Text("Ürün türü",13,UI.Muted));var category=new ComboBox{FontSize=16,Padding=new Thickness(8),Margin=new Thickness(0,6,0,12)};foreach(var s in ProductKnowledge.Categories)category.Items.Add(s);category.SelectedItem=product==null?"Diğer":product.Category;if(category.SelectedIndex<0)category.SelectedIndex=category.Items.Count-1;panel.Children.Add(category);panel.Children.Add(UI.Text("Etiketteki içerikler isteğe bağlı",13,UI.Muted));var ingredients=UI.Input(product==null?"":product.Ingredients,700);ingredients.Height=75;ingredients.TextWrapping=TextWrapping.Wrap;panel.Children.Add(ingredients);var started=new DatePicker{SelectedDate=product==null?DateTime.Today:ParseDate(product.Started),FontFamily=UI.AppFont,FontSize=15,Margin=new Thickness(0,4,0,10)};panel.Children.Add(UI.Text("Kullanmaya başladığım tarih",13,UI.Muted));panel.Children.Add(started);var active=UI.Check("Şu anda kullanıyorum",product==null||product.Active);panel.Children.Add(active);panel.Children.Add(UI.Button("Ürünü kaydet",()=>{if(string.IsNullOrWhiteSpace(name.Text))return;Value=new SkinProduct{Name=name.Text.Trim(),Category=(string)category.SelectedItem,Ingredients=ingredients.Text.Trim(),Started=Tracking.Key(started.SelectedDate??DateTime.Today),Active=active.IsChecked==true};DialogResult=true;},true));}
  static DateTime ParseDate(string s){DateTime date;return DateTime.TryParse(s,out date)?date:DateTime.Today;}
 }
 public class MeasurementEditor:Window {
  public Measurement Value;
  public MeasurementEditor(Window owner){Owner=owner;Title="Ölçüm ekle";Width=480;Height=Math.Min(760,SystemParameters.WorkArea.Height-40);WindowStartupLocation=WindowStartupLocation.CenterOwner;Background=UI.B(UI.PageBackground);FontFamily=UI.AppFont;var panel=new StackPanel{Margin=new Thickness(24)};Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};panel.Children.Add(UI.Text("Yeni ölçümüm",24));var date=new DatePicker{SelectedDate=DateTime.Today,FontSize=16,Margin=new Thickness(0,10,0,12)};panel.Children.Add(date);var values=new List<TextBox>();foreach(string label in new[]{"Omuz cm","Göğüs cm","Bel karın cm","Basen cm","Kilo kg","Yağ yüzde","VKİ","Kol cm tek veya çift değer","Bacak cm","Not"}){panel.Children.Add(UI.Text(label,13,UI.Muted));var box=UI.Input("",150);values.Add(box);panel.Children.Add(box);}panel.Children.Add(UI.Button("Ölçümü kaydet",()=>{if(!date.SelectedDate.HasValue||date.SelectedDate.Value.Year<2025)return;Value=new Measurement{Id=Guid.NewGuid().ToString("N"),Date=Tracking.Key(date.SelectedDate.Value),MeasuredOn=Tracking.Key(date.SelectedDate.Value),Shoulder=values[0].Text,Chest=values[1].Text,Waist=values[2].Text,Hip=values[3].Text,Weight=values[4].Text,Fat=values[5].Text,Bmi=values[6].Text,Arm=values[7].Text,Leg=values[8].Text,Notes=values[9].Text,Source="Elle girildi"};DialogResult=true;},true));}
 }
}
