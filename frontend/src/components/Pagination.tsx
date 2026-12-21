interface PaginationProps {
  page: number;
  totalPages: number;
  onPageChange: (page: number) => void;
}

export function Pagination({ page, totalPages, onPageChange }: PaginationProps) {
  if (totalPages <= 1) return null;

  const pages: number[] = [];
  const start = Math.max(1, page - 2);
  const end = Math.min(totalPages, page + 2);
  for (let p = start; p <= end; p += 1) pages.push(p);

  return (
    <nav className="pagination" aria-label="Пагинация">
      <button type="button" className="page-btn" disabled={page <= 1} onClick={() => onPageChange(page - 1)}>
        Назад
      </button>
      {start > 1 && (
        <>
          <button type="button" className="page-btn" onClick={() => onPageChange(1)}>
            1
          </button>
          <span className="page-dots">…</span>
        </>
      )}
      {pages.map((p) => (
        <button
          type="button"
          key={p}
          className={`page-btn ${p === page ? 'active' : ''}`}
          aria-current={p === page ? 'page' : undefined}
          onClick={() => onPageChange(p)}
        >
          {p}
        </button>
      ))}
      {end < totalPages && (
        <>
          <span className="page-dots">…</span>
          <button type="button" className="page-btn" onClick={() => onPageChange(totalPages)}>
            {totalPages}
          </button>
        </>
      )}
      <button type="button" className="page-btn" disabled={page >= totalPages} onClick={() => onPageChange(page + 1)}>
        Вперёд
      </button>
    </nav>
  );
}
