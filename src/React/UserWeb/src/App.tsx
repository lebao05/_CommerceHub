import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { ThemeProvider } from './hooks/useTheme';
import { I18nProvider } from './i18n/context';
import { AuthProvider } from './contexts/AuthContext';
import { Home as HomePage, Catalog as ProductListPage, ProductDetail as ProductDetailPage, Cart as CartPage, Checkout as CheckoutPage, Orders as MyOrdersPage, OrderDetail as OrderDetailPage } from './pages/CommercePages';

import NewsPage from './pages/NewsPage';



import OrderConfirmationPage from './pages/OrderConfirmationPage';


import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import MyAccountPage from './pages/MyAccountPage';
import MyVouchersPage from './pages/MyVouchersPage';
import NotFoundPage from './pages/NotFoundPage';
import './App.css';

function App() {
  return (
    <ThemeProvider>
      <I18nProvider>
        <Router>
          <AuthProvider>
            <Routes>
              <Route path="/" element={<HomePage />} />
              <Route path="/products" element={<ProductListPage />} />
              <Route path="/news" element={<NewsPage />} />
              <Route path="/products/:slug" element={<ProductDetailPage />} />
              <Route path="/cart" element={<CartPage />} />
              <Route path="/checkout" element={<CheckoutPage />} />
              <Route path="/order-confirmation/:orderId" element={<OrderConfirmationPage />} />
              <Route path="/my-orders" element={<MyOrdersPage />} />
              <Route path="/my-orders/:orderId" element={<OrderDetailPage />} />
              <Route path="/login" element={<LoginPage />} />
              <Route path="/register" element={<RegisterPage />} />
              <Route path="/my-account" element={<MyAccountPage />} />
              <Route path="/my-vouchers" element={<MyVouchersPage />} />
              <Route path="*" element={<NotFoundPage />} />
            </Routes>
          </AuthProvider>
        </Router>
      </I18nProvider>
    </ThemeProvider>
  );
}

export default App;
