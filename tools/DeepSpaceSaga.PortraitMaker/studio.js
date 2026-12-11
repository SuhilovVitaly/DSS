'use strict';
const $=id=>document.getElementById(id);
const initial={direction:'S',mode:'body',skin:2,hairColor:2,iris:0,mark:0,jewelry:0,bg:0};
for(const key of Object.keys(Catalog.parts))initial[key]=0;
const positions={spacing:['Расстояние между глазами',8],eyeY:['Высота глаз',9],browY:['Высота бровей',9],noseY:['Высота носа',9],mouthY:['Высота губ',9],earY:['Высота ушей',10]};
for(const key of Object.keys(positions))initial[key]=0;
const state={...initial};
const backgrounds=[null,'#e4e3da','#a6b4a7','#38424a','#c7977f'];
const skinNames=['Алебастр','Фарфор','Персик','Песок','Мёд','Олива','Бронза','Орех','Каштан','Умбра'];
const extras={mark:['Отметины',['Нет','Веснушки','Шрам']],jewelry:['Серьги',['Нет','Гвоздики','Кольца']],bg:['Фон PNG',['Прозрачный','Мел','Шалфей','Графит','Глина']]};
const storageKey='dss.portrait-maker.modular.v2';
let tab='Сборка',hairPage=0;
const frames=new Map(),assembled=new Map();
function read(){
  try{
    const linked=new URLSearchParams(location.hash.slice(1)).get('portrait');
    const old=JSON.parse(linked||localStorage.getItem(storageKey)||'null');
    if(!old||typeof old!=='object')return;
    for(const key of Object.keys(initial)){
      if(key==='direction'){if(Catalog.directions.includes(old[key]))state[key]=old[key];continue;}
      if(key==='mode'){if(['head','body'].includes(old[key]))state[key]=old[key];continue;}
      const limit=Catalog.parts[key]?.[1].length??(Catalog.colors[key]?.length-1||positions[key]?.[1]||extras[key]?.[1].length-1||0);
      if(Number.isInteger(old[key])&&old[key]<=limit&&old[key]>=(positions[key]?-limit:0))state[key]=old[key];
    }
    if(linked){
      persist();
      try{history.replaceState(null,'',location.href.split('#')[0]);}catch{}
    }
  }catch{/* file storage may be unavailable */}
}
function persist(){try{localStorage.setItem(storageKey,JSON.stringify(state));}catch{}}
function el(tag,text,cls){const item=document.createElement(tag);if(text!==null&&text!==undefined)item.textContent=text;if(cls)item.className=cls;return item;}
function button(text,fn,on){const b=el('button',text);b.type='button';b.onclick=fn;if(on!==undefined)b.setAttribute('aria-pressed',String(on));return b;}
function toggle(host,items,selected,change){host.replaceChildren(...items.map(([id,text])=>button(text,()=>change(id),id===selected)));}
function layers(d){if(!frames.has(d))frames.set(d,Portrait.layers(state,d));return frames.get(d);}
function frame(d){if(!assembled.has(d))assembled.set(d,Portrait.compose(layers(d),state.mode==='body',backgrounds[state.bg]));return assembled.get(d);}
function copy(canvas,source){canvas.width=source.width;canvas.height=source.height;canvas.getContext('2d').drawImage(source,0,0);}
function updatePositionReadouts(){
  for(const [key,measure,note] of [
    ['eyeY',Portrait.orbitalOffset,'Высота глаз отсчитана от глазниц выбранного овала.'],
    ['browY',Portrait.browOffset,'Достигнута граница посадки брови над веком.'],
    ['noseY',(s,d)=>Portrait.midfaceOffsets(s,d).noseY,'Применена посадка между глазами, носом и верхней губой.'],
    ['mouthY',(s,d)=>Portrait.midfaceOffsets(s,d).mouthY,'Применена посадка между глазами, носом и верхней губой.'],
    ['spacing',Portrait.eyeSpacing,'Достигнута граница переносицы или виска.']
  ]){
    const output=$('applied-'+key);
    if(!output)continue;
    const value=measure(state,state.direction);
    output.value=value+' px';
    const reason=key==='noseY'&&value>state[key]?'Переносица достигла нижнего века.':note;
    output.title=value===state[key]?'':'Задано '+state[key]+' px. '+reason;
    $('offset-'+key)?.setAttribute('aria-valuetext',output.value+(output.title?'. '+output.title:''));
  }
}
function selected(){
  if(!Hair.ready(state.hair)){persist();return;}
  const d=state.direction,i=Catalog.directions.indexOf(d);
  copy($('portrait'),frame(d));$('stageName').textContent=d+' / '+String(i*45)+'°';$('stageAngle').textContent=Catalog.angleNames[i];
  $('portrait').setAttribute('aria-label',Catalog.angleNames[i]+(state.mode==='body'?', примерка по плечи':''));
  for(const b of $('film').children)b.setAttribute('aria-pressed',String(b.dataset.dir===d));
  updatePositionReadouts();
  persist();
}
function turn(delta){const dirs=Catalog.directions;state.direction=dirs[(dirs.indexOf(state.direction)+delta+8)%8];selected();}
function film(){
  $('film').replaceChildren(...Catalog.directions.map((d,i)=>{
    const b=button('',()=>{state.direction=d;selected();},d===state.direction);b.dataset.dir=d;b.setAttribute('aria-label',Catalog.angleNames[i]);
    const c=Portrait.canvas(84,84),ctx=c.getContext('2d');ctx.imageSmoothingQuality='high';ctx.drawImage(frame(d),7,0,70,84);
    b.append(c,el('small',d));return b;
  }));
}
let revision=0;
async function render(clear=true){
  const request=++revision;
  if(clear)frames.clear();assembled.clear();
  if(!Hair.ready(state.hair)){
    $('openExport').disabled=true;$('portrait').setAttribute('aria-busy','true');
    try{await Hair.load(state.hair);}
    catch(err){if(request===revision)$('status').textContent='Не удалось открыть рисунок причёски';console.error(err);return;}
    if(request!==revision)return;
  }
  film();selected();$('openExport').disabled=false;$('portrait').removeAttribute('aria-busy');
  toggle($('modes'),[['head','Портрет'],['body','По плечи']],state.mode,v=>{state.mode=v;render(false);});
}
function change(key,val){
  state[key]=val;if(key==='hair'&&val)hairPage=Math.floor((val-1)/10);
  $('status').textContent='';settings();render(!['mode','bg'].includes(key));
}
function picker(parent,key,title,items){
  const row=el('div',null,'feature'),label=el('label',title),group=el('div',null,'picker');
  const select=el('select');select.id='part-'+key;label.htmlFor=select.id;
  items.forEach((name,i)=>select.add(new Option(i&&Catalog.parts[key]?String(i).padStart(2,'0')+' · '+name:name,String(i))));
  select.value=state[key];select.onchange=()=>change(key,Number(select.value));
  [-1,1].forEach(delta=>{
    const b=button(delta<0?'‹':'›',()=>change(key,(state[key]+delta+items.length)%items.length));
    b.setAttribute('aria-label',title+(delta<0?' · предыдущий':' · следующий'));b.dataset.focus=key+delta;
    group.append(b);if(delta<0)group.append(select);
  });
  row.append(label,group);parent.append(row);
}
function palette(parent,key,title){
  const row=el('div',null,'palette'),label=el('h3',title),list=el('div',null,'swatches');
  if(key==='skin')label.append(el('small',skinNames[state.skin]));
  Catalog.colors[key].forEach((color,i)=>{
    const name=key==='skin'?skinNames[i]:title+' '+(i+1);
    const b=button('',()=>change(key,i),state[key]===i);b.title=name;b.className='swatch';b.style.background=color;b.dataset.focus=key+i;b.setAttribute('aria-label',name);list.append(b);
  });
  row.append(label,list);parent.append(row);
}
function hairOptions(panel){
  picker(panel,'hair','Причёска',['Без волос',...Catalog.parts.hair[1]]);
  const nav=el('div',null,'hair-nav');
  for(let i=0;i<5;i++)nav.append(button((i*10+1)+'–'+(i*10+10),()=>{hairPage=i;settings();},i===hairPage));
  panel.append(nav);
  const grid=el('div',null,'hair-grid');
  for(let i=hairPage*10;i<hairPage*10+10;i++){
    const spec=Catalog.hair[i],b=button('',()=>change('hair',i+1),state.hair===i+1);
    b.title=spec.name;b.setAttribute('aria-label',(i+1)+' · '+spec.name);b.dataset.focus='tile'+i;
    const img=el('img');img.alt='';img.src=hairPaint[i].thumb;
    b.append(img,el('small',String(i+1).padStart(2,'0')));grid.append(b);
  }
  panel.append(grid);
  if(hairPage>=3)panel.append(el('small','Длинные волосы · два слоя','hint'));
  palette(panel,'hairColor','Цвет волос');
}
function settings(){
  const old=document.activeElement,focusId=old?.id,focusKey=old?.dataset.focus;
  toggle($('tabs'),['Сборка','Волосы','Положение','Детали'].map(v=>[v,v]),tab,v=>{tab=v;settings();});
  const panel=$('options');panel.replaceChildren();
  if(tab==='Сборка'){
    for(const [key,[name,items]] of Object.entries(Catalog.parts))
      picker(panel,key,name,['Нет',...items]);
    palette(panel,'skin','Кожа');palette(panel,'iris','Цвет глаз');
  }else if(tab==='Волосы')hairOptions(panel);
  else if(tab==='Положение'){
    for(const [key,[name,limit]] of Object.entries(positions)){
      const row=el('div',null,'position'),label=el('label',name),input=el('input'),output=el('output',state[key]+' px');
      input.type='range';input.min=-limit;input.max=limit;input.value=state[key];input.id='offset-'+key;label.htmlFor=input.id;
      output.id='applied-'+key;
      input.oninput=()=>{state[key]=Number(input.value);output.value=state[key]+' px';render();};row.append(label,input,output);panel.append(row);
    }
  }else for(const [key,[label,items]] of Object.entries(extras))picker(panel,key,label,items);
  updatePositionReadouts();
  if(focusId)document.getElementById(focusId)?.focus({preventScroll:true});
  else if(focusKey)panel.querySelector('[data-focus="'+focusKey+'"]')?.focus({preventScroll:true});
}
const roll=n=>Math.floor(Math.random()*n);
function randomize(soft){
  const keys=Object.keys(Catalog.parts);
  if(soft){
    const pool=[...keys,'skin','iris','hairColor'];
    for(let i=0;i<2;i++){
      const key=pool.splice(roll(pool.length),1)[0],opts=Catalog.parts[key]?.[1].length;
      if(opts)state[key]=state[key]?(state[key]-1+1+roll(opts-1))%opts+1:1+roll(opts);
      else{const n=Catalog.colors[key].length;state[key]=(state[key]+1+roll(n-1))%n;}
    }
  }else{
    keys.forEach(k=>state[k]=1+roll(Catalog.parts[k][1].length));
    Object.keys(Catalog.colors).forEach(k=>state[k]=roll(Catalog.colors[k].length));
    for(const k of ['mark','jewelry'])state[k]=roll(3);
    // Two draws keep ordinary proportions more frequent while allowing the
    // full signed slider range. The per-pose fit still constrains each feature.
    Object.entries(positions).forEach(([k,[,limit]])=>{state[k]=roll(limit+1)-roll(limit+1);});
  }
  if(state.hair)hairPage=Math.floor((state.hair-1)/10);
  settings();render();$('status').textContent=soft?'Изменены два параметра':'Собран новый портрет';
}
function exportSettings(){
  return {dirs:document.querySelector('[name=layout]:checked').value==='sheet'?Catalog.directions:[state.direction],layer:$('exportLayer').value};
}
function describe(){
  const {dirs,layer}=exportSettings();$('save').textContent=layer==='zip'?'↓ Скачать ZIP':'↓ Скачать PNG';
  $('exportInfo').textContent=(dirs.length===1?'400 × 480':'1600 × 960')+' px · '+dirs.join(' / ');
}
async function save(){
  const {dirs,layer}=exportSettings();$('save').disabled=true;
  try{
    const blob=layer==='zip'?await Exporter.pack(dirs,layers,state):await Exporter.png(Exporter.atlas(dirs,d=>layer==='composite'?frame(d):layers(d)[layer]));
    const url=URL.createObjectURL(blob),link=el('a');link.href=url;link.download='DSS-portrait-'+layer+'-'+(dirs.length===1?dirs[0]:'8-views')+(layer==='zip'?'.zip':'.png');
    document.body.append(link);link.click();link.remove();setTimeout(()=>URL.revokeObjectURL(url),30000);$('exportDialog').close();$('status').textContent='Экспорт готов';
  }catch(e){$('exportInfo').textContent='Не удалось сохранить файл';console.error(e);}finally{$('save').disabled=false;}
}
async function start(){
  read();await Portrait.init();hairPage=Math.max(0,Math.floor((state.hair-1)/10));
  $('prev').onclick=()=>turn(-1);$('next').onclick=()=>turn(1);$('viewCount').textContent='8 ракурсов';
  $('soft').onclick=()=>randomize(true);$('full').onclick=()=>randomize(false);
  $('gloria').onclick=()=>{
    const {direction,mode}=state;
    Object.assign(state,initial,{direction,mode,face:1,chin:1,lips:1,nose:1,eyes:1,brows:1,ears:1,hair:26,hairColor:6});
    hairPage=2;settings();render();$('status').textContent='Глория · все детали доступны для редактирования';
  };
  $('reset').onclick=()=>{
    const {direction,skin}=state;Object.assign(state,initial,{direction,skin,mode:'head'});tab='Сборка';hairPage=0;settings();render();$('status').textContent='Осталась только шея';
  };
  $('openExport').onclick=()=>{describe();$('exportDialog').showModal();};$('save').onclick=save;
  document.querySelectorAll('[name=layout],#exportLayer').forEach(n=>n.onchange=describe);
  document.addEventListener('keydown',e=>{
    if($('exportDialog').open||e.target.closest('select,input')||e.ctrlKey||e.metaKey||e.altKey)return;
    if(e.key==='ArrowLeft'||e.key==='ArrowRight'){e.preventDefault();turn(e.key==='ArrowLeft'?-1:1);}
  });
  settings();await render();$('status').textContent='';
}
start().catch(e=>{$('status').textContent='Не удалось загрузить рисунки';console.error(e);});
