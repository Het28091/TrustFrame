const assert = require('node:assert/strict');
const { chromium } = require('playwright');
const root = 'http://localhost:5186';
(async () => {
  const res = await fetch(root);
  assert.equal(res.status, 200);
  assert.equal(res.headers.get('x-content-type-options'), 'nosniff');
  assert.equal(res.headers.get('x-frame-options'), 'DENY');
  assert.equal(res.headers.get('referrer-policy'), 'no-referrer');
  assert.equal(res.headers.get('cache-control'), 'no-store');
  assert.match(res.headers.get('content-security-policy'), /frame-ancestors 'none'/);
  assert.equal(res.headers.has('server'), false);
  const icon = await fetch(root + '/course/favicon.svg');
  assert.match(icon.headers.get('content-type'), /image\/svg\+xml/);
  const ask = text => fetch(root+'/assistant', {
    method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify({text})
  });
  assert.equal((await ask(' ')).status,400);
  assert.equal((await ask('x'.repeat(301))).status,400);
  assert.equal((await ask('x'.repeat(4500))).status,413);
  const browser = await chromium.launch({channel:'chrome'});
  try {
    for (const width of [320,390,768,960,1024,1440]) {
      const page = await browser.newPage({viewport:{width,height:900}});
      page.setDefaultTimeout(5000);
      await page.goto(root);
      await page.waitForSelector('#number:not(:empty)');
      assert.equal(await page.locator('.tools a').count(),7);
      assert.equal(await page.locator('link[rel=icon]').getAttribute('href'),'favicon.svg');
      if (process.env.SCREEN_DIR)
        await page.screenshot({path:process.env.SCREEN_DIR+'/'+width+'.png'});
      if(width<=960) {
        await page.selectOption('#picker','#A10');
        await page.getByRole('heading',{name:'Mishandling of exceptional conditions'}).waitFor();
        await page.click('#menu');
      }
      await page.click('.tools a[href$="#review"]');
      await page.waitForSelector('fieldset');
      if(width<=960) {
        await page.selectOption('#picker','#review/1');
        await page.getByRole('heading',{name:'Release approval'}).waitFor();
      }
      assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
      await page.close();
      console.log('Navigation passed',width);
    }
  } finally { await browser.close(); }
})().catch(error=>{console.error(error);process.exitCode=1});
