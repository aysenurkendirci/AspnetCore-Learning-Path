using Microsoft.AspNetCore.Authorization;   
using Microsoft.AspNetCore.Mvc;            
using Microsoft.EntityFrameworkCore;        
using ProductsAPI.DTO;                      
using ProductsAPI.Models;                   

namespace ProductsAPI.Controllers
{
    // Base URL örneği: http://localhost:5000/api/products

    [ApiController]
    // ApiController: otomatik model binding/validation davranışları getirir
    // - Body boşsa otomatik 400 vs.
    // - Validation hatalarını otomatik döndürme vb.

    [Route("api/[controller]")]
    // Route: controller adı "Products" olduğu için:
    // api/products olur

    public class ProductsController : ControllerBase
    {
        // DbContext: veritabanı ile konuşan sınıf
        private readonly ProductsContext _context;

        // DI: ProductsContext Program.cs'de servis olarak eklenmiş olmalı
        public ProductsController(ProductsContext context)
        {
            _context = context; // injected context'i sakla
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            // Products tablosundan:
            // - IsActive olanları filtrele
            // - DTO'ya dönüştür (ProductToDTO)
            // - liste yap
            var products = await _context.Products
                .Where(i => i.IsActive)                // sadece aktif ürünler
                .Select(p => ProductToDTO(p))          // entity -> DTO
                .ToListAsync();                        // DB query async çalışır

            return Ok(products); // 200 + JSON listesi
        }

        // GET: api/products/{id}
        [Authorize]
        // Bu endpoint'e erişmek için auth gerekir
        // (JWT/cookie vs. hangi auth varsa onu Program.cs belirler)

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int? id)
        {
            // id null geldiyse 404
            // (Aslında route ile genelde null gelmez ama güvenlik için yazılmış)
            if (id == null)
            {
                return NotFound(); // 404
            }

            // Tek ürünü DTO olarak getir:
            // - ProductId == id olanı bul
            // - DTO'ya çevir
            // - ilkini al (yoksa null)
            var p = await _context.Products
                .Where(i => i.ProductId == id)
                .Select(p => ProductToDTO(p))
                .FirstOrDefaultAsync();

            // ürün yoksa 404
            if (p == null)
            {
                return NotFound();
            }

            return Ok(p); // 200 + JSON ürün
        }

        // POST: api/products
        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product entity)
        {
            // entity: request body'den gelir
            // (JSON -> Product model binding)

            _context.Products.Add(entity);       // DB'ye eklemek üzere EF'e bildir
            await _context.SaveChangesAsync();   // INSERT çalışır

            // 201 Created döndürür
            // CreatedAtAction:
            // - Location header içine yeni kaynağın URL'ini koyar
            // - GetProduct action'ını hedefler
            // Örn Location: /api/products/12
            return CreatedAtAction(
                nameof(GetProduct),              // action adı
                new { id = entity.ProductId },   // route parametresi
                entity                           // response body
            );
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product entity)
        {
            // URL'deki id ile body'deki ProductId aynı değilse:
            // istemci yanlış veri gönderiyor
            if (id != entity.ProductId)
            {
                return BadRequest(); // 400
            }

            // DB'den ürünü bul (entity tracking için)
            var product = await _context.Products
                .FirstOrDefaultAsync(i => i.ProductId == id);

            // yoksa 404
            if (product == null)
            {
                return NotFound();
            }

            // bulunan entity'nin alanlarını güncelle
            product.ProductName = entity.ProductName;
            product.Price = entity.Price;
            product.IsActive = entity.IsActive;

            try
            {
                // SaveChangesAsync -> UPDATE çalıştırır
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                // burada NotFound biraz garip (genelde 500/409 dönerler)
                // ama hocanın örneği böyle
                return NotFound();
            }

            return NoContent(); // 204 (başarılı ama body yok)
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int? id)
        {
            // id yoksa 404
            if (id == null)
            {
                return NotFound();
            }

            // DB'den ürünü bul
            var product = await _context.Products
                .FirstOrDefaultAsync(i => i.ProductId == id);

            // yoksa 404
            if (product == null)
            {
                return NotFound();
            }

            // silinecek olarak işaretle
            _context.Products.Remove(product);

            try
            {
                // DELETE çalışır
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return NotFound();
            }

            return NoContent(); // 204
        }

        // ENTITY -> DTO dönüştürme metodu
        private static ProductDTO ProductToDTO(Product p)
        {
            var entity = new ProductDTO(); // yeni DTO oluştur

            if (p != null)
            {
                // sadece dışarı açmak istediğin alanları doldur
                entity.ProductId = p.ProductId;
                entity.ProductName = p.ProductName;
                entity.Price = p.Price;

                // NOT: IsActive DTO'ya koymamışsın (gizlemek istiyor olabilirsin)
            }

            return entity; // DTO döndür
        }
    }
}
