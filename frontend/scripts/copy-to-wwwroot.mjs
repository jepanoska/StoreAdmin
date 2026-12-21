import { cpSync, existsSync, mkdirSync, readdirSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = dirname(fileURLToPath(import.meta.url));
const distDir = resolve(__dirname, '..', 'dist');
const wwwrootDir = resolve(__dirname, '..', '..', 'src', 'StoreAdmin.WebApi', 'wwwroot');

if (!existsSync(distDir)) {
  console.error('dist not found. Run "vite build" first.');
  process.exit(1);
}

mkdirSync(wwwrootDir, { recursive: true });

// Удаляем старые файлы фронта, сохраняя папку images (загруженные изображения товаров).
for (const entry of readdirSync(wwwrootDir)) {
  if (entry === 'images') continue;
  rmSync(join(wwwrootDir, entry), { recursive: true, force: true });
}

cpSync(distDir, wwwrootDir, { recursive: true });
console.log('Frontend copied to', wwwrootDir);
