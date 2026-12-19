import { lessons, year } from './lessons.js';
import { links } from './links.js';
import { record, clearGroup } from './progress.js';
links(String(year));
const $ = selector => document.querySelector(selector);
const put = (selector, value) => $(selector).textContent = value;
const key = 'trustframe.' + year + '.v1';
put('#edition','OWASP TOP 10 · ' + year);
document.querySelector("footer a").href = 'https://top10.owasp.org/' + year + '/';
const code = i => 'A' + String(i + 1).padStart(2, '0');
const done = new Set();
const warn = () => put('#storage', 'Progress is temporary in this browser');
try {
  const saved = JSON.parse(localStorage.getItem(key) || '[]');
  if (Array.isArray(saved)) lessons.forEach((_, i) => { if (saved.includes(i)) done.add(i); });
} catch { warn(); }
function save() {
  try { localStorage.setItem(key, JSON.stringify([...done])); } catch { warn(); }
}
function progress(i) {
  put('#count', done.size + ' of 10 complete');
  $('progress').value = done.size;
  $('nav').replaceChildren(...lessons.map(([title], j) => {
    const a = document.createElement('a');
    a.href = '#' + code(j);
    a.textContent = code(j) + '  ' + title + (done.has(j) ? ' ✓' : '');
    if (i === j) a.setAttribute('aria-current', 'page');
    return a;
  }));
  put('#finish', done.size === lessons.length ? 'Course complete · You passed all ten checks. Revisit any lesson to practice.' : '');
  const next = lessons.map((_, j) => (i + j + 1) % lessons.length).find(j => !done.has(j));
  $('#next').hidden = !done.has(i) || next === undefined;
  if (next !== undefined) {
    $('#next').href = '#' + code(next);
    put('#next', 'Continue to ' + code(next) + ' →');
  }
}
function show() {
  let i = lessons.findIndex((_, j) => location.hash === '#' + code(j));
  if (i < 0) i = Math.max(0, lessons.findIndex((_, j) => !done.has(j)));
  history.replaceState(null, '', '#' + code(i));
  const [title, intro, before, after, scenario, first, second, question, options, correct, why] = lessons[i];
  document.title = title + ' · TrustFrame';
  put('#number', code(i) + ' / SECURE CODING');
  put('h1', title);
  put('#intro', intro);
  put('#before', before);
  put('#after', after);
  put('#case', scenario);
  put('#question', question);
  const buttons = [...$('#toggle').children];
  function trace(n) {
    buttons.forEach((b, j) => b.setAttribute('aria-pressed', String(n === j)));
    put('#result', [first, second][n]);
  }
  buttons.forEach((b, j) => b.onclick = () => trace(j));
  trace(0);
  put('#feedback', done.has(i) ? 'Passed · ' + why : '');
  $('#choices').replaceChildren(...options.map((option, j) => {
    const button = document.createElement('button');
    button.textContent = option;
    button.onclick = () => {
      for (const b of $('#choices').children) b.className = '';
      const passed = j === correct;
      record(year + code(i), passed);
      button.className = passed ? 'pass' : 'retry';
      put('#feedback', passed ? 'Correct. ' + why : 'Try again. ' + why);
      if (passed) { done.add(i); save(); progress(i); }
    };
    return button;
  }));
  progress(i);
  $('h1').focus({preventScroll:true});
  window.scrollTo(0, 0);
}
$('#reset').onclick = () => {
  if (confirm('Clear all OWASP lesson scores?')) {
    clearGroup(String(year)); done.clear(); save(); history.replaceState(null, '', '#A01'); show();
  }
};
window.addEventListener('hashchange', show);
show();
