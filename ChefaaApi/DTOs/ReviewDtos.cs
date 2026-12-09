using System.ComponentModel.DataAnnotations;

namespace ChefaaApi.DTOs;

public class ReviewDto
{
    public int ReviewId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsMine { get; set; }
}

public class ReviewSaveDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }
}

public class ProductReviewsDto
{
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ReviewDto> Reviews { get; set; } = new();
}

public class ReviewStatusDto
{
    public bool CanReview { get; set; }
    public ReviewDto? MyReview { get; set; }
}
