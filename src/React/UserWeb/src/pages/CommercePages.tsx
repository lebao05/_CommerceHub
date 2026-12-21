import { Fragment, useEffect, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { ChevronDown, ChevronLeft, ChevronRight, Maximize2, Minus, Plus, Search, ShieldCheck, SlidersHorizontal, TicketPercent, Trash2, Truck, X } from 'lucide-react';
import DOMPurify from 'dompurify';
import MainLayout from '../layouts/MainLayout';
import CustomerHubNav from '../components/CustomerHubNav';
import { gateway, request, money, productImage, type Product, type Cart, type Order, type Campaign } from '../services/commerce';
import { useAuthContext } from '../contexts/AuthContext';
import { reviewService, type OrderReview } from '../services/review.service';
import '../commerce.css';
import './Cart.css';
import './Catalog.css';
import './Home.css';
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
  const brands = useLoad<{id:string;name:string;description:string|null}[]>('/brands');
  const [dismissed, setDismissed] = useState<string[]>([]);
  const [bannerIndex,setBannerIndex] = useState(0);
  const banners = campaigns.data?.filter(c => c.kind === 'banner') || [];
  const hero = banners[bannerIndex % Math.max(banners.length,1)];
  const popup = campaigns.data?.find(c => c.kind === 'popup' && !dismissed.includes(c.id) && !sessionStorage.getItem('popup-' + c.id));
  const featuredCategories = [
    { title: 'OUTDOOR', search: 'mountain', image: 'https://images.unsplash.com/photo-1472396961693-142e6e269027?auto=format&fit=crop&w=900&q=85', position: 'center' },
    { title: 'TRAIL RUNNING', search: 'trail', image: 'https://images.unsplash.com/photo-1552674605-db6ffd4facb5?auto=format&fit=crop&w=900&q=85', position: 'center' },
    { title: 'ROAD RUNNING', search: 'runner', image: 'https://images.unsplash.com/photo-1461896836934-ffe607ba8211?auto=format&fit=crop&w=900&q=85', position: 'center' },
    { title: 'SPORTSTYLE', search: 'summit', image: 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85', position: 'center' },
  ];
  const popularBrandNames = ['Nike','Adidas','Salomon','The North Face','New Balance'];
  const popularBrands = popularBrandNames.map(name=>brands.data?.find(brand=>brand.name.toLowerCase()===name.toLowerCase())).filter((brand):brand is {id:string;name:string;description:string|null}=>!!brand);
  const close = () => { if (popup) { sessionStorage.setItem('popup-' + popup.id, '1'); setDismissed([...dismissed, popup.id]); } };
  useEffect(() => { const listener = (e: KeyboardEvent) => { if (e.key === 'Escape') close(); }; document.addEventListener('keydown', listener); return () => document.removeEventListener('keydown', listener); }, [popup]);
  return <MainLayout><div className="ch-masthead">BUILT FOR EVERYDAY.</div><section className="ch-hero"><div><span className="ch-eyebrow">THE EVERYDAY COLLECTION</span>
    <h1>{hero?.title || 'Go further.\nMake it yours.'}</h1><p>{hero?.description || 'Find your next essential. Explore the collection.'}</p>
    <a className="ch-button light" href={hero?.linkUrl || '/products'}>{hero?.linkLabel || 'Shop the collection'}</a>
    {banners.length>1 && <div className="ch-banner-controls"><button onClick={()=>setBannerIndex((bannerIndex+banners.length-1)%banners.length)}>Previous</button>
      <span>{bannerIndex+1} / {banners.length}</span><button onClick={()=>setBannerIndex((bannerIndex+1)%banners.length)}>Next</button></div>}</div>
    <div className="ch-hero-image"><img src={hero?.imageUrl || editorialHero} alt=""/></div></section>
    <section className="ch-featured-categories" aria-labelledby="ch-featured-categories-title">
      <h2 id="ch-featured-categories-title">DANH MỤC NỔI BẬT</h2>
      <div className="ch-featured-categories-grid">{featuredCategories.map(item=><Link key={item.title} to={'/products?search='+encodeURIComponent(item.search)} className="ch-featured-category" style={{backgroundImage:`linear-gradient(180deg,rgba(0,0,0,.32),transparent 40%),url("${item.image}")`,backgroundPosition:item.position}}>
        <span>{item.title}</span><span className="ch-featured-category-cta">Explore collection <ChevronRight size={16}/></span>
      </Link>)}</div>
    </section>
    <section className="ch-popular-brands" aria-labelledby="ch-popular-brands-title">
      <span className="ch-eyebrow">SHOP THE LABELS</span><h2 id="ch-popular-brands-title">Popular brands.</h2>
      {popularBrands.length>0?<div className="ch-popular-brand-list">{popularBrands.map(brand=><Link key={brand.id} to={'/products?brand='+brand.id}>{brand.name}</Link>)}</div>:<div className="ch-popular-brand-list" aria-label="Popular brands"><span>Nike</span><span>Adidas</span><span>Salomon</span><span>The North Face</span><span>New Balance</span></div>}
    </section>
    <section className="ch-container ch-top-selling"><span className="ch-eyebrow">CUSTOMER FAVOURITES</span><h2>Top selling products.</h2>
    <Notice error={catalog.error}/>{catalog.data ? <Products items={catalog.data.slice(0,12)}/> : !catalog.error && <p>Loading the collection…</p>}</section>
    {popup && <div className="ch-overlay"><section role="dialog" aria-modal="true" aria-label={popup.title} className="ch-popup">
      <button autoFocus aria-label="Close promotion" className="ch-close" onClick={close}>×</button>
      {popup.imageUrl && <img src={popup.imageUrl} alt=""/>}<h2>{popup.title}</h2><p>{popup.description}</p>
      {popup.linkUrl && <a className="ch-button" href={popup.linkUrl}>{popup.linkLabel || 'Explore'}</a>}</section></div>}
    </MainLayout>;
}
export function Catalog() {
  const {data,error} = useLoad<Product[]>('/catalog/products');
  const categories = useLoad<{id:string;parentId:string|null;name:string;isActive:boolean}[]>('/categories');
  const brands = useLoad<{id:string;name:string;description:string|null}[]>('/brands');
  const [params,setParams] = useSearchParams();
  const category = params.get('category') || '';
  const query = params.get('search') || '';
  const brandId = params.get('brand') || '';
  const minimumPrice = params.get('minPrice') || '';
  const maximumPrice = params.get('maxPrice') || '';
  const colorValueId = params.get('color') || '';
  const featuredOnly = params.get('featured') === 'true';
  const sortBy = params.get('sort') || 'featured';
  const [filtersVisible,setFiltersVisible] = useState(true);
  const [openFilters,setOpenFilters] = useState<Record<string,boolean>>({category:true,brand:true,price:true,offers:true});
  const selectedCategories = new Set<string>(category ? [category] : []);
  if (category) {
    let changed = true;
    while (changed) {
      changed = false;
      for (const c of categories.data || []) {
        if (c.isActive && c.parentId && selectedCategories.has(c.parentId) && !selectedCategories.has(c.id)) {
          selectedCategories.add(c.id);
          changed = true;
        }
      }
    }
  }
  const updateParam = (key: string, value: string) => {
    const next = new URLSearchParams(params);
    if (value) next.set(key, value); else next.delete(key);
    setParams(next, {replace: true});
  };
  const priceOf = (product:Product) => {
    const prices=product.variants.filter(variant=>variant.isActive).map(variant=>variant.price);
    return prices.length?Math.min(...prices):null;
  };
  const filtered = (data || []).filter(product=>{
    const price=priceOf(product);
    return product.name.toLowerCase().includes(query.toLowerCase()) &&
      (!category || product.categoryIds.some(id => selectedCategories.has(id))) &&
      (!brandId || product.brandId===brandId) &&
      (!colorValueId || product.options.some(option=>/color|colour|màu/i.test(option.name)&&
        option.values.some(value=>value.id===colorValueId)&&product.variants.some(variant=>variant.isActive&&variant.optionValueIds.includes(colorValueId)))) &&
      (!minimumPrice || (price!==null&&price>=Number(minimumPrice))) &&
      (!maximumPrice || (price!==null&&price<=Number(maximumPrice))) &&
      (!featuredOnly || product.isFeatured);
  }).sort((first,second)=>{
    const firstPrice=priceOf(first)??Number.MAX_SAFE_INTEGER;
    const secondPrice=priceOf(second)??Number.MAX_SAFE_INTEGER;
    if(sortBy==='price-low')return firstPrice-secondPrice;
    if(sortBy==='price-high')return secondPrice-firstPrice;
    if(sortBy==='featured')return Number(second.isFeatured)-Number(first.isFeatured);
    return first.name.localeCompare(second.name);
  });
  const activeCategory=categories.data?.find(item=>item.id===category);
  const categoryParent=activeCategory?.parentId
    ?categories.data?.find(item=>item.id===activeCategory.parentId):activeCategory;
  const colorOptions=Array.from(new Map((data||[]).flatMap(product=>product.options
    .filter(option=>/color|colour|màu/i.test(option.name)).flatMap(option=>option.values.map(value=>[value.id,value.value] as const)))).entries());
  const subcategories=categoryParent
    ?categories.data?.filter(item=>item.isActive&&item.parentId===categoryParent.id)||[]
    :categories.data?.filter(item=>item.isActive&&!item.parentId)||[];
  const title=activeCategory?.name||'All Products';
  const toggleFilter=(key:string)=>setOpenFilters(current=>({...current,[key]:!current[key]}));
  const clearFilters=()=>setParams(query?{search:query}:{},{replace:true});
  const group=(key:string,label:string,content:React.ReactNode)=><section className="ch-catalog-filter-group" key={key}>
    <button type="button" aria-expanded={!!openFilters[key]} onClick={()=>toggleFilter(key)}>
      {label}<ChevronDown size={17} className={openFilters[key]?'is-open':''}/>
    </button>{openFilters[key]&&<div className="ch-catalog-filter-options">{content}</div>}
  </section>;
  return <MainLayout><main className="ch-catalog-page">
    <div className="ch-catalog-heading"><div><span className="ch-eyebrow">THE COLLECTION</span>
      <h1>{title} <small>({filtered.length})</small></h1></div>
      <div className="ch-catalog-toolbar"><button type="button" onClick={()=>setFiltersVisible(value=>!value)}>
        {filtersVisible?'Hide filters':'Show filters'}<SlidersHorizontal size={17}/></button>
        <label>Sort by<select value={sortBy} onChange={event=>updateParam('sort',event.target.value)}>
          <option value="featured">Featured</option><option value="name">Name</option>
          <option value="price-low">Price: Low-High</option><option value="price-high">Price: High-Low</option>
        </select></label></div></div>
    <Notice error={error||categories.error||brands.error}/>
    <div className={'ch-catalog-layout '+(!filtersVisible?'filters-hidden':'')}>
      {filtersVisible&&<aside className="ch-catalog-sidebar" aria-label="Product filters">
        <section className="ch-catalog-category-list">
          {categoryParent&&<button type="button" className="ch-catalog-shop-all" onClick={()=>updateParam('category',categoryParent.id)}>Shop all {categoryParent.name}</button>}
          {subcategories.map(item=><button type="button" key={item.id}
            className={category===item.id?'is-active':''} onClick={()=>updateParam('category',item.id)}>{item.name}</button>)}
        </section>
        {group('brand','Brand',brands.data?.length?brands.data.map(brand=><label className="ch-catalog-check" key={brand.id}>
          <input type="checkbox" checked={brandId===brand.id} onChange={()=>updateParam('brand',brandId===brand.id?'':brand.id)}/>{brand.name}
        </label>):<span className="ch-catalog-muted">No brands available</span>)}
        {group('color','Colour',colorOptions.length?colorOptions.map(([id,name])=><label className="ch-catalog-check" key={id}>
          <input type="checkbox" checked={colorValueId===id} onChange={()=>updateParam('color',colorValueId===id?'':id)}/>{name}
        </label>):<span className="ch-catalog-muted">No colour options available</span>)}
        {group('price','Shop by price',<div className="ch-catalog-price-inputs">
          <label>Min<input type="number" min="0" value={minimumPrice} onChange={event=>updateParam('minPrice',event.target.value)} placeholder="0"/></label>
          <span>to</span><label>Max<input type="number" min="0" value={maximumPrice} onChange={event=>updateParam('maxPrice',event.target.value)} placeholder="No limit"/></label>
        </div>)}
        {group('offers','Product highlights',<label className="ch-catalog-check">
          <input type="checkbox" checked={featuredOnly} onChange={event=>updateParam('featured',event.target.checked?'true':'')}/>Featured products
        </label>)}
        <button type="button" className="ch-catalog-clear" onClick={clearFilters}>Clear filters</button>
      </aside>}
      <section className="ch-catalog-results" aria-live="polite">
        {!data&&!error&&<p className="ch-catalog-status">Loading products…</p>}
        {data&&filtered.length===0&&<div className="ch-catalog-status"><h2>No products found</h2><p>Try changing your search or filters.</p><button onClick={clearFilters}>Clear filters</button></div>}
        {data&&filtered.length>0&&<div className="ch-catalog-products">{filtered.map(product=>{
          const image=productImage(product);const price=priceOf(product);const brand=brands.data?.find(item=>item.id===product.brandId);
          return <Link className="ch-catalog-card" to={'/products/'+product.slug} key={product.id}>
            <div className="ch-catalog-card-image">{image?<img src={image} alt={product.name}/>:<span>COMMERCEHUB</span>}
              {product.isFeatured&&<span className="ch-catalog-badge">Featured</span>}</div>
            <div className="ch-catalog-card-copy">{brand&&<span className="ch-catalog-brand">{brand.name}</span>}
              <h2>{product.name}</h2><p>{product.categoryIds.map(id=>categories.data?.find(item=>item.id===id)?.name).filter(Boolean).join(' · ')}</p>
              <strong>{price===null?'Unavailable':money(price)}</strong></div>
          </Link>;
        })}</div>}
      </section>
    </div>
  </main></MainLayout>;
}
export function ProductDetail() {
  const {slug} = useParams(); const {data,error} = useLoad<Product[]>('/catalog/products');
  const categories=useLoad<{id:string;parentId:string|null;name:string;isActive:boolean}[]>('/categories');
  const brands=useLoad<{id:string;name:string;description:string|null}[]>('/brands');
  const [selected,setSelected] = useState<Record<string,string>>({});
  const [quantity,setQuantity] = useState(1);
  const [message,setMessage] = useState(''); const [busy,setBusy] = useState(false);
  const [activeImage,setActiveImage]=useState(0); const [zoomed,setZoomed]=useState(false);
  const [activeSection,setActiveSection]=useState('Description');
  const auth=useAuthContext(); const navigate=useNavigate();
  const p = data?.find(p=>p.slug === slug || p.id === slug);
  useEffect(()=>{
    if(!p)return;
    const first=p.variants.find(variant=>variant.isActive)??p.variants[0];
    const next:Record<string,string>={};
    for(const option of p.options){
      const value=option.values.find(item=>first?.optionValueIds.includes(item.id))??option.values[0];
      if(value)next[option.id]=value.id;
    }
    setSelected(next);setQuantity(1);setActiveImage(0);setMessage('');
  },[p?.id]);
  useEffect(()=>{
    if(!zoomed)return;
    const closeOnEscape=(event:KeyboardEvent)=>{if(event.key==='Escape')setZoomed(false);};
    window.addEventListener('keydown',closeOnEscape);
    return()=>window.removeEventListener('keydown',closeOnEscape);
  },[zoomed]);
  const variant=p?.variants.find(item=>item.isActive&&p.options.every(option=>
    selected[option.id]&&item.optionValueIds.includes(selected[option.id]))&&
    item.optionValueIds.length===p.options.length) ??
    (p?.options.length===0?p.variants.find(item=>item.isActive):undefined);
  const media=p?.media.filter(item=>item.mediaType==='Image')??[];
  const mediaUrl=(id:string)=>gateway+'/api/catalog/products/'+p?.id+'/media/'+id;
  const nameForValue=(id:string)=>p?.options.flatMap(option=>option.values)
    .find(value=>value.id===id)?.value??'';
  const canChoose=(optionId:string,valueId:string)=>{
    if(!p)return false;
    const next={...selected,[optionId]:valueId};
    return p.variants.some(item=>item.isActive&&p.options.every(option=>
      next[option.id]&&item.optionValueIds.includes(next[option.id]))&&
      item.optionValueIds.length===p.options.length);
  };
  const currentCategory=p&&categories.data?.find(category=>category.id===p.categoryIds[0]);
  const parentCategory=currentCategory?.parentId
    ?categories.data?.find(category=>category.id===currentCategory.parentId):undefined;
  const brand=p?.brandId?brands.data?.find(item=>item.id===p.brandId):undefined;
  const related=(data??[]).filter(item=>item.id!==p?.id&&
    item.categoryIds.some(id=>p?.categoryIds.includes(id))).slice(0,6);
  const addToCart=async(buyNow=false)=>{
    if(!p||!variant||!Number.isInteger(quantity)||quantity<1)return;
    if(!auth.user){auth.login();return;}
    setBusy(true);setMessage('');
    try{
      await request('/cart/items','POST',{variantId:variant.id,quantity});
      if(buyNow)navigate('/checkout?items='+encodeURIComponent(variant.id));
      else setMessage('Added to your cart.');
    }catch(cause){setMessage((cause as Error).message);}
    finally{setBusy(false);}
  };
  return <MainLayout><section className="ch-product-page">
    <nav className="ch-product-breadcrumb" aria-label="Breadcrumb"><Link to="/">Home</Link><span>/</span>
      <Link to={currentCategory?'/products?category='+currentCategory.id:'/products'}>{parentCategory?.name??currentCategory?.name??'Collection'}</Link>
      {parentCategory&&<><span>/</span><Link to={'/products?category='+currentCategory!.id}>{currentCategory!.name}</Link></>}
      <span>/</span><span aria-current="page">{p?.name??'Product'}</span></nav>
    <Notice error={error||categories.error}/>
    {p?<><div className="ch-product-layout">
      <section className="ch-product-gallery" aria-label="Product images">
        <div className="ch-product-thumbnails">{media.map((image,index)=><button key={image.id}
          className={index===activeImage?'is-active':''} onClick={()=>setActiveImage(index)}
          aria-label={'View product image '+(index+1)} aria-pressed={index===activeImage}>
          <img src={mediaUrl(image.id)} alt=""/></button>)}</div>
        <div className="ch-product-main-image">
          {media.length>0?<img src={mediaUrl(media[Math.min(activeImage,media.length-1)].id)} alt={p.name}
            onClick={()=>setZoomed(true)}/>:<div className="ch-product-image-placeholder">COMMERCEHUB</div>}
          {media.length>1&&<><button className="ch-gallery-arrow previous" aria-label="Previous image"
            onClick={()=>setActiveImage((activeImage+media.length-1)%media.length)}><ChevronLeft/></button>
            <button className="ch-gallery-arrow next" aria-label="Next image"
              onClick={()=>setActiveImage((activeImage+1)%media.length)}><ChevronRight/></button></>}
          {media.length>0&&<button className="ch-gallery-zoom" aria-label="Enlarge product image"
            onClick={()=>setZoomed(true)}><Maximize2 size={18}/></button>}
          {media.length>1&&<span className="ch-gallery-count">{activeImage+1} / {media.length}</span>}
        </div>
    </section>
      <section className="ch-product-information">
        <div className="ch-product-meta">{brand?.name&&<span>{brand.name}</span>}</div>
        <h1>{p.name}</h1>
        <div className="ch-product-price">{variant?money(variant.price):'Currently unavailable'}</div>
        <div className="ch-product-promo"><span aria-hidden="true">%</span>
          <div><strong>Promotions</strong><p>Available offers are checked when you place your order.</p></div>
          <span aria-hidden="true">›</span></div>
        {p.options.map(option=><section className="ch-option-section" key={option.id}>
          <div className="ch-option-title"><strong>{option.name}</strong>
            <span>{nameForValue(selected[option.id]??'')}</span></div>
          <div className={/color|colour|màu/i.test(option.name)?'ch-option-values is-colors':'ch-option-values'}>
            {option.values.map(value=>{
              const chosen=selected[option.id]===value.id;const available=canChoose(option.id,value.id);
              const colors:Record<string,string>={black:'#242424',white:'#f4f4f2',olive:'#71775a',sand:'#c9b99c',
                clay:'#a26b55',blue:'#465d78',navy:'#253147',red:'#aa3630',grey:'#8b8b87',gray:'#8b8b87'};
              const swatch=colors[value.value.trim().toLowerCase()]??'#e8e8e6';
              return <button key={value.id} className={(chosen?'is-selected ':'')+(!available?'is-unavailable ':'')+
                (/color|colour|màu/i.test(option.name)?'ch-color-swatch':'')}
                disabled={!available} aria-pressed={chosen} title={value.value}
                onClick={()=>setSelected(current=>({...current,[option.id]:value.id}))}>
                {/color|colour|màu/i.test(option.name)?<span style={{backgroundColor:swatch}}/>:value.value}
              </button>;
            })}
          </div>
        </section>)}
        {!p.options.length&&<div className="ch-option-section"><div className="ch-option-title"><strong>Variant</strong><span>Standard</span></div></div>}
        <div className="ch-product-quantity"><strong>Quantity</strong><div className="ch-product-stepper">
          <button aria-label="Decrease quantity" disabled={quantity<=1} onClick={()=>setQuantity(value=>Math.max(1,value-1))}><Minus size={16}/></button>
          <span>{quantity}</span>
          <button aria-label="Increase quantity" onClick={()=>setQuantity(value=>value+1)}><Plus size={16}/></button>
        </div></div>
        <div className="ch-product-buy-actions">
          <button className="ch-add-to-cart" disabled={!variant||busy} onClick={()=>void addToCart()}>
            {busy?'Adding…':'Add to cart'}</button>
          <button className="ch-buy-now" disabled={!variant||busy} onClick={()=>void addToCart(true)}>Buy now</button>
        </div>
        <p className="ch-product-feedback" role="status">{message}</p>
        {message==='Added to your cart.'&&<Link className="ch-view-cart" to="/cart">View cart →</Link>}
        <div className="ch-product-promises"><span><Truck size={17}/> Shipping details at checkout</span>
          <span><ShieldCheck size={17}/> Secure VNPay checkout</span></div>
      </section>
    </div>
    <section className="ch-product-lower">
      <nav className="ch-product-tabs" aria-label="Product information">
        {['Description','Product information','Similar products'].map(name=><button key={name}
          className={activeSection===name?'is-active':''} onClick={()=>{
            setActiveSection(name);
            document.getElementById(name==='Similar products'?'similar-products':'product-details')?.scrollIntoView({behavior:'smooth',block:'start'});
          }}>{name}</button>)}
      </nav>
      <section className="ch-product-description" id="product-details">
        <h2>{activeSection==='Product information'?'Product information':'Product description'}</h2>
        <div className="ch-rich-description" dangerouslySetInnerHTML={{
          __html: DOMPurify.sanitize(p.description || '<p>Product information will be added soon.</p>', {
            ALLOWED_TAGS: ['p', 'br', 'h2', 'h3', 'strong', 'b', 'em', 'i', 'u', 'ul', 'ol', 'li', 'blockquote', 'a'],
            ALLOWED_ATTR: ['href', 'target', 'rel'],
          }),
        }} />
        {activeSection==='Product information'&&<dl><dt>Brand</dt><dd>{brand?.name??'—'}</dd>
          <dt>Category</dt><dd>{currentCategory?.name??'—'}</dd>
          {p.options.map(option=><Fragment key={option.id}><dt>{option.name}</dt>
            <dd>{option.values.map(value=>value.value).join(', ')}</dd></Fragment>)}</dl>}
      </section>
      <ProductReviews productId={p.id} productName={p.name} />
      {related.length>0&&<section className="ch-related-products" id="similar-products"><h2>Similar products</h2>
        <div>{related.map(item=><Link to={'/products/'+item.slug} key={item.id}>
          <span>{productImage(item)?<img src={productImage(item)} alt=""/>:<span>COMMERCEHUB</span>}</span>
          <strong>{item.name}</strong><b>{item.variants.length?money(Math.min(...item.variants.map(value=>value.price))):'Unavailable'}</b>
        </Link>)}</div>
      </section>}
    </section>
    </>:!error&&<div className="ch-product-loading">{data?'Product unavailable.':'Loading product…'}</div>}
    {zoomed&&media.length>0&&<div className="ch-product-zoom" role="dialog" aria-modal="true" aria-label="Product image">
      <button aria-label="Close enlarged image" onClick={()=>setZoomed(false)}><X/></button>
      <img src={mediaUrl(media[Math.min(activeImage,media.length-1)].id)} alt={p?.name??'Product'}/></div>}
  </section></MainLayout>;
}

type ReviewOrderItem = { id: string; productId: string; productName: string };
type ReviewOrderSummary = { id: string; status: string };
type ReviewOrderDetail = { id: string; status: string; items: { id: string; productId: string; productName: string }[] };

function ProductReviews({ productId, productName }: { productId?: string; productName: string }) {
  const auth = useAuthContext();
  const [result, setResult] = useState<{ totalCount: number; averageRating: number | null; items: OrderReview[] }>();
  const [reviewsPage, setReviewsPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [filter, setFilter] = useState<'all' | 'comment' | 'media' | 1 | 2 | 3 | 4 | 5>('all');
  const [writeOpen, setWriteOpen] = useState(false);
  const [editingReview, setEditingReview] = useState<OrderReview | null>(null);
  const [myReviewIds, setMyReviewIds] = useState<Set<string>>(new Set());
  const [eligibleItems, setEligibleItems] = useState<ReviewOrderItem[]>([]);
  const [selectedOrderItem, setSelectedOrderItem] = useState('');
  const [rating, setRating] = useState(5);
  const [content, setContent] = useState('');
  const [files, setFiles] = useState<File[]>([]);
  const [saving, setSaving] = useState(false);
  const [notice, setNotice] = useState('');

  const reload = async () => {
    if (!productId) { setLoading(false); return; }
    setLoading(true); setError('');
    try { setReviewsPage(1); setResult(await reviewService.getProductReviews(productId, 1, 50)); }
    catch (cause) { setError((cause as Error).message || 'Unable to load reviews.'); }
    finally { setLoading(false); }
  };

  const loadMore = async () => {
    if (!productId) return;
    const nextPage = reviewsPage + 1;
    try {
      const next = await reviewService.getProductReviews(productId, nextPage, 50);
      setResult(current => current ? { ...next, items: [...current.items, ...next.items] } : next);
      setReviewsPage(nextPage);
    } catch (cause) { setError((cause as Error).message || 'Unable to load more reviews.'); }
  };
  useEffect(() => { void reload(); }, [productId]);
  useEffect(() => {
    if (!auth.user || !productId) { setMyReviewIds(new Set()); return; }
    void reviewService.getMyReviews().then(mine => setMyReviewIds(new Set(mine.items.map(item => item.id))))
      .catch(() => setMyReviewIds(new Set()));
  }, [auth.user, productId]);

  const openReviewForm = async () => {
    if (!auth.user) { auth.login(); return; }
    setWriteOpen(true); setNotice('Checking completed purchases…');
    try {
      const page = await request<{ items: ReviewOrderSummary[] }>('/orders?page=1&pageSize=50&status=Completed');
      const details = await Promise.all(page.items.map(order => request<ReviewOrderDetail>('/orders/' + order.id)));
      const mine = await reviewService.getMyReviews();
      const reviewed = new Set(mine.items.map(item => item.orderItemId));
      const eligible = details.flatMap(order => order.status === 'Completed' ? order.items
        .filter(item => item.productId === productId && !reviewed.has(item.id))
        .map(item => ({ id: item.id, productId: item.productId, productName: item.productName })) : []);
      setEligibleItems(eligible);
      setSelectedOrderItem(eligible[0]?.id ?? '');
      setNotice(eligible.length ? '' : 'A review can be submitted after this product is in a completed order.');
    } catch (cause) { setNotice((cause as Error).message || 'Unable to check your completed purchases.'); }
  };

  const submitReview = async (event: React.FormEvent) => {
    event.preventDefault();
    if (!editingReview && !selectedOrderItem) return;
    setSaving(true); setNotice('');
    try {
      if (editingReview) {
        await reviewService.updateReview(editingReview.id, rating, content);
        setNotice('Your review has been updated.');
      } else {
        await reviewService.createReview(selectedOrderItem, rating, content, files);
        setNotice('Your review has been submitted.');
      }
      setWriteOpen(false); setEditingReview(null); setContent(''); setFiles([]);
      await reload();
      const mine = await reviewService.getMyReviews();
      setMyReviewIds(new Set(mine.items.map(item => item.id)));
    } catch (cause) { setNotice((cause as Error).message || 'Unable to submit this review.'); }
    finally { setSaving(false); }
  };

  const editReview = (review: OrderReview) => {
    setEditingReview(review); setRating(review.rating); setContent(review.content); setWriteOpen(true); setNotice('');
  };

  const removeReview = async (reviewId: string) => {
    if (!window.confirm('Delete this review and its attached media?')) return;
    setNotice('');
    try {
      await reviewService.deleteReview(reviewId);
      setNotice('Your review has been deleted.');
      await reload();
      const mine = await reviewService.getMyReviews();
      setMyReviewIds(new Set(mine.items.map(item => item.id)));
    } catch (cause) { setNotice((cause as Error).message || 'Unable to delete this review.'); }
  };

  const reviews = result?.items ?? [];
  const filtered = reviews.filter(review => filter === 'all' || filter === 'comment' ?
    (filter === 'all' || !!review.content.trim()) : filter === 'media' ? review.media.length > 0 : review.rating === filter);
  const counts = [5, 4, 3, 2, 1].map(stars => reviews.filter(item => item.rating === stars).length);
  const average = result?.averageRating ?? 0;
  return <section className="ch-reviews" aria-labelledby="ch-reviews-title">
    <div className="ch-reviews-heading"><div><span className="ch-eyebrow">FROM OUR COMMUNITY</span><h2 id="ch-reviews-title">Product ratings</h2></div>
      <button className="ch-reviews-write" onClick={() => void openReviewForm()}>Write a review</button></div>
    <div className="ch-reviews-summary"><div className="ch-reviews-score"><strong>{average.toFixed(1)}</strong><span>out of 5</span><div aria-label={`${average.toFixed(1)} out of 5 stars`}>{[1,2,3,4,5].map(star=><span key={star} className={star <= Math.round(average) ? 'is-filled' : ''}>★</span>)}</div>
      <small>{result?.totalCount ?? 0} verified {result?.totalCount === 1 ? 'review' : 'reviews'}</small></div>
      <div className="ch-reviews-filters"><button className={filter==='all'?'is-active':''} onClick={()=>setFilter('all')}>All ({result?.totalCount ?? 0})</button>
        {[5,4,3,2,1].map((stars,index)=><button key={stars} className={filter===stars?'is-active':''} onClick={()=>setFilter(stars as 1|2|3|4|5)}>{stars} Star ({counts[index]})</button>)}
        <button className={filter==='comment'?'is-active':''} onClick={()=>setFilter('comment')}>With Comments ({reviews.filter(item=>item.content.trim()).length})</button>
        <button className={filter==='media'?'is-active':''} onClick={()=>setFilter('media')}>With Media ({reviews.filter(item=>item.media.length).length})</button></div></div>
    {writeOpen&&<form className="ch-review-form" onSubmit={event=>void submitReview(event)}>
      <div className="ch-review-form-title"><h3>{editingReview?'Edit your review':'Your review for '+productName}</h3><button type="button" onClick={()=>{setWriteOpen(false);setEditingReview(null);}} aria-label="Close review form">×</button></div>
      {!editingReview&&eligibleItems.length>0&&<label>Completed purchase<select value={selectedOrderItem} onChange={event=>setSelectedOrderItem(event.target.value)}>
        {eligibleItems.map(item=><option key={item.id} value={item.id}>{item.productName}</option>)}</select></label>}
      <label>Rating <span className="ch-review-star-picker">{[1,2,3,4,5].map(value=><button type="button" key={value} aria-label={`${value} stars`} aria-pressed={value===rating} onClick={()=>setRating(value)}>{value<=rating?'★':'☆'}</button>)}</span></label>
      <label>Your comments<textarea required maxLength={5000} value={content} onChange={event=>setContent(event.target.value)} placeholder="Share your experience with this product"/></label>
      {!editingReview&&<label>Photos or video<input type="file" accept="image/jpeg,image/png,image/webp,image/gif,video/mp4,video/webm,video/quicktime" multiple onChange={event=>setFiles(Array.from(event.target.files ?? []))}/><small>Up to 5 images (10 MB each) and 1 video (100 MB).</small></label>}
      <p role="status">{notice}</p><button className="ch-reviews-write" type="submit" disabled={saving||(!editingReview&&eligibleItems.length===0)||!content.trim()}>{saving?'Saving…':editingReview?'Save changes':'Submit review'}</button></form>}
    {!writeOpen&&notice&&<p className="ch-review-notice" role="status">{notice}</p>}
    {error&&<p className="ch-error" role="alert">{error}</p>}
    {loading?<p className="ch-review-empty">Loading customer reviews…</p>:filtered.length?<div className="ch-review-list">{filtered.map(review=><article className="ch-review-card" key={review.id}>
      <div className="ch-review-avatar" aria-hidden="true">✓</div><div className="ch-review-body"><div className="ch-review-author">Verified customer <span>Verified purchase</span></div>
        <div className="ch-review-stars" aria-label={`${review.rating} out of 5 stars`}>{[1,2,3,4,5].map(star=><span key={star} className={star<=review.rating?'is-filled':''}>★</span>)}</div>
        <p className="ch-review-date">{new Date(review.createdAt).toLocaleString()}</p><p className="ch-review-content">{review.content}</p>
        {review.media.length>0&&<div className="ch-review-media">{review.media.map(media=>media.mediaType==='Image'
          ?<a key={media.id} href={reviewService.mediaUrl(media)} target="_blank" rel="noreferrer"><img src={reviewService.mediaUrl(media)} alt={media.fileName}/></a>
          :<video key={media.id} controls preload="metadata"><source src={reviewService.mediaUrl(media)} type={media.contentType}/></video>)}</div>}
        {myReviewIds.has(review.id)&&<div className="ch-review-actions"><button onClick={()=>editReview(review)}>Edit review</button><button onClick={()=>void removeReview(review.id)}>Delete review</button></div>}
      </div></article>)}{result&&result.items.length<result.totalCount&&<button className="ch-review-more" onClick={()=>void loadMore()}>Show more reviews</button>}</div>:<p className="ch-review-empty">{result?.totalCount ? 'No reviews match this filter.' : 'No reviews yet. Be the first verified customer to share your experience.'}</p>}
  </section>;
}

export function Cart() {
  const {data,error,reload,setError}=useLoad<Cart>('/cart'); const [busy,setBusy]=useState(false);
  const catalog=useLoad<Product[]>('/catalog/products');
  const [selected,setSelected]=useState<string[]|null>(null);
  const navigate=useNavigate();
  useEffect(()=>{if(data && selected===null)setSelected(data.items.map(item=>item.variantId));},[data,selected]);
  const selectedIds=selected||[];
  const allSelected=!!data?.items.length && data.items.every(item=>selectedIds.includes(item.variantId));
  const selectedItems=data?.items.filter(item=>selectedIds.includes(item.variantId))||[];
  const selectedSubtotal=selectedItems.some(item=>item.subtotal===null)?null:
    selectedItems.reduce((sum,item)=>sum+(item.subtotal??0),0);
  const toggleItem=(id:string)=>setSelected(selectedIds.includes(id)
    ? selectedIds.filter(value=>value!==id) : [...selectedIds,id]);
  const removeItems=async(ids:string[])=>{
    if(!ids.length)return;
    setBusy(true);setError('');
    try {
      await Promise.all(ids.map(id=>request('/cart/items/'+id,'DELETE')));
      setSelected(selectedIds.filter(id=>!ids.includes(id)));
      await reload();
    } catch(e) {setError((e as Error).message);await reload();}
    finally {setBusy(false);}
  };
  const changeQuantity = async (variantId: string, quantity: number) => {
    setBusy(true);
    try { await request('/cart/items/'+variantId+'/quantity','POST',{quantity}); await reload(); }
    catch(e) { setError((e as Error).message); }
    finally { setBusy(false); }
  };
  return <MainLayout><section className="ch-cart-page">
    <div className="ch-cart-heading"><span className="ch-eyebrow">YOUR ORDER</span><h1>Shopping cart</h1>
      {data&&<p>{data.items.length} {data.items.length===1?'item':'items'} in your cart</p>}</div>
    <Notice error={error}/>
    {!data&&!error&&<div className="ch-cart-loading">Loading your cart…</div>}
    {data&&(!data.items.length?<div className="ch-cart-empty"><div className="ch-cart-empty-mark">CH.</div>
      <h2>Your cart is empty</h2><p>Explore the collection and find something for your next adventure.</p>
      <Link className="ch-button" to="/products">Shop the collection</Link></div>
      :<><div className="ch-cart-table">
        <div className="ch-cart-columns"><label className="ch-cart-select"><input type="checkbox" checked={allSelected}
          onChange={()=>setSelected(allSelected?[]:data.items.map(item=>item.variantId))}/><span>Product</span></label>
          <span>Unit price</span><span>Quantity</span><span>Total price</span><span>Actions</span></div>
        <div className="ch-cart-products">{data.items.map(item=><article className="ch-cart-row" key={item.variantId}>
          <div className="ch-cart-product">
            <input type="checkbox" aria-label={'Select '+item.productName} checked={selectedIds.includes(item.variantId)}
              onChange={()=>toggleItem(item.variantId)}/>
            <Link className="ch-cart-thumb" to={'/products/'+item.productId}>{catalog.data?.find(product=>product.id===item.productId)
              ? <img src={productImage(catalog.data.find(product=>product.id===item.productId)!)} alt=""/>
              : <span>CH.</span>}</Link>
            <div className="ch-cart-product-info"><Link to={'/products/'+item.productId}>{item.productName||'Unavailable product'}</Link>
              <p>{item.options.length?item.options.map(option=>option.name+': '+option.value).join(' · '):'Standard variant'}</p>
              {!item.isAvailable&&<p className="ch-cart-unavailable">This quantity is currently unavailable.</p>}
            </div>
          </div>
          <div className="ch-cart-unit" data-label="Unit price">{money(item.unitPrice)}</div>
          <div className="ch-cart-quantity" data-label="Quantity">
            <div className="ch-quantity-control"><button aria-label="Decrease quantity" disabled={busy||item.quantity<=1}
              onClick={()=>void changeQuantity(item.variantId,item.quantity-1)}>−</button>
              <span>{item.quantity}</span><button aria-label="Increase quantity" disabled={busy||!item.isAvailable}
              onClick={()=>void changeQuantity(item.variantId,item.quantity+1)}>+</button></div>
          </div>
          <strong className="ch-cart-line-total" data-label="Total price">{item.subtotal!=null?money(item.subtotal):'Unavailable'}</strong>
          <div className="ch-cart-actions"><button disabled={busy} onClick={()=>void removeItems([item.variantId])}>Remove</button></div>
        </article>)}</div>
        <div className="ch-cart-voucher"><span className="ch-voucher-icon">%</span>
          <div><strong>Promotion code</strong><p>Enter a voucher at checkout to check eligibility.</p></div>
          <button onClick={()=>navigate('/checkout'+(selectedIds.length?'?items='+selectedIds.join(','):''))}
            disabled={!selectedIds.length}>Enter at checkout <span aria-hidden="true">→</span></button></div>
      </div>
      <div className="ch-cart-summary">
        <label className="ch-cart-select"><input type="checkbox" checked={allSelected} onChange={()=>
          setSelected(allSelected?[]:data.items.map(item=>item.variantId))}/><span>Select all ({data.items.length})</span></label>
        <button className="ch-cart-remove-selected" disabled={busy||!selectedIds.length} onClick={()=>void removeItems(selectedIds)}>Remove selected</button>
        <div className="ch-cart-summary-total"><span>Total ({selectedItems.length} {selectedItems.length===1?'item':'items'})</span>
          <strong>{selectedSubtotal===null?'Unavailable':money(selectedSubtotal)}</strong></div>
        <button className="ch-cart-checkout" disabled={busy||!selectedItems.length||selectedItems.some(item=>!item.isAvailable)}
          onClick={()=>navigate('/checkout?items='+selectedIds.join(','))}>Checkout</button>
      </div></>)}
  </section></MainLayout>;
}
export function Checkout() {
  const cart=useLoad<Cart>('/cart'); const [error,setError]=useState(''); const [busy,setBusy]=useState(false);
  const catalog=useLoad<Product[]>('/catalog/products');
  const navigate=useNavigate(); const [key]=useState(()=>crypto.randomUUID());
  const [params]=useSearchParams();
  const requestedIds=params.get('items')?.split(',').filter(Boolean);
  const checkoutItems=cart.data?.items.filter(item=>!requestedIds||requestedIds.includes(item.variantId))||[];
  const offers=useLoad<{id:string;name:string;code:string;discountType:string;discountValue:number;minimumOrderAmount:number|null;maximumDiscountAmount:number|null;startAt:string;endAt:string;categoryIds:string[];productIds:string[]}[]>('/promotions/available');
  const [voucherOpen,setVoucherOpen]=useState(false);const [voucherInput,setVoucherInput]=useState(()=>params.get('coupon')?.toUpperCase()||'');
  const [couponCode,setCouponCode]=useState(()=>params.get('coupon')?.toUpperCase()||'');const [voucherMessage,setVoucherMessage]=useState(()=>params.has('coupon')?'Voucher added. Eligibility is confirmed when you place the order.':'');
  const subtotal=checkoutItems.reduce((sum,item)=>sum+(item.subtotal??0),0);
  const selectedOffer=offers.data?.find(offer=>offer.code.toUpperCase()===couponCode);
  const offerEligibleSubtotal=selectedOffer?checkoutItems.filter(item=>{
    const product=catalog.data?.find(value=>value.id===item.productId);
    const matchesProduct=!selectedOffer.productIds.length||selectedOffer.productIds.includes(item.productId);
    const matchesCategory=!selectedOffer.categoryIds.length||!!product?.categoryIds.some(id=>selectedOffer.categoryIds.includes(id));
    return matchesProduct&&matchesCategory;
  }).reduce((sum,item)=>sum+(item.subtotal??0),0):0;
  const estimatedDiscount=selectedOffer&&subtotal>=(selectedOffer.minimumOrderAmount??0)
    ?Math.floor(Math.min(selectedOffer.discountType==='percentage'
      ?offerEligibleSubtotal*selectedOffer.discountValue/100:selectedOffer.discountValue,
      offerEligibleSubtotal,selectedOffer.maximumDiscountAmount??Number.MAX_SAFE_INTEGER)):0;
  const removeItem=async(variantId:string)=>{
    setBusy(true);setError('');
    try{await request('/cart/items/'+variantId,'DELETE');await cart.reload();}
    catch(cause){setError((cause as Error).message);}
    finally{setBusy(false);}
  };
  const changeCheckoutQuantity=async(variantId:string,quantity:number)=>{
    setBusy(true);setError('');
    try{await request('/cart/items/'+variantId+'/quantity','POST',{quantity});await cart.reload();}
    catch(cause){setError((cause as Error).message);}
    finally{setBusy(false);}
  };
  const applyCode=(code:string)=>{
    const normalized=code.trim().toUpperCase();
    if(!normalized){setVoucherMessage('Enter a promotion code or choose an offer.');return;}
    setCouponCode(normalized);setVoucherInput(normalized);
    setVoucherMessage('Code selected. Eligibility and discount are confirmed when you place the order.');
    setVoucherOpen(false);
  };
  return <MainLayout><section className="ch-container ch-checkout-page"><h1>Checkout.</h1><Notice error={error || cart.error}/>
    {checkoutItems.length ? <form className="ch-form" onSubmit={async e=>{e.preventDefault();setBusy(true);setError('');
      const f=new FormData(e.currentTarget);
      try {const order=await request<Order>('/orders','POST',{items:checkoutItems.map(i=>({productId:i.productId,variantId:i.variantId,quantity:i.quantity})),
        shippingAddress:{recipientName:f.get('name'),street:f.get('street'),city:f.get('city'),country:'VN',phone:f.get('phone')},
        paymentMethod:'vnpay',customerPhone:f.get('phone'),couponCode:couponCode || null,idempotencyKey:key});
        await Promise.allSettled(checkoutItems.map(i=>request('/cart/items/'+i.variantId,'DELETE')));
        navigate('/my-orders/'+order.id);
      }catch(e){setError((e as Error).message);}finally{setBusy(false);}}}>
      <div className="ch-checkout-review"><h2>Items in this order</h2>{checkoutItems.map(item=><div className="ch-checkout-item" key={item.variantId}>
        <div className="ch-checkout-item-copy"><span>{item.productName}</span>
          {item.options.length>0&&<small>{item.options.map(option=>option.value).join(' / ')}</small>}</div>
        <span className="ch-checkout-unit-price">{money(item.unitPrice)}</span>
        <div className="ch-checkout-quantity" aria-label={'Quantity for '+item.productName}>
          <button type="button" aria-label="Decrease quantity" disabled={busy||item.quantity<=1}
            onClick={()=>void changeCheckoutQuantity(item.variantId,item.quantity-1)}>−</button>
          <span aria-live="polite">{item.quantity}</span>
          <button type="button" aria-label="Increase quantity" disabled={busy||!item.isAvailable}
            onClick={()=>void changeCheckoutQuantity(item.variantId,item.quantity+1)}>+</button>
        </div>
        <strong>{item.subtotal===null?'Unavailable':money(item.subtotal)}</strong>
        <button type="button" className="ch-checkout-remove" disabled={busy} onClick={()=>void removeItem(item.variantId)} aria-label={'Remove '+item.productName+' from checkout'}><Trash2 size={16}/>Remove</button>
      </div>)}
        <strong className="ch-checkout-review-total">Subtotal {money(subtotal)}</strong></div>
      <div className="ch-checkout-voucher"><div><TicketPercent size={19}/><div><strong>Promotion code</strong>
        <span>{couponCode?`Selected code ${couponCode}`:'Enter a code or choose an available offer'}</span></div></div>
        <button type="button" onClick={()=>{setVoucherInput(couponCode);setVoucherMessage('');setVoucherOpen(true);}}>Choose or enter code</button></div>
      {couponCode&&<button type="button" className="ch-checkout-clear-voucher" onClick={()=>{setCouponCode('');setVoucherInput('');setVoucherMessage('Promotion code removed.');}}>Remove selected code</button>}
      {voucherMessage&&<p className="ch-checkout-voucher-message" role="status">{voucherMessage}</p>}
      <div className="ch-checkout-totals" aria-label="Order total">
        <div><span>Merchandise subtotal</span><strong>{money(subtotal)}</strong></div>
        <div><span>Promotion discount{couponCode?' (estimate)':''}</span><strong className="ch-checkout-discount">{couponCode&&!selectedOffer?'Pending':`−${money(estimatedDiscount)}`}</strong></div>
        <div className="ch-checkout-grand-total"><span>Estimated total</span><strong>{money(Math.max(0,subtotal-estimatedDiscount))}</strong></div>
        {couponCode&&<p>Promotion eligibility and final discount are confirmed by the order service.</p>}
      </div>
      <h2>Delivery details</h2>{[['name','Full name'],['phone','Phone number'],['street','Street address'],['city','City']].map(([name,label])=><label key={name}>{label}<input name={name} required/></label>)}
      <h2>Pay with VNPay</h2><p>Your discount and stock are validated before payment becomes available.</p>
      <button className="ch-button" disabled={busy || checkoutItems.some(i=>!i.isAvailable)}>{busy?'Creating order…':'Place order'}</button></form> : !cart.error && <p>Your cart has no items selected for checkout. <Link to="/cart">Return to cart</Link></p>}</section>
    {voucherOpen&&<div className="ch-overlay" onMouseDown={event=>{if(event.target===event.currentTarget)setVoucherOpen(false);}}>
      <section className="ch-voucher-dialog" role="dialog" aria-modal="true" aria-labelledby="ch-voucher-title">
        <header><h2 id="ch-voucher-title">Choose a promotion</h2><button type="button" className="ch-close" aria-label="Close promotion chooser" onClick={()=>setVoucherOpen(false)}>×</button></header>
        <div className="ch-voucher-code-entry"><label htmlFor="checkout-voucher-code">Enter promotion code</label>
          <input id="checkout-voucher-code" value={voucherInput} onChange={event=>setVoucherInput(event.target.value.toUpperCase())}
            onKeyDown={event=>{if(event.key==='Enter'){event.preventDefault();applyCode(voucherInput);}}} placeholder="e.g. SAVE10" maxLength={64}/>
          <button type="button" className="ch-button" onClick={()=>applyCode(voucherInput)}>Apply</button></div>
        {voucherMessage&&!couponCode&&<p className="ch-checkout-voucher-message" role="status">{voucherMessage}</p>}
        <div className="ch-voucher-offers"><h3>Available offers</h3>
          {offers.error?<p role="alert">Could not load offers. You can still enter a code above.</p>:
            !offers.data?<p>Loading offers…</p>:offers.data.length===0?<p>No promotion codes are available right now.</p>:
              offers.data.map(offer=><article className="ch-voucher-offer" key={offer.id}>
                <div className="ch-voucher-offer-badge"><TicketPercent size={22}/><strong>{offer.discountType==='percentage'?`${offer.discountValue}% off`:money(offer.discountValue)}</strong></div>
                <div className="ch-voucher-offer-copy"><strong>{offer.name}</strong><span>Code <b>{offer.code}</b></span>
                  {offer.minimumOrderAmount!==null&&<small>Minimum order {money(offer.minimumOrderAmount)}</small>}
                  {(offer.categoryIds.length>0||offer.productIds.length>0)&&<small>Applies to eligible products only</small>}
                  {offer.maximumDiscountAmount!==null&&offer.discountType==='percentage'&&<small>Maximum discount {money(offer.maximumDiscountAmount)}</small>}
                  <small>Expires {new Date(offer.endAt).toLocaleDateString()}</small></div>
                <button type="button" onClick={()=>applyCode(offer.code)}>{couponCode===offer.code?'Selected':'Select'}</button>
              </article>)}
        </div>
        <footer><span>Offer eligibility and final discount are checked when the order is submitted.</span>
          <button type="button" onClick={()=>setVoucherOpen(false)}>Done</button></footer>
      </section></div>}
    </MainLayout>;
}
export function Orders() {
  const [page,setPage]=useState(1);
  const [tab,setTab]=useState('All');
  const [search,setSearch]=useState('');
  const [details,setDetails]=useState<Order[]>([]);
  const [detailsLoading,setDetailsLoading]=useState(false);
  const [detailsError,setDetailsError]=useState('');
  const [paying,setPaying]=useState('');
  const navigate=useNavigate();
  const {data,error}=useLoad<{items:{id:string;status:string;grandTotal:number;itemCount:number;placedAt:string}[];totalItems:number;pageSize:number}>('/orders?page='+page+'&pageSize=10');
  const catalog=useLoad<Product[]>('/catalog/products');

  useEffect(()=>{
    let current=true;
    if(!data?.items.length){setDetails([]);setDetailsLoading(false);return;}
    setDetailsLoading(true);setDetailsError('');
    Promise.all(data.items.map(order=>request<Order>('/orders/'+order.id)))
      .then(items=>{if(current)setDetails(items);})
      .catch(cause=>{if(current)setDetailsError((cause as Error).message);})
      .finally(()=>{if(current)setDetailsLoading(false);});
    return()=>{current=false;};
  },[data]);
  const tabs=['All','To Pay','To Ship','To Receive','Completed','Cancelled','Return / Refund'];
  const inTab=(status:string)=>{
    if(tab==='All')return true;
    if(tab==='To Pay')return status==='AwaitingPayment';
    if(tab==='To Ship')return ['Submitted','AwaitingValidation','StockConfirmed','Confirmed'].includes(status);
    if(tab==='To Receive')return ['PartiallyShipped','Shipped'].includes(status);
    if(tab==='Completed')return ['Delivered','Completed'].includes(status);
    if(tab==='Cancelled')return ['Cancelled','Failed'].includes(status);
    return false;
  };
  const filtered=details.filter(order=>inTab(order.status)&&(!search.trim()||
    order.id.toLowerCase().includes(search.trim().toLowerCase())||
    order.items.some(item=>item.productName.toLowerCase().includes(search.trim().toLowerCase()))));
  const payNow=async(orderId:string)=>{
    setPaying(orderId);setDetailsError('');
    try {
      const result=await request<{paymentUrl:string}>('/payments/vnpay/'+orderId+'/checkout','POST');
      window.location.assign(result.paymentUrl);
    } catch(cause) {setDetailsError((cause as Error).message);setPaying('');}
  };
  return <MainLayout><div className="ch-customer-hub-layout"><aside><CustomerHubNav active="purchases"/></aside><section className="ch-purchases">
    <div className="ch-purchases-heading"><span className="ch-eyebrow">YOUR ACCOUNT</span><h1>My purchases</h1></div>
    <nav className="ch-order-tabs" aria-label="Filter orders">
      {tabs.map(name=><button key={name} className={tab===name?'is-selected':''}
        aria-current={tab===name?'page':undefined} onClick={()=>{setTab(name);setPage(1);}}>
        {name}
      </button>)}
    </nav>
    <label className="ch-order-search"><Search size={19}/><input aria-label="Search purchases"
      placeholder="Search by order ID or product name" value={search}
      onChange={event=>{setSearch(event.target.value);setPage(1);}}/>
      {search&&<button type="button" aria-label="Clear search" onClick={()=>setSearch('')}>×</button>}
    </label>
    <Notice error={error||detailsError}/>
    {!data&&!error&&<div className="ch-purchases-empty">Loading your purchases…</div>}
    {data&&detailsLoading&&<div className="ch-purchases-empty">Loading order details…</div>}
    {data&&!detailsLoading&&tab==='Return / Refund'&&<div className="ch-purchases-empty">
      <h2>Returns and refunds</h2><p>Return and refund requests are not available yet.</p></div>}
    {data&&!detailsLoading&&tab!=='Return / Refund'&&filtered.length===0&&<div className="ch-purchases-empty">
      <h2>{search?'No matching purchases':'No purchases here yet'}</h2>
      <p>{search?'Try another order number or product name.':'Your orders will appear here.'}</p>
      {!search&&<Link className="ch-button" to="/products">Explore the collection</Link>}</div>}
    {data&&!detailsLoading&&filtered.map(order=><article className="ch-purchase-card" key={order.id}>
      <header className="ch-purchase-card-header"><Link to="/products" className="ch-purchase-store">COMMERCEHUB</Link>
        <span className={'ch-purchase-status '+(order.status==='Cancelled'||order.status==='Failed'?'is-cancelled':'')}>
          {order.status.replace(/([a-z])([A-Z])/g,'$1 $2')}
        </span></header>
      <div className="ch-purchase-lines">{order.items.map(item=>{
        const product=catalog.data?.find(value=>value.id===item.productId);
        const image=product?productImage(product):undefined;
        return <Link className="ch-purchase-line" to={'/my-orders/'+order.id} key={item.id}>
          <div className="ch-purchase-image">{image?<img src={image} alt=""/>:<span>CH.</span>}</div>
          <div className="ch-purchase-product"><strong>{item.productName}</strong><span>Quantity × {item.quantity}</span>
            <span>Order #{order.id.slice(0,8)}</span></div>
          <strong className="ch-purchase-line-price">{money(item.unitPrice*item.quantity)}</strong>
        </Link>;
      })}</div>
      <div className="ch-purchase-card-footer"><span className="ch-purchase-date">
        Placed {new Date(order.placedAt).toLocaleDateString('en-GB')}</span>
        <div className="ch-purchase-total"><span>Order total</span><strong>{money(order.grandTotal)}</strong></div>
        <div className="ch-purchase-actions">
          {order.status==='AwaitingPayment'&&<button className="ch-purchase-primary" disabled={paying===order.id}
            onClick={()=>void payNow(order.id)}>{paying===order.id?'Opening payment…':'Pay now'}</button>}
          <button className={order.status==='AwaitingPayment'?'ch-purchase-secondary':'ch-purchase-primary'}
            onClick={()=>navigate('/my-orders/'+order.id)}>View order</button>
        </div>
      </div>
    </article>)}
    {data&&data.totalItems>data.pageSize&&<div className="ch-purchase-pagination">
      <button disabled={page<=1} onClick={()=>setPage(page-1)}>Previous</button>
      <span>Page {page} of {Math.ceil(data.totalItems/data.pageSize)}</span>
      <button disabled={page*data.pageSize>=data.totalItems} onClick={()=>setPage(page+1)}>Next</button>
    </div>}
  </section></div></MainLayout>;
}
export function OrderDetail() {
  const {orderId}=useParams(); const {data,error,reload,setError}=useLoad<Order>('/orders/'+orderId);
  const tracking=useLoad<{trackingHistory:{status:string;timestamp:string}[]}>('/orders/'+orderId+'/track');
  const [busy,setBusy]=useState(false);
  useEffect(()=>{if(!data || ['Submitted','AwaitingValidation','StockConfirmed','AwaitingPayment'].includes(data.status)){const timer=setInterval(reload,4000);return()=>clearInterval(timer);}},[orderId,data?.status]);
  useEffect(()=>{if(data)void tracking.reload();},[data?.status]);
  return <MainLayout><div className="ch-customer-hub-layout"><aside><CustomerHubNav active="purchases"/></aside><section className="ch-container ch-order-detail-page"><span className="ch-eyebrow">ORDER {orderId?.slice(0,8)}</span><h1>{data?.status || 'Your order'}</h1><Notice error={error}/>
    {data && <><p>{data.cancelReason}</p>{data.items.map((i,index)=><div className="ch-line" key={index}><span>{i.productName} × {i.quantity}</span><strong>{money(i.unitPrice*i.quantity)}</strong></div>)}
    <p>Discount {money(data.discountAmount)}</p><h2>Total {money(data.grandTotal)}</h2>
    <h2>Order tracking</h2>{tracking.data?.trackingHistory.map((entry,i)=><p key={i}>{entry.status} · {new Date(entry.timestamp).toLocaleString()}</p>)}
    {data.status==='AwaitingPayment' && <button className="ch-button" disabled={busy} onClick={async()=>{setBusy(true);try{const r=await request<{paymentUrl:string}>('/payments/vnpay/'+orderId+'/checkout','POST');window.location.assign(r.paymentUrl);}catch(e){setError((e as Error).message);setBusy(false);}}}>Pay with VNPay</button>}
    {['Submitted','AwaitingValidation'].includes(data.status) && <button disabled={busy} onClick={async()=>{setBusy(true);try{await request('/orders/'+orderId+'/cancel','POST',{reason:'Cancelled by customer'});await reload();}catch(e){setError((e as Error).message);}finally{setBusy(false);}}}>Cancel order</button>}
    <p><Link to="/my-orders">All orders →</Link></p></>}</section></div></MainLayout>;
}
