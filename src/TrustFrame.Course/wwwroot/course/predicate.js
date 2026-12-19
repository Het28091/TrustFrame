// Parse a deliberately small Boolean grammar. No dynamic evaluation.
export function compile(source, names) {
  if (source.length > 180) throw Error('Keep the expression under 181 characters.');
  const tokens = source.match(/[a-zA-Z_][a-zA-Z_0-9]*|&&|\|\||[^\s]/g) || [];
  let i = 0;
  function accept(t) {
    if (tokens[i] !== t) return false;
    i++;
    return true;
  }
  function atom() {
    if (accept('!')) {
      const f = atom();
      return values => !f(values);
    }
    if (accept('(')) {
      const f = or();
      if (!accept(')')) throw Error('Add a closing parenthesis.');
      return f;
    }
    const pos = names.indexOf(tokens[i++]);
    if (pos < 0) throw Error('Expected a listed variable, ! or an opening parenthesis.');
    return values => values[pos];
  }
  function and() {
    const terms = [atom()];
    while (accept('&&')) terms.push(atom());
    return values => terms.every(f=>f(values));
  }
  function or() {
    const terms = [and()];
    while (accept('||')) terms.push(and());
    return values => terms.some(f=>f(values));
  }
  const expression = or();
  if (i !== tokens.length) throw Error('Unexpected token. Use && or || between conditions.');
  return expression;
}
export function check(task, source) {
  const rule=compile(source,task.vars);
  return Array.from({length:2**task.vars.length}, (_,mask)=>{
    const values=task.vars.map((_,j)=>Boolean(mask & (1<<j)));
    const expected=task.expected(...values);
    return { values, expected, actual:rule(values) };
  });
}
