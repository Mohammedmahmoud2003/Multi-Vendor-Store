export const environment = {
  production: false,
  apiUrl: '/api',
  apiHost: typeof window !== 'undefined' ? window.location.origin : 'http://localhost:4200',
  mediaHost: 'http://localhost:5033'
};
