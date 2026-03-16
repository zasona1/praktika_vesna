using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace NovitskyPartnersLib.Models
{
    [Table("partner_types", Schema = "app")]
    public class PartnerType
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("name")]
        [StringLength(50)]
        public string Name { get; set; }

        public virtual ICollection<Partner> Partners { get; set; }
    }

    [Table("product_types", Schema = "app")]
    public class ProductType
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("name")]
        [StringLength(50)]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }

    [Table("products", Schema = "app")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("product_type_id")]
        public int ProductTypeId { get; set; }

        [Required]
        [Column("name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [Column("article")]
        [StringLength(50)]
        public string Article { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Required]
        [Column("price")]
        public decimal Price { get; set; }

        [ForeignKey("ProductTypeId")]
        public virtual ProductType ProductType { get; set; }

        public virtual ICollection<Sale> Sales { get; set; }

        [NotMapped]
        public string DisplayName => $"{Article} - {Name}";
    }

    [Table("partners", Schema = "app")]
    public class Partner
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("partner_type_id")]
        public int PartnerTypeId { get; set; }

        [Required]
        [Column("name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [Column("director_name")]
        [StringLength(200)]
        public string DirectorName { get; set; }

        [Required]
        [Column("email")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [Column("phone")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        [Column("address")]
        public string Address { get; set; }

        [Required]
        [Column("rating")]
        public int Rating { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey("PartnerTypeId")]
        public virtual PartnerType PartnerType { get; set; }

        public virtual ICollection<Sale> Sales { get; set; }

        [NotMapped]
        public decimal TotalSalesAmount => Sales?.Sum(s => s.TotalPrice) ?? 0;

        [NotMapped]
        public int DiscountPercent
        {
            get
            {
                var total = TotalSalesAmount;
                if (total < 10000) return 0;
                if (total < 50000) return 5;
                if (total < 300000) return 10;
                return 15;
            }
        }
    }

    [Table("sales", Schema = "app")]
    public class Sale
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("partner_id")]
        public int PartnerId { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("sale_date")]
        public DateTime SaleDate { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey("PartnerId")]
        public virtual Partner Partner { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [NotMapped]
        public decimal TotalPrice => Product?.Price * Quantity ?? 0;
    }
}