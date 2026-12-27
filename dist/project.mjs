// User-selected, local review files. No storage, network or executable data.
export const PROJECT_LIMIT=12*1024*1024;
const MAX_TEXT=400000, MAX_TOTAL=1200000, MAX_CLAIMS=150, MAX_SOURCES=12, MAX_SEGMENTS=100000;
const kinds=new Set(['quote','figure','date','reference','judgement']);
const verdicts=new Set(['Pending','Supported by source','Not supported','Needs interpretation','Needs further evidence']);
function fail(message='This is not a valid ProofPass review file.'){throw Error(message);}
function txt(value,max){if(typeof value!=='string'||value.length>max)fail();return value;}
function obj(value){if(!value||typeof value!=='object'||Array.isArray(value))fail();return value;}
export function createProject({draft,sources,claims,demo,modifiedExample,selected}) {
  return {format:'proofpass-review-project',version:1,draft,sources,claims,example:!!demo,modifiedExample:!!demo&&!!modifiedExample,selected};
}
export function parseProject(text){
  if(typeof text!=='string'||text.length>PROJECT_LIMIT)fail('Review file is too large (12 MB limit).');
  let data;try{data=JSON.parse(text);}catch{fail('The review file is not valid JSON.');}
  obj(data);if(data.format!=='proofpass-review-project'||data.version!==1)fail('Choose a ProofPass project file saved by this app (.proofpass.json), not an evidence export.');
  if(!Array.isArray(data.sources)||data.sources.length>MAX_SOURCES||!Array.isArray(data.claims)||data.claims.length>MAX_CLAIMS)fail();
  const draft=txt(data.draft,MAX_TEXT),ids=new Set();let total=0,locations=0;
  const sources=data.sources.map(s=>{obj(s);const id=txt(s.id,128),name=txt(s.name,500),format=txt(s.format,15),fingerprint=txt(s.fingerprint||'',64);
    if(!id||ids.has(id)||!name||!['text','txt','md','csv','pdf','docx'].includes(format)||!Array.isArray(s.segments)||!s.segments.length||(!/^(?:[0-9a-f]{64})?$/i.test(fingerprint)&&!(data.example===true&&fingerprint==='fictional-example')))fail();
    ids.add(id);let sourceTotal=0;
    const segments=s.segments.map(v=>{obj(v);const text=txt(v.text,MAX_TEXT),label=txt(v.label,180);sourceTotal+=text.length;total+=text.length;locations++;if(sourceTotal>MAX_TEXT||total>MAX_TOTAL||locations>MAX_SEGMENTS||!label)fail('The review exceeds the safe document limits.');return {label,text};});
    if(!segments.some(v=>v.text.trim()))fail('A source contains no readable text.');
    const warnings=Array.isArray(s.warnings)&&s.warnings.length<=250?s.warnings.map(w=>txt(w,1200)):fail();
    const note='Restored from a saved review. The original file fingerprint is recorded but its bytes were not rechecked.';if(fingerprint&&fingerprint!=='fictional-example'&&!warnings.includes(note))warnings.push(note);return {id,name,format,fingerprint,warnings,segments};});
  ids.clear();const claims=data.claims.map(c=>{obj(c);const id=txt(c.id,128),kind=txt(c.kind,32),value=txt(c.value,2500),context=txt(c.context,1400),verdict=txt(c.verdict,60),reviewNote=txt(c.reviewNote,2400);
    if(!id||ids.has(id)||!value.trim()||!kinds.has(kind)||!verdicts.has(verdict))fail();ids.add(id);
    // A saved file is editable. Retain prior decisions and notes but ask the
    // reader to confirm them again on open; never elevate imported evidence.
    return {id,kind,value,context,verdict,reviewNote,stale:verdict!=='Pending'||c.stale===true,draftOutdated:c.draftOutdated===true};});
  if(typeof data.example!=='boolean'||typeof data.modifiedExample!=='boolean'||data.modifiedExample&&!data.example)fail();
  return {draft,sources,claims,demo:data.example,modifiedExample:data.modifiedExample,selected:typeof data.selected==='string'&&ids.has(data.selected)?data.selected:claims[0]?.id??null};
}
