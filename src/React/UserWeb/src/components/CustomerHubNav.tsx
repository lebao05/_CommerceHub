import { Link, useLocation } from 'react-router-dom';
import { Bell, CreditCard, IdCard, LockKeyhole, MapPin, Package, ShieldCheck, TicketPercent, UserRound, type LucideIcon } from 'lucide-react';
import { useAuthContext } from '../contexts/AuthContext';

type CustomerHubSection = 'account' | 'purchases' | 'vouchers';

export default function CustomerHubNav({ active, showUser = true }: { active: CustomerHubSection; showUser?: boolean }) {
  const { user } = useAuthContext();
  const location = useLocation();
  const accountSection = new URLSearchParams(location.search).get('section') || 'profile';
  const accountLinks: { id: string; label: string; icon: LucideIcon }[] = [
    { id: 'profile', label: 'My Profile', icon: UserRound },
    { id: 'banks', label: 'Banks & Cards', icon: CreditCard },
    { id: 'addresses', label: 'Addresses', icon: MapPin },
    { id: 'password', label: 'Change Password', icon: LockKeyhole },
    { id: 'notifications', label: 'Notification Settings', icon: Bell },
    { id: 'privacy', label: 'Privacy Settings', icon: ShieldCheck },
    { id: 'personal', label: 'Personal Information', icon: IdCard },
  ];
  return <nav className="ch-customer-hub-nav" aria-label="Customer account">
    {showUser&&<div className="ch-customer-hub-user"><span><UserRound size={20}/></span><div>
      <strong>{user?.name || 'Your account'}</strong><small>{user?.email || ''}</small>
    </div></div>}
    <Link to="/my-account" className={'ch-customer-hub-main-link '+(active==='account'?'is-active':'')}
      aria-current={active==='account'?'page':undefined}><UserRound size={18}/>My Account</Link>
    <div className="ch-customer-hub-subnav" aria-label="My Account sections">
      {accountLinks.map(({ id, label, icon: Icon }) => <Link key={id} to={id==='profile'?'/my-account':'/my-account?section='+id}
        className={active==='account'&&accountSection===id?'is-active':''}
        aria-current={active==='account'&&accountSection===id?'page':undefined}>
        <Icon size={15}/>{label}
      </Link>)}
    </div>
    <Link to="/my-orders" className={'ch-customer-hub-main-link '+(active==='purchases'?'is-active':'')}
      aria-current={active==='purchases'?'page':undefined}><Package size={18}/>My Purchases</Link>
    <Link to="/my-vouchers" className={'ch-customer-hub-main-link '+(active==='vouchers'?'is-active':'')}
      aria-current={active==='vouchers'?'page':undefined}><TicketPercent size={18}/>My Vouchers</Link>
  </nav>;
}
