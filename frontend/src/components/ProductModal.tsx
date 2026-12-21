import { useEffect } from 'react';
import type { ProductDto } from '../api/types';
import { formatPrice, stockLabel } from '../utils/format';

interface ProductModalProps {
  product: ProductDto;
  onClose: () => void;
}

export function ProductModal({ product, onClose }: ProductModalProps) {
  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [onClose]);

  return (
    <div className="modal-backdrop" onClick={onClose} role="presentation">
      <div
        className="modal product-modal"
        role="dialog"
        aria-modal="true"
        aria-label={product.name}
        onClick={(e) => e.stopPropagation()}
      >
        <button type="button" className="modal-close" onClick={onClose} aria-label="Закрыть">
          ×
        </button>
        <div className="product-modal-image">
          {product.imagePath ? (
            <img src={`/${product.imagePath}`} alt={product.name} />
          ) : (
            <div className="product-image-placeholder large" aria-hidden="true">
              {product.name.slice(0, 1).toUpperCase()}
            </div>
          )}
        </div>
        <div className="product-modal-body">
          {product.categoryName && <span className="product-category">{product.categoryName}</span>}
          <h2>{product.name}</h2>
          {product.description && <p className="product-description">{product.description}</p>}
          <div className="product-modal-price">{formatPrice(product.price)}</div>
          <div className={`product-stock ${product.stock > 0 ? 'in-stock' : 'out-of-stock'}`}>
            {stockLabel(product.stock)}
          </div>
        </div>
      </div>
    </div>
  );
}
