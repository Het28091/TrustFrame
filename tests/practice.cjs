const {chromium}=require('playwright');
const assert=require('node:assert/strict');
(async()=>{
 const browser=await chromium.launch({channel:'chrome'});
 try {
  for(const width of [1280,768,375]){
   const p=await browser.newPage({viewport:{width,height:850}});
   p.setDefaultTimeout(5000);
   const errors=[];
   p.on('pageerror',e=>errors.push(e.message));
   const open=async hash=>{
     await p.goto('http://localhost:5186/course/practice.html#'+hash);
     await p.waitForSelector('#body:has(*)');
     await p.waitForFunction(hash=>document.querySelector('.tools [aria-current]').href.endsWith('#'+hash.split('/')[0])&&(!hash.includes('/')||document.querySelector('nav [aria-current]').href.endsWith('#'+hash)),hash);
     assert(await p.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),hash);
   };
   const choose=async (answers)=>{
     for(const [i,a] of answers.entries()) await p.locator('fieldset').nth(i).locator('input').nth(a).check();
   };
   const submit=async()=>{
     await p.locator('#body section button').first().click();
     await p.waitForSelector('.positive');
   };
   for(const [j,[lines,a]] of [[[1,3],1],[[2],0],[[1,3],2]].entries()){
    await open('review/'+j);
    for(const i of lines) await p.locator('.line input').nth(i).check();
    await choose([a]);
    if(j===0) {
      await p.locator('.line input').nth(2).check();
      await p.click('#body section button');
      await p.waitForSelector('.negative');
      await p.locator('.line input').nth(2).uncheck();
    }
    await submit();
   }
   const fixes=['!alreadyPaid && hasReceipt && isManager','!(revoked || !approved || !trustedBuilder)','!archived && (isOwner || assignedReviewer)','critical || repeated && !acknowledged'];
   for(const [j,code] of fixes.entries()){
    await open('fix/'+j);
    await p.click('#body section button');
    await p.waitForSelector('.negative');
    await p.fill('textarea','oops()');
    await p.click('#body section button');
    assert.match(await p.textContent('.negative'),/Expected/);
    await p.fill('textarea',code);
    await submit();
    assert.equal(await p.locator('.testrow').count(),8);
   }
   for(const [group,answers] of [['incident',[[1,0,2],[2,1,0]]],['sdlc',[[1],[0],[2],[1],[0],[2],[1]]]]){
    for(const [i,a] of answers.entries()){
     await open(group+'/'+i);
     await choose(a);
     await submit();
    }
   }
   await open('skills');
   await p.reload();
   await p.waitForSelector('#body section');
   const cards=await p.locator('#body section').allTextContents();
   assert.match(cards[0],/67% first pass/);
   assert.match(cards[1],/4 \/ 4 completed.*0% first pass/);
   assert.match(cards[2],/2 \/ 2 completed/);
   assert.match(cards[3],/7 \/ 7 completed/);
   await open('tutor');
   await p.fill('textarea','How do I prevent duplicate payments?');
   await p.click('form button');
   await p.waitForSelector('#body a[href$="A06"]');
   await p.fill('textarea','What is a good banana recipe?');
   await p.click('form button');
   await p.getByText(/No close match/).waitFor();
   assert.deepEqual(errors,[]);
   console.log('Practice and assistant passed',width);
   await p.close();
  }
 } finally {await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1});
