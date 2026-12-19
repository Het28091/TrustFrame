export const areas = [
 ['review','Code review'],['fix','Fix the code'],['incident','Incidents'],
 ['sdlc','Secure SDLC'],['skills','Skill assessment'],['tutor','AI assistant']
];
export function links(active) {
  const bar = document.querySelector('.tools');
  bar.replaceChildren();
  for (const [id,label] of [['2025','OWASP 2025'],...areas]) {
    const a=document.createElement('a');
    a.href = id==='2025' ? 'index.html' : 'practice.html#'+id;
    a.textContent=label;
    if (active===id) a.setAttribute('aria-current','page');
    bar.append(a);
  }
}

const menu=document.querySelector('#menu');
const tools=document.querySelector('.tools');
const nav=document.querySelector('aside nav');
const picker=document.querySelector('#picker');
function toggle(open) {
  menu.setAttribute('aria-expanded',String(open));
  tools.classList.toggle('open',open);
}
menu.onclick=()=>toggle(!tools.classList.contains('open'));
tools.onclick=()=>toggle(false);
document.addEventListener('keydown',e=>{
  if(e.key==='Escape' && tools.classList.contains('open')) { toggle(false); menu.focus(); }
});
new MutationObserver(()=>{
  const options=[...nav.children].map(a=>new Option(a.textContent,a.hash,false,a.hasAttribute('aria-current')));
  if(!nav.querySelector('[aria-current]')) options.unshift(new Option('Choose a practice area','',true,true));
  picker.replaceChildren(...options);
}).observe(nav,{childList:true});
picker.onchange=()=>{if(picker.value) location.hash=picker.value;};
