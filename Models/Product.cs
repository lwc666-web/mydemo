using System.ComponentModel.DataAnnotations;

namespace DapperCrudDemo.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "请输入商品名称")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999, ErrorMessage = "价格必须大于 0")]
    public decimal Price { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }
}
