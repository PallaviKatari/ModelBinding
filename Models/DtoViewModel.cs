using System.ComponentModel.DataAnnotations;

public class BasicDto
{
    [Required]
    public string Name { get; set; }

    [Range(1, 90)]
    public int Age { get; set; }
}

public class OrderDto
{
    [Required]
    public string Product { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class OrderListDto
{
    public List<OrderDto> Orders { get; set; } = new();
}

public class CustomerDto
{
    [Required, StringLength(50)]
    public string Name { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    public AddressDto Address { get; set; } = new();
}

public class AddressDto
{
    [Required]
    public string Street { get; set; }

    [Required]
    public string City { get; set; }
}

public class UploadDto
{
    [Required]
    public IFormFile File { get; set; }
}

