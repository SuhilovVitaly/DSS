'use strict';
const Exporter=(()=>{
  const names={back:'01-hair-back',core:'02-head-and-neck',suit:'03-suit-shoulders',front:'04-hair-front'};
  const png=c=>new Promise((resolve,reject)=>c.toBlob(b=>b?resolve(b):reject(Error('PNG')),'image/png'));
  function atlas(dirs,draw){
    const cols=Math.min(4,dirs.length),out=Portrait.canvas(cols*Portrait.width,Math.ceil(dirs.length/cols)*Portrait.height),ctx=out.getContext('2d');
    dirs.forEach((d,i)=>ctx.drawImage(draw(d),(i%cols)*Portrait.width,Math.floor(i/cols)*Portrait.height));
    return out;
  }
  // ZIP's stored method keeps already-compressed PNG files directly readable offline.
  const crcTable=Uint32Array.from({length:256},(_,v)=>{
    for(let i=0;i<8;i++)v=(v>>>1)^((v&1)?0xedb88320:0);return v>>>0;
  });
  function crc(bytes){let c=0xffffffff;for(const b of bytes)c=crcTable[(c^b)&255]^(c>>>8);return (c^0xffffffff)>>>0;}
  function header(length,fields){
    const out=new Uint8Array(length),v=new DataView(out.buffer);
    for(const [n,offset,value] of fields){if(n===2)v.setUint16(offset,value,true);else v.setUint32(offset,value,true);}
    return out;
  }
  function zip(files){
    const body=[],central=[],enc=new TextEncoder();let offset=0,centralSize=0;
    for(const [name,bytes] of files){
      const label=enc.encode(name),n=bytes.length,c=crc(bytes);
      const local=header(30,[[4,0,0x04034b50],[2,4,20],[2,12,33],[4,14,c],[4,18,n],[4,22,n],[2,26,label.length]]);
      body.push(local,label,bytes);
      central.push(header(46,[[4,0,0x02014b50],[2,4,20],[2,6,20],[2,14,33],[4,16,c],[4,20,n],[4,24,n],[2,28,label.length],[4,42,offset]]),label);
      centralSize+=46+label.length;offset+=30+label.length+n;
    }
    const end=header(22,[[4,0,0x06054b50],[2,8,files.length],[2,10,files.length],[4,12,centralSize],[4,16,offset]]);
    return new Blob([...body,...central,end],{type:'application/zip'});
  }
  async function pack(dirs,get,state){
    const files=[];
    for(const [key,name] of Object.entries(names)){
      const blob=await png(atlas(dirs,d=>get(d)[key]));
      files.push([name+'.png',new Uint8Array(await blob.arrayBuffer())]);
    }
    const manifest={version:2,cell:{width:400,height:480},columns:Math.min(4,dirs.length),directions:dirs,neckAnchor:[200,363],drawOrder:Object.values(names).map(n=>n+'.png'),parameters:{...state}};
    files.push(['portrait.json',new TextEncoder().encode(JSON.stringify(manifest,null,2))]);
    return zip(files);
  }
  return {atlas,png,pack};
})();
