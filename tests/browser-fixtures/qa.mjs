import {parseFile} from '../../dist/parsers.mjs';
let r=[];
for(const name of ['check.txt','check.docx','check.pdf']){
try{const res=await fetch(name);const file=new File([await res.blob()],name);const parsed=await parseFile(file);if(name.endsWith('pdf')&&!(parsed.segments[1].label==='Page 2'&&parsed.segments[1].text.includes('precise phrase')))throw Error('PDF page mismatch');if(name.endsWith('docx')&&!(parsed.segments[1].label==='Paragraph 2'&&parsed.segments[1].text.includes('45 attendees')))throw Error('DOCX paragraph mismatch');if(name.endsWith('txt')&&!parsed.segments[1].text.includes('Second test line'))throw Error('TXT line mismatch');if(!parsed.fingerprint.match(/^[a-f0-9]{64}$/))throw Error('Fingerprint unavailable');r.push(name+' PASS: '+parsed.segments.length+' locations, SHA-256 present');}
catch(e){r.push(name+' FAIL: '+e.message);}
}
document.getElementById('out').textContent=r.join('\n')
