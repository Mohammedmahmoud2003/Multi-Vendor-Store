import { environment } from '../../../environments/environment';

export function resolveAssetUrl(url?: string | null): string | null {
  if (!url) return null;
  if (url.startsWith('http://') || url.startsWith('https://')) return url;
  return `${environment.apiHost}${url.startsWith('/') ? '' : '/'}${url}`;
}
