using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

class FluentGlass {
 delegate bool EnumProc(IntPtr w,IntPtr l);
 [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc callback,IntPtr param);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out uint pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr w,StringBuilder s,int n);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
 [DllImport("user32.dll")] static extern long GetWindowLongPtr(IntPtr w,int index);
 [DllImport("user32.dll")] static extern IntPtr SetWindowLongPtr(IntPtr w,int index,IntPtr newLong);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr w,IntPtr ins,int x,int y,int cx,int cy,uint flags);
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr w,int attr,ref int val,int size);
 [StructLayout(LayoutKind.Sequential)] struct WTA_OPTIONS {public uint dwFlags,dwMask;}
 [DllImport("uxtheme.dll")] static extern int SetWindowThemeAttribute(IntPtr w,int attr,ref WTA_OPTIONS pv,uint cb);
 [StructLayout(LayoutKind.Sequential)] struct AccentPolicy {public int State,Flags,Color,Animation;}
 [StructLayout(LayoutKind.Sequential)] struct CompositionData {public int Attribute;public IntPtr Data;public int Size;}
 [DllImport("user32.dll")] static extern int SetWindowCompositionAttribute(IntPtr w,ref CompositionData data);
 const int SystemBackdropType=38,CornerPreference=33,BorderColor=34,BackdropNone=1,CornerRound=2,AccentBlurBehind=3,ExTransparent=0x20;
 static readonly Dictionary<IntPtr,bool> Applied=new Dictionary<IntPtr,bool>();
 [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr window);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window,out Rect rectangle);
 [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr window,uint flags);
 [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr monitor,ref MonitorInfo info);
 [StructLayout(LayoutKind.Sequential)] struct Rect {public int Left,Top,Right,Bottom;}
 [StructLayout(LayoutKind.Sequential)] struct MonitorInfo {public int Size;public Rect Monitor,Work;public uint Flags;}
 static void ConstrainMaximizedWindow(IntPtr window){
  if(!IsZoomed(window))return;
  var info=new MonitorInfo{Size=Marshal.SizeOf(typeof(MonitorInfo))};Rect current;
  if(!GetMonitorInfo(MonitorFromWindow(window,2),ref info)||!GetWindowRect(window,out current))return;
  var work=info.Work;
  if(current.Left==work.Left&&current.Top==work.Top&&current.Right==work.Right&&current.Bottom==work.Bottom)return;
  SetWindowPos(window,IntPtr.Zero,work.Left,work.Top,work.Right-work.Left,work.Bottom-work.Top,0x0014);
 }
 static bool NativeTitleBar(){
  try{string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"com.fluentsoundswitcher.app","config.json");var settings=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(path));object style;return settings.TryGetValue("titleBarStyle",out style)&&Convert.ToString(style)=="native";}catch{return false;}
 }

 static HashSet<uint> pids=new HashSet<uint>();
 static long pidsAt,hiddenSince,lastTrimAt;
 static int trimStage;
 public static bool AppRunning{get{return pids.Count>0;}}
 public static bool AnyVisible{get;private set;}
 [DllImport("psapi.dll")] static extern bool EmptyWorkingSet(IntPtr hProcess);
 [StructLayout(LayoutKind.Sequential)] struct PROCESS_MEMORY_COUNTERS {
  public uint cb,PageFaultCount;
  public UIntPtr PeakWorkingSetSize,WorkingSetSize,QuotaPeakPagedPoolUsage,QuotaPagedPoolUsage,QuotaPeakNonPagedPoolUsage,QuotaNonPagedPoolUsage,PagefileUsage,PeakPagefileUsage;
 }
 [DllImport("psapi.dll",SetLastError=true)] static extern bool GetProcessMemoryInfo(IntPtr hProcess,out PROCESS_MEMORY_COUNTERS counters,uint size);
 [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags,uint th32ProcessID);
 [DllImport("kernel32.dll",SetLastError=true,CharSet=CharSet.Unicode)] static extern bool Process32FirstW(IntPtr hSnapshot,ref PROCESSENTRY32 lppe);
 [DllImport("kernel32.dll",SetLastError=true,CharSet=CharSet.Unicode)] static extern bool Process32NextW(IntPtr hSnapshot,ref PROCESSENTRY32 lppe);
 [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr OpenProcess(uint dwDesiredAccess,bool bInheritHandle,uint dwProcessId);
 [DllImport("kernel32.dll",SetLastError=true)] static extern bool CloseHandle(IntPtr hObject);
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct PROCESSENTRY32 {
  public uint dwSize,cntUsage,th32ProcessID;public IntPtr th32DefaultHeapID;public uint th32ModuleID,cntThreads,th32ParentProcessID;public int pcPriClassBase;public uint dwFlags;
  [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)] public string szExeFile;
 }
 static HashSet<uint> ProcessTree(){
  if(pids.Count==0)RefreshPids();
  var tree=new HashSet<uint>(pids);
  var children=new Dictionary<uint,uint>();
  IntPtr snap=CreateToolhelp32Snapshot(2,0);
  if(snap!=IntPtr.Zero&&snap!=new IntPtr(-1)){
   try{
    var pe=new PROCESSENTRY32{dwSize=(uint)Marshal.SizeOf(typeof(PROCESSENTRY32))};
    if(Process32FirstW(snap,ref pe)){
     do{children[pe.th32ProcessID]=pe.th32ParentProcessID;}while(Process32NextW(snap,ref pe));
    }
   }finally{CloseHandle(snap);}
   bool added=true;
   while(added){
    added=false;
    foreach(var kv in children){if(tree.Contains(kv.Value)&&tree.Add(kv.Key))added=true;}
   }
  }
  return tree;
 }
 static long TreeWorkingSetBytes(){
  long total=0;
  try{
   var counters=new PROCESS_MEMORY_COUNTERS{cb=(uint)Marshal.SizeOf(typeof(PROCESS_MEMORY_COUNTERS))};
   if(GetProcessMemoryInfo(Process.GetCurrentProcess().Handle,out counters,counters.cb))total+=(long)counters.WorkingSetSize.ToUInt64();
   foreach(uint pid in ProcessTree()){
    IntPtr h=OpenProcess(0x1000,false,pid);
    if(h!=IntPtr.Zero){try{if(GetProcessMemoryInfo(h,out counters,counters.cb))total+=(long)counters.WorkingSetSize.ToUInt64();}finally{CloseHandle(h);}}
   }
  }catch{}
  return total;
 }
 public static int TrimIdleMemory(){
  int trimmed=0;
  try{
   GC.Collect(2,GCCollectionMode.Optimized,false);
   EmptyWorkingSet(Process.GetCurrentProcess().Handle);
   foreach(uint pid in ProcessTree()){
    IntPtr h=OpenProcess(0x1100,false,pid);
    if(h!=IntPtr.Zero){try{if(EmptyWorkingSet(h))trimmed++;}finally{CloseHandle(h);}}
   }
   lastTrimAt=Environment.TickCount;
  }catch{}
  return trimmed;
 }
 static int Blur(IntPtr w){var policy=new AccentPolicy{State=AccentBlurBehind};IntPtr ptr=Marshal.AllocHGlobal(Marshal.SizeOf(policy));try{Marshal.StructureToPtr(policy,ptr,false);var data=new CompositionData{Attribute=19,Data=ptr,Size=Marshal.SizeOf(policy)};return SetWindowCompositionAttribute(w,ref data);}finally{Marshal.FreeHGlobal(ptr);}}
 static void RefreshPids(){
  var found=new HashSet<uint>();
  string baseDir=AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\','/');
  foreach(var p in Process.GetProcessesByName("fluent-sound-switcher")){
   try{
    string path=p.MainModule.FileName;
    string dir=Path.GetDirectoryName(path).TrimEnd('\\','/');
    if(string.Equals(dir,baseDir,StringComparison.OrdinalIgnoreCase) ||
       string.Equals(Path.GetFileName(path),"fluent-sound-switcher.exe",StringComparison.OrdinalIgnoreCase)){
     found.Add((uint)p.Id);
    }
   }catch{}finally{p.Dispose();}
  }
  pids=found;pidsAt=Environment.TickCount;
 }
 [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr window,int command);
 [DllImport("user32.dll")] static extern bool IsIconic(IntPtr window);
 [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);
 static void EnsureMainWidth(IntPtr window){
  if(IsZoomed(window)||IsIconic(window))return;Rect current;var info=new MonitorInfo{Size=Marshal.SizeOf(typeof(MonitorInfo))};
  if(!GetWindowRect(window,out current)||!GetMonitorInfo(MonitorFromWindow(window,2),ref info))return;
  int width=Math.Min(1000,info.Work.Right-info.Work.Left-32);if(current.Right-current.Left>=width)return;
  int left=Math.Max(info.Work.Left+16,Math.Min(current.Left,info.Work.Right-width-16));SetWindowPos(window,IntPtr.Zero,left,current.Top,width,current.Bottom-current.Top,0x0014);
 }
 public static void ShowMain(){
  RefreshPids();EnumWindows(delegate(IntPtr window,IntPtr unused){uint pid;GetWindowThreadProcessId(window,out pid);if(!pids.Contains(pid))return true;var text=new StringBuilder(256);GetWindowText(window,text,text.Capacity);string title=text.ToString();if(title=="音效裝置切換器"||title=="Fluent Sound Switcher"){ShowWindowAsync(window,IsIconic(window)?9:5);EnsureMainWidth(window);SetWindowPos(window,IntPtr.Zero,0,0,0,0,0x0003);SetForegroundWindow(window);}return true;},IntPtr.Zero);
 }
 public static void HideMain(){
  RefreshPids();EnumWindows(delegate(IntPtr window,IntPtr unused){uint pid;GetWindowThreadProcessId(window,out pid);if(!pids.Contains(pid))return true;var text=new StringBuilder(256);GetWindowText(window,text,text.Capacity);string title=text.ToString();if(title=="音效裝置切換器"||title=="Fluent Sound Switcher")ShowWindowAsync(window,0);return true;},IntPtr.Zero);
 }
 public static string Apply(bool force){
  if(force||pids.Count==0||unchecked(Environment.TickCount-pidsAt)>5000)RefreshPids();
  var output=new StringBuilder();var alive=new HashSet<IntPtr>();
  bool anyInteractive=false;
  EnumWindows(delegate(IntPtr w,IntPtr l){
   uint pid;GetWindowThreadProcessId(w,out pid);
   if(!pids.Contains(pid))return true;
   var title=new StringBuilder(256);GetWindowText(w,title,256);string t=title.ToString();
   if(t!="Tauri App"&&t!="\u97F3\u6548\u88DD\u7F6E\u5207\u63DB\u5668"&&t!="Fluent Sound Switcher")return true;
   alive.Add(w);bool visible=IsWindowVisible(w),wasVisible;bool known=Applied.TryGetValue(w,out wasVisible);Applied[w]=visible;
   long style=GetWindowLongPtr(w,-16);
   long exStyle=GetWindowLongPtr(w,-20);
   bool main=t=="\u97F3\u6548\u88DD\u7F6E\u5207\u63DB\u5668"||t=="Fluent Sound Switcher";
   bool osd=!main&&(exStyle&ExTransparent)!=0;
   if(visible&&!osd)anyInteractive=true;
   if(main&&!NativeTitleBar())ConstrainMaximizedWindow(w);
   if(!main){
    var wta=new WTA_OPTIONS{dwFlags=0x0F,dwMask=0x0F};
    SetWindowThemeAttribute(w,1,ref wta,(uint)Marshal.SizeOf(wta));
    long cleanStyle=style&~0x000B0000L;
    if(cleanStyle!=style){
     SetWindowLongPtr(w,-16,new IntPtr(cleanStyle));
     SetWindowPos(w,IntPtr.Zero,0,0,0,0,0x0037);
    }
   }
   if(!force&&known)return true;
   int backdrop=BackdropNone,corner=CornerRound,border=osd?0x00c1d1db:0x00202020;
   if(!main&&!osd){int disabled=1;DwmSetWindowAttribute(w,3,ref disabled,4);}
   int hrBackdrop=DwmSetWindowAttribute(w,SystemBackdropType,ref backdrop,4);
   int blur=Blur(w);
   int hrBorder=main?0:DwmSetWindowAttribute(w,BorderColor,ref border,4);
   int hrCorner=DwmSetWindowAttribute(w,CornerPreference,ref corner,4);
   output.AppendLine(w+" "+(main?"main":osd?"osd":"flyout")+" visible="+visible+" backdrop="+hrBackdrop+" accent="+blur+" border="+hrBorder+" corner="+hrCorner);
   return true;
  },IntPtr.Zero);
  foreach(var w in new List<IntPtr>(Applied.Keys)){
   if(!alive.Contains(w))Applied.Remove(w);
  }
  AnyVisible=anyInteractive;
  if(pids.Count>0){
   if(anyInteractive){hiddenSince=0;trimStage=0;}
   else if(hiddenSince==0){hiddenSince=Environment.TickCount;trimStage=0;}
   else{
    int elapsed=unchecked(Environment.TickCount-(int)hiddenSince);
    if(trimStage==0&&elapsed>=400){trimStage=1;TrimIdleMemory();}
    else if(trimStage==1&&elapsed>=3000){trimStage=2;TrimIdleMemory();}
    else if(trimStage==2&&elapsed>=10000){trimStage=3;TrimIdleMemory();}
    else if(trimStage>=3&&unchecked(Environment.TickCount-(int)lastTrimAt)>=20000){
     if(TreeWorkingSetBytes()>95L*1024*1024)TrimIdleMemory();
     else lastTrimAt=Environment.TickCount;
    }
   }
  }
  return output.ToString();
 }
}
class GlassProbe{static void Main(string[] args){Console.WriteLine(FluentGlass.Apply(true));Console.WriteLine("trimmed="+FluentGlass.TrimIdleMemory());}}
