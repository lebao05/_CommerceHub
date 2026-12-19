import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Clock3, TicketPercent } from 'lucide-react';
import MainLayout from '../layouts/MainLayout';
import CustomerHubNav from '../components/CustomerHubNav';
import { money, request } from '../services/commerce';
import './Cart.css';

type Offer = {
  id: string; name: string; code: string; discountType: string; discountValue: number;
  minimumOrderAmount: number | null; maximumDiscountAmount: number | null;
  startAt: string; endAt: string; categoryIds: string[]; productIds: string[];
};

export default function MyVouchersPage() {
  const [offers, setOffers] = useState<Offer[] | null>(null);
  const [error, setError] = useState('');
  const [copied, setCopied] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    let current = true;
    request<Offer[]>('/promotions/available')
      .then(value => { if (current) setOffers(value); })
      .catch(cause => { if (current) setError((cause as Error).message); });
    return () => { current = false; };
  }, []);

  const copyCode = async (code: string) => {
    try {
      await navigator.clipboard.writeText(code);
      setCopied(code);
      window.setTimeout(() => setCopied(''), 1800);
    } catch {
      setCopied('');
    }
  };

  return <MainLayout><div className="ch-customer-hub-layout">
    <aside><CustomerHubNav active="vouchers"/></aside>
    <section className="ch-customer-hub-content ch-vouchers-page">
      <div className="ch-customer-page-heading"><div><span className="ch-eyebrow">YOUR ACCOUNT</span>
        <h1>My Vouchers</h1><p>Browse active promotion codes and use one at checkout.</p></div></div>
      {error&&<p className="ch-error" role="alert">{error}</p>}
      {!offers&&!error&&<p role="status">Loading available vouchers…</p>}
      {offers?.length===0&&<div className="ch-hub-empty"><TicketPercent size={28}/>
        <h2>No available vouchers</h2><p>New promotion codes will appear here when they are available.</p>
        <Link className="ch-button" to="/products">Explore products</Link></div>}
      {!!offers?.length&&<div className="ch-my-voucher-list">{offers.map(offer=><article key={offer.id} className="ch-my-voucher-card">
        <div className="ch-my-voucher-mark"><TicketPercent size={24}/><strong>{offer.discountType==='percentage'?`${offer.discountValue}% OFF`:money(offer.discountValue)}</strong></div>
        <div className="ch-my-voucher-info"><h2>{offer.name}</h2><p className="ch-my-voucher-code">Code <strong>{offer.code}</strong>
          <button type="button" onClick={()=>void copyCode(offer.code)}>{copied===offer.code?'Copied':'Copy code'}</button></p>
          <div className="ch-my-voucher-terms">
            {offer.minimumOrderAmount!==null&&<span>Minimum spend {money(offer.minimumOrderAmount)}</span>}
            {offer.maximumDiscountAmount!==null&&offer.discountType==='percentage'&&<span>Discount up to {money(offer.maximumDiscountAmount)}</span>}
            {(offer.productIds.length>0||offer.categoryIds.length>0)&&<span>Eligible products only</span>}
            <span><Clock3 size={14}/> Expires {new Date(offer.endAt).toLocaleDateString()}</span>
          </div>
        </div>
        <button className="ch-my-voucher-use" type="button" onClick={()=>navigate('/checkout?coupon='+encodeURIComponent(offer.code))}>Use at checkout</button>
      </article>)}</div>}
    </section>
  </div></MainLayout>;
}
