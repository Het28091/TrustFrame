import {groups} from './cases.js';
import {areas,links} from './links.js';
import {check} from './predicate.js';
import {record,read,temporary,clearGroup} from './progress.js';

const $ = selector=>document.querySelector(selector);
const body = $('#body');
const names = Object.fromEntries(areas);
function el(parent, tag, text, cls) {
  const node = document.createElement(tag);
  if (text !== undefined) node.textContent = text;
  if (cls) node.className = cls;
  parent.append(node);
  return node;
}
function action(parent,text,fn) {
  const btn = el(parent,'button',text);
  btn.type='button';
  btn.onclick=fn;
  return btn;
}
function status(parent) {
  const note=el(parent,'p');
  note.setAttribute('role','status');
  return note;
}
function anchor(parent,label,url) {
  const a=el(parent,'a',label);
  a.href=url;
  return a;
}
function activityList(group,index) {
  const nav=$('nav');
  nav.replaceChildren();
  $('#storage').textContent=temporary?'Temporary results only':'Results saved in this browser';
  const items=groups[group];
  $('#label').textContent=items?names[group]:'Practice areas';
  if(!items) {
    for(const key of Object.keys(groups)) anchor(nav,names[key],'#'+key);
    return;
  }
  items.forEach((item,j)=>{
    const a=anchor(nav,(j+1)+'  '+item.title+(read(group+j).passed?' ✓':''),'#'+group+'/'+j);
    if(index===j) a.setAttribute('aria-current','page');
  });
}
function choices(parent,question,options,n) {
  const box=el(parent,'fieldset');
  el(box,'legend',question);
  const radios=options.map(text=>{
    const label=el(box,'label');
    const input=el(label,'input');
    input.type='radio';
    input.name='q'+n;
    label.append(text);
    return input;
  });
  return ()=>radios.findIndex(r=>r.checked);
}
function exercise(group,index,task) {
  el(body,'p',task.goal,'lead');
  const card=el(body,'section');
  const details=el(body,'section');
  details.hidden=true;
  const note=status(details);
  const output=el(details,'div');
  const next=el(details,'div');
  function report(passed,message,graded=true) {
    details.hidden=false;
    output.replaceChildren();
    next.replaceChildren();
    if(graded) record(group+index,passed);
    activityList(group,index);
    note.textContent=message;
    note.className=passed?'positive':'negative';
    if(passed) {
      if(index+1<groups[group].length) anchor(next,'Next exercise →','#'+group+'/'+(index+1));
      else anchor(next,'View skill assessment →','#skills');
    }
  }
  if(group==='fix') {
    el(card,'small','C# · Boolean expression');
    el(card,'p','Use the listed variable names, !, &&, || and parentheses. Tests cover all eight possible inputs.');
    el(card,'pre','bool Allow('+task.vars.map(v=>'bool '+v).join(', ')+') =>');
    const input=el(card,'textarea');
    input.setAttribute('aria-label','Return expression');
    input.maxLength=180;
    input.spellcheck=false;
    input.value=task.start;
    input.oninput=()=>details.hidden=true;
    action(card,'Run tests',()=>{
      let rows;
      try { rows=check(task,input.value); }
      catch(error) { report(false,error.message,false); return; }
      const errors=rows.filter(r=>r.actual!==r.expected);
      report(!errors.length,(8-errors.length)+' / 8 tests passed. '+(errors.length?task.hint:'All conditions match the policy.'));
      for(const row of rows) {
        const summary=task.vars.map((v,j)=>v+'='+row.values[j]).join(', ');
        el(output,'p',(row.actual===row.expected?'✓ ':'× ')+summary+' → expected '+row.expected+', got '+row.actual,'testrow');
      }
    });
  } else if(group==='review') {
    el(card,'small',task.file);
    el(card,'h2','Mark each added line that needs a change');
    const lines=task.lines.map((line,j)=>{
      const label=el(card,'label',undefined,'line');
      const input=el(label,'input');
      input.type='checkbox';
      input.disabled=!line.startsWith('+');
      el(label,'code',(j+1)+'  '+line);
      return input;
    });
    const selected=choices(card,task.prompt,task.options,0);
    action(card,'Submit review',()=>{
      if(selected()<0 || !lines.some(x=>x.checked)) return report(false,'Select lines and a requested revision.',false);
      const missed=task.select.filter(j=>!lines[j].checked).length;
      const extra=lines.filter((x,j)=>x.checked&&!task.select.includes(j)).length;
      const passed=!missed&&!extra&&selected()===task.answer;
      report(passed,passed?'Review accepted. '+task.why:
        'Missed lines: '+missed+' · Unnecessary flags: '+extra+'. '+(selected()===task.answer?'Keep your revision.':'Reconsider the revision.'));
      if(passed) el(output,'pre',task.patch);
    });
  } else {
    if(task.evidence) {
      el(card,'small','Incident log · UTC');
      el(card,'pre',task.evidence.join('\n'));
    }
    const answers=task.steps.map(([q,opts],i)=>choices(card,q,opts,i));
    action(card,task.evidence?'Submit investigation':'Check decision',()=>{
      if(answers.some(get=>get()<0)) return report(false,'Answer every question first.',false);
      const correct=task.steps.map((s,j)=>s[2]===answers[j]());
      report(correct.every(Boolean),correct.filter(Boolean).length+' / '+correct.length+' decisions correct.');
      task.steps.forEach((s,j)=>el(output,'p',(correct[j]?'✓ ':'Revisit · ')+s[3]));
    });
  }
  card.onchange=()=>details.hidden=true;
  if(group==='fix') card.onchange=null;
}
function skills() {
  el(body,'p','First-pass accuracy counts only attempted exercises. Completion includes successful retries. Each investigation counts as one exercise.','lead');
  const sets=Object.keys(groups).map(g=>[names[g],groups[g].map((t,i)=>[g+i,t.title,'#'+g+'/'+i])]);
  for(const year of [2025]) {
    sets.push(['OWASP '+year,Array.from({length:10},(_,i)=>{
      const id='A'+String(i+1).padStart(2,'0');
      return [year+id,id,'index.html?year='+year+'#'+id];
    })]);
  }
  for(const [name,items] of sets) {
    const card=el(body,'section');
    const stats=items.map(([id])=>read(id));
    const tried=stats.filter(s=>s.attempts);
    const passed=stats.filter(s=>s.passed).length;
    el(card,'small',name);
    el(card,'h2',passed+' / '+items.length+' completed');
    const bar=el(card,'progress');
    bar.max=items.length; bar.value=passed;
    bar.setAttribute('aria-label',name);
    el(card,'p',tried.length?Math.round(100*tried.filter(s=>s.first).length/tried.length)+'% first pass · '+tried.length+' attempted · '+tried.reduce((n,s)=>n+s.attempts,0)+' submissions':'No submissions yet');
    const j=[s=>s.attempts&&!s.passed,s=>!s.passed,s=>!s.first].map(f=>stats.findIndex(f)).find(n=>n>=0);
    if(j!==undefined) anchor(card,(stats[j].attempts?'Review ':'Try ')+items[j][1]+' →',items[j][2]);
  }
  el(body,'p','Practice scores are for self-assessment. Earlier course completions without attempt records are excluded. Reset OWASP scores on the course page.');
  action(body,'Reset practice scores',()=>{
    if(confirm('Clear review, coding, incident and SDLC scores?')) {
      Object.keys(groups).forEach(clearGroup);
      render();
    }
  });
}
function tutor() {
  el(body,'p','Ask a question in English. A local MiniLM model matches it to a reviewed explanation. Questions stay on this computer.','lead');
  const form=el(body,'form');
  const input=el(form,'textarea');
  input.placeholder='How do I prevent a refund being paid twice?';
  input.setAttribute('aria-label','Security question');
  input.maxLength=300;
  input.required=true;
  const submit=el(form,'button','Ask assistant');
  const response=status(body);
  const result=el(body,'div');
  const samples=el(body,'section');
  el(samples,'small','Try a question');
  for(const q of ['How do I read a code diff?','Why does a permission timeout matter?','How do I investigate a missed alert?','How do Boolean operators work?']) {
    action(samples,q,()=>{input.value=q;input.focus();});
  }
  form.onsubmit=async e=>{
    e.preventDefault();
    if(!input.value.trim()||submit.disabled) return;
    result.replaceChildren();
    response.textContent='Matching your question locally…';
    submit.disabled=true;
    try {
      const r=await fetch('/assistant',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({text:input.value})});
      if(!r.ok) throw Error();
      const {match}=await r.json();
      response.textContent=match?'Closest course topic':'No close match. Try a question about permissions, logging or another course topic.';
      if(match && /^(index|practice)\.html[?#]/.test(match.link)) {
        el(result,'h2',match.topic);
        el(result,'p',match.answer);
        anchor(result,'Open related material →',match.link);
      }
    } catch {
      response.textContent='Local model unavailable. Launch TrustFrame.Course with its Model folder and open localhost:5186.';
    } finally {submit.disabled=false;}
  };
}
function render() {
  const [area,n]=location.hash.slice(1).split('/');
  const group=Object.hasOwn(names,area)?area:'review';
  const index=Number.isInteger(+n)&&+n>=0&&+n<(groups[group]?.length??0)?+n:0;
  const task=groups[group]?.[index];
  links(group);
  activityList(group,index);
  $('#eyebrow').textContent=task?names[group]+' / '+(index+1)+' of '+groups[group].length:'TrustFrame · Local';
  $('h1').textContent=task?.title??names[group];
  document.title=$('h1').textContent+' · TrustFrame';
  body.replaceChildren();
  if(task) exercise(group,index,task);
  else if(group==='skills') skills();
  else tutor();
  $('h1').focus({preventScroll:true});
  window.scrollTo(0,0);
}
window.addEventListener('hashchange',render);
render();
