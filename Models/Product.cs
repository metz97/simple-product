using System.ComponentModel.DataAnnotations;

namespace SimpleProduct.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Nama produk wajib diisi")]
        [Display(Name = "Nama Produk")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Deskripsi wajib diisi")]
        [Display(Name = "Deskripsi")]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Harga wajib diisi")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Harga harus lebih dari 0")]
        [Display(Name = "Harga")]
        public decimal Price { get; set; }
        
        [Required(ErrorMessage = "Stok wajib diisi")]
        [Range(0, int.MaxValue, ErrorMessage = "Stok tidak boleh negatif")]
        [Display(Name = "Stok")]
        public int Stock { get; set; }
        
        [Display(Name = "Kategori")]
        public string Category { get; set; } = string.Empty;
    }
}
