using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LucyDesktop {
 public partial class PetWindow {
  internal const int CameraKiss=6;
  BitmapSource kissOpen,kissClosed;

  static bool IsCameraMove(AdventureMove move){
   return move>=AdventureMove.KissRise&&move<=AdventureMove.KissRun;
  }

  public void GiveKiss(){
   if(FocusActive||DateTime.Now<snoozeUntil){
    Say(new Notice{Title="Birazdan öpücük!",Text="Hatırlatmalara devam ettiğinde öpücüğümü verebilirim."},true);
    return;
   }
   if(settings!=null)settings.Close();
   if(userHidden)ShowPet();
   BeginAdventure(CameraKiss,0);
  }

  void PlanCameraKiss(AdventureSession a){
   var dpi=Dpi();
   var monitor=System.Windows.Forms.Screen.PrimaryScreen.Bounds;
   a.CameraArea=new Rect(monitor.Left/dpi.X,monitor.Top/dpi.Y,monitor.Width/dpi.X,monitor.Height/dpi.Y);
   var middle=new Point(a.CameraArea.Left+a.CameraArea.Width*.5,a.Cursor.Y);
   double facing=Direction(a.Cursor,middle);
   a.Add(AdventureMove.KissRise,a.Cursor,.52,facing);
   Walk(a,middle);
   a.Add(AdventureMove.KissTurn,middle,.46,facing);
   a.Add(AdventureMove.KissApproach,middle,3.55,1);
   a.Add(AdventureMove.KissContact,middle,1.28,1);
   a.Add(AdventureMove.KissBack,middle,2.85,1);
   double homeFacing=Direction(middle,a.Home);
   a.Add(AdventureMove.KissTurnBack,middle,.44,homeFacing);
   Walk(a,new Point(middle.X,a.Home.Y));
   double runTime=AdventureMath.Clamp((a.Home-a.Cursor).Length/(a.Size*2.8),.24,1.70);
   a.Add(AdventureMove.KissRun,a.Home,runTime,homeFacing);
   a.Add(AdventureMove.Idle,a.Home,.26,1);
  }

  void LoadCameraKiss(){
   if(kissOpen!=null)return;
   var open=Sprites.Load("lucy-camera-kiss.png");
   var closed=Sprites.Load("lucy-camera-kiss-closed.png");
   kissClosed=closed;
   kissOpen=open;
  }

  static Rect GroundedKissPose(AdventureFrame frame,Point floor,double size,double width){
   return new Rect(floor.X-size*width*.5,floor.Y-size*(frame.Anchor+frame.Bounds.Bottom),size*width,size);
  }

  void DrawCameraKiss(AdventureSession a,AdventureBeat beat,double elapsed,double u){
   double s=a.Size;
   var move=beat.Move;
   var stage=a.Stage;
   Point floor=beat.From;
   if(move==AdventureMove.KissRise){
    double blend=AdventureMath.Smooth((u-.12)/.80);
    var sitting=new Rect(floor.X-s*.5,floor.Y-s*idleMotion.Anchor,s,s);
    var standing=GroundedKissPose(motionFrames[0],floor,s,1);
    sitting.Offset(0,-s*.045*Math.Sin(Math.PI*u));
    stage.DrawKissPose(floor,idleMotion.Bitmap,sitting,false,motionFrames[0].Bitmap,standing,beat.Facing<0,blend,blend);
    return;
   }
   if(move==AdventureMove.KissTurn||move==AdventureMove.KissTurnBack){
    double front=move==AdventureMove.KissTurn?u:1-u;
    double blend=AdventureMath.Smooth((front-.28)/.40);
    double pivot=Math.Sin(Math.PI*front);
    var side=GroundedKissPose(motionFrames[0],floor,s,1-.43*pivot);
    side.Offset(-beat.Facing*s*.16*pivot,0);
    var face=GroundedKissPose(motionFrames[FrontRun+1],floor,s,1-.16*pivot);
    stage.DrawKissPose(floor,motionFrames[0].Bitmap,side,beat.Facing<0,motionFrames[FrontRun+1].Bitmap,face,false,blend,1);
    return;
   }
   if(move==AdventureMove.KissRun){
    double pace=u-.72*Math.Sin(2*Math.PI*u)/(2*Math.PI);
    floor=AdventureMath.Lerp(beat.From,beat.To,pace);
    // Reuse Lucy's planted and airborne side silhouettes for the gallop.
    double phase=elapsed*3.5;
    int index=u<.05||u>.91?0:KissGallopFrames[(int)(phase*KissGallopFrames.Length)%KissGallopFrames.Length];
    var run=GroundedKissPose(motionFrames[index],floor,s,1);
    run.Offset(0,-s*.085*Math.Pow(Math.Sin(phase*Math.PI),2)*Math.Sin(Math.PI*u));
    stage.DrawKissPose(floor,motionFrames[index].Bitmap,run,beat.Facing<0,null,Rect.Empty,false,0,1);
    return;
   }

   // A single projection drives the approach and the walk backwards.
   var screen=a.CameraArea;
   bool contact=move==AdventureMove.KissContact;
   double travel=contact?1:move==AdventureMove.KissBack?1-u:u;
   double depth=travel-.28*Math.Sin(2*Math.PI*travel)/(2*Math.PI);
   double farWidth=s*.46;
   double nearWidth=Math.Min(screen.Width*.99,screen.Height*1.90);
   double width=farWidth*Math.Pow(nearWidth/farWidth,depth);
   double naturalHeight=width*kissOpen.PixelHeight/kissOpen.PixelWidth;
   double torsoRoom=AdventureMath.Clamp(screen.Height*1.36-naturalHeight,0,naturalHeight*.16);
   double closeHeight=naturalHeight+torsoRoom*AdventureMath.Smooth((depth-.69)/.31);
   double closeBlend=AdventureMath.Smooth((depth-.665)/.105);
   var frontal=motionFrames[FrontRun+1];
   var start=GroundedKissPose(frontal,floor,s,1);
   var glass=new Point(screen.Left+screen.Width*.5,screen.Top+screen.Height*.5);
   var mouth=AdventureMath.Lerp(new Point(floor.X,start.Top+s*.517),glass,AdventureMath.Smooth(Math.Pow(depth,3.8)));
   double gait=elapsed*(move==AdventureMove.KissBack?1.7:2.15);
   if(move==AdventureMove.KissBack)gait=-gait;
   double steadies=AdventureMath.Smooth((depth-.53)/.14);
   double walkWeight=contact?0:AdventureMath.Smooth(travel/.085)*(1-steadies);
   double walkSize=width/.46;
   mouth.X+=Math.Sin(gait*Math.PI*2)*walkSize*.021*walkWeight;
   mouth.Y-=Math.Pow(Math.Sin(gait*Math.PI*2),2)*walkSize*.027*walkWeight;
   int step=(int)Math.Floor((gait+20)*4)%4;
   bool liftPaws=step%2==0&&walkWeight>.015;
   var stride=liftPaws?motionFrames[FrontRun]:frontal;
   double strideMouth=liftPaws?.577:.517;
   double walkWidth=walkSize*(1-.10*steadies);
   var walk=new Rect(mouth.X-walkWidth*.5,mouth.Y-walkSize*strideMouth,walkWidth,walkSize);
   var close=new Rect(mouth.X-width*.507,mouth.Y-closeHeight*.615,width,closeHeight);

   if(!contact){
    stage.DrawKissPose(floor,stride.Bitmap,walk,step>=2&&walkWeight>.015,kissOpen,close,false,closeBlend,1-AdventureMath.Smooth(depth/.55));
    return;
   }

   // The grip remains fixed while Lucy closes her eyes and leans her muzzle into the glass.
   double eyes=AdventureMath.Smooth((elapsed-.12)/.19)*(1-AdventureMath.Smooth((elapsed-.91)/.28));
   double press=AdventureMath.Smooth((elapsed-.25)/.29)*(1-AdventureMath.Smooth((elapsed-.65)/.40));
   double breath=AdventureMath.Smooth((elapsed-.42)/.23)*(1-AdventureMath.Smooth((elapsed-.69)/.48));
   stage.DrawKissPose(floor,kissOpen,close,false,kissClosed,close,false,eyes,0);
   stage.DrawGlassContact(kissClosed,close,glass,press,breath);
  }

  internal void VerifyCameraKiss(string folder){
   var a=adventure;
   var screen=a.CameraArea;
   var stage=a.Stage;
   var middle=screen.Left+screen.Width*.5;
   var walk=a.Beats.First(b=>b.Move==AdventureMove.Walk);
   var approach=a.Beats.First(b=>b.Move==AdventureMove.KissApproach);
   var contact=a.Beats.First(b=>b.Move==AdventureMove.KissContact);
   var back=a.Beats.First(b=>b.Move==AdventureMove.KissBack);
   var run=a.Beats.First(b=>b.Move==AdventureMove.KissRun);
   if(walk.From.Y!=walk.To.Y||walk.To.X!=middle||run.To!=a.Home||run.Duration>=walk.Duration)
    throw new InvalidOperationException("The kiss must begin with a horizontal walk to center and finish with a run home.");
   var actual=new Rect(stage.Left,stage.Top,stage.Width,stage.Height);
   if((actual.TopLeft-screen.TopLeft).Length>2||(actual.BottomRight-screen.BottomRight).Length>2)
    throw new InvalidOperationException("The close-up stage must span the full monitor. Expected "+screen+", found "+actual+".");

   DrawAdventure(a,approach,approach.Duration*.40);
   var distant=stage.ActorBounds;
   DrawAdventure(a,approach,approach.Duration*.78);
   var near=stage.ActorBounds;
   SaveAdventureStage(a,System.IO.Path.Combine(folder,"camera-kiss-approach.png"));
   if(near.Width<=distant.Width*1.3)throw new InvalidOperationException("Approaching the glass must increase perspective scale.");

   DrawAdventure(a,approach,approach.Duration);
   var atGlass=stage.ActorBounds;
   DrawAdventure(a,contact,0);
   if(stage.ActorBounds!=atGlass||atGlass.Width<Math.Min(screen.Width,screen.Height)*.9||
     Math.Abs(atGlass.Left+atGlass.Width*.507-middle)>.5||
     Math.Abs(atGlass.Top+atGlass.Height*.615-screen.Top-screen.Height*.5)>.5)
    throw new InvalidOperationException("The kiss must meet the center of the monitor without jumping.");
   DrawAdventure(a,contact,contact.Duration*.47);
   if(stage.Actor.Source!=kissClosed||stage.ActorBounds!=atGlass)
    throw new InvalidOperationException("Lucy must close her eyes while keeping her grip fixed.");
   SaveAdventureStage(a,System.IO.Path.Combine(folder,"camera-kiss.png"));

   DrawAdventure(a,back,0);
   if(stage.ActorBounds!=atGlass)throw new InvalidOperationException("The retreat must start at the glass.");
   DrawAdventure(a,back,back.Duration*.22);
   if((stage.ActorBounds.TopLeft-near.TopLeft).Length>1||(stage.ActorBounds.BottomRight-near.BottomRight).Length>1)
    throw new InvalidOperationException("The retreat must reverse the perspective path.");
   AdvanceAdventure(a.Started+a.Duration+.01);
   var corner=CornerPosition(Area());
   if(AdventureActive||pet.Source!=lucyFrames[0]||(new Point(Left,Top)-corner).Length>2)
    throw new InvalidOperationException("The kiss must restore Lucy's home portrait.");
  }

  static readonly int[] KissGallopFrames={0,5,6,7};
 }

 sealed partial class AdventureStage {
  readonly Image kissMuzzle=new Image{IsHitTestVisible=false,Stretch=Stretch.Fill,Visibility=Visibility.Collapsed};
  readonly Ellipse kissBreath=new Ellipse{IsHitTestVisible=false,Visibility=Visibility.Collapsed};
  static readonly Brush KissMuzzleMask=KissRadialMask(.507,.604,.243,.139,Colors.Black);
  static readonly Brush KissBreathFill=KissRadialMask(.47,.43,.5,.5,Color.FromArgb(82,251,238,224));
  static readonly Brush KissChestMask=MakeKissChestMask();

  static Brush KissRadialMask(double x,double y,double rx,double ry,Color color){
   var brush=new RadialGradientBrush{Center=new Point(x,y),GradientOrigin=new Point(x,y),RadiusX=rx,RadiusY=ry};
   brush.GradientStops.Add(new GradientStop(color,0));
   brush.GradientStops.Add(new GradientStop(color,.26));
   brush.GradientStops.Add(new GradientStop(Color.FromArgb(0,color.R,color.G,color.B),1));
   brush.Freeze();
   return brush;
  }

  static Brush MakeKissChestMask(){
   var brush=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(0,1)};
   brush.GradientStops.Add(new GradientStop(Colors.Black,.93));
   brush.GradientStops.Add(new GradientStop(Colors.Transparent,1));
   brush.Freeze();
   return brush;
  }

  void InstallCameraLayers(){
   kissMuzzle.OpacityMask=KissMuzzleMask;
   RenderOptions.SetBitmapScalingMode(kissMuzzle,BitmapScalingMode.HighQuality);
   kissBreath.Fill=KissBreathFill;
   Surface.Children.Add(kissMuzzle);
   Surface.Children.Add(kissBreath);
  }

  void ClearGlassContact(){
   kissMuzzle.Visibility=kissBreath.Visibility=Visibility.Collapsed;
  }

  void PlaceKissImage(Image image,BitmapSource bitmap,Rect rect,bool mirror,double opacity){
   image.Opacity=opacity;
   if(bitmap==null||opacity<=0)return;
   image.Source=bitmap;
   image.Width=rect.Width;
   image.Height=rect.Height;
   image.OpacityMask=rect.Width>rect.Height?KissChestMask:null;
   image.RenderTransformOrigin=new Point(.5,.5);
   image.RenderTransform=mirror?KissMirror:Transform.Identity;
   Canvas.SetLeft(image,rect.Left-Left);
   Canvas.SetTop(image,rect.Top-Top);
  }

  static readonly ScaleTransform KissMirror=MakeKissMirror();

  static ScaleTransform MakeKissMirror(){
   var mirror=new ScaleTransform(-1,1);
   mirror.Freeze();
   return mirror;
  }

  public void DrawKissPose(Point floor,BitmapSource first,Rect firstRect,bool firstMirror,BitmapSource second,Rect secondRect,bool secondMirror,double mix,double shadowWeight){
   currentBeat=null;
   Floor=floor;
   ActorBounds=mix<.5?firstRect:secondRect;
   ClearGlassContact();
   if(mix<=0||second==null){
    previousPose.Opacity=0;
    PlaceKissImage(Actor,first,firstRect,firstMirror,1);
   }else{
    double fade=firstRect==secondRect?0:secondRect.Width>secondRect.Height?AdventureMath.Smooth((mix-.38)/.62):mix;
    PlaceKissImage(previousPose,first,firstRect,firstMirror,1-fade);
    PlaceKissImage(Actor,second,secondRect,secondMirror,mix);
   }
   DrawFootShadow(floor.X-Left,floor.Y-Top,1,0,shadowWeight);
  }

  public void DrawGlassContact(BitmapSource bitmap,Rect pose,Point glass,double press,double breath){
   kissMuzzle.Visibility=press>0?Visibility.Visible:Visibility.Collapsed;
   kissBreath.Visibility=breath>0?Visibility.Visible:Visibility.Collapsed;
   if(press>0){
    double expansion=1+press*.19;
    kissMuzzle.Source=bitmap;
    kissMuzzle.Width=pose.Width*expansion;
    kissMuzzle.Height=pose.Height*expansion;
    kissMuzzle.Opacity=press;
    Canvas.SetLeft(kissMuzzle,glass.X+(pose.Left-glass.X)*expansion-Left);
    Canvas.SetTop(kissMuzzle,glass.Y+(pose.Top-glass.Y)*expansion-Top-press*pose.Height*.013);
   }
   if(breath>0){
    kissBreath.Width=pose.Width*(.20+.05*breath);
    kissBreath.Height=pose.Height*(.10+.04*breath);
    kissBreath.Opacity=breath;
    Canvas.SetLeft(kissBreath,glass.X-Left-kissBreath.Width*.48);
    Canvas.SetTop(kissBreath,glass.Y-Top-kissBreath.Height*.32);
   }
  }
 }
}
