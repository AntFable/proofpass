using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ProofPass {
  internal static class LocalPolicy {
    internal const string Host="proofpass.invalid";
    internal const string Origin="https://proofpass.invalid";
    internal const string Index=Origin+"/index.html";
    internal static bool IsLocal(string raw) {
      Uri u; return Uri.TryCreate(raw,UriKind.Absolute,out u) && u.Scheme=="https" && u.Host==Host && u.IsDefaultPort && String.IsNullOrEmpty(u.UserInfo) && String.IsNullOrEmpty(u.Query);
    }
    internal static bool IsIndex(string raw) {
      Uri u; return IsLocal(raw)&&Uri.TryCreate(raw,UriKind.Absolute,out u)&&u.AbsolutePath=="/index.html";
    }
    internal static bool IsGeneratedDownload(string raw,string name) {
      return raw!=null && raw.StartsWith("blob:"+Origin+"/",StringComparison.Ordinal) && Regex.IsMatch(name??"","^proofpass-[a-z0-9.-]+\\.(csv|md|json)$",RegexOptions.IgnoreCase);
    }
    internal static bool IsAllowedAsset(string raw,string root) {
      if(!IsLocal(raw))return false;
      try {
        var u=new Uri(raw); var p=Uri.UnescapeDataString(u.AbsolutePath);
        if(!p.StartsWith("/")||p.Contains("\\")||p.Contains("\0"))return false;
        foreach(string part in p.Split('/'))if(part==".."||part=="."||part.StartsWith("."))return false;
        string target=Path.GetFullPath(Path.Combine(root,p.TrimStart('/').Replace('/',Path.DirectorySeparatorChar)));
        string prefix=Path.GetFullPath(root)+Path.DirectorySeparatorChar;
        return target.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)&&File.Exists(target);
      }catch{return false;}
    }
  }
  internal sealed partial class ReviewWindow : Form {
    readonly WebView2 view=new WebView2();
    readonly string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"dist");
    readonly string profile=Path.Combine(Path.GetTempPath(),"ProofPass-WebView2-"+Guid.NewGuid().ToString("N"));
    CoreWebView2Environment environment;
    bool closeApproved=false,closingCheck=false,ready=false;
    internal ReviewWindow(){
      Text="ProofPass";Width=1230;Height=860;MinimumSize=new Size(680,560);StartPosition=FormStartPosition.CenterScreen;
      BackColor=Color.FromArgb(246,248,253);
      string icon=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"proofpass.ico");if(File.Exists(icon))Icon=new Icon(icon);
      view.Dock=DockStyle.Fill;Controls.Add(view);Shown+=async delegate{await StartAsync();};FormClosing+=OnFormClosing;FormClosed+=delegate{try{view.Dispose();}catch{}};
    }
    internal void CleanupProfile(){
      try{string full=Path.GetFullPath(profile),basePath=Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;if(!full.StartsWith(basePath,StringComparison.OrdinalIgnoreCase)||!Path.GetFileName(full).StartsWith("ProofPass-WebView2-",StringComparison.Ordinal))return;for(int i=0;i<12;i++){try{if(Directory.Exists(full))Directory.Delete(full,true);return;}catch(IOException){System.Threading.Thread.Sleep(200);}catch(UnauthorizedAccessException){System.Threading.Thread.Sleep(200);}}}catch{}
    }
    async Task StartAsync(){
      try{
        string runtimeVersion=CoreWebView2Environment.GetAvailableBrowserVersionString();
        var options=new CoreWebView2EnvironmentOptions{AdditionalBrowserArguments="--disable-background-networking --disable-component-update --disable-sync --disk-cache-size=1"};
        environment=await CoreWebView2Environment.CreateAsync(null,profile,options);
        var controller=environment.CreateCoreWebView2ControllerOptions();controller.IsInPrivateModeEnabled=true;
        await view.EnsureCoreWebView2Async(environment,controller);
        CoreWebView2 core=view.CoreWebView2;
        var s=core.Settings;s.AreHostObjectsAllowed=false;s.IsWebMessageEnabled=false;s.AreDevToolsEnabled=false;s.AreDefaultContextMenusEnabled=false;s.IsStatusBarEnabled=false;s.IsBuiltInErrorPageEnabled=false;s.AreBrowserAcceleratorKeysEnabled=false;s.IsGeneralAutofillEnabled=false;s.IsPasswordAutosaveEnabled=false;s.AreDefaultScriptDialogsEnabled=true;
        core.SetVirtualHostNameToFolderMapping(LocalPolicy.Host,root,CoreWebView2HostResourceAccessKind.Deny);
        core.NavigationStarting+=delegate(object sender,CoreWebView2NavigationStartingEventArgs e){if(!LocalPolicy.IsIndex(e.Uri))e.Cancel=true;};
        core.FrameNavigationStarting+=delegate(object sender,CoreWebView2NavigationStartingEventArgs e){e.Cancel=true;};
        core.NewWindowRequested+=delegate(object sender,CoreWebView2NewWindowRequestedEventArgs e){e.Handled=true;};
        core.PermissionRequested+=delegate(object sender,CoreWebView2PermissionRequestedEventArgs e){e.State=CoreWebView2PermissionState.Deny;e.Handled=true;};
        core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All,CoreWebView2WebResourceRequestSourceKinds.All);
        core.WebResourceRequested+=delegate(object sender,CoreWebView2WebResourceRequestedEventArgs e){
          string raw=e.Request.Uri;
          bool local=LocalPolicy.IsAllowedAsset(raw,root) && (e.Request.Method=="GET"||e.Request.Method=="HEAD");
          bool generated=raw.StartsWith("blob:"+LocalPolicy.Origin+"/",StringComparison.Ordinal)||raw.StartsWith("data:",StringComparison.Ordinal);
          if(!local&&!generated)e.Response=environment.CreateWebResourceResponse(new MemoryStream(new byte[0]),403,"Blocked","Content-Type: text/plain\r\nCache-Control: no-store");
        };
        core.DownloadStarting+=OnDownload;
        core.NavigationCompleted+=async delegate(object sender,CoreWebView2NavigationCompletedEventArgs e){
          if(!e.IsSuccess){MessageBox.Show(this,"ProofPass could not load its local files.","ProofPass",MessageBoxButtons.OK,MessageBoxIcon.Error);return;}
          if(ready)return;ready=true;
#if QA
          await RunQaAsync(runtimeVersion);
#else
          await Task.FromResult(0);
#endif
        };
        core.Navigate(LocalPolicy.Index);
      }catch(Exception e){
#if QA
        File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"QA-FAILED.txt"),e.ToString());Environment.ExitCode=1;closeApproved=true;Close();
#else
        MessageBox.Show(this,"ProofPass could not start. "+e.Message,"ProofPass",MessageBoxButtons.OK,MessageBoxIcon.Error);closeApproved=true;Close();
#endif
      }
    }
    void OnDownload(object sender,CoreWebView2DownloadStartingEventArgs e){
      string name=Path.GetFileName(e.ResultFilePath);
#if QA
      report.Add("QA download event: "+name+" local blob="+e.DownloadOperation.Uri.StartsWith("blob:"+LocalPolicy.Origin+"/",StringComparison.Ordinal));
#endif
      if(!LocalPolicy.IsGeneratedDownload(e.DownloadOperation.Uri,name)){e.Cancel=true;e.Handled=true;return;}
      e.Handled=true;var deferral=e.GetDeferral();BeginInvoke(new Action(delegate{
        try{
#if QA
          e.ResultFilePath=Path.Combine(qaOutput,name);qaDownload=e.DownloadOperation;
#else
          using(var save=new SaveFileDialog()){
            save.Title="Save ProofPass file";save.FileName=name;save.Filter="Review file|*.json|CSV evidence table|*.csv|Markdown report|*.md";save.AddExtension=false;save.OverwritePrompt=true;save.RestoreDirectory=true;
            if(save.ShowDialog(this)!=DialogResult.OK){e.Cancel=true;return;}e.ResultFilePath=save.FileName;
          }
#endif
        }catch{e.Cancel=true;}finally{deferral.Complete();}
      }));
    }
    async void OnFormClosing(object sender,FormClosingEventArgs e){
      if(closeApproved)return;if(closingCheck){e.Cancel=true;return;}e.Cancel=true;closingCheck=true;
      bool hasWork=true;
      try{if(ready)hasWork=(await view.CoreWebView2.ExecuteScriptAsync("(!document.getElementById('save-project').disabled || document.getElementById('intake-pane').getAttribute('aria-busy')==='true')"))=="true";}catch{}
      bool leave=!hasWork;
      if(hasWork){
#if QA
        leave=qaCloseAllow;qaClosePrompted=true;
#else
        leave=MessageBox.Show(this,"This review is held in memory. If you'd like to reopen it, save a review file first. Close without saving?","Close review?",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
#endif
      }
      closingCheck=false;if(leave){closeApproved=true;BeginInvoke(new Action(Close));}
    }
  }
  internal static class Program{
    [STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);var w=new ReviewWindow();Application.Run(w);w.CleanupProfile();}
  }
}


