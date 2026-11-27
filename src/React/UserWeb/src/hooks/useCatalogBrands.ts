import { useEffect, useState } from 'react';
import { FEATURED_BRANDS, type Brand } from '../data/brands';
import { getCatalogBrands } from '../services/brand.service';

const BRAND_COLORS = ['#111111', '#D62828', '#1D3557', '#0B5FA5', '#E94F37', '#C8102E'];

function toBrandSlug(name: string) {
  return name.toLowerCase().trim().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '');
}

function toDisplayBrand(brand: { id: string; name: string }, index: number): Brand {
  const fixture = FEATURED_BRANDS.find(
    item => item.name.toLowerCase() === brand.name.toLowerCase(),
  );
  const nameParts = brand.name.trim().split(/\s+/);

  return {
    id: brand.id,
    name: brand.name,
    slug: toBrandSlug(brand.name),
    monogram: fixture?.monogram
      ?? nameParts.slice(0, 2).map(part => part[0]).join('').toUpperCase(),
    color: fixture?.color ?? BRAND_COLORS[index % BRAND_COLORS.length],
    productCount: fixture?.productCount ?? 0,
  };
}

export function useCatalogBrands() {
  const [brands, setBrands] = useState<Brand[]>(FEATURED_BRANDS);
  const [loadError, setLoadError] = useState('');

  useEffect(() => {
    const controller = new AbortController();
    getCatalogBrands(controller.signal)
      .then(records => setBrands(records.map(toDisplayBrand)))
      .catch(cause => {
        if (controller.signal.aborted) return;
        const detail = cause instanceof Error ? cause.message : 'Unknown catalog API error.';
        setLoadError(`Could not load catalog brands; showing featured brands instead. ${detail}`);
      });

    return () => controller.abort();
  }, []);

  return { brands, loadError };
}
