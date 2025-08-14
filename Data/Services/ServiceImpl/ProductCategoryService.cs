using Common;
using Data.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Data.Services.ServiceImpl
{
    public class ProductCategoryService : IProductCategoryService
    {
        TGClothesDbContext db = null;
        public ProductCategoryService()
        {
            db = new TGClothesDbContext();
        }

        public long Insert(ProductCategory productCategory)
        {
            if (string.IsNullOrEmpty(productCategory.MetaTitle))
            {
                productCategory.MetaTitle = StringHelper.ToUnsignString(productCategory.Name);
            }
            productCategory.CreatedDate = DateTime.Now;
            db.ProductCategories.Add(productCategory);
            db.SaveChanges();
            return productCategory.Id;
        }

        public ProductCategory GetProductCategoryByName(string userName)
        {
            return db.ProductCategories.SingleOrDefault(x => x.Name == userName);
        }

        public IEnumerable<ProductCategory> GetAllPaging(int page, int pageSize)
        {
            IQueryable<ProductCategory> model = db.ProductCategories;
            return model.OrderBy(x => x.DisplayOrder).ToPagedList(page, pageSize);
        }

        public bool Update(ProductCategory productCategory)
        {
            try
            {
                var data = db.ProductCategories.Find(productCategory.Id);
                data.Name = productCategory.Name;
                data.MetaTitle = productCategory.MetaTitle;
                data.DisplayOrder = productCategory.DisplayOrder;
                data.ParentId = productCategory.ParentId;
                data.Status = productCategory.Status;
                data.ModifiedDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public ProductCategory GetProductCategoryById(long id)
        {
            return db.ProductCategories.Find(id);
        }

        public ProductCategory GetProductCategoryByMetaTitle(string metaTitle)
        {
            // Tìm theo MetaTitle chính xác trước tiên
            var category = db.ProductCategories.SingleOrDefault(x => x.MetaTitle == metaTitle && x.Status == true);
            
            // Nếu không tìm thấy, thử tìm theo MetaTitle đã được chuyển đổi
            if (category == null)
            {
                var unsignMetaTitle = StringHelper.ToUnsignString(metaTitle);
                category = db.ProductCategories.SingleOrDefault(x => x.MetaTitle == unsignMetaTitle && x.Status == true);
            }
            
            // Debug: Log để kiểm tra
            System.Diagnostics.Debug.WriteLine($"Searching for MetaTitle: '{metaTitle}'");
            System.Diagnostics.Debug.WriteLine($"Found category: {category?.Name} (ID: {category?.Id}, MetaTitle: {category?.MetaTitle})");
            
            return category;
        }

        public bool Delete(long id)
        {
            try
            {
                var productCategory = db.ProductCategories.Find(id);
                db.ProductCategories.Remove(productCategory);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ChangeStatus(long id)
        {
            var productCategory = db.ProductCategories.Find(id);
            productCategory.Status = !productCategory.Status;
            db.SaveChanges();
            return productCategory.Status;
        }

        public List<ProductCategory> GetAll()
        {
            var categories = db.ProductCategories.Where(x => x.Status == true).ToList();
            
            // Đảm bảo tất cả danh mục đều có MetaTitle
            foreach (var category in categories)
            {
                if (string.IsNullOrEmpty(category.MetaTitle))
                {
                    category.MetaTitle = StringHelper.ToUnsignString(category.Name);
                    // Cập nhật vào database
                    var dbCategory = db.ProductCategories.Find(category.Id);
                    if (dbCategory != null)
                    {
                        dbCategory.MetaTitle = category.MetaTitle;
                        db.SaveChanges();
                    }
                }
            }
            
            // Debug: Kiểm tra MetaTitle trùng lặp
            var duplicateMetaTitles = categories.GroupBy(x => x.MetaTitle)
                                               .Where(g => g.Count() > 1)
                                               .Select(g => g.Key)
                                               .ToList();
            
            if (duplicateMetaTitles.Any())
            {
                System.Diagnostics.Debug.WriteLine("=== DUPLICATE META TITLES ===");
                foreach (var metaTitle in duplicateMetaTitles)
                {
                    var duplicates = categories.Where(x => x.MetaTitle == metaTitle).ToList();
                    System.Diagnostics.Debug.WriteLine($"MetaTitle '{metaTitle}' is used by:");
                    foreach (var dup in duplicates)
                    {
                        System.Diagnostics.Debug.WriteLine($"  - {dup.Name} (ID: {dup.Id})");
                    }
                }
            }
            
            return categories;
        }

        public List<ProductCategory> GetCategoriesWithParentName()
        {
            List<ProductCategory> categories = db.ProductCategories.ToList();

            foreach (var category in categories)
            {
                if (category.ParentId != 0)
                {
                    // Tìm danh mục cha trong danh sách các danh mục
                    var parentCategory = categories.FirstOrDefault(c => c.Id == category.ParentId);

                    if (parentCategory != null)
                    {
                        // Gán tên của danh mục cha vào thuộc tính ParentName
                        category.Name = parentCategory.Name;
                    }
                }

                categories.Add(category);
            }

            return categories;
        }

        public void FixDuplicateMetaTitles()
        {
            var categories = db.ProductCategories.Where(x => x.Status == true).ToList();
            
            // Tìm MetaTitle trùng lặp
            var duplicateGroups = categories.GroupBy(x => x.MetaTitle)
                                           .Where(g => g.Count() > 1)
                                           .ToList();
            
            foreach (var group in duplicateGroups)
            {
                var duplicates = group.ToList();
                for (int i = 1; i < duplicates.Count; i++)
                {
                    var category = duplicates[i];
                    var newMetaTitle = $"{category.MetaTitle}-{category.Id}";
                    category.MetaTitle = newMetaTitle;
                    
                    var dbCategory = db.ProductCategories.Find(category.Id);
                    if (dbCategory != null)
                    {
                        dbCategory.MetaTitle = newMetaTitle;
                    }
                }
            }
            
            db.SaveChanges();
        }
    }
}
