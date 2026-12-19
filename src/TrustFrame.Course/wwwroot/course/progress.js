const key = 'trustframe.practice.v1';
export let temporary = false;
let data = {};
try {
  const saved = JSON.parse(localStorage.getItem(key));
  if (saved && typeof saved === 'object' && !Array.isArray(saved)) data = saved;
} catch { temporary = true; }
export function read(id) {
  return data[id] || { attempts:0, passed:false, first:false };
}
export function record(id, passed) {
  const old = read(id);
  data[id] = { attempts:old.attempts+1, first:old.attempts ? old.first : passed, passed:old.passed || passed };
  save();
}
export function clearGroup(prefix) {
  for (const id of Object.keys(data)) if (id.startsWith(prefix)) delete data[id];
  save();
}
function save() {
  try { localStorage.setItem(key,JSON.stringify(data)); }
  catch { temporary = true; }
}
