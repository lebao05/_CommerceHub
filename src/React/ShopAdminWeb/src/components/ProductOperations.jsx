import {useEffect,useState} from 'react';
import {request} from '../services/catalog.service';
export default function ProductOperations({product,refresh}) {
  const [price,setPrice]=useState(''),[stocks,setStocks]=useState([]),[drafts,setDrafts]=useState({}),[error,setError]=useState(''),[busy,setBusy]=useState(false);
  const load=()=>request('/products/'+product.id+'/stock').then(setStocks).catch(e=>setError(e.message));
  useEffect(()=>{void load();},[product.id,product.status]);
  async function act(fn){setBusy(true);setError('');try{await fn();await refresh();await load();}catch(e){setError(e.message);}finally{setBusy(false);}}
  return <div className="card" style={{marginBottom:20}}><h3>Publication, stock & media</h3>{error&&<p role="alert">{error}</p>}
    {product.status==='Draft'&&<form onSubmit={e=>{e.preventDefault();void act(()=>request('/products/'+product.id+'/submit',{method:'POST',body:{price:Number(price)}}));}}>
      <label>Base price for products without options<input required min="0.01" step="0.01" type="number" value={price} onChange={e=>setPrice(e.target.value)}/></label>
      <p>Products with options use the lowest selected option-value price. Every option needs values and prices before submission.</p>
      <button className="btn primary" disabled={busy}>Submit product</button></form>}
    <table className="table"><thead><tr><th>Variant</th><th>Price</th><th>On hand</th><th>Reserved</th><th>Action</th></tr></thead><tbody>{product.variants?.map(v=>{
      const stock=stocks.find(s=>s.variantId===v.id); const label=product.options.flatMap(o=>o.values.filter(x=>v.optionValueIds.includes(x.id)).map(x=>x.value)).join(' / ')||'Standard';
      return <tr key={v.id}><td>{label}</td><td>{v.price}</td><td><input aria-label={'Stock for '+label} type="number" min={stock?.reserved||0} value={drafts[v.id]??stock?.onHand??0} onChange={e=>setDrafts({...drafts,[v.id]:e.target.value})}/></td><td>{stock?.reserved??0}</td><td><button disabled={busy} onClick={()=>act(()=>request('/products/'+product.id+'/variants/'+v.id+'/stock',{method:'PUT',body:{onHand:Number(drafts[v.id]??stock?.onHand??0)}}))}>Save stock</button></td></tr>;
    })}</tbody></table>
    <label>Upload product image or video<input type="file" accept="image/jpeg,image/png,image/webp,image/gif,video/mp4,video/webm,video/quicktime" disabled={busy} onChange={e=>{
      const file=e.target.files?.[0]; if(!file)return;
      void act(async()=>{const body=new FormData();body.append('file',file);
        const cookie=document.cookie.split(';').map(v=>v.trim()).find(v=>v.startsWith('XSRF-TOKEN='));
        const response=await fetch((import.meta.env.VITE_GATEWAY_BASE_URL||'http://localhost:5108')+'/api/products/'+product.id+(file.type.startsWith('video/')?'/videos':'/images'),
          {method:'POST',credentials:'include',headers:cookie?{'X-XSRF-TOKEN':decodeURIComponent(cookie.substring(11))}:{},body});
        if(!response.ok)throw new Error('Media upload failed. Check the file type and size.');
      });e.target.value='';
    }}/></label>
    <p>{product.media?.length||0} media files uploaded.</p></div>;
}
