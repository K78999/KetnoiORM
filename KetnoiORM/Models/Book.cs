using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KetnoiORM.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Tên sách không được trống")]
        [StringLength(200, ErrorMessage = "Tên sách không được vượt quá 200 ký tự")]
        [Display(Name = "Tên Sách")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Tác giả không được trống")]
        [StringLength(100, ErrorMessage = "Tác giả không được vượt quá 100 ký tự")]
        [Display(Name = "Tác Giả")]
        public string? Author { get; set; }

        [Required(ErrorMessage = "Nhà xuất bản không được trống")]
        [StringLength(100)]
        [Display(Name = "Nhà Xuất Bản")]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Năm xuất bản không được trống")]
        [Display(Name = "Năm Xuất Bản")]
        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Giá không được trống")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá (VND)")]

        public decimal Price { get; set; }

        [StringLength(500)]
        [Display(Name = "Mô Tả")]
        public string? Description { get; set; }

        [Display(Name = "Số Trang")]
        public int? PageCount { get; set; }

        [Display(Name = "ISBN")]
        [StringLength(20)]
        public string? ISBN { get; set; }

        [Display(Name = "Số Lượng Tồn")]
        public int Quantity { get; set; } = 0;

        [Display(Name = "Ngày Tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
