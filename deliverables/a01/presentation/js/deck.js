/*
  Astro Clash A01 deck engine: slide and fragment navigation, count-up numbers, starfield,
  overview, presenter window, inline notes and print mode. No dependencies.
*/
(function(){
'use strict';
/* stages of the story, shown as the progress bar; data-sec on each main slide is an index into SECS */
var SECS=['Hook','Problem','Answer','Demo','How','Proof','Status'];
var stage=document.getElementById('stage');
var slides=[].slice.call(document.querySelectorAll('#stage > .slide'));
var params=new URLSearchParams(location.search);
var PRINT=params.has('print'), STILL=params.has('still');
var reduce=window.matchMedia&&matchMedia('(prefers-reduced-motion: reduce)').matches;
var mainCount=slides.filter(function(s){return !s.hasAttribute('data-backup')}).length;
var endIdx=Math.max(0,slides.findIndex(function(s){return s.hasAttribute('data-end')}));
var planTotal=slides.reduce(function(a,s){return a+(+s.dataset.time||0)},0);
slides.forEach(function(s){s.classList.add(s.dataset.theme==='dark'?'dark':'light')});
var prevShown=0, warp=function(){}, textAreas=function(){}, starTheme=0, stars=document.getElementById('stars');
var cur=0, step=0, timers=[], pw=null, t0=null, slideT0=Date.now();

/* per-slide chrome: speaker tag, progress over the story stages, page number (x / main slides).
   Backup slides (data-backup="B3") show their backup ID instead and no progress bar. */
slides.forEach(function(s,i){
  var sec=+s.dataset.sec, who=s.dataset.who, bk=s.dataset.backup;
  var c=document.createElement('div'); c.className='chrome';
  var label=bk?'Backup '+bk+' · '+who:(i>0&&!s.hasAttribute('data-end')?SECS[sec]+' · ':'')+who;
  var p='<div class="prog">';
  for(var k=0;k<SECS.length;k++) p+='<span class="'+(k<sec?'done':k===sec?'now':'')+'"><i>'+SECS[k]+'</i></span>';
  p+='</div>';
  var showProg=!bk&&i>0&&!s.hasAttribute('data-end');
  c.innerHTML='<div class="tag who-'+who+'">'+label+'</div>'+(showProg?p:'')+'<div class="pgno">'+(bk?bk:(i+1)+' / '+mainCount)+'</div>';
  s.appendChild(c);
});

/* videos (demo fallback): pause on slide change, mark a missing file so the slide says what to record */
var vids=[].slice.call(document.querySelectorAll('#stage video'));
vids.forEach(function(v){
  function chk(){if(v.error||v.networkState===3)v.parentNode.classList.add('missing')}
  v.addEventListener('error',chk,true); v.addEventListener('loadeddata',function(){v.parentNode.classList.remove('missing')});
  setTimeout(chk,1500);
});

function frags(s){return [].slice.call(s.querySelectorAll('.f'))}
function nums(root){return [].slice.call(root.querySelectorAll('.num'))}
function inFrag(el,s){var f=el.closest('.f');return f&&s.contains(f)?f:null}
function fmt(el,v){var d=+(el.dataset.dec||0);return v.toFixed(d)}
function finalNum(el){el.textContent=fmt(el,+el.dataset.value);el.style.color='';el.style.textShadow=''}
function rgb(c){var m=c.match(/[\d.]+/g)||[0,0,0];return [+m[0],+m[1],+m[2]]}
function zeroNum(el){el.textContent=fmt(el,+(el.dataset.from||0))}
function count(el,extra){
  var to=+el.dataset.value, from=+(el.dataset.from||0), dur=1500;
  var delay=(el.dataset.delay!=null?+el.dataset.delay:250)+(extra||0);
  if(reduce){finalNum(el);return}
  zeroNum(el);
  /* data-step="180": a small number counts up one by one, one step every 180 ms (only numbers that ask for it) */
  if(el.dataset.step){
    var stepMs=+el.dataset.step, n=Math.round(to-from);
    el.classList.remove('land');
    for(var k=1;k<=n;k++)(function(k){timers.push(setTimeout(function(){
      el.textContent=fmt(el,from+k);
      if(k===n){void el.offsetWidth;el.classList.add('land')}
    },delay+(k-1)*stepMs))})(k);
    timers.push(setTimeout(function(){finalNum(el)},delay+n*stepMs+150));
    return;
  }
  /* the colour ramps with the count: from the muted grey to the number's own colour, then a short pop on landing */
  el.style.color=''; el.classList.remove('land');
  var endC=rgb(getComputedStyle(el).color); el.style.color='#AEB6CC';
  var startC=rgb(getComputedStyle(el).color); el.style.textShadow='none';
  var id=setTimeout(function(){
    var st=performance.now();
    (function tick(now){
      var p=Math.min(1,(now-st)/dur), e=1-Math.pow(1-p,3);
      el.textContent=fmt(el,from+(to-from)*e);
      var ce=e*e; /* the colour follows the count: grey while it is far from the value, almost full when close */
      el.style.color='rgb('+[0,1,2].map(function(k){return Math.round(startC[k]+(endC[k]-startC[k])*ce)}).join(',')+')';
      if(p<1) el._raf=requestAnimationFrame(tick);
      else{el.style.color='';el.style.textShadow='';void el.offsetWidth;el.classList.add('land')}
    })(st);
  },delay);
  timers.push(id);
  /* backstop: the final value always lands, even if the browser throttles animation frames */
  timers.push(setTimeout(function(){if(el._raf)cancelAnimationFrame(el._raf);finalNum(el);el.style.color=''},delay+dur+150));
}
function clearTimers(){timers.forEach(clearTimeout);timers=[];nums(stage).forEach(function(n){if(n._raf)cancelAnimationFrame(n._raf)})}

function layers(s){
  s.querySelectorAll('.layers').forEach(function(L){
    var ls=[].slice.call(L.children).filter(function(x){return x.classList.contains('layer')});
    var top=0; ls.forEach(function(l,i){if(!l.classList.contains('f')||l.classList.contains('on'))top=i});
    ls.forEach(function(l,i){l.classList.toggle('under',i<top)});
    s.querySelectorAll('.crumbs [data-layer]').forEach(function(c){c.classList.toggle('on',+c.dataset.layer<=top)});
  });
}
function typeTitle(s,instant){
  var t=s.querySelector('#typed'); if(!t)return;
  var txt=t.dataset.text;
  if(instant||reduce){t.textContent=txt;return}
  t.textContent='';
  for(var i=1;i<=txt.length;i++)(function(i){timers.push(setTimeout(function(){t.textContent=txt.slice(0,i)},200+i*70))})(i);
}

function show(n,final){
  n=Math.max(0,Math.min(slides.length-1,n));
  clearTimers();
  vids.forEach(function(v){v.pause()});
  slides.forEach(function(s,i){
    s.classList.toggle('past',i<n);
    if(i!==n){s.classList.remove('cur','run');}
  });
  var s=slides[n]; cur=n;
  /* theme change between a dark and a light slide: a circle of the new background grows (from the ship on the
     title slide), the stars streak into a warp, and the new slide enters a beat later */
  var dk=s.classList.contains('dark');
  if(dk!==stage.classList.contains('dark')&&!document.getElementById('tw')){
    if(!final&&!reduce&&!STILL&&!PRINT){
      var tw=document.createElement('div'); tw.id='tw'; tw.className=dk?'dark':'light';
      var fromShip=!dk&&slides[prevShown]&&slides[prevShown].querySelector('.recoil');
      tw.style.setProperty('--x',fromShip?'1580px':'960px'); tw.style.setProperty('--y',fromShip?'320px':'540px');
      stars.insertAdjacentElement('afterend',tw); starTheme=dk?1:0; warp(n>=prevShown?1:-1);
      stage.classList.add('warping'); void tw.offsetWidth; tw.classList.add('go');
      setTimeout(function(){stage.classList.toggle('dark',dk);tw.remove();stage.classList.remove('warping')},850);
    }else{stage.classList.toggle('dark',dk);starTheme=dk?1:0}
  }
  var fs=frags(s);
  if(final){
    s.classList.add('instant');
    fs.forEach(function(f){f.classList.add('on')});
    step=fs.length;
    s.classList.add('cur','run');
    nums(s).forEach(finalNum); typeTitle(s,true); layers(s);
    void s.offsetWidth;
    timers.push(setTimeout(function(){s.classList.remove('instant')},60));
  }else{
    s.classList.add('instant'); s.classList.remove('run');
    fs.forEach(function(f){f.classList.remove('on')});
    step=0; layers(s);
    nums(s).forEach(zeroNum);
    void s.offsetWidth; s.classList.remove('instant');
    s.classList.add('cur');
    void s.offsetWidth; /* commit the hidden state so the entrance transitions run */
    s.classList.add('run');
    nums(s).forEach(function(el){if(!inFrag(el,s))count(el,0)});
    typeTitle(s,false);
  }
  stage.classList.toggle('dim',s.hasAttribute('data-dim'));
  prevShown=n;
  textAreas(s); timers.push(setTimeout(function(){textAreas(slides[cur])},900));
  slideT0=Date.now();
  if(!PRINT) history.replaceState(null,'','#/'+(n+1));
  renderNotes(); updatePresenter();
}
function next(){
  var s=slides[cur], fs=frags(s);
  if(step<fs.length){
    var f=fs[step++]; f.classList.add('on');
    nums(f).forEach(function(el){count(el,100)});
    layers(s); renderNotes(); updatePresenter();
    timers.push(setTimeout(function(){textAreas(slides[cur])},700));
  }else if(cur<slides.length-1) show(cur+1,false);
}
function prev(){
  var s=slides[cur], fs=frags(s);
  if(step>0){
    var f=fs[--step]; s.classList.add('instant'); f.classList.remove('on'); layers(s);
    void s.offsetWidth; s.classList.remove('instant'); updatePresenter();
  }else if(cur>0) show(cur-1,true);
}

/* scaling to the window, letterboxed */
function fit(){
  if(PRINT)return;
  var k=Math.min(innerWidth/1920,innerHeight/1080);
  stage.style.transform='scale('+k+')';
}
addEventListener('resize',function(){fit();textAreas(slides[cur])});

/* starfield in both themes. Dark slides: pale pixel dots plus a few pale sparkles. Light slides: the dots are hidden
   (on a pale background they read as dust) and only pixel-art four-point stars show, in three sizes and four ink
   colours, each twinkling on its own beat. A theme change fades the colours while the stars streak into a warp. */
(function stars(){
  var cv=document.getElementById('stars'), cx=cv.getContext('2d'), S=[], U=3;
  for(var i=0;i<170;i++){
    var k=i%17===0?3:i%8===0?2:i%7===0?1:0;
    S.push({x:Math.random()*1920,y:Math.random()*1080,z:[1,2,3][i%3],p:Math.random()*6.28,k:k,c:i%4,tw:0.6+Math.random()*0.9,f:1});
  }
  var mix=-1, W=0, dir=1, last=0, R=[];
  warp=function(d){W=1;dir=d};
  /* stars fade out where they would sit on text, so they never cross a word */
  textAreas=function(sl){
    R=[]; if(!sl)return;
    var st=stage.getBoundingClientRect(), k=st.width/1920||1;
    var w=document.createTreeWalker(sl,NodeFilter.SHOW_TEXT,{acceptNode:function(n){
      return n.nodeValue.trim()&&!n.parentNode.closest('.notes')?NodeFilter.FILTER_ACCEPT:NodeFilter.FILTER_REJECT}});
    var n, rg=document.createRange();
    while((n=w.nextNode())){rg.selectNodeContents(n);[].forEach.call(rg.getClientRects(),function(r){
      if(r.width>0)R.push([(r.left-st.left)/k-18,(r.top-st.top)/k-14,(r.right-st.left)/k+18,(r.bottom-st.top)/k+14])})}
  };
  function onText(x,y){for(var i=0;i<R.length;i++){var r=R[i];if(x>r[0]&&x<r[2]&&y>r[1]&&y<r[3])return true}return false}
  var PALE=[232,236,255], INK=[[26,33,64],[10,106,147],[184,74,0],[176,122,0]];
  function px(x,y,w,h){cx.fillRect(Math.round(x),Math.round(y),w,h)}
  function sprite(x,y,k,arm,a){
    /* pixel star: a centre block, four arms that fade toward the tips, faint diagonals on the largest */
    var c=k===3?2:1, o=x-(c*U)/2, q=y-(c*U)/2;
    if(k>=2){var g=cx.createRadialGradient(x,y,0,x,y,k===3?26:16), st=cx.fillStyle;
      g.addColorStop(0,st); g.addColorStop(1,'rgba(0,0,0,0)');
      cx.globalAlpha=a*0.22; cx.fillStyle=g; cx.fillRect(x-30,y-30,60,60); cx.fillStyle=st}
    cx.globalAlpha=a; px(o,q,c*U,c*U);
    if(k>=2){cx.globalAlpha=a*0.55; px(o-U,q-U,U,U);px(o+c*U,q-U,U,U);px(o-U,q+c*U,U,U);px(o+c*U,q+c*U,U,U)}
    for(var j=1;j<=arm;j++){
      cx.globalAlpha=a*(1-(j-1)/(arm+0.5));
      px(o-j*U,q+(c-1)*U/2,U,U); px(o+(c-1+j)*U,q+(c-1)*U/2,U,U);
      px(o+(c-1)*U/2,q-j*U,U,U); px(o+(c-1)*U/2,q+(c-1+j)*U,U,U);
    }
    cx.globalAlpha=1;
  }
  function draw(t){
    var dt=last?Math.min(50,t-last):16; last=t;
    var target=starTheme; if(mix<0)mix=target;
    mix+=(target-mix)*Math.min(1,dt/260); if(Math.abs(target-mix)<.002)mix=target;
    W=Math.max(0,W-dt/850);
    var e=W*W*(3-2*W);
    cx.clearRect(0,0,1920,1080);
    for(var i=0;i<S.length;i++){
      var s=S[i], v=0.05*s.z*(1+e*90)*dir;
      if(!reduce&&!STILL){s.x-=v; if(s.x<-40)s.x+=1960; if(s.x>1960)s.x-=1960;}
      var tw=0.5+0.5*Math.sin(t/(700*s.tw)+s.p);
      s.f+=((onText(s.x,s.y)?0:1)-s.f)*Math.min(1,dt/180); if(STILL||reduce)s.f=onText(s.x,s.y)?0:1;
      if(s.f<0.02&&!e)continue;
      var ink=INK[s.c], col=[0,1,2].map(function(j){return Math.round(ink[j]+(PALE[j]-ink[j])*mix)});
      cx.fillStyle='rgb('+col[0]+','+col[1]+','+col[2]+')';
      var len=e>0.02?e*s.z*70:0;
      if(s.k===0){
        var a0=(0.18+0.12*s.z)*(0.75+0.25*tw)*mix*(e?1:s.f); if(a0<0.01)continue;
        var sz=s.z===3?3:2; cx.globalAlpha=a0;
        if(len)px(dir>0?s.x:s.x-len,s.y,len+sz,sz); else px(s.x,s.y,sz,sz);
        cx.globalAlpha=1; continue;
      }
      var a=(s.k===3?0.62:s.k===2?0.52:0.42)*(0.55+0.45*tw)*(1-0.35*mix)*(e?1:s.f);
      if(len){cx.globalAlpha=a;px(dir>0?s.x:s.x-len,s.y,len+U,U);cx.globalAlpha=1;continue}
      var arm=s.k===3?4+(tw>0.7?1:0):s.k===2?3:2;
      sprite(s.x,s.y,s.k,arm,a);
    }
    if(!reduce&&!STILL&&!PRINT) requestAnimationFrame(draw);
  }
  requestAnimationFrame(draw);
})();

/* notes (inline fallback) */
var inotes=document.getElementById('inotes');
function notesHTML(i){var a=slides[i].querySelector('.notes');return a?a.innerHTML:''}
function renderNotes(){
  if(!inotes.classList.contains('on'))return;
  var s=slides[cur];
  inotes.innerHTML='<b>'+(cur+1)+' · '+s.dataset.who+' · planned '+mmss(+s.dataset.time)+'</b> (step '+step+'/'+frags(s).length+')'+notesHTML(cur);
}
function mmss(sec){sec=Math.max(0,Math.round(sec));return Math.floor(sec/60)+':'+String(sec%60).padStart(2,'0')}

/* clone a slide for thumbnails: final state, no transitions */
function cloneFinal(i){
  var c=slides[i].cloneNode(true);
  c.classList.add('cur','run','instant'); c.classList.remove('past');
  c.querySelectorAll('.f').forEach(function(f){f.classList.add('on')});
  nums(c).forEach(finalNum);
  var t=c.querySelector('#typed'); if(t){t.textContent=t.dataset.text;t.removeAttribute('id')}
  c.querySelectorAll('.layers').forEach(function(L){var ls=L.querySelectorAll('.layer');ls.forEach(function(l,k){l.classList.toggle('under',k<ls.length-1)})});
  return c;
}
function cloneNow(){
  var c=slides[cur].cloneNode(true); c.classList.add('instant');
  var t=c.querySelector('#typed'); if(t){t.textContent=t.dataset.text;t.removeAttribute('id')}
  return c;
}
function thumb(c,w,doc){
  var box=(doc||document).createElement('div'); box.className='thumb';
  c.style.transform='scale('+(w/1920)+')'; box.style.width=w+'px'; box.style.height=(w*9/16)+'px';
  box.appendChild(c); return box;
}

/* overview */
var ov=document.getElementById('overview');
function toggleOverview(){
  if(ov.classList.toggle('on')){
    ov.innerHTML='';
    var w=Math.floor((innerWidth-80-24*3)/4);
    slides.forEach(function(_,i){
      var b=thumb(cloneFinal(i),w); if(i===cur)b.classList.add('now');
      var lab=document.createElement('b'); lab.textContent=(slides[i].dataset.backup||(i+1))+' · '+slides[i].dataset.who; b.appendChild(lab);
      b.onclick=function(){ov.classList.remove('on');show(i,false)};
      ov.appendChild(b);
    });
  }
}

/* presenter view in a separate window */
function openPresenter(){
  pw=window.open('','astroPresenter','width=1400,height=860');
  if(!pw){toast('Popup blocked. Press N for notes on this screen.');return}
  var base=location.href.replace(/[?#].*$/,'');
  pw.document.open();
  pw.document.write('<!doctype html><html><head><meta charset="utf-8"><title>Presenter · Astro Clash</title><base href="'+base+'"><link rel="stylesheet" href="css/fonts.css"><link rel="stylesheet" href="css/deck.css"><style>'+
  'html,body{overflow:auto;background:#05080f}body{padding:18px;font-family:var(--body)}#g{display:grid;grid-template-columns:auto 1fr;gap:18px}'+
  '.lab{font-family:var(--pixel);font-size:26px;color:var(--muted);margin:0 0 6px}#clock{display:flex;gap:28px;font-family:var(--pixel);font-size:44px;margin-bottom:12px}#clock span small{font-size:22px;color:var(--muted);display:block}'+
  '#pn{font-size:19px;line-height:1.5;background:var(--panel);padding:16px 20px;border-radius:8px;max-height:52vh;overflow:auto}#pn .vi{color:#b9c3e0;border-top:1px solid var(--border);margin-top:12px;padding-top:10px}'+
  '.ahead{color:var(--green)}.behind{color:var(--red)}</style><\/head><body class="dark"><div id="clock"></div><div id="g"><div><div class="lab" id="lc">Now</div><div id="cur"></div><div class="lab" id="ln" style="margin-top:14px">Next</div><div id="nxt"></div></div><div><div class="lab" id="who"></div><div id="pn"></div><div class="lab" style="margin-top:10px">Keys: → next · ← back · T reset timer · B black · F (main window) fullscreen</div></div></div><\/body><\/html>');
  pw.document.close();
  pw.addEventListener('keydown',onKey);
  if(!t0)t0=Date.now();
  updatePresenter();
}
function plannedBefore(i){var s=0;for(var k=0;k<i;k++)s+=+slides[k].dataset.time;return s}
function updatePresenter(){
  if(!pw||pw.closed)return;
  var d=pw.document, s=slides[cur], fs=frags(s);
  var curBox=d.getElementById('cur'), nx=d.getElementById('nxt'); if(!curBox)return;
  curBox.innerHTML=''; curBox.appendChild(thumb(cloneNow(),620,d));
  nx.innerHTML='';
  var nextLabel;
  if(step<fs.length){nextLabel='Next: click '+(step+1)+' of '+fs.length+' on this slide';nx.appendChild(thumb(cloneFinal(cur),380,d))}
  else if(cur<slides.length-1){nextLabel='Next: slide '+(cur+2)+' · '+slides[cur+1].dataset.who;nx.appendChild(thumb(cloneFinal(cur+1),380,d))}
  else nextLabel='End of deck';
  d.getElementById('ln').textContent=nextLabel;
  d.getElementById('lc').textContent='Now: slide '+(cur+1)+' / '+slides.length+' · step '+step+'/'+fs.length;
  d.getElementById('who').textContent='Speaker: '+s.dataset.who+' · planned '+mmss(+s.dataset.time)+' for this slide';
  d.getElementById('pn').innerHTML=notesHTML(cur);
  tickClock();
}
function tickClock(){
  if(!pw||pw.closed)return;
  var c=pw.document.getElementById('clock'); if(!c)return;
  var el=t0?(Date.now()-t0)/1000:0, se=(Date.now()-slideT0)/1000, plan=+slides[cur].dataset.time;
  var pace=el-plannedBefore(cur)-Math.min(se,plan);
  c.innerHTML='<span>'+mmss(el)+'<small>elapsed (plan '+mmss(planTotal)+')</small></span><span class="'+(se>plan?'behind':'')+'">'+mmss(se)+' / '+mmss(plan)+'<small>this slide</small></span><span class="'+(pace>5?'behind':'ahead')+'">'+(pace>=0?'+':'−')+mmss(Math.abs(pace))+'<small>'+(pace>5?'behind plan':'on or ahead of plan')+'</small></span><span>'+new Date().toLocaleTimeString([], {hour:'2-digit',minute:'2-digit'})+'<small>clock</small></span>';
}
setInterval(tickClock,500);

var toastEl=document.getElementById('toast');
function toast(m){toastEl.textContent=m;toastEl.classList.add('on');setTimeout(function(){toastEl.classList.remove('on')},2500)}

function onKey(e){
  if(e.ctrlKey||e.metaKey||e.altKey)return;
  var k=e.key;
  if(ov.classList.contains('on')&&k!=='o'&&k!=='O'&&k!=='Escape')return;
  switch(k){
    case 'ArrowRight':case 'PageDown':case ' ':case 'ArrowDown':case 'Enter': next();break;
    case 'ArrowLeft':case 'PageUp':case 'ArrowUp':case 'Backspace': prev();break;
    case 'Home': show(0,false);break;
    case 'End': show(endIdx,true);break;  /* the thank-you slide; backups follow it */
    case 'f':case 'F': if(document.fullscreenElement)document.exitFullscreen();else document.documentElement.requestFullscreen&&document.documentElement.requestFullscreen();break;
    case 'o':case 'O': toggleOverview();break;
    case 'Escape': ov.classList.remove('on');break;
    case 'b':case 'B':case '.': document.getElementById('black').classList.toggle('on');break;
    case 's':case 'S': openPresenter();break;
    case 'n':case 'N': inotes.classList.toggle('on');renderNotes();break;
    case 't':case 'T': t0=Date.now();slideT0=Date.now();tickClock();break;
    default:return;
  }
  e.preventDefault();
}
document.addEventListener('keydown',onKey);
stage.addEventListener('click',function(e){if(e.target.closest('a,video'))return;next()});
var tx=null;
addEventListener('touchstart',function(e){tx=e.touches[0].clientX},{passive:true});
addEventListener('touchend',function(e){if(tx==null)return;var dx=e.changedTouches[0].clientX-tx;if(Math.abs(dx)>50)(dx<0?next:prev)();tx=null});
addEventListener('hashchange',function(){var n=hashSlide();if(n!==cur)show(n,false)});
function hashSlide(){var m=location.hash.match(/^#\/(\d+)/);return m?Math.max(0,Math.min(slides.length-1,+m[1]-1)):0}

if(PRINT){
  document.body.classList.add('print');
  slides.forEach(function(s){
    s.classList.add('cur','run');
    frags(s).forEach(function(f){f.classList.add('on')});
    nums(s).forEach(finalNum); typeTitle(s,true); layers(s);
    s.querySelectorAll('.layers').forEach(function(L){var ls=L.querySelectorAll('.layer');ls.forEach(function(l,k){l.classList.toggle('under',k<ls.length-1)})});
    s.querySelectorAll('.crumbs [data-layer]').forEach(function(c){c.classList.add('on')});
  });
  stage.classList.remove('dim');
}else{
  fit();
  prevShown=hashSlide(); stage.classList.toggle('dark',slides[prevShown].classList.contains('dark')); starTheme=stage.classList.contains('dark')?1:0;
  show(prevShown,STILL);
}
})();
