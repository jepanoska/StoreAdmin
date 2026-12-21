import type { ProductDto } from '../api/types';
import { formatPrice, stockLabel } from '../utils/format';

interface ProductCardProps {
  product: ProductDto;
  onOpen: (product: ProductDto) => void;
}

export function ProductCard({ product, onOpen }: ProductCardProps) {
  return (
    <article
      className="product-card"
      role="button"
      tabIndex={0}
      onClick={() => onOpen(product)}
      onKeyDown={(e) => {
        if (e.key === 'Enter' || e.key === ' ') {
          e.preventDefault();
          onOpen(product);
        }
      }}
    >
      <div className="product-image">
        {product.imagePath ? (
          <img src={`/${product.imagePath}`} alt={product.name} loading="lazy" />
        ) : (
          <div className="product-image-placeholder" aria-hidden="true">
            {product.name.slice(0, 1).toUpperCase()}
          </div>
        )}
      </div>
      <div className="product-body">
        {product.categoryName && <span className="product-category">{product.categoryName}</span>}
        <h3 className="product-title">{product.name}</h3>
        <div className="product-footer">
          <span className="product-price">{formatPrice(product.price)}</span>
          <span className={`product-stock ${product.stock > 0 ? 'in-stock' : 'out-of-stock'}`}>
            {stockLabel(product.stock)}
          </span>
        </div>
      </div>
    </article>
  );
}
