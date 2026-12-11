'use strict';
const Portrait=(()=>{
  const width=400,height=480;
  const art={},suits={},collarBacks={},colors=new WeakMap();
  const freckles={},freckleTints=new Map();
  const apertureImages=new WeakMap(),headSilhouettes=new WeakMap(),browLimits=new Map(),spacingLimits=new Map();
  const lipScales=new Map(),bridgeScales=new Map();
  const paintedHighlights=new WeakMap();
  function canvas(w=width,h=height){const c=document.createElement('canvas');c.width=w;c.height=h;return c;}
  async function decode(url){const im=new Image();im.src=url;await im.decode();return im;}
  async function init(){
    await Promise.all(Catalog.directions.map(async d=>{
      art[d]=await Promise.all(facePaint.map(async (source,donor)=>{
        const view={};
        await Promise.all(Object.entries(source[d]).map(async ([key,value])=>{
          const parts=Array.isArray(value)?value:[value];
          view[key]=await Promise.all(parts.map(async part=>{
            const image=await decode(part.src),globeMatte=decodeMatte(part.globeMatte);
            return {...part,donor,image,irisMatte:decodeMatte(part.irisMatte),irisRegion:decodeMatte(part.irisRegion),
              globeMatte,globeRim:globeMatte&&extendGlobe(globeMatte,image.width),
              lidOpacity:globeMatte&&lowerLidMatte(globeMatte,image)};
          }));
        }));
        const cheek=farCheekInk[d]?.[donor];
        if(cheek){
          const ink=await decode(cheek.src);
          for(const piece of [view.face[0],view.jawFace[0]]){
            const image=canvas(piece.image.width,piece.image.height),g=image.getContext('2d');
            g.drawImage(piece.image,0,0);g.globalCompositeOperation='source-atop';
            g.drawImage(ink,cheek.box[0]-piece.box[0],cheek.box[1]-piece.box[1]);
            piece.image=image;
          }
        }
        return view;
      }));
      suits[d]=await decode(suitPaint[d]);
      if(frecklePaint[d])freckles[d]=await decode(frecklePaint[d].src);
      if(suitBackPaint[d]){
        const image=await decode(suitBackPaint[d]);
        const g=canvas(image.width,image.height).getContext('2d',{willReadFrequently:true});
        g.drawImage(image,0,0);collarBacks[d]=g.getImageData(0,0,image.width,image.height);
      }
    }));
  }
  const rgb=hex=>[1,3,5].map(i=>parseInt(hex.slice(i,i+2),16));
  const clamp=n=>Math.max(0,Math.min(1,n));
  function decodeMatte(data){return data?Uint8Array.from(atob(data),c=>c.charCodeAt(0)):null;}
  function lowerLidMatte(globe,image){
    const w=image.width,h=image.height,g=canvas(w,h).getContext('2d',{willReadFrequently:true});
    g.drawImage(image,0,0);
    const native=g.getImageData(0,0,w,h).data,alpha=new Uint8Array(w*h).fill(255);
    for(let x=0;x<w;x++){
      let bottom=h-1;
      while(bottom>=0&&globe[bottom*w+x]<110)bottom--;
      if(bottom<0)continue;
      for(let y=bottom-1;y<h;y++){
        if(y<0)continue;
        const i=y*w+x,k=i*4;
        const value=.299*native[k]+.587*native[k+1]+.114*native[k+2];
        // Retain the lower lash and the painted sclera. Let the actual
        // complexion show through the donor skin immediately below them.
        const ink=clamp((156-value)/83);
        alpha[i]=Math.max(globe[i],255*ink);
      }
    }
    return alpha;
  }
  function extendGlobe(mask,w){
    const rim=mask.slice(),h=mask.length/w;
    for(let y=0;y<h;y++)for(let x=0;x<w;x++){
      let value=mask[y*w+x];
      for(let v=Math.max(0,y-3);v<=Math.min(h-1,y+3);v++)
        for(let u=Math.max(0,x-3);u<=Math.min(w-1,x+3);u++)
          if((u-x)**2+(v-y)**2<=10)value=Math.max(value,mask[v*w+u]);
      rim[y*w+x]=value;
    }
    return rim;
  }
  function featureHighlights(piece,key,pixels,w,h){
    if(paintedHighlights.has(piece))return paintedHighlights.get(piece);
    const mask=new Uint8Array(w*h),[ax,ay]=piece.anchor;
    const cx=ax-piece.box[0],cy=ay-piece.box[1],radius=key==='lips'?5:3;
    const luminance=i=>.299*pixels[i]+.587*pixels[i+1]+.114*pixels[i+2];
    for(let y=0;y<h;y++)for(let x=radius;x<w-radius;x++){
      // Reflections are small islands of lighter paint. Require pigment
      // on both sides so an outline or pale donor skin cannot turn shiny.
      if(key==='lips'&&(y<cy+1||y>cy+8||Math.abs(x-cx)>w*.28))continue;
      if(key==='nose'&&(Math.abs(y-cy)>h*.32||Math.abs(x-cx)>w*.32))continue;
      const i=4*(y*w+x),left=i-4*radius,right=i+4*radius;
      if(Math.min(pixels[left+3],pixels[i+3],pixels[right+3])<160)continue;
      const peak=luminance(i)-Math.max(luminance(left),luminance(right));
      mask[i/4]=Math.max(0,Math.min(28,(peak-2)*.84));
    }
    paintedHighlights.set(piece,mask);return mask;
  }
  function removeFeaturePaper(pixels,w,h){
    // Estimate the donor skin from the feathered margin of this feature.
    // Its lit and shaded sides have different values in a turned face.
    const quarters=Array.from({length:4},()=>[[],[],[]]);
    for(let y=0;y<h;y++)for(let x=0;x<w;x++){
      const i=4*(y*w+x);
      if(pixels[i+3]<24||pixels[i+3]>155)continue;
      const samples=quarters[2*Number(y>=h/2)+Number(x>=w/2)];
      for(let k=0;k<3;k++)samples[k].push(pixels[i+k]);
    }
    if(quarters.some(samples=>!samples[0].length))return;
    const paper=quarters.map(channels=>channels.map(values=>values.sort((a,b)=>a-b)[values.length>>1]));
    for(let y=0;y<h;y++)for(let x=0;x<w;x++){
      const i=4*(y*w+x);if(!pixels[i+3])continue;
      const u=clamp((x/w-.15)/.70),v=clamp((y/h-.15)/.70);
      const ground=paper[0].map((a,k)=>(a*(1-u)+paper[1][k]*u)*(1-v)+(paper[2][k]*(1-u)+paper[3][k]*u)*v);
      let coverage=0,difference=0;
      for(let k=0;k<3;k++){
        const delta=pixels[i+k]-ground[k];
        difference=Math.max(difference,Math.abs(delta));
        coverage=Math.max(coverage,Math.abs(delta)/Math.max(1,delta<0?ground[k]:255-ground[k]));
      }
      if(difference<1.5){pixels[i+3]=0;continue;}
      coverage=Math.max(coverage,smooth(difference/52));
      // Unmix the old paper from the antialiasing. Compositing this pigment
      // onto the original ground reproduces its paint; on another cheek
      // the host's own shading passes through the edge.
      for(let k=0;k<3;k++)pixels[i+k]=ground[k]+(pixels[i+k]-ground[k])/coverage;
      pixels[i+3]*=coverage;
    }
  }
  function paint(piece,key,s,d){
    const nativeIris=piece.nativeIris??(piece.irisMatte||piece.donor===0||['S','W','E'].includes(d)?[0,3,1][piece.donor]:-1);
    const nativeBrow=s.hairColor===6&&(!skull[d]||(s.skin<5&&piece.donor===0&&!piece.browStudy));
    const matchPaper=Boolean(s.face&&skull[d]&&(key==='lips'||key==='nose')&&!piece.relief);
    if(s.skin===2&&!matchPaper&&!piece.relief&&!piece.lipPaper&&(key!=='eyes'||s.iris===nativeIris)&&(key!=='brows'||nativeBrow))return piece.image;
    let variants=colors.get(piece);
    if(!variants){variants=new Map();colors.set(piece,variants);}
    const id=s.skin+'/'+(key==='eyes'?s.iris:key==='brows'?s.hairColor:0)+'/'+Number(matchPaper);
    if(variants.has(id))return variants.get(id);
    const im=piece.image,c=canvas(im.width,im.height),g=c.getContext('2d');g.drawImage(im,0,0);
    const data=g.getImageData(0,0,c.width,c.height),a=data.data,base=[231,185,164],skin=rgb(Catalog.colors.skin[s.skin]),iris=rgb(Catalog.colors.iris[s.iris]),hair=rgb(Catalog.colors.hairColor[s.hairColor]);
    const highlights=skull[d]&&(key==='lips'||key==='nose')?featureHighlights(piece,key,a,c.width,c.height):null;
    const irisLuma=.299*iris[0]+.587*iris[1]+.114*iris[2];
    const shadowStrength=skull[d]?clamp((base[1]-skin[1]-25)/76)*.82:0;
    const cx=piece.anchor?piece.anchor[0]-piece.box[0]:0,cy=piece.anchor?piece.anchor[1]-piece.box[1]:0;
    for(let i=0;i<a.length;i+=4){
      if(!a[i+3])continue;
      const r=a[i],b=a[i+2],light=.299*r+.587*a[i+1]+.114*b;
      if(piece.relief){
        const high=light/255;
        for(let k=0;k<3;k++){
          const dark=skin[k]*[.27,.21,.19][k],shine=skin[k]+(255-skin[k])*.52;
          a[i+k]=dark+(shine-dark)*high;
        }
        continue;
      }
      if(piece.lipPaper||(s.skin!==2&&skull[d]&&(key==='lips'||key==='nose'))){
        // Keep the painted light and shade relative to the complexion.
        // Subtracting a fixed RGB offset crushes the whole nose tip into ink
        // on dark skin. Lip tissue retains a little of its own red pigment.
        const paper=piece.lipPaper?[220,182,167]:base;
        const depth=1-Math.min(1,skin[1]/paper[1]);
        const tissue=key==='lips'?clamp((r-2*a[i+1]+b-(paper[0]-2*paper[1]+paper[2])+4)/25):0;
        for(let k=0;k<3;k++){
          const ratio=a[i+k]/paper[k];
          const painted=skin[k]*Math.pow(ratio,piece.lipPaper?1.17:1);
          // A specular reflection keeps its value when the underlying pigment darkens.
          const glint=Math.max(0,a[i+k]-paper[k])*.82;
          const reflection=(highlights?.[i/4]||0)*[1,.94,.9][k];
          a[i+k]=painted+depth*(glint+reflection+tissue*[32,10,13][k]);
        }
        continue;
      }
      if(key==='brows'&&piece.browRange){
        if(!nativeBrow){
          const [shadow,lightTip]=piece.browRange;
          const fibre=clamp((light-shadow)/(lightTip-shadow));
          for(let k=0;k<3;k++){
            const root=Math.min(hair[k]*.28+4,skin[k]*.33),tip=Math.min(hair[k]*.56+8,skin[k]*.67);
            a[i+k]=root+(tip-root)*fibre;
          }
        }
        continue;
      }
      const pigment=piece.irisMatte?piece.irisMatte[i/4]/255:0;
      if(s.skin!==2&&!piece.inkLid){
        let globe=piece.globeMatte?piece.globeMatte[i/4]/255:pigment;
        if(skull[d]&&piece.globeMatte&&light>115){
          // The softly filtered border of the sclera contains warm greys
          // beyond the inner globe mask. Preserve them along with its white.
          const chroma=Math.max(r,a[i+1],b)-Math.min(r,a[i+1],b);
          // Pale peach along the lower waterline is skin. A three-pixel
          // dilation alone keeps that peach even over the deepest swatch.
          // Protect only near-neutral sclera beyond the traced aperture.
          globe=Math.max(globe,(piece.globeRim[i/4]/255)*(1-smooth((chroma-17)/28)));
        }
        const paperWeight=piece.referencePaper?clamp((light-23)/113):clamp((r-b-3)/22)*clamp(light/143);
        const w=paperWeight*(1-Math.max(globe,pigment));
        for(let k=0;k<3;k++){
          // Preserve the painted value range in the ear and the cast shadow
          // under the chin when the selected complexion has less light to lose.
          const shade=Math.max(0,base[k]-a[i+k]);
          const lift=shade*(1-skin[k]/base[k])*shadowStrength;
          a[i+k]+=(skin[k]-base[k]+lift)*w;
        }
      }
      if(key==='eyes'&&s.iris!==nativeIris){
        const x=(i/4)%c.width,y=Math.floor(i/4/c.width);
        const q=((x-cx)/10)**2+((y-cy)/10)**2;
        const ink=piece.globeMatte?clamp((light-13)/24):clamp((light-22)/44);
        const w=(piece.irisMatte?pigment:clamp((1-q)*5))*ink*clamp((215-light)/55);
        const diffuse=piece.irisLight||128;
        // The pupil and limbus keep their painted values. Remove the donor's
        // residual hue from their antialiased edge when the user changes iris.
        const region=piece.irisRegion?piece.irisRegion[i/4]/255:0;
        const shadow=Math.max(0,region-w)*clamp((211-light)/48);
        for(let k=0;k<3;k++){
          const shade=light+(iris[k]-irisLuma)*clamp(light/125);
          // Hue follows the swatch; painted luminance keeps the dark rim and the
          // socket shadow when switching between green, brown and blue.
          const tinted=skull[d]?light*.96+(iris[k]-irisLuma)*clamp((light-12)/92)*.90:iris[k]*light/diffuse;
          a[i+k]=a[i+k]*(1-w-shadow)+tinted*w+shade*shadow;
        }
      }
      if(key==='brows'&&(s.hairColor!==6||skull[d]&&s.skin>=5)){
        const w=clamp((154-light)/75)*clamp((28-(r-b))/26);
        for(let k=0;k<3;k++)a[i+k]+=(hair[k]*(.34+light/186)-a[i+k])*w;
      }
    }
    if(matchPaper)removeFeaturePaper(a,c.width,c.height);
    g.putImageData(data,0,0);
    if(variants.size>=10)variants.delete(variants.keys().next().value);
    variants.set(id,c);return c;
  }
  // Outer and inner canthus lift, then upper and lower lid fullness. Units
  // are proportions of this eye's painted opening. The pupil stays at its
  // reference centre as the corners move, including on the foreshortened eye.
  const lidProfiles=[
    [.15,0,.03,0],[-.14,.02,.03,.01],[.02,-.03,0,.07],
    [.04,0,-.20,-.15],[.09,0,.11,-.06],[.04,0,-.13,-.05],
    [-.01,.01,.12,.11],[.07,.02,-.01,-.06],[.11,.01,.13,-.08],
    [.02,0,-.06,-.04],[-.02,0,-.15,-.04],[.22,-.02,-.07,-.07]
  ];
  const lidImages=new WeakMap(),lidBounds=new WeakMap();
  function cornerFit(im,eye,slot,side,lensX,lensY,bend){
    let choices=lidImages.get(im);
    if(!choices){choices=new Map();lidImages.set(im,choices);}
    const id=[slot,side,lensX,lensY].join('/');
    if(choices.has(id))return choices.get(id);
    const w=im.width,h=im.height,cy=eye.anchor[1]-eye.box[1];
    if(!lidBounds.has(eye)){
      let left=w,right=-1,top=h,bottom=-1;
      eye.globeMatte.forEach((value,i)=>{
        if(value<128)return;
        const x=i%w,y=Math.floor(i/w);
        left=Math.min(left,x);right=Math.max(right,x);top=Math.min(top,y);bottom=Math.max(bottom,y);
      });
      lidBounds.set(eye,[left,right,bottom-top]);
    }
    const [left,right,height]=lidBounds.get(eye),cx=eye.anchor[0]-eye.box[0];
    const [outer,inner,upper,lower]=lidProfiles[slot-4]||[0,0,0,0];
    const pad=Math.ceil(height*.32)+2;
    const out=canvas(w,h+2*pad),g=out.getContext('2d',{willReadFrequently:true});
    g.drawImage(im,0,pad);
    const src=g.getImageData(0,pad,w,h).data,dst=g.createImageData(w,out.height);
    for(let x=0;x<w;x++){
      const u=Math.max(-1,Math.min(1,(x-cx)/Math.max(1,x<cx?cx-left:right-cx)))*(side?1:-1);
      const corner=smooth((Math.abs(u)-.26)/.72);
      const across=(x+.5)/w*2-1;
      const shift=-(u>0?outer:inner)*height*.59*corner+bend*(1-across*across),centre=cy+pad+shift;
      const full=(1-.65*corner)*.54;
      for(let y=0;y<out.height;y++){
        const sy=(y-centre)/(1+full*(y<centre?upper:lower))+cy;
        if(sy<=-1||sy>=h)continue;
        const row=Math.floor(sy),f=sy-row,j0=4*(row*w+x),j1=j0+4*w,k=4*(y*w+x);
        const a=row<0?0:src[j0+3]*(1-f)*eye.lidOpacity[row*w+x]/255;
        const b=row+1>=h?0:src[j1+3]*f*eye.lidOpacity[(row+1)*w+x]/255;
        if(!a&&!b)continue;
        for(let ch=0;ch<3;ch++)dst.data[k+ch]=((a?src[j0+ch]*a:0)+(b?src[j1+ch]*b:0))/(a+b);
        dst.data[k+3]=a+b;
        // Inside the white of the eye, sample the original painted globe at
        // its own aspect. The lids can open or narrow around it. Never sample
        // skin or an eyelash into the pupil when a lid reveals more white.
        const coverage=((row<0?0:eye.globeMatte[row*w+x])*(1-f)+
          (row+1>=h?0:eye.globeMatte[(row+1)*w+x])*f)/255;
        if(coverage<.58)continue;
        const tx=cx+(x-cx)*lensX,ty=cy+(y-pad-cy)*lensY;
        const x0=Math.floor(tx),y0=Math.floor(ty);
        if(x0<0||y0<0||x0+1>=w||y0+1>=h)continue;
        const fx=tx-x0,fy=ty-y0,v=y0*w+x0;
        const p00=(1-fx)*(1-fy),p10=fx*(1-fy),p01=(1-fx)*fy,p11=fx*fy;
        const safe=(eye.globeMatte[v]*p00+eye.globeMatte[v+1]*p10+
          eye.globeMatte[v+w]*p01+eye.globeMatte[v+w+1]*p11)/255;
        const blend=smooth((coverage-.58)/.35)*smooth((safe-.58)/.35);
        if(!blend)continue;
        for(let ch=0;ch<3;ch++){
          const i=4*v+ch;
          const pigment=src[i]*p00+src[i+4]*p10+src[i+4*w]*p01+src[i+4*w+4]*p11;
          dst.data[k+ch]+=(pigment-dst.data[k+ch])*blend;
        }
      }
    }
    g.putImageData(dst,0,0);
    if(choices.size>=96)choices.delete(choices.keys().next().value);
    const result={image:out,pad};choices.set(id,result);return result;
  }
  function drawPart(ctx,piece,key,s,d,index,count,image=null,browLift=0,spacing=s.spacing){
    let im=image||paint(piece,key,s,d);
    if(!piece.anchor){ctx.drawImage(im,...piece.box);return;}
    const [x,y]=piece.anchor,dx=piece.box[0]-x;
    let dy=piece.box[1]-y;
    const shape=s[key]<=3?[1,1,0,0]:Catalog.shapes[key]?.[s[key]-1]||[1,1,0,0];
    let [sx,sy,rotation,bend]=shape,shiftX=0,shiftY=0;
    if(skull[d]&&key!=='ears'){
      // These dimensions are relative to the painted donor, whose natural
      // cut, lip volume and nose width are already present in the artwork.
      sx=1+(sx-1)*.44;sy=1+(sy-1)*.40;
      rotation*=.65;bend*=.55;
    }
    if(key==='eyes'||key==='brows'){
      if(count===2)shiftX=(index?1:-1)*spacing*(d==='S'?1:.72);
      shiftY=s.eyeY+(key==='brows'?s.browY-browLift:0);
      if(index===1)rotation=-rotation;
    }
    if(key==='lips')shiftY=s.mouthY;
    if(key==='nose')shiftY=s.noseY;
    if(key==='ears'&&(!s.face||!skull[d]))shiftY=s.earY;
    if(skull[d]&&['eyes','brows','nose','lips'].includes(key)){
      const [span,eyeLine,noseLine,mouthLine,alar,mouth,depth]=Catalog.landmarks[(s.face||1)-1];
      const sign=d==='SW'?-1:d==='SE'?1:0;
      if(key==='eyes'||key==='brows'){
        const near=!sign||(index===1)===(sign<0),perspective=!sign?1:near?.78:.36;
        shiftX=(index?1:-1)*(spacing+span)*perspective;
        shiftY+=eyeLine;
        // Keep the ocular and brow bands together as the whole orbital
        // complex moves. The artist's own lid-to-brow space is the origin.
        shiftY+=orbitalOffset(s,d)-s.eyeY-eyeLine*.35;
        shiftX-=(index?1:-1)*span*perspective*.43;
        rotation=-rotation;
        if(key==='brows')rotation*=.72;
        if(key==='eyes'){
          // Preserve the globe. Narrow and open apertures have their own lid drawings.
          // Work from the painted lids and irises of the reference portraits.
          // An extreme roll rotates the pupil with the lashes and makes the
          // two eyes appear to look in opposite directions.
          sy=Math.max(.86,Math.min(1.14,sy));
          rotation*=d==='S'?.32:.25;bend*=.32;
          const host=art[d][Math.max(0,s.face-1)%3].eyes[index];
          if(host){shiftX+=host.anchor[0]-x;shiftY+=host.anchor[1]-y;}
          if(s.eyes>3||s.face>3){
            const [,temple,cheek,length]=Catalog.faceProfile(s.face||1,d);
            const breadth=temple+(cheek-temple)*smooth((y+shiftY-185)/112);
            const ax=sx*breadth,ay=sy*length;
            const size=Math.max(.94,Math.min(1.065,Math.sqrt(ax*ay)));
            const quantize=v=>Math.round(v*48)/48;
            const fitted=cornerFit(im,piece,s.eyes,index,quantize(ax/size),quantize(ay/size),bend);
            im=fitted.image;dy-=fitted.pad;bend=0;
          }
        }
      }else if(key==='nose'){
        sx*=1+(alar-1)*.5;shiftY+=noseLine;shiftX+=sign*depth;
        // The bridge projects toward opposite edges of the canvas during a
        // turn. Keep the nostril pair level in front and mirror only its roll.
        rotation*=sign||.14;bend*=sign?.68:.42;
      }else{
        sx*=1+(mouth-1)*.5;shiftY+=mouthLine;shiftX+=sign*depth*.45;
        if(s.face){
          // Measure the host at the lip seam. A lowered, broad mouth on a
          // short jaw otherwise nearly spans both cheeks. Preserve the
          // painted centre and apply the same breadth in both turned views.
          const row=art.S[piece.donor].lips[0].anchor[1]+mouthLine+s.mouthY;
          const [left,right]=templeEdges(facePlate(s,'S'),row);
          const cheekWidth=right-left+1,paintedSpan=[46,55,55][piece.donor]*sx;
          const normal=cheekWidth*.42,excess=paintedSpan-normal;
          if(excess>0)sx*=(normal+excess/(1+excess/(cheekWidth*.10)))/paintedSpan;
        }
        // Keep the volume under the lip seam, including on narrow mouths.
        sy=Math.max(.85,Math.min(1.19,sy));
        bend*=(s.lips===17||s.lips===18)?-.58:.58;
      }
    }
    ctx.save();ctx.translate(x+shiftX,y+shiftY);ctx.rotate(rotation*Math.PI/180);ctx.scale(sx,sy);
    if(!bend)ctx.drawImage(im,dx,dy);
    else{
      // A single continuous warp keeps ink strokes and antialiased skin edges intact.
      const warped=canvas(im.width,im.height+2*Math.ceil(Math.abs(bend)));
      const target=warped.getContext('2d'),padding=Math.ceil(Math.abs(bend));
      for(let u=0;u<im.width;u++){
        const t=(u+.5)/im.width*2-1;
        target.drawImage(im,u,0,1,im.height,u,padding+bend*(1-t*t),1,im.height);
      }
      ctx.drawImage(warped,dx,dy-padding);
    }
    ctx.restore();
  }
  // An anatomical right-cheek mark stays on the far cheek in SW. The three
  // curves follow the cheek plane between the lower lid and the jaw.
  const scarPaths={
    S:[[153,249],[157,252],[160,259],[166,266]],
    SW:[[98,241],[99,245],[101,251],[104,257]],
    SE:[[225,237],[230,241],[234,247],[240,255]]
  };
  function skinMark(g,s,d){
    if(!s.mark)return;
    const skin=rgb(Catalog.colors.skin[s.skin]);
    g.save();g.globalCompositeOperation='source-atop';
    if(s.mark===1){
      const key=d+'/'+s.skin;
      if(!freckleTints.has(key)){
        const mask=freckles[d],tint=canvas(mask.width,mask.height),ctx=tint.getContext('2d');
        ctx.drawImage(mask,0,0);ctx.globalCompositeOperation='source-in';
        ctx.fillStyle=`rgb(${skin.map((v,i)=>Math.round(v*[.62,.51,.46][i])).join(',')})`;
        ctx.fillRect(0,0,tint.width,tint.height);freckleTints.set(key,tint);
      }
      const {x,y}=frecklePaint[d];g.drawImage(freckleTints.get(key),x,y);
    }else if(s.mark===2){
      const [[x0,y0],[x1,y1],[x2,y2],[x3,y3]]=scarPaths[d];
      const breadth=d==='SW'?.46:.9;
      g.fillStyle=`rgba(${skin.map((v,i)=>Math.round(v*[.78,.53,.53][i])).join(',')},.72)`;
      g.beginPath();g.moveTo(x0,y0);
      g.bezierCurveTo(x1+breadth,y1,x2+breadth,y2,x3,y3);
      g.bezierCurveTo(x2-breadth,y2+.7,x1-breadth,y1+.2,x0,y0);g.fill();
      g.fillStyle=`rgba(${skin.map((v,i)=>Math.round(v+(255-v)*[.61,.43,.40][i])).join(',')},.49)`;
      g.beginPath();g.moveTo(x1-.4,y1+.6);
      g.quadraticCurveTo(x2-.5,y2+2,x3,y3);
      g.quadraticCurveTo(x2-1.6*breadth,y2+.8,x1-.4,y1+.6);g.fill();
    }
    g.restore();
  }
  // Points on the fleshy part of the lobe in each of the three ear paintings.
  // Front-facing ears turn nearly edge-on; the near ear opens in three quarters.
  const piercings={
    S:[[[9,23],[-10,23]],[[11,27],[-12,27]],[[10,25],[-11,25]]],
    SW:[[[-13,23]],[[-11,26]],[[-14,24]]],
    SE:[[[13,24]],[[16,27]],[[15,25]]]
  };
  function drawJewelry(g,s,d){
    const ears=featureParts(s,'ears',d);
    ears.forEach((ear,i)=>{
      const [dx,dy]=piercings[d][s.ears-1][i];
      const [cx,cy]=ear.anchor;
      const side=d==='S'?(i?1:-1):d==='SW'?1:-1;
      g.save();g.translate(cx+dx+earInset(s,d,i,cy+dy),cy+dy+s.earY);
      g.rotate(side*(d==='S'?.13:.21));
      if(s.jewelry===1){
        g.fillStyle='rgba(81,50,43,.46)';
        g.beginPath();g.ellipse(.4,.7,2.65,2.65,0,0,2*Math.PI);g.fill();
        const metal=g.createRadialGradient(-.8,-.9,0,0,0,2.4);
        metal.addColorStop(0,'#fff2bd');metal.addColorStop(.54,'#ddbf82');metal.addColorStop(1,'#8a6846');
        g.fillStyle=metal;g.beginPath();g.ellipse(0,0,2.3,2.2,0,0,2*Math.PI);g.fill();
      }else{
        const rx=d==='S'?2.6:4,ry=d==='S'?5.6:6.2;
        const from=-Math.PI/2+.28,to=1.5*Math.PI-.26;
        g.lineCap='round';g.beginPath();g.ellipse(0,ry-.2,rx,ry,0,from,to);
        g.strokeStyle='#645244';g.lineWidth=2.35;g.stroke();
        g.strokeStyle='#d4b479';g.lineWidth=1.14;g.stroke();
        g.beginPath();g.ellipse(0,ry-.2,rx,ry,0,.58*Math.PI,1.19*Math.PI);
        g.strokeStyle='#f4deb0';g.lineWidth=.9;g.stroke();
        g.fillStyle='#796046';g.beginPath();g.arc(0,0,1.05,0,2*Math.PI);g.fill();
      }
      g.restore();
    });
  }
  function details(g,s,d){
    const p=art[d][Math.max(0,s.face-1)%3],nose=p.nose[0];
    if(skull[d])return;
    let seed=973;const roll=()=>{seed=(Math.imul(seed,1664525)+1013904223)>>>0;return seed/4294967296;};
    if((s.face||s.chin)&&nose){
      const [x,y]=nose.anchor;
      const side=['SW','W'].includes(d)?-1:['SE','E'].includes(d)?1:0;
      if(s.mark===1){g.fillStyle='rgba(121,71,50,.35)';
        for(let i=0;i<100;i++){const u=roll()*2-1,v=roll()*2-1;if(u*u+v*v>1)continue;
          g.beginPath();g.arc(x+u*(side?27:52)-side*23,y-11+v*10,.55+roll()*.65,0,Math.PI*2);g.fill();}}
      if(s.mark===2){g.strokeStyle='#a7756a';g.lineWidth=1.4;const cx=x-(side||1)*32;
        g.beginPath();g.moveTo(cx,y-17);g.lineTo(cx+9,y+2);g.stroke();}
    }
    if(s.ears&&s.jewelry)p.ears.forEach(ear=>{
      const [x,y]=ear.anchor,shift=s.face&&skull[d]?0:s.earY;g.beginPath();g.arc(x,y+shift+19,s.jewelry===1?2.8:5,0,2*Math.PI);
      g.strokeStyle='#6c5744';g.lineWidth=3;g.stroke();g.strokeStyle='#e6ce9c';g.lineWidth=1.5;g.stroke();
      if(s.jewelry===1){g.fillStyle='#f6dfa8';g.fill();}
    });
  }
  const socketStart=353;
  function smooth(t){t=clamp(t);return t*t*(3-2*t);}
  const jawBand=y=>smooth((y-249)/39)*(1-smooth((y-304)/33));
  function earInset(s,d,side,y){
    return d==='S'&&s.face?(side?-1:1)*Catalog.jawInset[s.face-1]*jawBand(y):0;
  }
  function drawEar(g,p,s,d,index,count){
    if(d!=='S'||!s.face||!Catalog.jawInset[s.face-1]){
      drawPart(g,p,'ears',s,d,index,count);return;
    }
    // The lower pinna meets the same cheek it did in the donor painting.
    // Its attachment and piercing follow the skin, while its top stays put.
    const im=paint(p,'ears',s,d),[x,y]=p.box;
    for(let row=0;row<im.height;row++)
      g.drawImage(im,0,row,im.width,1,x+earInset(s,d,index,y+row),y+row,im.width,1);
  }
  const jawPaint=new WeakMap();
  function facePlate(s,d){
    const native=art[d][(s.face-1)%3][s.chin?'jawFace':'face'][0];
    const inset=skull[d]?Catalog.jawInset[s.face-1]:0;
    if(!inset&&d!=='S')return native;
    let variants=jawPaint.get(native);
    if(!variants){variants=new Map();jawPaint.set(native,variants);}
    if(variants.has(inset))return variants.get(inset);
    const image=canvas(native.image.width,native.image.height),g=image.getContext('2d',{willReadFrequently:true});
    g.drawImage(native.image,0,0);
    const [left,top]=native.box,w=image.width,h=image.height;
    const result=g.getImageData(0,0,w,h);
    if(d==='S'){
      // The neutral ear was subtracted from the painting, but its lobe
      // left a tab below each temple. Continue the exposed cheek edge from
      // the intact temple to the intact jaw, including when ears are off.
      for(let y=253;y<=286;y++){
        const cheek=127.25+(y-252)*.185;
        for(let x=left;x<left+w;x++){
          const inside=Math.min(x-cheek,399-cheek-x);
          const mask=clamp(inside+.5);
          result.data[4*((y-top)*w+x-left)+3]*=mask;
        }
      }
    }
    const input=result.data.slice();
    // In front, move the mass below the cheekbone towards the midline.
    // On a turn the far outline recedes and the visible near jaw slants up
    // towards the ear. Leave the central chin pad, lips and collar in place.
    for(let y=249;inset&&y<337;y++){
      const vertical=jawBand(y);
      for(let x=left;x<left+w;x++){
        const side=d==='SW'?-1:1,span=Math.abs(x-200);
        const far=d==='SW'?118-x:x-282;
        const along=d==='SW'?x-204:x-184;
        const dx=d==='S'?Math.sign(x-200)*smooth((span-32)/31):
          side*.40*smooth((far+2)/19);
        const dy=d==='S'?0:.71*(1-smooth(Math.abs(along)/48));
        if(!dx&&!dy)continue;
        const row=y-top,col=x-left;
        if(row<0||row>=h)continue;
        const sx=Math.min(w-1,Math.max(0,col+inset*vertical*dx));
        const sy=Math.min(h-1,Math.max(0,row+inset*vertical*dy));
        const u=Math.floor(sx),v=Math.floor(sy),fx=sx-u,fy=sy-v;
        const first=4*(v*w+u),right=Math.min(u+1,w-1)-u,down=Math.min(v+1,h-1)-v;
        const second=first+4*right,third=first+4*w*down,fourth=third+4*right;
        const a=(1-fx)*(1-fy)*input[first+3],b=fx*(1-fy)*input[second+3];
        const c=(1-fx)*fy*input[third+3],e=fx*fy*input[fourth+3],alpha=a+b+c+e;
        const dest=4*(row*w+col);
        result.data[dest+3]=alpha;
        for(let channel=0;channel<3;channel++)
          result.data[dest+channel]=(a*input[first+channel]+b*input[second+channel]+c*input[third+channel]+e*input[fourth+channel])/(alpha||1);
      }
    }
    g.putImageData(result,0,0);
    const fitted={...native,image};variants.set(inset,fitted);return fitted;
  }
  // Per-donor skull edges at y=160 and crown height, in the neutral frame.
  // The eye line stays registered; the shoulder ends keep their export coordinates.
  const skull={S:[[120,277,104],[123,275,110],[121,273,108]],
    SW:[[87,267,102],[90,271,99],[95,264,108]],SE:[[104,304,86],[121,301,100],[105,302,92]]};
  // Midpoint of the lowest ink stroke on each original jaw. The part
  // anchor is a registration point above that stroke, not the chin tip.
  const chinTips={S:[[200,337],[200,342],[199,338]],SW:[[134,331],[135,333],[135,327]],
    SE:[[262,332],[263,332],[265,333]]};
  // Slide the socket, the pinna and the nearest skin together. Blend into
  // the untouched cheek before the nose, jaw tip or collar is reached.
  function fitEars(image,s,d,hair,coverage){
    if(!s.earY||!s.ears||!s.face||!skull[d])return image;
    const output=canvas(),g=output.getContext('2d',{willReadFrequently:true});g.drawImage(image,0,0);
    for(const ear of art[d][(s.face-1)%3].ears){
      const [cx,cy]=ear.anchor,left=cx-44,top=cy-61,w=89,h=123;
      const src=g.getImageData(left,top,w,h),dst=g.createImageData(w,h);
      if(hair){
        // A curtain or a braid hanging in front of the pinna moves independently.
        const window=coverage.getContext('2d').getImageData(cx-10,cy-10,21,21).data;
        let covered=0;for(let y=0;y<21;y+=2)for(let x=0;x<21;x+=2)covered+=window[(y*21+x)*4+3]>128;
        if(covered>68)continue;
      }
      for(let x=0;x<w;x++){
        const dx=s.earY*(1-smooth((Math.abs(x-44)-19)/24));
        for(let y=0;y<h;y++){
          let sy=y;
          for(let k=0;k<4;k++)sy=y-dx*(1-smooth((Math.abs(sy-61)-26)/33));
          sy=Math.max(0,Math.min(h-1,sy));const lo=Math.floor(sy),f=sy-lo;
          const i=(lo*w+x)*4,j=(Math.min(h-1,lo+1)*w+x)*4,o=(y*w+x)*4;
          const a=src.data[i+3]*(1-f),b=src.data[j+3]*f;
          for(let k=0;k<3;k++)dst.data[o+k]=(a*src.data[i+k]+b*src.data[j+k])/(a+b||1);
          dst.data[o+3]=a+b;
        }
      }
      g.putImageData(dst,left,top);
    }
    return output;
  }
  function drawNapeRow(ctx,head,y,d,chin,nape){
    // Two inverse maps meet inside the opaque neck. The front follows the
    // chosen chin; the rear contour follows the neck of the same face.
    const start=d==='SW'?193:172,end=start+34;
    const blend=x=>d==='SW'?smooth((x-start)/(end-start)):1-smooth((x-start)/(end-start));
    const sampleX=(x,t)=>(x-chin.left)/chin.scale*(1-t)+(x-nape.left)/nape.scale*t;
    function strip(x0,x1){
      const t=blend((x0+x1)*.5);
      const sx0=sampleX(x0,blend(x0)),sx1=sampleX(x1,blend(x1));
      const sy=chin.y*(1-t)+nape.y*t;
      ctx.drawImage(head,sx0,sy-.5,sx1-sx0,1,x0,y,x1-x0,1);
    }
    strip(0,start);
    for(let x=start;x<end;x+=2)strip(x,x+2);
    strip(end,width);
  }
  function fitHead(ctx,head,s,anchor,hair=false,d,coverage){
    if(hair)head=fitEars(head,s,d,true,coverage);
    // A hoop is rigid. Attach it to the moved lobe after fitting the skin
    // so its lower half does not stretch into the neck with the ear socket.
    if(!hair&&skull[d]&&s.ears&&s.jewelry)drawJewelry(head.getContext('2d'),s,d);
    const [,temple,cheek,length]=Catalog.faceProfile(s.face||1,d);
    const jaw=skull[d]&&s.face?Catalog.mandible[s.face-1]:null;
    const hanging=hair&&s.hair>=31;
    const pointed=s.chin===2&&!hanging;
    const donor=Math.max(0,s.face-1)%3,registered=hair&&donor!==0;
    const snug=hair&&[8,25].includes(s.hair)?(s.hair===8?5:3):0;
    const quiff=hair&&s.hair===11&&d==='S';
    if(temple===1&&cheek===1&&length===1&&!pointed&&!registered&&!snug&&!quiff&&(!jaw||jaw.every(v=>v===0))){ctx.drawImage(head,0,0);return;}
    const from=hair?skull[d][0]:null,to=hair?skull[d][donor]:null;
    const crown=y=>1-smooth((y-150)/79);
    const [chinX,chinY]=anchor;
    const sculptTip=!hair&&s.face&&skull[d];
    const [padX,padY]=sculptTip?chinTips[d][donor]:anchor;
    const jawCentre=chinX+(d==='SW'?32:d==='SE'?-32:0);
    const jawAt=y=>{
      if(hanging||!jaw||y<=chinY-85||y>=chinY+3)return 1;
      const t=y-chinY;
      let width;
      if(t< -43)width=jaw[0]*smooth((t+85)/42);
      else if(t< -21)width=jaw[0]+(jaw[1]-jaw[0])*smooth((t+43)/22);
      else width=jaw[1]*(1-smooth((t+21)/24));
      return 1+(d==='S'?.42:.35)*width;
    };
    const liftSpan=sculptTip?30:28;
    const chinHeight=y=>hanging||!jaw?0:jaw[2]*.55*smooth((y-padY+liftSpan)/liftSpan)*(1-smooth((y-padY)/(socketStart-padY)));
    // The roots follow the skull. Below the ear a free lock hangs under its
    // own weight. Carry its displacement smoothly to zero at the shoulder,
    // independent of the width of the mandible and the selected chin.
    const release=hanging?201:305;
    const influence=y=>1-smooth((y-release)/(socketStart-release));
    const portraitPose=Boolean(skull[d]),lengthAxis=portraitPose?236:168;
    const taper=portraitPose?.043:.11,tipDepth=portraitPose?2.2:6;
    const tip=y=>{
      if(!pointed)return 0;
      if(sculptTip)return smooth((y-padY+35)/35)*(1-smooth((y-padY)/(socketStart-padY)));
      return smooth(1-Math.abs(y-chinY)/(portraitPose?41:31))*influence(y);
    };
    // Seat the lower face against the collar. Share a change of length above
    // and below the cheek rather than putting it all between chin and rim.
    const project=y=>y+influence(y)*(length-1)*(y-lengthAxis)+tipDepth*tip(y)+chinHeight(y)+
      (registered?(to[2]-from[2])*crown(y):0)-snug*crown(y)+(quiff?10*smooth(1-Math.abs(y-137)/78):0);
    const protectNape=!hair&&(pointed||jaw?.some(v=>v!==0))&&(d==='SW'||d==='SE');
    const neckProject=y=>y+influence(y)*(length-1)*(y-lengthAxis);
    // Invert the vertical map once per destination row. Each row is written
    // exactly once, including the cheek, under-jaw shadow and both neck edges.
    let source=0,neckSource=0;
    for(let y=Math.max(0,Math.floor(project(0)));y<socketStart;y++){
      while(source+1<socketStart&&project(source+1)<y+.5)source++;
      const t=clamp((y+.5-project(source))/(project(source+1)-project(source)));
      const sy=source+t,w=influence(sy),k=tip(sy);
      const scale=1+w*(temple-1+(cheek-temple)*smooth((sy-185)/112));
      let jawWidth=scale*(1-taper*k);
      const axis=Catalog.faceAxis(d,sy);
      let left=axis*(1-scale)+padX*scale*taper*k;
      if(registered){
        const weight=1-smooth((sy-174)/92),ratio=(to[1]-to[0])/(from[1]-from[0]);
        left+=jawWidth*weight*(to[0]-ratio*from[0]);jawWidth*=1+weight*(ratio-1);
      }
      if(snug){
        const extra=snug*crown(sy)/100;
        left-=200*extra;jawWidth+=extra;
      }
      const contour=jawAt(sy);
      left=jawCentre+(left-jawCentre)*contour;jawWidth*=contour;
      if(protectNape&&(k>0||contour!==1||chinHeight(sy)!==0)){
        while(neckSource+1<socketStart&&neckProject(neckSource+1)<y+.5)neckSource++;
        const fraction=clamp((y+.5-neckProject(neckSource))/(neckProject(neckSource+1)-neckProject(neckSource)));
        const neckY=neckSource+fraction;
        const neckScale=1+influence(neckY)*(temple-1+(cheek-temple)*smooth((neckY-185)/112));
        drawNapeRow(ctx,head,y,d,{y:sy,left,scale:jawWidth},{y:neckY,left:Catalog.faceAxis(d,neckY)*(1-neckScale),scale:neckScale});
      }else{
        ctx.drawImage(head,0,Math.max(0,sy-.5),width,1,left,y,width*jawWidth,1);
      }
    }
    if(hair)ctx.drawImage(head,0,socketStart,width,height-socketStart,0,socketStart,width,height-socketStart);
  }
  function featureParts(s,key,d){
    const variant=skull[d]&&Catalog.drawings[key]?Catalog.drawings[key][s[key]-1]:(s[key]-1)%3;
    const suffix=['','Alt','Alt2'][Math.floor(variant/3)];
    return art[d][variant%3][key+suffix];
  }
  // Rows of the lower nostril ink and upper lip ink in the neutral 400 px
  // artwork. Each entry was measured on its own painted feature.
  const philtrumEdges={
    S:[[279,277,277,277,276,280,278,278,278,278,279,277,277,276,276,281,279,277,275,278],
       [290,289,288,289,290,289,289,288,291,290,290,289,291,290,287,290,292,287,288,289]],
    SW:[[265,267,266,268,264,266,269,264,268,267,264,268,266,267,265,267,265,268,264,270],
       [280,282,280,280,280,282,280,281,280,282,281,280,281,282,279,282,281,278,279,282]],
    SE:[[271,270,270,271,268,272,272,270,272,272,270,271,270,270,269,273,270,271,268,273],
       [285,283,283,284,285,283,284,282,285,283,285,284,286,284,283,284,286,282,283,283]]
  };
  function midfaceOffsets(s,d,spacing=eyeSpacing(s,d)){
    const edges=philtrumEdges[d];
    if(!edges||!s.face||!s.nose)return s;
    // The artist's orbital plane bounds the vertical travel of a mixed face.
    // A clamp keeps already applied positions stable for individual layers.
    if(s.eyes&&s.lips){
      const orbit=orbitalOffset(s,d);
      const noseY=Math.max(orbit-6,Math.min(orbit+6,s.noseY));
      const mouthY=Math.max(-7,Math.min(7,s.mouthY));
      s={...s,noseY,mouthY};
    }
    const [,,noseLine,mouthLine]=Catalog.landmarks[s.face-1];
    const nose=edges[0][s.nose-1]+noseLine+s.noseY;
    const lip=s.lips?edges[1][s.lips-1]+mouthLine+s.mouthY:Infinity;
    const gap=lip-nose,maxGap=d==='S'?21:24;
    const correction=Math.max(0,6-gap);
    if(s.lips&&gap>maxGap){
      // A high nose and low mouth can each fit their own socket while
      // leaving a long strip of unpainted upper lip between them.
      const excess=gap-maxGap;
      const lower=Math.min(9-s.noseY,Math.max(Math.ceil(excess/2),excess-(s.mouthY+9)));
      s={...s,noseY:s.noseY+lower,mouthY:s.mouthY-(excess-lower)};
    }else if(correction){
      const raise=Math.min(s.noseY+9,Math.max(Math.floor(correction/2),correction-(9-s.mouthY)));
      s={...s,noseY:s.noseY-raise,mouthY:s.mouthY+correction-raise};
    }
    if(!s.eyes)return s;
    // First use free space above the mouth. A bridge retains more of its
    // natural length when the whole nose can sit slightly lower on the face.
    const room=s.lips?Math.max(0,Math.min(maxGap,gap)-6):Infinity;
    if(!room)return s;
    const fit=bridgeFit(featureParts(s,'nose',d),s,d,spacing);
    const drop=Math.min(fit.drop,9-s.noseY,room);
    return drop?{...s,noseY:s.noseY+drop}:s;
  }
  function drawLips(g,pieces,s,d){
    const edges=philtrumEdges[d];
    if(edges&&s.nose&&s.face){
      const [,,noseLine,mouthLine]=Catalog.landmarks[s.face-1];
      const upper=edges[1][s.lips-1]+mouthLine+s.mouthY;
      const gap=upper-(edges[0][s.nose-1]+noseLine+s.noseY);
      if(gap<11){
        // The paint plates include skin around the lips. Let the skin above
        // the cupid's bow fade out before it can paint over either nostril.
        const top=upper-4,strip=canvas(width,50),ctx=strip.getContext('2d');
        ctx.translate(0,-top);
        pieces.forEach((p,i)=>drawPart(ctx,p,'lips',s,d,i,pieces.length));
        const mask=ctx.createLinearGradient(0,top,0,upper);
        mask.addColorStop(0,'transparent');mask.addColorStop(1,'black');
        ctx.globalCompositeOperation='destination-in';ctx.fillStyle=mask;
        ctx.fillRect(0,top,width,strip.height);g.drawImage(strip,0,top);return;
      }
    }
    pieces.forEach((p,i)=>drawPart(g,p,'lips',s,d,i,pieces.length));
  }
  function fitLipCorner(g,pieces,s,d){
    if(!s.face||(d!=='SW'&&d!=='SE')){drawLips(g,pieces,s,d);return;}
    const sign=d==='SW'?-1:1;
    const [,,,mouthLine,,,depth]=Catalog.landmarks[s.face-1];
    const [x,y]=pieces[0].anchor,pivot=Math.round(x+sign*depth*.45);
    const key=[d,s.face,s.chin,s.lips,s.mouthY].join('/');
    const half=59,h=53,left=pivot-half,top=y+mouthLine+s.mouthY-26;
    let scale=lipScales.get(key);
    if(scale===undefined){
      const probe=canvas(2*half,h),ctx=probe.getContext('2d',{willReadFrequently:true});
      ctx.translate(-left,-top);
      pieces.forEach((p,i)=>drawPart(ctx,p,'lips',s,d,i,pieces.length,p.image));
      const rgba=ctx.getImageData(0,0,probe.width,h).data;
      const host=facePlate(s,d);
      scale=1;
      for(let row=0;row<h;row++){
        let col=sign<0?0:probe.width-1;
        while(col>=0&&col<probe.width&&rgba[4*(row*probe.width+col)+3]<64)col-=sign;
        if(col<0||col>=probe.width)continue;
        const reach=sign*(left+col-pivot);
        if(reach<=0)continue;
        const contour=templeEdges(host,top+row)[sign<0?0:1];
        scale=Math.min(scale,(sign*(contour-pivot)-2)/reach);
      }
      scale=Math.max(.5,scale);
      if(lipScales.size>=1200)lipScales.delete(lipScales.keys().next().value);
      lipScales.set(key,scale);
    }
    g.save();g.globalCompositeOperation='source-atop';
    if(scale===1)drawLips(g,pieces,s,d);
    else{
      // The centre and the near corner retain their expression. Foreshorten
      // only the far half when lowering a wide mouth toward a receding cheek.
      const mouth=canvas(2*half,h),ctx=mouth.getContext('2d');
      ctx.translate(-left,-top);drawLips(ctx,pieces,s,d);
      const far=sign<0?0:half,near=half-far,w=half*scale;
      g.drawImage(mouth,near,0,half,h,left+near,top,half,h);
      g.drawImage(mouth,far,0,half,h,sign<0?pivot-w:pivot,top,w,h);
    }
    g.restore();
  }
  function apertureImage(piece){
    if(apertureImages.has(piece))return apertureImages.get(piece);
    const mask=canvas(piece.image.width,piece.image.height),g=mask.getContext('2d');
    const data=g.createImageData(mask.width,mask.height);
    for(let i=0;i<piece.globeMatte.length;i++)data.data[i*4+3]=piece.globeMatte[i];
    g.putImageData(data,0,0);apertureImages.set(piece,mask);return mask;
  }
  function bridgeFit(pieces,s,d,spacing){
    const key=[d,s.face,s.eyes,s.nose,s.eyeY,s.noseY,spacing].join('/');
    if(bridgeScales.has(key))return bridgeScales.get(key);
    const [x,y]=pieces[0].anchor;
    const noseLine=Catalog.landmarks[s.face-1][2];
    const pivot=philtrumEdges[d][0][s.nose-1]+noseLine+s.noseY-3;
    const left=x-54,top=y+noseLine+s.noseY-64,w=108,h=92,split=pivot-top;
    let scale=1,drop=0;
    const stamp=canvas(w,h),ctx=stamp.getContext('2d',{willReadFrequently:true});
    ctx.translate(-left,-top);
    const eyes=featureParts(s,'eyes',d);
    eyes.forEach((p,i)=>drawPart(ctx,p,'eyes',s,d,i,eyes.length,apertureImage(p),0,spacing));
    const eye=ctx.getImageData(0,0,w,h).data;
    ctx.clearRect(left,top,w,h);
    pieces.forEach((p,i)=>drawPart(ctx,p,'nose',s,d,i,pieces.length,p.image));
    const nose=ctx.getImageData(0,0,w,h).data;
    const lower=new Int16Array(w).fill(-1);
    for(let col=0;col<w;col++){
      for(let row=0;row<split;row++)if(eye[4*(row*w+col)+3]>34)lower[col]=row;
    }
    for(let col=2;col<w-2;col++){
      const lid=Math.max(lower[col-2],lower[col-1],lower[col],lower[col+1],lower[col+2]);
      if(lid<0)continue;
      let first=0;
      while(first<split&&nose[4*(first*w+col)+3]<16)first++;
      if(first<split){
        scale=Math.min(scale,(split-lid-3)/(split-first));
        drop=Math.max(drop,lid+3-first);
      }
    }
    const fit={scale:Math.max(.18,scale),drop,pivot,left,top,w,h,split};
    if(bridgeScales.size>=1700)bridgeScales.delete(bridgeScales.keys().next().value);
    bridgeScales.set(key,fit);return fit;
  }
  function drawNose(g,pieces,s,d,spacing){
    const paintNose=ctx=>pieces.forEach((p,i)=>drawPart(ctx,p,'nose',s,d,i,pieces.length));
    if(!skull[d]||!s.face||!s.eyes){paintNose(g);return;}
    const {scale,pivot,left,top,w,h,split}=bridgeFit(pieces,s,d,spacing);
    if(scale===1){paintNose(g);return;}
    // Keep the tip and both nostrils in place. At opposing slider extremes
    // foreshorten the upper bridge so its skin cannot cover the far iris.
    const nose=canvas(w,h),ctx=nose.getContext('2d');ctx.translate(-left,-top);paintNose(ctx);
    const upper=split*scale;
    g.drawImage(nose,0,0,w,split,left,pivot-upper,w,upper);
    g.drawImage(nose,0,split,w,h-split,left,pivot,w,h-split);
  }
  function templeEdges(piece,y){
    if(!headSilhouettes.has(piece)){
      const c=canvas(piece.image.width,piece.image.height),g=c.getContext('2d',{willReadFrequently:true});
      g.drawImage(piece.image,0,0);headSilhouettes.set(piece,g.getImageData(0,0,c.width,c.height).data);
    }
    const data=headSilhouettes.get(piece),w=piece.image.width,row=Math.round(y-piece.box[1]);
    let left=0,right=w-1;
    while(left<right&&data[(row*w+left)*4+3]<180)left++;
    while(right>left&&data[(row*w+right)*4+3]<180)right--;
    return [piece.box[0]+left,piece.box[0]+right];
  }
  function orbitalOffset(s,d){return skull[d]&&s.face?Math.round(s.eyeY*.60):s.eyeY;}
  function eyeSpacing(s,d){
    if(!s.face||!s.eyes||!skull[d]||!art[d])return s.spacing;
    const key=[d,s.face,s.eyes,s.eyeY].join('/');
    if(!spacingLimits.has(key)){
      const host=art[d][(s.face-1)%3],eyes=featureParts(s,'eyes',d);
      const scale=d==='S'?[1,1]:d==='SW'?[.36,.78]:[.78,.36];
      let max=8;
      const bounds=eyes.map((piece,side)=>{
        const [cx,cy]=host.eyes[side].anchor,w=110,h=80;
        const c=canvas(w,h),g=c.getContext('2d',{willReadFrequently:true});
        const x0=cx-55,y0=cy-40+s.eyeY;
        g.translate(-x0,-y0);
        drawPart(g,piece,'eyes',s,d,side,2,apertureImage(piece),0,0);
        const data=g.getImageData(0,0,w,h).data;
        let lo=width,hi=0;
        for(let y=0;y<h;y++){
          let first=w,last=-1;
          for(let x=0;x<w;x++)if(data[(y*w+x)*4+3]>105){first=Math.min(first,x);last=x;}
          if(last<0)continue;
          first+=x0;last+=x0;lo=Math.min(lo,first);hi=Math.max(hi,last);
          const [left,right]=templeEdges(host.face[0],y0+y);
          const room=side===0?first-left:right-last;
          // A far canthus may touch the silhouette at three quarters.
          const margin=d==='S'?2:0;
          max=Math.min(max,Math.floor((room-margin)/scale[side]));
        }
        return [lo,hi];
      });
      const gap=bounds[1][0]-bounds[0][1];
      const meanWidth=bounds.reduce((sum,[left,right])=>sum+right-left,0)/2;
      // Keep the bridge in proportion to the selected lids. Its visible width
      // shortens when the far eye turns away in three-quarter views.
      const required=Math.max(d==='S'?20:8,meanWidth*(d==='S'?.70:.53));
      const min=Math.min(8,Math.max(-8,Math.ceil((required-gap)/(scale[0]+scale[1]))));
      if(spacingLimits.size>=1100)spacingLimits.delete(spacingLimits.keys().next().value);
      spacingLimits.set(key,[min,Math.max(min,Math.max(0,max))]);
    }
    const [min,max]=spacingLimits.get(key);
    return Math.min(max,Math.max(min,Math.round(s.spacing*.61)));
  }
  function browOffset(s,d){
    if(!s.eyes||!s.brows||!skull[d]||!art[d])return s.browY;
    const donor=Math.max(s.face-1,0)%3,key=[d,donor,s.eyes,s.brows].join('/');
    if(!browLimits.has(key)){
      // Relative clearance is independent of skin, eye height and spacing.
      // Measure each real brow against its own transformed eye aperture.
      const neutral={...s,face:donor+1,eyeY:0,browY:0,spacing:0};
      const eyes=featureParts(neutral,'eyes',d),brows=featureParts(neutral,'brows',d);
      let upper=9,lower=-9;
      for(let side=0;side<eyes.length;side++){
        const [x,y]=eyes[side].anchor,w=100,h=78;
        const probe=canvas(w,h),g=probe.getContext('2d',{willReadFrequently:true});
        g.translate(50-x,48-y);
        drawPart(g,eyes[side],'eyes',neutral,d,side,eyes.length,apertureImage(eyes[side]));
        const eye=g.getImageData(0,0,w,h).data;
        g.clearRect(x-50,y-48,w,h);
        drawPart(g,brows[side],'brows',neutral,d,side,brows.length,brows[side].image);
        const brow=g.getImageData(0,0,w,h).data;
        const gaps=[];
        for(let col=0;col<w;col++){
          let top=h,bottom=-h;
          for(let row=0;row<h;row++){
            const i=4*(row*w+col)+3;
            if(eye[i]>86)top=Math.min(top,row);
            if(brow[i]>92)bottom=row;
          }
          if(top<h&&bottom>=0){
            const gap=top-bottom;upper=Math.min(upper,gap-3);
            if(Math.abs(col-50)<=12)gaps.push(gap);
          }
        }
        if(gaps.length){
          gaps.sort((a,b)=>a-b);
          const typical=gaps[Math.floor(gaps.length/2)];
          // In the references the centre of a raised brow stays on its
          // orbital arch. The farther eye has less visible vertical space.
          const far=(d==='SW'&&side===0)||(d==='SE'&&side===1);
          lower=Math.max(lower,Math.min(0,typical-(far?16:18)));
        }
      }
      if(browLimits.size>=900)browLimits.delete(browLimits.keys().next().value);
      browLimits.set(key,[Math.min(lower,upper),upper]);
    }
    const [lower,upper]=browLimits.get(key);
    return Math.max(lower,Math.min(Math.round(s.browY*.70),upper));
  }
  function drawCheekPlane(g,piece,s,d){
    const image=paint(piece,'cheekPlane',s,d),[x,y]=piece.box;
    const [,,,mouthLine]=Catalog.landmarks[s.face-1];
    const lid=d==='S'?226:215;
    const eyeShift=s.eyes?s.eyeY+Catalog.landmarks[s.face-1][1]:0;
    const lipShift=s.lips?s.mouthY+mouthLine:0;
    // The orbital fold moves with the lid. Keep the wide malar highlight
    // over the cheekbone and let the lower crease follow the mouth a little.
    const shift=row=>eyeShift*.68*(1-smooth((row-lid-10)/34))+
      lipShift*.36*smooth((row-lid-26)/36);
    g.save();g.globalCompositeOperation='source-atop';
    const strength=piece.donor===1?.67:.82;
    for(let row=0;row<image.height;row++){
      const y0=y+row,a=y0+shift(y0),b=y0+1+shift(y0+1);
      // Feather the narrow lower-lid and smile lines on the painted relief.
      const body=smooth((y0-lid-13)/23)*(1-smooth((y0-lid-51)/23));
      g.globalAlpha=strength*(.60+.40*body);
      g.drawImage(image,0,row,image.width,1,x,a,image.width,b-a);
    }
    g.restore();
  }
  function layers(s,d){
    const core=canvas(),base=canvas(),back=canvas(),front=canvas();
    let head=canvas(),g=head.getContext('2d');
    const ng=base.getContext('2d'),sources=art[d];
    drawPart(ng,sources[0].neck[0],'neck',s,d,0,1);
    const shape=sources[Math.max(0,s.face-1)%3];
    const spacing=eyeSpacing(s,d),midface=midfaceOffsets(s,d,spacing);
    if(s.face){
      drawPart(g,facePlate(s,d),'face',s,d,0,1);

    }else{
      g.drawImage(base,0,0);
      if(s.chin)drawPart(g,shape.chin[0],'chin',s,d,0,1);
    }
    if(s.ears){
      const ears=featureParts(s,'ears',d);
      ears.forEach((p,i)=>drawEar(g,p,s,d,i,ears.length));
      // Only the pinna and its skin socket travel with the ear slider.
      // Fitting the complete face also tilted the outer eyelids by up to
      // ten pixels and could turn a neutral gaze into a squint or stare.
      head=fitEars(head,s,d,false);g=head.getContext('2d');
    }
    if(s.face&&skull[d]){
      const plane=Catalog.cheekPlanes[s.face-1];
      if(plane)drawCheekPlane(g,sources[plane-1].cheekPlane[0],midface,d);
      skinMark(g,s,d);
    }
    for(const key of ['eyes','brows','nose','lips']){
      if(!s[key])continue;
      const parts=featureParts(s,key,d);
      const insideSocket=skull[d]&&s.face&&(key==='eyes'||key==='brows');
      const lift=key==='brows'?s.browY-browOffset(s,d):0;
      if(insideSocket)g.globalCompositeOperation='source-atop';
      if(key==='lips')fitLipCorner(g,parts,midface,d);
      else if(key==='nose')drawNose(g,parts,midface,d,spacing);
      else parts.forEach((piece,i)=>drawPart(g,piece,key,s,d,i,parts.length,null,lift,spacing));
      if(insideSocket)g.globalCompositeOperation='source-over';
    }
    details(g,s,d);
    const fitted=core.getContext('2d');
    fitHead(fitted,head,s,shape.chin[0].anchor,false,d);
    // Copy the exact socket pixels, including antialiasing, from the neck
    // layer. Separately compressed paint plates may differ even at the same RGB.
    fitted.clearRect(0,socketStart,width,height-socketStart);
    fitted.drawImage(base,0,socketStart,width,height-socketStart,0,socketStart,width,height-socketStart);
    Hair.draw(back.getContext('2d'),front.getContext('2d'),s,d,fitHead,shape.chin[0].anchor);
    if(s.face&&s.chin)Hair.seatBehindJaw(back,front,core,s.hair,d);
    return {back,core,neck:base,front,suit:dress(core,d)};
  }
  function dress(core,d){
    if(!collarBacks[d])return suits[d];
    // Encode the rear lining under the neck in the single registered suit
    // layer. At a partially covered skin edge, preserve the lining's full
    // opacity and mix its colour once. Punching the same alpha out of both
    // layers would let the background show through an opaque garment.
    const suit=canvas(),g=suit.getContext('2d');
    const rear=collarBacks[d],patch=g.createImageData(rear.width,rear.height);
    const skin=core.getContext('2d').getImageData(120,312,rear.width,rear.height).data;
    for(let i=0;i<rear.data.length;i+=4){
      if(!rear.data[i+3]||skin[i+3]===255)continue;
      const weight=skin[i+3]/255;
      for(let ch=0;ch<3;ch++)patch.data[i+ch]=skin[i+ch]*weight+rear.data[i+ch]*(1-weight);
      patch.data[i+3]=rear.data[i+3];
    }
    g.putImageData(patch,120,312);g.drawImage(suits[d],0,0);
    return suit;
  }
  function compose(parts,withSuit,bg=null){
    const out=canvas(),g=out.getContext('2d');
    if(bg){g.fillStyle=bg;g.fillRect(0,0,width,height);}
    for(const key of withSuit?['back','core','suit','front']:['back','core','front'])g.drawImage(parts[key],0,0);
    return out;
  }
  return {init,canvas,layers,compose,browOffset,eyeSpacing,orbitalOffset,midfaceOffsets,width,height};
})();
