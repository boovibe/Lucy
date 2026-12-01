using System;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LucyDesktop {
 internal sealed class ArtCard {
  public readonly int Id;
  public readonly string Title,Artist,Detail;
  public ArtCard(int id,string title,string artist,string detail){Id=id;Title=title;Artist=artist;Detail=detail;}
  public string Url {get{return "https://www.artic.edu/artworks/"+Id;}}
  public BitmapSource LoadImage(){
   var file=Path.Combine("art",Id+".jpg");
   if(!File.Exists(Path.Combine(Store.Root,"assets",file)))return null;
   try{return Sprites.Load(file);}
   catch(IOException){return null;}
   catch(FormatException){return null;}
   catch(NotSupportedException){return null;}
  }
 }

 internal static class DailyArt {
  // Original Turkish notes; the source button opens the museum collection record.
  static readonly ArtCard[] Collection={
   new ArtCard(27992,"Grande Jatte Adası’nda Pazar","Georges Seurat","Yan yana duran küçük renk noktaları, tabloya uzaktan bakınca gözümüzde birleşir."),
   new ArtCard(11320,"Âdem","Auguste Rodin","Bronz figürün bükülen duruşu ve aşağı sarkan eli, dengeyi ve ağırlığı hissettirir."),
   new ArtCard(28560,"Yatak Odası","Vincent van Gogh","Van Gogh, Arles’daki odasını üç kez resmetti. Bu resim o üç versiyondan biri."),
   new ArtCard(24645,"Kanagawa Açıklarında Büyük Dalga","Katsushika Hokusai","Bu ahşap baskıda uzaktaki Fuji Dağı, dev dalganın hemen altında küçücük görünür."),
   new ArtCard(111442,"Çocuğun Banyosu","Mary Cassatt","Yukarıdan bakış ve desenli kumaşlar, gündelik bir banyo anını tabloya dönüştürür."),
   new ArtCard(91194,"Altın Kuş","Constantin Brâncuși","Brâncuși, uçuş hissini kanat çizmeden, yukarı doğru incelen parlak bir biçimle verir."),
   new ArtCard(16568,"Nilüferler","Claude Monet","Monet’nin Giverny’deki bahçesinden: Ufuk çizgisi yok; yalnızca su, yansımalar ve çiçekler."),
   new ArtCard(719,"Calais Burjuvaları: Jean d’Aire","Auguste Rodin","Jean d’Aire elinde şehrin anahtarını tutar. Bu figür, altı kişilik bir anıt için tasarlandı."),
   new ArtCard(20684,"Paris Sokağı; Yağmurlu Gün","Gustave Caillebotte","Şemsiyeler ve ıslak taşlarla dolu bu sahnenin ortasında bir sokak lambası durur."),
   new ArtCard(14655,"İki Kız Kardeş (Terasta)","Pierre-Auguste Renoir","Tablonun adına rağmen iki model kardeş değildi. Kırmızı şapka ilk bakışta göze çarpar."),
   new ArtCard(14572,"Şapkacı Dükkânı","Edgar Degas","Raflardaki renkli şapkalar sahneyi sarar. Ortadaki kadın elindeki şapkayı inceler."),
   new ArtCard(111628,"Gece Kuşları","Edward Hopper","Işıklı lokantanın geniş camı bizi içeriye baktırır. Sokağa açılan bir kapı ise görünmez."),
   new ArtCard(87479,"Meryem’in Göğe Yükselişi","El Greco","Mezarın çevresinde toplanan figürler aşağıda, Meryem ve melekler yukarıda yer alır."),
   new ArtCard(111436,"Elma Sepeti","Paul Cézanne","Masanın kenarı örtünün iki yanında hizalanmaz. Bakış açısı sanki resmin içinde değişir."),
   new ArtCard(16963,"Düşüşten Sonra Havva","Auguste Rodin","Yüzünü saklayan mermer figür kollarını gövdesine dolayarak içine kapanır."),
   new ArtCard(14586,"Şairin Bahçesi","Vincent van Gogh","Van Gogh, Arles’daki bir parkı mavi gökyüzü ve sarı yeşil fırça izleriyle canlandırır."),
   new ArtCard(148413,"Apollon’un Başı","Antoine Bourdelle","Heykeltıraş, klasik bir tanrı başını belirgin hatlar ve sert yüzey geçişleriyle yorumlar."),
   new ArtCard(24306,"Mavi ve Yeşil Müzik","Georgia O’Keeffe","O’Keeffe, müziği bir sahneyle anlatmak yerine ritmi renk ve kıvrımlarla resmeder."),
   new ArtCard(14620,"Pourville’de Uçurum Yolu","Claude Monet","Kıyıdaki iki küçük figüre bak: Eğilen otlar ve kısa fırça izleri rüzgârı hissettirir."),
   new ArtCard(25865,"Ringa Ağı","Winslow Homer","İki balıkçı, dalgalı denizde ağır bir ağı çeker. Resmin dengesi teknenin eğimine bağlı."),
   new ArtCard(87643,"Mezardaki İki Havari","Henry Ossawa Tanner","Mezarın içinden gelen ışık, karanlıkta duran iki figürün yüzüne ve giysilerine vurur."),
   new ArtCard(80607,"Otoportre","Vincent van Gogh","Van Gogh, yüzüne ve arka plana kısa, değişik yönlere giden renkli fırça izleri bırakır."),
   new ArtCard(61603,"Paris Operası’nda Bale","Edgar Degas","Degas, baleyi sahneden ve orkestradan parçalar gösteren alışılmadık bir açıyla çizer."),
   new ArtCard(28067,"Yaşlı Gitarist","Pablo Picasso","Picasso’nun Mavi Dönem’inden: Kahverengi gitar resmin mavi tonlarından ayrılır."),
   new ArtCard(27987,"Jacques ve Berthe Lipchitz","Amedeo Modigliani","Modigliani, heykeltıraş arkadaşıyla eşini ince yüz hatları ve uzun boyunlarla resmeder."),
   new ArtCard(16571,"Normandiya Treninin Gelişi","Claude Monet","Gare Saint-Lazare’da buhar, demir çatının çizgilerini ve gelen trenin hatlarını yumuşatır."),
   new ArtCard(64818,"Buğday Yığınları (Yaz Sonu)","Claude Monet","Monet aynı yığınları farklı ışıklarda resmetti. Burada gölgeler maviye çalıyor."),
   new ArtCard(100829,"Açık Mavi Kadifede Manolyalar","Martin Johnson Heade","Açık renkli manolya yaprakları, mavi kadifenin kıvrımları üzerinde ışığı toplar."),
  };
  public static ArtCard ForDate(DateTime day){
   return Collection[(int)(day.Date.Ticks/TimeSpan.TicksPerDay%Collection.Length)];
  }
  public static bool IsDue(DateTime now,string seenDate){
   return now.Hour>=11&&seenDate!=TaskState.Day(now);
  }
 }

 public partial class PetWindow {
  TextBlock bubbleArtworkTitle;
  Image bubbleArtworkImage;

  void BuildArtworkContent(Grid body,StackPanel copy){
   bubbleArtworkTitle=UI.Text("",13);
   bubbleArtworkTitle.FontWeight=FontWeights.SemiBold;
   bubbleArtworkTitle.Margin=new Thickness(0,0,0,3);
   bubbleArtworkTitle.Visibility=Visibility.Collapsed;
   copy.Children.Add(bubbleArtworkTitle);
   bubbleArtworkImage=new Image{
    Width=98,Height=111,Margin=new Thickness(12,0,0,0),Stretch=Stretch.Uniform,
    VerticalAlignment=VerticalAlignment.Top,Visibility=Visibility.Collapsed
   };
   RenderOptions.SetBitmapScalingMode(bubbleArtworkImage,BitmapScalingMode.HighQuality);
   Grid.SetColumn(bubbleArtworkImage,1);
   body.Children.Add(bubbleArtworkImage);
  }

  void SetArtwork(ArtCard card){
   bool art=card!=null;
   bubbleArtworkTitle.Text=art?card.Title:"";
   bubbleArtworkTitle.Visibility=art?Visibility.Visible:Visibility.Collapsed;
   bubbleArtworkImage.Source=art?card.LoadImage():null;
   bubbleArtworkImage.Visibility=bubbleArtworkImage.Source==null?Visibility.Collapsed:Visibility.Visible;
   AutomationProperties.SetName(bubbleArtworkImage,art?card.Title+" — "+card.Artist:"");
   bubbleText.MaxHeight=art?double.PositiveInfinity:78;
   bubbleText.LineHeight=art?16:19;
   bubbleActions.Margin=new Thickness(0,art?7:12,0,0);
  }

  void ShowArtToday(){ShowArt(DateTime.Now,true);}
  void ShowArt(DateTime now,bool manual){
   var card=DailyArt.ForDate(now);
   var notice=new Notice{Title="Sanatta bugün",Text=card.Artist+" · "+card.Detail,Url=card.Url,Artwork=card};
   Say(notice,manual);
   if(current!=notice)return;
   var day=TaskState.Day(now);
   if(P.ArtSeenDate==day)return;
   P.ArtSeenDate=day;
   Save();
  }

  void TryShowDailyArt(DateTime now){
   if(Store.TestMode||!DailyArt.IsDue(now,P.ArtSeenDate)||adventure!=null||pending.Count!=0||now<nextNotice||
    bubble.Visibility==Visibility.Visible||settings!=null||activePetMenu!=null||dragging||!IsVisible||
    Native.Fullscreen(new System.Windows.Interop.WindowInteropHelper(this).Handle))return;
   ShowArt(now,false);
  }
 }
}
