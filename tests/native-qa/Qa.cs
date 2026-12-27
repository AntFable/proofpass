#if QA
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
namespace ProofPass {
  internal sealed partial class ReviewWindow {
    readonly string qaOutput=Path.Combine(Path.GetTempPath(),"ProofPass-QA-"+Guid.NewGuid().ToString("N"));
    CoreWebView2DownloadOperation qaDownload;
    bool qaCloseAllow=false,qaClosePrompted=false;
    readonly List<string> report=new List<string>();
    static string Quote(string x){return "\""+x.Replace("\\","\\\\").Replace("\"","\\\"").Replace("\r","\\r").Replace("\n","\\n")+"\"";}
    async Task<string> JS(string code){return await view.CoreWebView2.ExecuteScriptAsync(code);}
    async Task Wait(string code){for(int i=0;i<100;i++){if(await JS(code)=="true")return;await Task.Delay(150);}throw new Exception("Timed out: "+code);}
    void Check(bool ok,string name){if(!ok)throw new Exception("Failed: "+name);report.Add("PASS: "+name);}
    async Task FileInput(string id,string filename,byte[] bytes){string data=Convert.ToBase64String(bytes);await JS("(()=>{const f=new File([Uint8Array.from(atob("+Quote(data)+"),c=>c.charCodeAt(0))],"+Quote(filename)+");const d=new DataTransfer();d.items.add(f);const i=document.getElementById("+Quote(id)+");i.files=d.files;i.dispatchEvent(new Event('change',{bubbles:true}));})()");}
    async Task Download(string click,string filename){qaDownload=null;await JS(click);for(int i=0;i<100;i++){if(qaDownload!=null&&qaDownload.State==CoreWebView2DownloadState.Completed&&File.Exists(Path.Combine(qaOutput,filename)))return;await Task.Delay(150);}throw new Exception("Download not completed: "+filename);}
    async Task CaptureQa(string name){using(var f=File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name))){await view.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);}}
    async Task RunQaAsync(string runtime){
      string reportPath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"QA-RESULT.txt");
      try{
        Directory.CreateDirectory(qaOutput);string fixtures=Environment.GetEnvironmentVariable("PROOFPASS_QA_FIXTURE");if(String.IsNullOrEmpty(fixtures))throw new Exception("QA fixtures path missing");
        await Wait("!!document.getElementById('start-review').onclick");
        Check(await JS("isSecureContext && !!crypto.subtle && typeof require==='undefined' && typeof process==='undefined' && location.origin==='https://proofpass.invalid'")=="true","native secure virtual origin without Node");
        report.Add("Runtime: "+runtime);
        await JS("fetch('http://127.0.0.1:1/blocked').then(()=>document.body.dataset.net='fail',()=>document.body.dataset.net='blocked')");
        await Wait("document.body.dataset.net==='blocked'");report.Add("PASS: nonlocal HTTP blocked");
        await JS("fetch('/.openai/hosting.json').then(r=>document.body.dataset.hidden=String(r.status),()=>document.body.dataset.hidden='403')");
        await Wait("document.body.dataset.hidden==='403'");report.Add("PASS: hidden resource blocked");
        await CaptureQa("QA-Home.png");
        await JS("document.getElementById('start-review').click()");
        await FileInput("draft-file","check.txt",File.ReadAllBytes(Path.Combine(fixtures,"check.txt")));
        await Wait("document.getElementById('draft-text').value.includes('Second test line')");report.Add("PASS: local TXT input");
        await FileInput("source-files","check.docx",File.ReadAllBytes(Path.Combine(fixtures,"check.docx")));
        await Wait("document.getElementById('sources-list').innerText.includes('check.docx')");report.Add("PASS: local DOCX input");
        await FileInput("source-files","check.pdf",File.ReadAllBytes(Path.Combine(fixtures,"check.pdf")));
        await Wait("document.getElementById('sources-list').innerText.includes('check.pdf') && document.getElementById('intake-pane').getAttribute('aria-busy')==='false'");report.Add("PASS: local PDF input");
        string bytes=Convert.ToBase64String(File.ReadAllBytes(Path.Combine(fixtures,"check.pdf")));
        await JS("(async()=>{try{const p=await import('./parsers.mjs');const r=await p.parseFile(new File([Uint8Array.from(atob("+Quote(bytes)+"),c=>c.charCodeAt(0))],'check.pdf'));document.body.dataset.pdf=String(r.segments[1].label==='Page 2'&&r.segments[1].text.includes('precise phrase')&&/^[a-f0-9]{64}$/.test(r.fingerprint));}catch(e){document.body.dataset.pdf='error';}})()");
        await Wait("document.body.dataset.pdf==='true'");report.Add("PASS: PDF precise text, page, SHA256");
        await FileInput("source-files","bad.pdf",Encoding.UTF8.GetBytes("invalid PDF"));await Wait("document.getElementById('notice').innerText.includes('bad.pdf') && document.getElementById('intake-pane').getAttribute('aria-busy')==='false'");
        Check(await JS("!document.getElementById('sources-list').innerText.includes('bad.pdf')")=="true","invalid PDF does not replace sources");
        await JS("window.confirm=()=>true;document.getElementById('example-btn').click()");
        await Wait("document.getElementById('claim-position').textContent.includes('1 of 8')");Check(await JS("document.getElementById('claim-detail').innerText.includes('Found exact')")=="true","sample exact finding");
        await JS("document.getElementById('record-verdict').click();document.querySelector('input[name=human-verdict][value=\"Supported by source\"]').click();document.getElementById('save-verdict').click()");
        await Wait("document.getElementById('progress-text').textContent.includes('1 of 8')");report.Add("PASS: explicit verdict");
        await CaptureQa("QA-Review.png");
        if(Environment.GetEnvironmentVariable("PROOFPASS_QA_MODE")=="CSV"){
          await JS("document.getElementById('export-btn').click()");await Download("document.querySelector('[data-export=csv]').click()","proofpass-evidence.csv");
          Check(File.ReadAllText(Path.Combine(qaOutput,"proofpass-evidence.csv")).Contains("Fictional example"),"native generated CSV audit export");
          File.WriteAllLines(reportPath,report);closeApproved=true;Close();return;
        }
        await Download("document.getElementById('save-project').click()","proofpass-review.proofpass.json");
        byte[] project=File.ReadAllBytes(Path.Combine(qaOutput,"proofpass-review.proofpass.json"));string payload=Encoding.UTF8.GetString(project);
        Check(payload.Contains("Supported by source")&&payload.Contains("proofpass-review-project")&&payload.Contains("fictional-example"),"native generated review file");
        await FileInput("open-project","invalid.proofpass.json",Encoding.UTF8.GetBytes("not JSON"));await Wait("document.getElementById('notice').innerText.includes('not valid JSON')");
        Check(await JS("document.getElementById('progress-text').textContent.includes('1 of 8')")=="true","invalid review keeps active state");
        await JS("window.confirm=()=>false");await FileInput("open-project","review.proofpass.json",project);await Task.Delay(350);
        Check(await JS("document.getElementById('progress-text').textContent.includes('1 of 8')")=="true","cancelled replacement keeps active state");
        await JS("window.confirm=()=>true");await FileInput("open-project","review.proofpass.json",project);
        await Wait("document.getElementById('progress-text').textContent.includes('0 of 8')");Check(await JS("document.getElementById('decision-state').textContent.toLowerCase().includes('outdated')")=="true","reopened review recomputes and prior judgement marked stale");
        qaCloseAllow=false;Close();await Task.Delay(350);Check(qaClosePrompted&&!IsDisposed,"close warning cancellation keeps review");
        qaCloseAllow=true;report.Add("PASS: explicit close accepted");File.WriteAllLines(reportPath,report);Close();
      }catch(Exception e){report.Add("FAIL: "+e.ToString());File.WriteAllLines(reportPath,report);Environment.ExitCode=1;closeApproved=true;Close();}
      finally{try{string temp=Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;string full=Path.GetFullPath(qaOutput);if(full.StartsWith(temp,StringComparison.OrdinalIgnoreCase)&&Path.GetFileName(full).StartsWith("ProofPass-QA-",StringComparison.Ordinal)&&Directory.Exists(full))Directory.Delete(full,true);}catch{}}
    }
  }
}
#endif


