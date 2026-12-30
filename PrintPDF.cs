using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Reflection;
[assembly: AssemblyVersion("1.0.1.0")]
[assembly: AssemblyProduct("PrintPDF")]

class PrintPDF {
 static readonly string[] extensions={".psd",".psb",".tif",".tiff"};
 static string version=Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
 static string home=AppDomain.CurrentDomain.BaseDirectory;
 static void Alert(string message){MessageBox.Show(message,"PrintPDF "+version,MessageBoxButtons.OK,MessageBoxIcon.Information,MessageBoxDefaultButton.Button1,MessageBoxOptions.RightAlign|MessageBoxOptions.RtlReading);}
 static void Menu(bool add){
  foreach(string ext in extensions){
   string key=@"Software\Classes\SystemFileAssociations\"+ext+@"\shell\PrintPDF";
   if(!add){Registry.CurrentUser.DeleteSubKeyTree(key,false);continue;}
   using(var k=Registry.CurrentUser.CreateSubKey(key)){
    k.SetValue("","تحويل إلى PDF • PrintPDF");
    k.SetValue("Icon","\"" + Application.ExecutablePath + "\",0");
    k.SetValue("MultiSelectModel","Document");
    using(var c=k.CreateSubKey("command")) c.SetValue("","\""+Application.ExecutablePath+"\" \"%1\"");
   }
  }
 }
 static string available;
 static void Notify(){if(available!=null && MessageBox.Show("يتوفر إصدار أحدث "+available+"\nفتح صفحة التحميل؟","PrintPDF",MessageBoxButtons.YesNo)==DialogResult.Yes)System.Diagnostics.Process.Start("https://github.com/music-dj/PrintPDF/releases/latest");}
 static string Updates(){
  try{
   string file=Path.Combine(home,"latest.txt");
   string source=Path.Combine(home,"update-url.txt");
   string value;
   if(File.Exists(source)||!File.Exists(file)){
    var uri=new Uri(File.Exists(source)?File.ReadAllText(source).Trim():"https://github.com/music-dj/PrintPDF/releases/latest/download/version.txt");
    if(uri.Scheme!="https")return "رابط التحديث غير صالح";
    var req=System.Net.WebRequest.CreateHttp(uri);
    req.MaximumAutomaticRedirections=4; req.Timeout=3500;req.ReadWriteTimeout=1500;
    using(var resp=req.GetResponse())using(var r=new StreamReader(resp.GetResponseStream())){
     char[] buf=new char[64];value=new string(buf,0,r.ReadBlock(buf,0,64));
    }
   }else value=File.ReadAllText(file);

   var latest=new Version(value.Trim());
   if(latest>Assembly.GetExecutingAssembly().GetName().Version){available=latest.ToString();return "يتوفر إصدار أحدث "+latest;}
   return "الإصدار الحالي محدّث";
  }catch{return "تعذّر فحص التحديثات";}
 }
 [STAThread] static int Main(string[] args){
  System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
  try{
   if(args.Length==1 && (args[0]=="/install"||args[0]=="/remove")){Menu(args[0]=="/install");return 0;}
   string status=args.Length==0?Updates():"";
   if(args.Length>0){var check=System.Threading.Tasks.Task.Run((Action)(()=>Updates()));int code=ConvertFiles(args);if(check.Wait(150))Notify();return code;}
   Application.EnableVisualStyles();Notify();
   var f=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="PrintPDF "+version,Width=410,Height=200,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterScreen,AllowDrop=true};
   var pick=new Button{Text="اسحب الملفات هنا أو اضغط لاختيارها",Left=15,Top=12,Width=364,Height=65};
   pick.Click+=delegate{using(var d=new OpenFileDialog{Multiselect=true,Filter="Photoshop & TIFF|*.psd;*.psb;*.tif;*.tiff"})if(d.ShowDialog()==DialogResult.OK){f.Hide();ConvertFiles(d.FileNames);f.Close();}};
   f.DragEnter+=(s,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
   f.DragDrop+=(s,e)=>{f.Hide();ConvertFiles((string[])e.Data.GetData(DataFormats.FileDrop));f.Close();};
   f.Controls.Add(pick);
   foreach(bool add in new[]{true,false}){
    var b=new Button{Text=add?"إضافة لقائمة الزر الأيمن":"إزالة من قائمة الزر الأيمن",Left=add?200:15,Top=84,Width=179,Height=34};
    b.Click+=delegate{try{Menu(add);Alert(add?"تمت الإضافة":"تمت الإزالة");}catch(Exception ex){Alert(ex.Message);}};
    f.Controls.Add(b);
   }
   f.Controls.Add(new Label{Text=status,Left=15,Top=130,Width=364,RightToLeft=RightToLeft.Yes});
   Application.Run(f);return 0;
  }catch(Exception ex){if(Environment.GetEnvironmentVariable("PRINTPDF_TEST")=="1")File.WriteAllText("test-error.log",ex.ToString());else Alert(ex.Message);return 1;}
 }
 static int ConvertFiles(string[] paths){
  int result=0;
  foreach(string path in paths)try{
   string ext=Path.GetExtension(path).ToLowerInvariant();
   Check(Array.IndexOf(extensions,ext)>=0,"امتداد غير مدعوم");
   string dest=Path.ChangeExtension(path,"pdf");
   string temp=dest+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{
    using(var input=File.OpenRead(path))
    using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,65536)){
     var job=new PrintPDF{src=input,pdf=output};
     if(ext.StartsWith(".p"))job.Photoshop();else job.Tiff();
     job.Export();
    }
    string target=dest;
    for(int n=2;File.Exists(target);n++)target=Path.ChangeExtension(path,null)+" ("+n+").pdf";
    File.Move(temp,target);
   }finally{if(File.Exists(temp))File.Delete(temp);}
  }catch(Exception ex){result=1;if(Environment.GetEnvironmentVariable("PRINTPDF_TEST")=="1")throw;Alert(Path.GetFileName(path)+"\n"+ex.Message);}
  return result;
 }
 FileStream src,pdf;
 int w,h,channels,bits;
 double dx,dy;
 byte[] profile;
 Action<int,byte[]> row;
 static void Check(bool ok,string msg="الملف ناقص أو غير صالح"){if(!ok)throw new InvalidDataException(msg);}
 static void Read(Stream s,byte[] b,int count){
  for(int i=0;i<count;){int n=s.Read(b,i,count-i);if(n==0)throw new EndOfStreamException();i+=n;}
 }
 long Number(int size){
  long v=0;while(size-->0){int b=src.ReadByte();Check(b>=0);v=checked(v*256+b);}return v;
 }
 void Skip(long length){Check(length<=src.Length-src.Position);src.Position+=length;}
 void Photoshop(){
  Check(Number(4)==0x38425053);
  int ver=(int)Number(2);Check(ver==1||ver==2);Skip(6);
  int planes=(int)Number(2);h=checked((int)Number(4));w=checked((int)Number(4));bits=(int)Number(2);
  int mode=(int)Number(2);channels=mode==1?1:mode;
  Check((mode==1||mode==3||mode==4)&&planes>=channels&&(bits==8||bits==16),"يدعم Photoshop بتدرج رمادي أو RGB أو CMYK بعمق 8 أو 16 بت");
  Skip(Number(4));long len=Number(4),end=src.Position+len;
  while(src.Position<end){
   Check(Number(4)==0x3842494d);long id=Number(2),name=Number(1);Skip(name+1-name%2);
   long size=Number(4),next=src.Position+size+size%2;Check(next<=end);
   if(id==1005){Check(size>=16);dx=Number(4)/65536.0;Skip(4);dy=Number(4)/65536.0;}
   if(id==1039){Check(size<=67108864);profile=new byte[size];Read(src,profile,profile.Length);}
   if(id==1057){Check(size>=5);Skip(4);Check(Number(1)!=0,"أعد الحفظ مع Maximize Compatibility في فوتوشوب");}
   src.Position=next;
  }
  Skip(Number(ver==1?4:8));
  int compression=(int)Number(2);Check(compression<2,"ضغط Photoshop غير مدعوم. أعد الحفظ مع Maximize Compatibility");
  Check(w>0&&w<=300000&&h>0&&h<=300000&&planes<=56);
  int stride=w*(bits/8);
  int[] lengths=new int[channels*h];
  if(compression==1){
   for(int i=0;i<lengths.Length;i++){long n=Number(ver*2);Check(n<=2*stride+1024);lengths[i]=(int)n;}
   Skip((planes-channels)*(long)h*ver*2);
  }
  long[] pos=new long[channels];long offset=src.Position;
  for(int c=0;c<channels;c++){
   pos[c]=offset;
   for(int y=0;y<h;y++)offset+=compression==0?stride:lengths[c*h+y];
  }
  Check(offset<=src.Length);
  byte[] plane=new byte[stride],packed=new byte[2*stride+1024];
  var streams=new FileStream[channels];
  try{
   for(int c=0;c<channels;c++){streams[c]=File.OpenRead(src.Name);streams[c].Position=pos[c];}
  }catch{foreach(var s in streams)if(s!=null)s.Dispose();throw;}
  cleanup=()=>{foreach(var s in streams)s.Dispose();};
  row=(y,dst)=>{
   for(int c=0;c<channels;c++){
    if(compression==0)Read(streams[c],plane,stride);
    else{
     int n=lengths[c*h+y];Read(streams[c],packed,n);
     int j=0;
     for(int i=0;i<n;){
      int t=packed[i++];
      if(t<128){Check(i+t+1<=n);Buffer.BlockCopy(packed,i,plane,j,t+1);i+=t+1;j+=t+1;}
      else if(t>128){Check(i<n);byte v=packed[i++];for(int k=257-t;k>0;k--)plane[j++]=v;}
     }
     Check(j==stride);
    }
    for(int i=0,j=c*(bits/8);i<stride;j+=channels*(bits/8)){
     dst[j]=plane[i++];if(bits==16)dst[j+1]=plane[i++];
    }
   }
   if(channels==4)for(int i=0;i<dst.Length;i++)dst[i]^=255;
  };
 }
 Action cleanup=delegate{};
 void Tiff(){
  var decoder=new TiffBitmapDecoder(src,BitmapCreateOptions.PreservePixelFormat|BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.None);
  Check(decoder.Frames.Count==1,"ملف TIFF متعدد الصفحات غير مدعوم");
  var frame=decoder.Frames[0];var fmt=frame.Format;
  w=frame.PixelWidth;h=frame.PixelHeight;dx=frame.DpiX;dy=frame.DpiY;
  channels=fmt==PixelFormats.Cmyk32?4:fmt==PixelFormats.Gray8||fmt==PixelFormats.Gray16?1:3;
  Check(channels!=3||fmt==PixelFormats.Bgr24||fmt==PixelFormats.Rgb24||fmt==PixelFormats.Rgb48,"تنسيق TIFF غير مدعوم. احفظ نسخة مسطحة بلا قناة شفافية");
  bits=fmt.BitsPerPixel/channels;
  var meta=frame.Metadata as BitmapMetadata;
  if(meta!=null){
   object orientation=meta.GetQuery("/ifd/{ushort=274}");
   Check(orientation==null||Convert.ToInt32(orientation)==1,"احفظ TIFF باتجاه عادي");
   object icc=meta.GetQuery("/ifd/{ushort=34675}");
   if(icc is BitmapMetadataBlob)profile=((BitmapMetadataBlob)icc).GetBlobValue();
   else if(icc!=null)profile=(byte[])icc;
  }
  int stride=checked(w*fmt.BitsPerPixel/8);
  int rows=Math.Max(1,Math.Min(h,4194304/stride));
  byte[] block=new byte[rows*stride];
  row=(y,dst)=>{
   if(y%rows==0)frame.CopyPixels(new System.Windows.Int32Rect(0,y,w,Math.Min(rows,h-y)),block,stride,0);
   Buffer.BlockCopy(block,(y%rows)*stride,dst,0,stride);
   if(fmt==PixelFormats.Bgr24)for(int i=0;i<stride;i+=3){byte b=dst[i];dst[i]=dst[i+2];dst[i+2]=b;}
   if(bits==16)for(int i=0;i<stride;i+=2){byte b=dst[i];dst[i]=dst[i+1];dst[i+1]=b;}
  };
 }
 void Write(string s){byte[] b=Encoding.ASCII.GetBytes(s);pdf.Write(b,0,b.Length);}
 long[] offsets=new long[8];
 void Obj(int n,string body){offsets[n]=pdf.Position;Write(n+" 0 obj\n"+body+"\n");}
 void Export(){
  try{
   Check(dx>0&&dy>0,"تعذر تحديد دقة الطباعة");
   double unit=Math.Max(1,Math.Ceiling(Math.Max(w*72.0/dx,h*72.0/dy)/14400));
   string size=(w*72.0/dx/unit).ToString("0.########")+" "+(h*72.0/dy/unit).ToString("0.########");
   string space=channels==4?"/DeviceCMYK":channels==3?"/DeviceRGB":"/DeviceGray";
   Write("%PDF-1.7\n");pdf.Write(new byte[]{37,222,223,226,227,10},0,6);
   Obj(1,"<< /Type /Catalog /Pages 2 0 R >>\nendobj");
   Obj(2,"<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj");
   Obj(3,"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 "+size+"] /UserUnit "+unit+" /Resources << /XObject << /Im 5 0 R >> >> /Contents 4 0 R >>\nendobj");
   string cmd="q "+size.Replace(" "," 0 0 ")+" 0 0 cm /Im Do Q\n";
   Obj(4,"<< /Length "+cmd.Length+" >>\nstream\n"+cmd+"endstream\nendobj");
   if(profile!=null){
    Check(profile.Length>=128&&Encoding.ASCII.GetString(profile,16,4)==(channels==4?"CMYK":channels==3?"RGB ":"GRAY"),"ملف ICC لا يتطابق مع الألوان");
    Obj(7,"<< /N "+channels+" /Alternate "+space+" /Length "+profile.Length+" >>\nstream");
    pdf.Write(profile,0,profile.Length);Write("\nendstream\nendobj\n");space="[/ICCBased 7 0 R]";
   }
   Obj(5,"<< /Type /XObject /Subtype /Image /Width "+w+" /Height "+h+" /BitsPerComponent "+bits+" /ColorSpace "+space+" /Filter /FlateDecode /Length 6 0 R >>\nstream");
   long start=pdf.Position;
   // Framework DeflateStream emits raw DEFLATE. PDF needs the zlib wrapper.
   pdf.WriteByte(120);pdf.WriteByte(1);
   uint a=1,b=0;byte[] line=new byte[checked(w*channels*(bits/8))];
   using(var zip=new DeflateStream(pdf,CompressionLevel.Fastest,true)){
    for(int y=0;y<h;y++){
     row(y,line);zip.Write(line,0,line.Length);
     for(int i=0;i<line.Length;){
      int limit=Math.Min(i+5552,line.Length);
      while(i<limit){a+=line[i++];b+=a;}
      a%=65521;b%=65521;
     }
    }
   }
   foreach(uint v in new[]{b,a}){pdf.WriteByte((byte)(v>>8));pdf.WriteByte((byte)v);}
   long length=pdf.Position-start;Write("\nendstream\nendobj\n");
   Obj(6,length+"\nendobj");
   long xref=pdf.Position;Check(xref<10000000000L,"حجم PDF يتجاوز حد هذا الإصدار");
   int count=profile==null?7:8;
   Write("xref\n0 "+count+"\n0000000000 65535 f \n");
   for(int i=1;i<count;i++)Write(offsets[i].ToString("D10")+" 00000 n \n");
   Write("trailer\n<< /Size "+count+" /Root 1 0 R >>\nstartxref\n"+xref+"\n%%EOF\n");
  }finally{cleanup();}
 }
}



