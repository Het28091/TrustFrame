const {chromium} = require('playwright');
const assert = require('node:assert/strict');
(async () => {
  const browser = await chromium.launch({channel:'chrome'});
  try {
    for (const width of [1280,768,375]) {
      const page = await browser.newPage({viewport:{width,height:850}});
      const errors = [];
      page.on('pageerror', e => errors.push(e.message));
      await page.goto('http://localhost:5186/course/index.html');
      page.setDefaultTimeout(3000);
      await page.waitForSelector('nav a',{state:'attached'});
      assert.equal(await page.locator('nav a').count(),10);
      for (const [i, answer] of [1,2,2,2,0,1,1,2,1,0].entries()) {
        await page.waitForSelector('nav a:nth-child('+(i+1)+')[aria-current]',{state:'attached'});
        assert(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth));
        const before = await page.textContent('#result');
        await page.click('#toggle button:last-child');
        assert.notEqual(before,await page.textContent('#result'));
        const buttons = page.locator('#choices button');
        await buttons.nth((answer+1)%3).click();
        assert.match(await page.textContent('#feedback'),/Try again/);
        assert.equal(await page.locator('progress').evaluate(p=>p.value),i);
        await buttons.nth(answer).click();
        assert.equal(await page.locator('progress').evaluate(p=>p.value),i+1);
        if(i<9) await page.click('#next');
      }
      await page.reload();
      await page.waitForSelector('#finish:not(:empty)');
      page.once('dialog', d => d.accept());
      await page.click('#reset');
      await page.reload();
      await page.waitForSelector('nav a',{state:'attached'});
      assert.equal(await page.textContent('#count'),'0 of 10 complete');
      assert.deepEqual(errors,[]);
      console.log(width,'passed');
      await page.close();
    }
  } finally {await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1});
