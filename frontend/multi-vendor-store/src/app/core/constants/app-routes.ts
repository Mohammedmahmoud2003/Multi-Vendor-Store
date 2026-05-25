export const AppRoutes = {
  Home: '',
  Products: 'products',
  ProductDetail: 'products/:id',
  Login: 'auth/login',
  Register: 'auth/register',
  Cart: 'cart',
  Checkout: 'checkout',
  CheckoutConfirmation: 'checkout/confirmation',
  VendorDashboard: 'vendor/dashboard',
  Account: 'account',
  AccountProfile: 'account/profile',
  AccountAddresses: 'account/addresses',
  AccountWishlist: 'account/wishlist',
  AccountFavorites: 'account/favorites',
  AccountOrders: 'account/orders',
  AccountReviews: 'account/reviews'
} as const;
