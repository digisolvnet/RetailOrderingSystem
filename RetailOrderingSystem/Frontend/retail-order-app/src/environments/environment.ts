const isDefaultDevPort = typeof window !== 'undefined' && window.location.port === '4200';

export const environment = {
  production: false,
  apiUrl: isDefaultDevPort ? 'http://localhost:5271/api' : '/api'
};
