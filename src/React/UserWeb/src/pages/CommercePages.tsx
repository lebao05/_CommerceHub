import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import MainLayout from '../layouts/MainLayout';
import { request, money, productImage, type Product, type Cart, type Order, type Campaign } from '../services/commerce';
import { useAuthContext } from '../contexts/AuthContext';
import '../commerce.css';
import editorialHero from '../assets/storefront-editorial.png';

function useLoad<T>(path: string) {
  const [data, setData] = useState<T>();
  const [error, setError] = useState('');
  const reload = () => request<T>(path).then(setData).catch(e => setError(e.message));
  useEffect(() => { setData(undefined); setError(''); void reload(); }, [path]);
  return { data, error, reload, setError };
}
function Notice({error}: {error: string}) { return error ? <p role="alert" className="ch-error">{error}</p> : null; }
export function Account() {
  const auth = useAuthContext();
  return <MainLayout><section className="ch-container"><span className="ch-eyebrow">YOUR ACCOUNT</span><h1>Account details.</h1>
    {auth.isLoading ? <p>Loading…</p> : auth.user ? <><h2>{auth.user.name}</h2><p>{auth.user.email}</p>
      <Link className="ch-button" to="/my-orders">View orders</Link> <button onClick={auth.logout}>Sign out</button></>
      : <button className="ch-button" onClick={auth.login}>Sign in</button>}</section></MainLayout>;
}
function Products({items}: {items: Product[]}) {
  return <div className="ch-grid">{items.map(p => <Link className="ch-product" to={'/products/' + p.slug} key={p.id}>
    <div className="ch-image">{productImage(p) ? <img src={productImage(p)} alt={p.name}/> : <span>COMMERCEHUB</span>}</div>
    <h3>{p.name}</h3><p>{p.variants.length ? money(Math.min(...p.variants.map(v => v.price))) : 'Unavailable'}</p>
  </Link>)}</div>;
}
export function Home() {
  const catalog = useLoad<Product[]>('/catalog/products');
  const campaigns = useLoad<Campaign[]>('/content');
  const [dismissed, setDismissed] = useState<string[]>([]);
  const [bannerIndex,setBannerIndex] = useState(0);
  const banners = campaigns.data?.filter(c => c.kind === 'banner') || [];
  const hero = banners[bannerIndex % Math.max(banners.length,1)];
  const popup = campaigns.data?.find(c => c.kind === 'popup' && !dismissed.includes(c.id) && !sessionStorage.getItem('popup-' + c.id));
  const close = () => { if (popup) { sessionStorage.setItem('popup-' + popup.id, '1'); setDismissed([...dismissed, popup.id]); } };
  useEffect(() => { const listener = (e: KeyboardEvent) => { if (e.key === 'Escape') close(); }; document.addEventListener('keydown', listener); return () => document.removeEventListener('keydown', listener); }, [popup]);
  return <MainLayout><div className="ch-masthead">BUILT FOR EVERYDAY.</div><section className="ch-hero"><div><span className="ch-eyebrow">THE EVERYDAY COLLECTION</span>
    <h1>{hero?.title || 'Go further.\nMake it yours.'}</h1><p>{hero?.description || 'Find your next essential. Explore the collection.'}</p>
    <a className="ch-button light" href={hero?.linkUrl || '/products'}>{hero?.linkLabel || 'Shop the collection'}</a>
    {banners.length>1 && <div className="ch-banner-controls"><button onClick={()=>setBannerIndex((bannerIndex+banners.length-1)%banners.length)}>Previous</button>
      <span>{bannerIndex+1} / {banners.length}</span><button onClick={()=>setBannerIndex((bannerIndex+1)%banners.length)}>Next</button></div>}</div>
    <div className="ch-hero-image"><img src={hero?.imageUrl || editorialHero} alt=""/></div></section>
    <section className="ch-container"><span className="ch-eyebrow">DISCOVER COMMERCEHUB</span><h2>Your next favourites.</h2>
    <Notice error={catalog.error}/>{catalog.data ? <Products items={catalog.data.slice(0,8)}/> : !catalog.error && <p>Loading the collection…</p>}</section>
    {popup && <div className="ch-overlay"><section role="dialog" aria-modal="true" aria-label={popup.title} className="ch-popup">
      <button autoFocus aria-label="Close promotion" className="ch-close" onClick={close}>×</button>
      {popup.imageUrl && <img src={popup.imageUrl} alt=""/>}<h2>{popup.title}</h2><p>{popup.description}</p>
      {popup.linkUrl && <a className="ch-button" href={popup.linkUrl}>{popup.linkLabel || 'Explore'}</a>}</section></div>}
    </MainLayout>;
}
export function Catalog() {
  const {data,error} = useLoad<Product[]>('/catalog/products'); const [query,setQuery] = useState('');
  const categories = useLoad<{id:string;name:string;isActive:boolean}[]>('/categories');
  const [params,setParams] = useSearchParams(); const category = params.get('category') || '';
  const filtered = (data || []).filter(p=>p.name.toLowerCase().includes(query.toLowerCase()) && (!category || p.categoryIds.includes(category)));
  return <MainLayout><section className="ch-container"><span className="ch-eyebrow">THE COLLECTION</span><h1>Find your everyday.</h1>
    <label>Search products<input value={query} onChange={e => setQuery(e.target.value)} placeholder="Search the collection"/></label>
    <label>Category<select value={category} onChange={e=>setParams(e.target.value?{category:e.target.value}:{})}>
      <option value="">All categories</option>{categories.data?.filter(c=>c.isActive).map(c=><option key={c.id} value={c.id}>{c.name}</option>)}</select></label>
    <Notice error={error || categories.error}/>{data && <><p>{filtered.length} products</p><Products items={filtered}/></>}
    {!data && !error && <p>Loading…</p>}</section></MainLayout>;
}
export function ProductDetail() {
  const {slug} = useParams(); const {data,error} = useLoad<Product[]>('/catalog/products');
  const [selected,setSelected] = useState(''); const [quantity,setQuantity] = useState(1);
  const [message,setMessage] = useState(''); const [busy,setBusy] = useState(false); const auth=useAuthContext();
  const p = data?.find(p=>p.slug === slug || p.id === slug);
  const variant = p?.variants.find(v=>v.id === selected) || p?.variants[0];
  const label = (ids: string[]) => p?.options.flatMap(o=>o.values.filter(v=>ids.includes(v.id)).map(v=>o.name + ' / ' + v.value)).join(' · ') || 'Standard';
  return <MainLayout><section className="ch-container"><Notice error={error}/>{p ? <div className="ch-detail">
    <div className="ch-image">{productImage(p) ? <img src={productImage(p)} alt={p.name}/> : <span>COMMERCEHUB</span>}</div>
    <div><Link to="/products">← Collection</Link><h1>{p.name}</h1><h2>{variant ? money(variant.price) : 'Unavailable'}</h2><p>{p.description}</p>
      <label>Choose your variant<select value={variant?.id || ''} onChange={e=>setSelected(e.target.value)}>{p.variants.map(v=><option value={v.id} key={v.id}>{label(v.optionValueIds)} — {money(v.price)}</option>)}</select></label>
      <label>Quantity<input type="number" min="1" step="1" value={quantity} onChange={e=>setQuantity(Number(e.target.value))}/></label>
      <button className="ch-button" disabled={!variant || busy || !Number.isInteger(quantity) || quantity<1} onClick={async()=>{
        if(!auth.user){auth.login();return;} setBusy(true);setMessage('');
        try {await request('/cart/items','POST',{variantId:variant!.id,quantity});setMessage('Added to your bag.');} catch(e){setMessage((e as Error).message);}finally{setBusy(false);}
      }}>{busy?'Adding…':'Add to bag'}</button><p role="status">{message}</p><Link to="/cart">View your bag →</Link></div></div> : !error && <p>{data?'Product unavailable.':'Loading…'}</p>}</section></MainLayout>;
}
export function Bag() {
  const {data,error,reload,setError}=useLoad<Cart>('/cart'); const [busy,setBusy]=useState(false);
  const changeQuantity = async (variantId: string, quantity: number) => {
    setBusy(true);
    try { await request('/cart/items/'+variantId+'/quantity','POST',{quantity}); await reload(); }
    catch(e) { setError((e as Error).message); }
    finally { setBusy(false); }
  };
  return <MainLayout><section className="ch-container"><h1>Your bag.</h1><Notice error={error}/>
    {data && <>{data.items.map(item=><article className="ch-line" key={item.variantId}><div><h3>{item.productName || 'Unavailable product'}</h3><p>{item.options.map(o=>o.value).join(' / ')} · Quantity {item.quantity}</p>{!item.isAvailable && <p>Currently unavailable in this quantity.</p>}</div>
      <strong>{item.subtotal != null ? money(item.subtotal):'Unavailable'}</strong>
      <div><button aria-label="Decrease quantity" disabled={busy || item.quantity<=1} onClick={()=>void changeQuantity(item.variantId,item.quantity-1)}>−</button>
      <span> {item.quantity} </span><button aria-label="Increase quantity" disabled={busy || !item.isAvailable} onClick={()=>void changeQuantity(item.variantId,item.quantity+1)}>+</button></div>
      <button disabled={busy} onClick={async()=>{setBusy(true);try{await request('/cart/items/'+item.variantId,'DELETE');await reload();}catch(e){setError((e as Error).message);}finally{setBusy(false);}}}>Remove</button></article>)}
      {!data.items.length ? <p>Your bag is empty. <Link to="/products">Explore the collection</Link></p> :
      <div className="ch-summary"><h2>Subtotal {data.subtotal != null ? money(data.subtotal):'Unavailable'}</h2><p>Shipping and promotions are confirmed at checkout.</p>
      {data.items.every(i=>i.isAvailable) && <Link className="ch-button" to="/checkout">Continue to checkout</Link>}</div>}</>}
      {!data && !error && <p>Loading your bag…</p>}</section></MainLayout>;
}
export function Checkout() {
  const cart=useLoad<Cart>('/cart'); const [error,setError]=useState(''); const [busy,setBusy]=useState(false);
  const navigate=useNavigate(); const [key]=useState(()=>crypto.randomUUID());
  return <MainLayout><section className="ch-container"><h1>Checkout.</h1><Notice error={error || cart.error}/>
    {cart.data?.items.length ? <form className="ch-form" onSubmit={async e=>{e.preventDefault();setBusy(true);setError('');
      const f=new FormData(e.currentTarget);
      try {const order=await request<Order>('/orders','POST',{items:cart.data!.items.map(i=>({productId:i.productId,variantId:i.variantId,quantity:i.quantity})),
        shippingAddress:{recipientName:f.get('name'),street:f.get('street'),city:f.get('city'),country:'VN',phone:f.get('phone')},
        paymentMethod:'vnpay',customerPhone:f.get('phone'),couponCode:f.get('coupon') || null,idempotencyKey:key});
        await Promise.allSettled(cart.data!.items.map(i=>request('/cart/items/'+i.variantId,'DELETE')));
        navigate('/my-orders/'+order.id);
      }catch(e){setError((e as Error).message);}finally{setBusy(false);}}}>
      <h2>Delivery details</h2>{[['name','Full name'],['phone','Phone number'],['street','Street address'],['city','City']].map(([name,label])=><label key={name}>{label}<input name={name} required/></label>)}
      <label>Voucher code<input name="coupon"/></label><h2>Pay with VNPay</h2><p>Your discount and stock are validated before payment becomes available.</p>
      <button className="ch-button" disabled={busy || cart.data.items.some(i=>!i.isAvailable)}>{busy?'Creating order…':'Place order'}</button></form> : !cart.error && <p>Your bag has no items ready for checkout.</p>}</section></MainLayout>;
}
export function Orders() {
  const [page,setPage]=useState(1);
  const {data,error}=useLoad<{items:Order[];totalItems:number;pageSize:number}>('/orders?page='+page);
  const items=data?.items;
  return <MainLayout><section className="ch-container"><h1>Your orders.</h1><Notice error={error}/>{items?.map(o=><Link className="ch-line" to={'/my-orders/'+o.id} key={o.id}><span>{new Date(o.placedAt).toLocaleDateString()}<br/>{o.id.slice(0,8)}</span><strong>{o.status}</strong><span>{money(o.grandTotal)}</span></Link>)}
    {items?.length===0 && <p>No orders yet.</p>}
    {data && <div className="ch-banner-controls"><button disabled={page<=1} onClick={()=>setPage(page-1)}>Previous</button>
      <span>Page {page}</span><button disabled={page*data.pageSize>=data.totalItems} onClick={()=>setPage(page+1)}>Next</button></div>}</section></MainLayout>;
}
export function OrderDetail() {
  const {orderId}=useParams(); const {data,error,reload,setError}=useLoad<Order>('/orders/'+orderId);
  const tracking=useLoad<{trackingHistory:{status:string;timestamp:string}[]}>('/orders/'+orderId+'/track');
  const [busy,setBusy]=useState(false);
  useEffect(()=>{if(!data || ['Submitted','AwaitingValidation','StockConfirmed','AwaitingPayment'].includes(data.status)){const timer=setInterval(reload,4000);return()=>clearInterval(timer);}},[orderId,data?.status]);
  useEffect(()=>{if(data)void tracking.reload();},[data?.status]);
  return <MainLayout><section className="ch-container"><span className="ch-eyebrow">ORDER {orderId?.slice(0,8)}</span><h1>{data?.status || 'Your order'}</h1><Notice error={error}/>
    {data && <><p>{data.cancelReason}</p>{data.items.map((i,index)=><div className="ch-line" key={index}><span>{i.productName} × {i.quantity}</span><strong>{money(i.unitPrice*i.quantity)}</strong></div>)}
    <p>Discount {money(data.discountAmount)}</p><h2>Total {money(data.grandTotal)}</h2>
    <h2>Order tracking</h2>{tracking.data?.trackingHistory.map((entry,i)=><p key={i}>{entry.status} · {new Date(entry.timestamp).toLocaleString()}</p>)}
    {data.status==='AwaitingPayment' && <button className="ch-button" disabled={busy} onClick={async()=>{setBusy(true);try{const r=await request<{paymentUrl:string}>('/payments/vnpay/'+orderId+'/checkout','POST');window.location.assign(r.paymentUrl);}catch(e){setError((e as Error).message);setBusy(false);}}}>Pay with VNPay</button>}
    {['Submitted','AwaitingValidation'].includes(data.status) && <button disabled={busy} onClick={async()=>{setBusy(true);try{await request('/orders/'+orderId+'/cancel','POST',{reason:'Cancelled by customer'});await reload();}catch(e){setError((e as Error).message);}finally{setBusy(false);}}}>Cancel order</button>}
    <p><Link to="/my-orders">All orders →</Link></p></>}</section></MainLayout>;
}
