import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { request } from '../services/catalog.service';
import { useCatalog } from '../store/catalog.jsx';
const money = v => new Intl.NumberFormat('vi-VN',{style:'currency',currency:'VND'}).format(v);
function useRows(path) {
  const [rows,setRows]=useState([]), [error,setError]=useState(''), [loading,setLoading]=useState(true);
  const load=()=>request(path).then(setRows).catch(e=>setError(e.message)).finally(()=>setLoading(false));
  useEffect(()=>{void load();},[path]);
  return {rows,error,load,setError,loading};
}
export function Orders() {
  const {rows,error,loading}=useRows('/admin/orders');
  const [query,setQuery]=useState(''),[status,setStatus]=useState('');
  const filtered=rows.filter(o=>(!status||o.status===status)&&
    (o.id+' '+o.customerId+' '+(o.customerPhone||'')).toLowerCase().includes(query.toLowerCase()));
  function exportCsv(){
    const cell=v=>'"'+String(v??'').replace(/^[=+@-]/,"'$&").replaceAll('"','""')+'"';
    const csv=[['Order','Customer','Date','Status','Total'],...filtered.map(o=>[o.id,o.customerId,o.placedAt,o.status,o.grandTotal])]
      .map(row=>row.map(cell).join(',')).join('\r\n');
    const url=URL.createObjectURL(new Blob([csv],{type:'text/csv;charset=utf-8'}));
    const a=document.createElement('a');a.href=url;a.download='orders.csv';a.click();URL.revokeObjectURL(url);
  }
  return <section className="card"><h3>Orders</h3><div className="toolbar">
    <input placeholder="Search orders or customers" value={query} onChange={e=>setQuery(e.target.value)}/>
    <select value={status} onChange={e=>setStatus(e.target.value)}><option value="">All statuses</option>
      {[...new Set(rows.map(o=>o.status))].map(s=><option key={s}>{s}</option>)}</select>
    <button className="btn secondary" onClick={exportCsv} disabled={!filtered.length}>Export CSV</button></div>
    {error&&<p role="alert">{error}</p>}{loading&&<p>Loading…</p>}
    <table className="table"><thead><tr><th>Order</th><th>Date</th><th>Customer</th><th>Status</th><th>Total</th></tr></thead><tbody>
    {filtered.map(o=><tr key={o.id}><td><details><summary>{o.id.slice(0,8)}</summary>{o.items.map((i,n)=><p key={n}>{i.productName} × {i.quantity} — {money(i.unitPrice)}</p>)}</details></td><td>{new Date(o.placedAt).toLocaleDateString()}</td><td>{o.customerPhone || o.customerId}</td><td>{o.status}</td><td>{money(o.grandTotal)}</td></tr>)}</tbody></table>
    {!loading&&!filtered.length&&!error&&<p>No matching orders.</p>}</section>;
}
export function Dashboard() {
  const orders=useRows('/admin/orders'), products=useRows('/products');
  const confirmedValue=orders.rows.filter(o=>['Confirmed','PartiallyShipped','Shipped','Delivered','Completed'].includes(o.status)).reduce((n,o)=>n+o.grandTotal,0);
  const hasError=!!(orders.error||products.error), isLoading=orders.loading||products.loading;
  return <div className="admin-dashboard">
    <section className="dashboard-intro"><div><span className="dashboard-kicker">STORE OVERVIEW</span><h1>Your store, at a glance.</h1><p>Here’s what’s happening across your CommerceHub store.</p></div>
      <div className={'dashboard-live '+(hasError?'is-offline':'')}><span/>{hasError?'Data unavailable':isLoading?'Connecting to services':'Connected to services'}</div></section>
    {(orders.error||products.error)&&<div className="admin-alert" role="alert">{orders.error||products.error}</div>}
    <div className="grid metrics admin-metrics">
      <article className="card admin-stat"><div className="admin-stat-icon orders-icon">O</div><div><span className="admin-stat-label">Orders</span><strong className="admin-stat-value">{orders.loading?'—':orders.rows.length}</strong><span className="admin-stat-note">Latest 500 orders</span></div></article>
      <article className="card admin-stat"><div className="admin-stat-icon products-icon">P</div><div><span className="admin-stat-label">Catalog products</span><strong className="admin-stat-value">{products.loading?'—':products.rows.length}</strong><span className="admin-stat-note">Across all categories</span></div></article>
      <article className="card admin-stat"><div className="admin-stat-icon revenue-icon">₫</div><div><span className="admin-stat-label">Confirmed order value</span><strong className="admin-stat-value">{money(confirmedValue)}</strong><span className="admin-stat-note">Confirmed and fulfilled orders</span></div></article>
    </div>
    <section className="dashboard-next card"><div><span className="dashboard-kicker">NEXT UP</span><h2>Keep your store moving.</h2><p>Manage products, review orders, or prepare your next promotion.</p></div>
      <div className="dashboard-shortcuts"><Link to="/products">Manage products <span>↗</span></Link><Link to="/orders">Review orders <span>↗</span></Link><Link to="/promotions">Create promotion <span>↗</span></Link></div></section>
  </div>;
}
const freshCampaign=()=>({kind:'banner',title:'',description:'',imageUrl:'',linkUrl:'/products',linkLabel:'Shop now',
  startsAt:new Date().toISOString().slice(0,16),endsAt:new Date(Date.now()+7*86400000).toISOString().slice(0,16),enabled:false,sortOrder:0});
export function Banners() {
  const {rows,error,load,setError,loading}=useRows('/content/admin');
  const [form,setForm]=useState(null),[busy,setBusy]=useState(false);
  const field=(name,value)=>setForm(f=>({...f,[name]:value}));
  async function save(e){e.preventDefault();setBusy(true);setError('');try{
    await request('/content/admin'+(form.id?'/'+form.id:''),{method:form.id?'PUT':'POST',body:{
      ...form,id:form.id||'00000000-0000-0000-0000-000000000000',startsAt:new Date(form.startsAt+'Z').toISOString(),endsAt:new Date(form.endsAt+'Z').toISOString()}});
    setForm(null);await load();
  }catch(e){setError(e.message);}finally{setBusy(false);}}
  return <><div className="toolbar"><h2>Banners & pop-ups</h2><button className="btn primary" onClick={()=>setForm(freshCampaign())}>New campaign</button></div>
    {error&&<p role="alert" className="card">{error}</p>}{loading&&<p>Loading…</p>}
    {form&&<form className="card form-grid" onSubmit={save}><h3>{form.id?'Edit campaign':'Create campaign'}</h3>
      <label>Type<select value={form.kind} onChange={e=>field('kind',e.target.value)}><option value="banner">Homepage banner</option><option value="popup">Pop-up</option></select></label>
      {['title','description','imageUrl','linkUrl','linkLabel'].map(k=><label key={k}>{k}<input required={k==='title'} value={form[k]||''} onChange={e=>field(k,e.target.value)}/></label>)}
      {['startsAt','endsAt'].map(k=><label key={k}>{k} (UTC)<input required type="datetime-local" value={form[k]} onChange={e=>field(k,e.target.value)}/></label>)}
      <label>Display order<input type="number" value={form.sortOrder} onChange={e=>field('sortOrder',Number(e.target.value))}/></label>
      <label><input type="checkbox" checked={form.enabled} onChange={e=>field('enabled',e.target.checked)}/> Published</label>
      <div><button className="btn primary" disabled={busy}>Save campaign</button><button type="button" className="btn secondary" onClick={()=>setForm(null)}>Close</button></div></form>}
    <div className="grid two">{rows.map(c=><article className="card" key={c.id}>{c.imageUrl&&<img src={c.imageUrl} alt="" style={{width:'100%',height:200,objectFit:'cover'}}/>}
      <p>{c.kind} · {c.enabled?'Published':'Draft'}</p><h2>{c.title}</h2><p>{c.description}</p>
      <button className="btn secondary" onClick={()=>setForm({...c,startsAt:c.startsAt.slice(0,16),endsAt:c.endsAt.slice(0,16)})}>Edit</button>
      <button className="btn ghost" onClick={async()=>{if(!window.confirm('Delete this campaign?'))return;try{await request('/content/admin/'+c.id,{method:'DELETE'});await load();}catch(e){setError(e.message);}}}>Delete</button></article>)}</div>
    {!loading&&!rows.length&&!error&&<div className="card">Create your first banner or pop-up.</div>}</>;
}
export function Promotions() {
  const {rows,error,load,setError}=useRows('/promotions');
  const {products,flatCategories}=useCatalog();
  const [form,setForm]=useState(null),[busy,setBusy]=useState(false);
  const field=(name,value)=>setForm(f=>({...f,[name]:value}));
  return <><div className="toolbar"><h2>Promotions</h2><button className="btn primary" onClick={()=>setForm({name:'',type:'coupon',code:'',discountType:'percentage',discountValue:10,minimumOrderAmount:'',maximumDiscountAmount:'',totalUsageLimit:'',categoryIds:'',productIds:'',startAt:new Date().toISOString().slice(0,16),endAt:new Date(Date.now()+7*86400000).toISOString().slice(0,16),active:false})}>Create promotion</button></div>
    {error&&<p role="alert">{error}</p>}
    {form&&<form className="card form-grid" onSubmit={async e=>{e.preventDefault();setBusy(true);setError('');try{
      await request('/promotions'+(form.id?'/'+form.id:''),{method:form.id?'PUT':'POST',body:{...form,code:form.type==='coupon'?form.code:null,
        categoryIds:form.categoryIds.split(',').map(s=>s.trim()).filter(Boolean),productIds:form.productIds.split(',').map(s=>s.trim()).filter(Boolean),
        minimumOrderAmount:form.minimumOrderAmount===''?null:Number(form.minimumOrderAmount),maximumDiscountAmount:form.maximumDiscountAmount===''?null:Number(form.maximumDiscountAmount),totalUsageLimit:form.totalUsageLimit===''?null:Number(form.totalUsageLimit),
        startAt:new Date(form.startAt+'Z').toISOString(),endAt:new Date(form.endAt+'Z').toISOString()}});
      setForm(null);await load();}catch(e){setError(e.message);}finally{setBusy(false);}}}>
      <label>Name<input required value={form.name} onChange={e=>field('name',e.target.value)}/></label>
      <label>Type<select value={form.type} onChange={e=>field('type',e.target.value)}>{['coupon','automatic','flash_sale'].map(t=><option key={t}>{t}</option>)}</select></label>
      {form.type==='coupon'&&<label>Code<input required value={form.code} onChange={e=>field('code',e.target.value)}/></label>}
      <label>Discount<select value={form.discountType} onChange={e=>field('discountType',e.target.value)}><option value="percentage">Percentage</option><option value="fixed_amount">Fixed amount</option></select></label>
      {['discountValue','minimumOrderAmount','maximumDiscountAmount','totalUsageLimit'].map(k=><label key={k}>{k}<input type="number" min="0" value={form[k]} onChange={e=>field(k,e.target.value===''?'':Number(e.target.value))}/></label>)}
      {[['categoryIds','Eligible categories',flatCategories.map(c=>({id:c.id,name:c.label}))],
        ['productIds','Eligible products',products]].map(([key,label,options])=>
        <label key={key}>{label}<select multiple value={form[key].split(',').filter(Boolean)}
          onChange={e=>field(key,Array.from(e.target.selectedOptions,o=>o.value).join(','))}>
          {options.map(o=><option key={o.id} value={o.id}>{o.name}</option>)}
        </select><small>Leave empty to allow all.</small></label>)}
      {['startAt','endAt'].map(k=><label key={k}>{k} (UTC)<input required type="datetime-local" value={form[k]} onChange={e=>field(k,e.target.value)}/></label>)}
      <label><input type="checkbox" checked={form.active} onChange={e=>field('active',e.target.checked)}/> Active</label>
      <button className="btn primary" disabled={busy}>{form.id?'Save promotion':'Create promotion'}</button><button type="button" onClick={()=>setForm(null)}>Close</button></form>}
    <div className="card"><table className="table"><thead><tr><th>Name</th><th>Type</th><th>Code</th><th>Discount</th><th>Status</th><th>Action</th></tr></thead><tbody>{rows.map(p=><tr key={p.id}><td>{p.name}</td><td>{p.type}</td><td>{p.code||'Automatic'}</td><td>{p.discountValue}{p.discountType==='percentage'?'%':' VND'}</td><td>{p.active?'Active':'Paused'}</td><td>
      <button onClick={()=>setForm({...p,code:p.code||'',minimumOrderAmount:p.minimumOrderAmount??'',maximumDiscountAmount:p.maximumDiscountAmount??'',totalUsageLimit:p.totalUsageLimit??'',
        categoryIds:(p.categoryIds||[]).join(','),productIds:(p.productIds||[]).join(','),startAt:p.startAt.slice(0,16),endAt:p.endAt.slice(0,16)})}>Edit</button>
      <button disabled={busy} onClick={async()=>{setBusy(true);try{await request('/promotions/'+p.id+'/active?active='+!p.active,{method:'PUT'});await load();}catch(e){setError(e.message);}finally{setBusy(false);}}}>{p.active?'Pause':'Activate'}</button></td></tr>)}</tbody></table></div></>;
}
