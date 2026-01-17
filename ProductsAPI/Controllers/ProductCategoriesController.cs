using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Data;
using ProductsAPI.Models;

namespace ProductsAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductCategoriesController : ControllerBase
    {
        private readonly ProductsAPIContext _context;

        public ProductCategoriesController(ProductsAPIContext context)
        {
            _context = context;
        }

        // GET: ProductCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductCategory>>> GetProductCategory()
        {
            List<ProductCategory> listPCategory = new List<ProductCategory>();
             try
            {
                listPCategory = await _context.ProductCategory.Include(pc => pc.Products).ToListAsync();
            }
            catch (Exception ex) 
            {

            }
            return listPCategory;
        }

        // GET: ProductCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductCategory>> GetProductCategory(int id)
        {
            var productCategory = await _context.ProductCategory.Include(pc => pc.Products).SingleAsync(pc => pc.ProductCategoryID == id);

            if (productCategory == null)
            {
                return NotFound();
            }

            return productCategory;
        }

        // PUT: ProductCategories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductCategory(int id, ProductCategory productCategory)
        {
            if (id != productCategory.ProductCategoryID)
            {
                return BadRequest();
            }

            try
            {

                #region Product save
                if (productCategory.Products != null)
                {
                    foreach (var item in productCategory.Products)
                    {
                        var oProduct = (from x in _context.Product where x.ProductID == item.ProductID select x).FirstOrDefault();
                        if (oProduct != null)
                        {
                            oProduct.ProductNumber = item.ProductNumber;
                            oProduct.Name = item.Name;
                            oProduct.ListPrice = item.ListPrice;
                            oProduct.Color = item.Color;
                            oProduct.ProductCategoryID = item.ProductCategoryID;
                            oProduct.Size = item.Size;
                            oProduct.StandardCost = item.StandardCost;
                            oProduct.Weight = item.Weight;
                        }
                        else
                        {
                            oProduct = new Product();
                            oProduct.ProductNumber = item.ProductNumber;
                            oProduct.Name = item.Name;
                            oProduct.ListPrice = item.ListPrice;
                            oProduct.Color = item.Color;
                            oProduct.ProductCategoryID = productCategory.ProductCategoryID;
                            oProduct.Size = item.Size;
                            oProduct.StandardCost = item.StandardCost;
                            oProduct.Weight = item.Weight;
                            _context.Product.Add(oProduct);
                        }
                        await _context.SaveChangesAsync();
                    }
                }
                #endregion

                _context.Entry(productCategory).State = EntityState.Modified;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                if (!ProductCategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: ProductCategories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ProductCategory>> PostProductCategory(ProductCategory productCategory)
        {
            _context.ProductCategory.Add(productCategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProductCategory", new { id = productCategory.ProductCategoryID }, productCategory);
        }

        // DELETE: ProductCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductCategory(int id)
        {
            var productCategory = await _context.ProductCategory.FindAsync(id);
            if (productCategory == null)
            {
                return NotFound();
            }

            _context.ProductCategory.Remove(productCategory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductCategoryExists(int id)
        {
            return _context.ProductCategory.Any(e => e.ProductCategoryID == id);
        }
    }
}
