'use strict';
// Each cut has its own eight painted projections and independently exportable
// near/far atlases. Decode the current cut on demand to bound browser memory.
const Hair=(()=>{
  const loaded=new Map(),pending=new Map(),frames=new Map();
  // Exposed partings in the painted S, SW and SE tiles. Each triple gives
  // the two temple-side roots and their height in the source artwork.
  const partings={
    16:[[181,237,144],[116,174,143],[252,290,137]],
    18:[[168,230,149],[104,146,141],[237,287,140]],
    25:[[168,233,151],[106,153,143],[247,293,141]],
    28:[[166,235,124],[104,158,129],[238,292,130]],
    29:[[174,222,144],[104,145,142],[246,291,128]],
    30:[[157,237,142],[102,166,139],[228,301,139]],
    31:[[168,234,129],[104,150,123],[238,283,113]],
    34:[[159,231,140],[106,151,133],[229,295,129]],
    35:[[158,239,141],[104,164,139],[221,278,130]],
    36:[[165,234,141],[108,155,138],[233,289,132]],
    37:[[176,217,139],[98,127,130],[251,283,126]],
    39:[[173,230,131],[104,154,129],[242,281,128]],
    41:[[159,239,147],[104,165,141],[222,290,137]],
    42:[[159,231,142],[102,148,136],[225,290,131]],
    43:[[156,208,148],[91,118,144],[224,278,132]],
    44:[[169,220,149],[106,146,140],[233,284,139]],
    45:[[164,236,138],[122,157,136],[228,287,133]],
    48:[[159,231,142],[101,150,140],[236,293,137]],
    49:[[161,234,140],[104,155,137],[228,284,128]],
    50:[[159,236,128],[104,158,123],[236,290,122]]
  };
  // Lower the exposed frontal roots without shortening the braid, crown or
  // hanging ends. The same deformation applies to both registered hair plates.
  const hairlineDepth={28:[13,5,5],31:[8,10,12],39:[7,6,6],50:[8,8,8]};
  function fitParting(ctx,[left,right,rootY],lower=0,shapePart=true){
    const span=right-left,cx=(left+right)/2,margin=lower?Math.ceil(span*.5):12,mid=lower?47:28;
    const x0=left-margin,y0=rootY-mid;
    const w=span+2*margin+1,h=mid*2+1,source=ctx.getImageData(x0,y0,w,h),out=ctx.createImageData(w,h);
    const depth=Math.min(7,span*.12);
    for(let x=0;x<w;x++){
      const t=(x+x0-cx)/(span/2),a=Math.abs(t),fade=Math.max(0,Math.min(1,(1.35-a)/.32));
      // The highest partings already touch the fitted temple on long faces.
      // Draw their curvature into the forehead to preserve scalp coverage.
      const crownAllowance=rootY<=122?1:0;
      const shift=Number(shapePart)*depth*fade*(crownAllowance+Math.min(0,t*t-1)+.45*Math.exp(-t*t/.031)+.72*Math.exp(-((a-.88)**2)/.07));
      const shoulder=Math.min(1,Math.max(0,(a-.35)/1.45));
      const settle=lower*(1-shoulder*shoulder*(3-2*shoulder));
      for(let y=0;y<h;y++){
        let sy=y;
        for(let n=0;n<5;n++){
          const v=Math.min(1,Math.abs(sy-mid)/26),u=Math.min(1,Math.abs(sy-mid)/45);
          sy=y-shift*(1-v*v*(3-2*v))-settle*(1-u*u*(3-2*u));
        }
        sy=Math.max(0,Math.min(h-1,sy));
        const row=Math.floor(sy),f=sy-row,i=4*(row*w+x),j=4*(Math.min(h-1,row+1)*w+x),o=4*(y*w+x);
        const lo=source.data[i+3]*(1-f),hi=source.data[j+3]*f;
        out.data[o+3]=lo+hi;
        for(let ch=0;ch<3;ch++)out.data[o+ch]=(source.data[i+ch]*lo+source.data[j+ch]*hi)/(lo+hi||1);
      }
    }
    ctx.putImageData(out,x0,y0);
  }
  // Some frontal cuts have a broad curtain around the artist's original
  // neck socket. Behind a narrower jaw, reveal an inset copy of the same
  // painted fibres. The original outer contour and shoulder tips stay intact.
  const frontalCurtains=new Set([31,32,33,34,36,37,38,39,47,48,49,50]);
  function seatFrontalCurtain(back,front,head,id){
    if(!frontalCurtains.has(id))return;
    const left=79,top=248,w=242,h=116;
    const ctx=back.getContext('2d'),rear=ctx.getImageData(left,top,w,h);
    const near=front.getContext('2d').getImageData(left,top,w,h+18).data;
    // This wavy style stores its nape on the back plate. Read an immutable
    // sample so the newly drawn pixels can never feed into the next row.
    const nape=id===32?ctx.getImageData(left,top,w,h+18).data:null;
    const skin=head.getContext('2d').getImageData(left,top,w,h).data;
    const ramp=t=>{t=Math.min(1,Math.max(0,t));return t*t*(3-2*t);};
    for(let y=0;y<h;y++)for(const side of [-1,1]){
      const mid=200-left;
      let edge=mid;
      while(edge>0&&edge<w-1&&skin[(y*w+edge)*4+3]>241)edge+=side;
      for(let step=-4;step<=32;step++){
        const x=edge+side*step,tx=x+side*26;
        if(x<0||x>=w||tx<0||tx>=w)continue;
        const i=(y*w+x)*4,k=((y+13)*w+tx)*4;
        const fade=ramp((y-2)/19)*(1-ramp((step-21)/11));
        const donor=nape&&nape[k+3]>near[k+3]?nape:near;
        const under=donor[k+3]*fade*(1-rear.data[i+3]/255);
        if(under<=0)continue;
        const alpha=rear.data[i+3]+under;
        for(let c=0;c<3;c++)rear.data[i+c]=(rear.data[i+c]*rear.data[i+3]+donor[k+c]*.88*under)/alpha;
        rear.data[i+3]=alpha;
      }
    }
    ctx.putImageData(rear,left,top);
  }
  // The rear sheets on these illustrations were cut around the artist's
  // original chin. Recover only the short strip bounded by opaque jaw above
  // and the same painted lock below. Free curls retain their negative space.
  const jawCutStyles=new Set([31,32,33,34,35,36,37,38,39,42,44,45,47,48,49,50]);
  function seatBehindJaw(back,front,head,id,d){
    // The tucked bob exposes an ear inside an otherwise continuous lock.
    // Continue the adjacent fibres behind the socket when the ear moves.
    if(id===19&&['S','SW','SE'].includes(d)){
      const g=back.getContext('2d');
      const sockets=d==='S'?[[117,18],[283,-18]]:d==='SW'?[[258,-18]]:[[149,18]];
      for(const [x,shift] of sockets){
        g.save();g.beginPath();g.ellipse(x,228,24,37,0,0,Math.PI*2);g.clip();
        g.globalCompositeOperation='destination-over';g.drawImage(front,shift,2);g.restore();
      }
    }
    if(d==='S'){seatFrontalCurtain(back,front,head,id);return;}
    if(!jawCutStyles.has(id)||(d!=='SW'&&d!=='SE'))return;
    const left=d==='SW'?101:224,top=286,w=72,h=68;
    const g=back.getContext('2d',{willReadFrequently:true});
    const rear=g.getImageData(left,top,w,h),source=new Uint8ClampedArray(rear.data);
    const skin=head.getContext('2d').getImageData(left,top,w,h).data;
    const ix=(x,y)=>4*(y*w+x);
    const jaws=new Int16Array(w).fill(-1),roots=new Int16Array(w).fill(-1);
    for(let x=0;x<w;x++){
      // At the throat the core continues below the sample. Only consider
      // columns with an actual lower silhouette in the chin window.
      let jaw=h-1;
      while(jaw>=0&&skin[ix(x,jaw)+3]<247)jaw--;
      if(jaw<12||jaw>=h-5)continue;
      jaws[x]=jaw;
      let start=jaw+1;
      while(start<h-6&&(source[ix(x,start)+3]<248||source[ix(x,start+1)+3]<246))start++;
      if(start<h-6&&start-jaw<=24&&source[ix(x,start+3)+3]>=205)roots[x]=start;
    }
    for(let x=0;x<w;x++){
      const jaw=jaws[x];if(jaw<0)continue;
      let strand=x;
      // A diagonal lock can meet the jaw in the neighbouring column.
      // Continue its painted edge sideways into that tiny triangular corner.
      if(roots[strand]<0){
        for(let step=1;step<=4;step++){
          if(x>=step&&roots[x-step]>=0){strand=x-step;break;}
          if(x+step<w&&roots[x+step]>=0){strand=x+step;break;}
        }
      }
      const start=roots[strand];
      if(start<0||start<=jaw+1||start-jaw>24)continue;
      for(let y=jaw-2;y<=start+3;y++){
        const dest=ix(x,y),row=Math.min(h-1,start+4+Math.max(0,Math.floor((start-y)*.38)));
        const sample=ix(strand,row);
        // Taper sideways into an oblique edge and blend out the old
        // antialiased extraction rim within the opaque body of the strand.
        const edge=1-Math.abs(strand-x)/5;
        const mix=Math.min(1,(start+4-y)/4)*edge;
        const a=source[sample+3]*mix,b=source[dest+3]*(1-mix);
        if(!a)continue;
        for(let ch=0;ch<3;ch++)rear.data[dest+ch]=(source[sample+ch]*a+source[dest+ch]*b)/(a+b);
        rear.data[dest+3]=Math.max(source[dest+3],a+b);
      }
    }
    g.putImageData(rear,left,top);
  }
  let latestId=0;
  async function load(id){
    latestId=id;
    if(!id||loaded.has(id))return;
    if(pending.has(id))return pending.get(id);
    const job=(async()=>{
      const art=hairPaint[id-1];
      const sources=[art.back,art.front,hairFitMasks[id-1]];
      if(id===37)sources.push(templeTips.SW.src,templeTips.SE.src);
      const pair=await Promise.all(sources.map(async url=>{
        const img=new Image();img.src=url;await img.decode();return img;
      }));
      loaded.set(id,pair);
      if(loaded.size>3)loaded.delete([...loaded.keys()].find(key=>key!==latestId));
    })();
    pending.set(id,job);
    try{await job;}finally{pending.delete(id);}
  }
  function tile(id,d,color){
    const k=id+'/'+d+'/'+color;
    if(frames.has(k))return frames.get(k);
    const angle=Catalog.directions.indexOf(d),rgb=[1,3,5].map(i=>parseInt(Catalog.colors.hairColor[color].slice(i,i+2),16));
    const source=loaded.get(id),view=['S','SW','SE'].indexOf(d);
    const images=source.slice(0,2).map(img=>{
      const c=Portrait.canvas(),g=c.getContext('2d');g.drawImage(img,400*(angle%4),480*Math.floor(angle/4),400,480,0,0,400,480);
      return c;
    });
    if(view>=0){
      const stencil=Portrait.canvas().getContext('2d');
      stencil.drawImage(source[2],400*view,0,400,480,0,0,400,480);
      const mask=stencil.getImageData(0,0,400,480).data;
      const near=images[1].getContext('2d'),far=images[0].getContext('2d');
      far.drawImage(images[1],0,0);
      const joined=far.getImageData(0,0,400,480),front=near.createImageData(400,480);
      const rearEdge=new Uint8Array(400*480);
      for(let p=0;p<rearEdge.length;p++){
        if(mask[4*p]>0&&mask[4*p]<128&&joined.data[4*p+3]>64)rearEdge[p]=1;
      }
      for(let i=0;i<mask.length;i+=4){
        // In three-quarter views, the painted tips of the bob and the loose
        // locks by the ear finish above the collar and stay on the near side.
        const label=mask[i],value=id>=16&&id<=30&&view>0?label|128:label;
        const alpha=Math.round(joined.data[i+3]*(value&127)/127);
        // The matte is normally gray. At an intersection of two painted
        // strands, green zero reserves blue for fractional foreground coverage.
        const crossing=value>0&&value<128&&mask[i+1]===0;
        const frontAlpha=value>=128?alpha:crossing?Math.round(alpha*mask[i+2]/255):0;
        if(frontAlpha){
          front.data[i]=joined.data[i];front.data[i+1]=joined.data[i+1];
          front.data[i+2]=joined.data[i+2];front.data[i+3]=frontAlpha;
        }
        // Leave a two-pixel painted overlap behind the dividing stroke. Without
        // that bleed, independently filtered PNGs show a pale seam on a curl.
        const p=i/4,edge=rearEdge[p-1]||rearEdge[p+1]||rearEdge[p-2]||rearEdge[p+2]||
          rearEdge[p-400]||rearEdge[p+400]||rearEdge[p-800]||rearEdge[p+800];
        joined.data[i+3]=crossing&&frontAlpha<255
          ?Math.round((alpha-frontAlpha)*255/(255-frontAlpha)):value<128||edge?alpha:0;
      }
      far.putImageData(joined,0,0);near.putImageData(front,0,0);
      // The original wave crosses in front of this lock below the collar.
      // In the modular outfit the wave is behind the shoulder.
      if(id===37&&view>0)near.drawImage(source[view+2],templeTips[d].x,templeTips[d].y);
      if(partings[id]){
        const lower=hairlineDepth[id]?.[view]||0;
        const shapePart=id!==28&&id!==50;
        fitParting(far,partings[id][view],lower,shapePart);fitParting(near,partings[id][view],lower,shapePart);
      }
      // The loose rear tendril of the side fall and side braid originally
      // ended in the transparent space above a shoulder in these views.
      if([40,43,46].includes(id)){
        const extended=Portrait.canvas(),g=extended.getContext('2d');
        const right=d==='SE'&&id!==40,cut=right?222:d==='SE'?186:167,start=306;
        const x=right?cut:0,w=right?400-cut:cut;
        const bend=right?-40:d==='SW'?53:d==='S'?10:-9;
        let lastRow=start;
        for(let y=start;y<480;y++)for(let u=x;u<x+w;u++)
          if(joined.data[(y*400+u)*4+3]>36)lastRow=y;
        const reach=Math.max(1,Math.min(2.15,(458-start)/Math.max(1,lastRow-start)));
        g.drawImage(images[0],0,0,400,start,0,0,400,start);
        const fixedX=right?0:cut,fixedW=right?cut:400-cut;
        g.drawImage(images[0],fixedX,start,fixedW,480-start,fixedX,start,fixedW,480-start);
        for(let y=start;y<480;y++){
          const sy=start+(y-start)/reach,t=Math.min(1,(y-start)/110);
          g.drawImage(images[0],x,sy,w,1,x+bend*t*t*(3-2*t),y,w,1);
        }
        images[0]=extended;
      }
    }
    const result=images.map(c=>{
      const g=c.getContext('2d');
      if(id!==26||color!==6){
        const data=g.getImageData(0,0,400,480),a=data.data;
        const middle=hairPaint[id-1].midtone;
        for(let i=0;i<a.length;i+=4){
          if(!a[i+3])continue;
          const value=.299*a[i]+.587*a[i+1]+.114*a[i+2];
          for(let j=0;j<3;j++){
            const channel=rgb[j];
            a[i+j]=value<=middle?channel*value/middle:channel+(255-channel)*(value-middle)/(255-middle)*.84;
          }
        }g.putImageData(data,0,0);
      }return c;
    });
    if(frames.size>=32)frames.delete(frames.keys().next().value);
    frames.set(k,result);return result;
  }
  function draw(back,front,s,d,fit,chin){
    if(!s.hair)return;
    const [far,near]=tile(s.hair,d,s.hairColor);
    if(['S','SW','SE'].includes(d)){
      for(const [ctx,im] of [[back,far],[front,near]])fit(ctx,im,s,chin,true,d,near);
      return;
    }
    const [,width,,height]=Catalog.faces[(s.face||1)-1];
    for(const [ctx,im] of [[back,far],[front,near]]){
      ctx.save();ctx.translate(200,168);ctx.scale(width,1+(height-1)*.56);
      ctx.drawImage(im,-200,-168);ctx.restore();
    }
  }
  return {load,ready:id=>!id||loaded.has(id),draw,seatBehindJaw};
})();
