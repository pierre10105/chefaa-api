using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Enums;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IReviewService
{
    Task<ServiceResult<ProductReviewsDto>> GetReviewsAsync(int productId, int? currentUserId);
    Task<ServiceResult<ReviewStatusDto>> GetMyStatusAsync(int productId, int userId);
    Task<ServiceResult<ReviewDto>> SaveAsync(int productId, int userId, ReviewSaveDto dto);
    Task<ServiceResult<bool>> DeleteMineAsync(int productId, int userId);
}

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;

    public ReviewService(AppDbContext db)
    {
        _db = db;
    }

    // Shared by every place that shows a product's average, so they all round the same way
    public static double RoundAverage(double? average) =>
        average.HasValue ? Math.Round(average.Value, 1, MidpointRounding.AwayFromZero) : 0;

    public async Task<ServiceResult<ProductReviewsDto>> GetReviewsAsync(int productId, int? currentUserId)
    {
        if (!await ProductExistsAsync(productId))
            return ServiceResult<ProductReviewsDto>.Fail("Product not found.", 404);

        var reviews = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.ReviewId)
            .Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                UserName = r.User!.FullName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                IsMine = currentUserId.HasValue && r.UserId == currentUserId.Value
            })
            .ToListAsync();

        return ServiceResult<ProductReviewsDto>.Ok(new ProductReviewsDto
        {
            AverageRating = RoundAverage(reviews.Count == 0 ? null : reviews.Average(r => r.Rating)),
            ReviewCount = reviews.Count,
            Reviews = reviews
        });
    }

    public async Task<ServiceResult<ReviewStatusDto>> GetMyStatusAsync(int productId, int userId)
    {
        if (!await ProductExistsAsync(productId))
            return ServiceResult<ReviewStatusDto>.Fail("Product not found.", 404);

        var myReview = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.ProductId == productId && r.UserId == userId)
            .Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                UserName = r.User!.FullName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                IsMine = true
            })
            .FirstOrDefaultAsync();

        return ServiceResult<ReviewStatusDto>.Ok(new ReviewStatusDto
        {
            CanReview = await HasReceivedProductAsync(productId, userId),
            MyReview = myReview
        });
    }

    public async Task<ServiceResult<ReviewDto>> SaveAsync(int productId, int userId, ReviewSaveDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return ServiceResult<ReviewDto>.Fail("Rating must be between 1 and 5.");

        if (!await ProductExistsAsync(productId))
            return ServiceResult<ReviewDto>.Fail("Product not found.", 404);

        if (!await HasReceivedProductAsync(productId, userId))
            return ServiceResult<ReviewDto>.Fail("You can only review products you have received.", 403);

        var comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim();

        var review = await _db.Reviews
            .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);

        if (review == null)
        {
            review = new Review
            {
                UserId = userId,
                ProductId = productId,
                Rating = dto.Rating,
                Comment = comment
            };
            _db.Reviews.Add(review);
        }
        else
        {
            review.Rating = dto.Rating;
            review.Comment = comment;
        }

        await _db.SaveChangesAsync();

        var userName = await _db.Users
            .Where(u => u.UserId == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync() ?? "";

        return ServiceResult<ReviewDto>.Ok(new ReviewDto
        {
            ReviewId = review.ReviewId,
            UserName = userName,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            IsMine = true
        });
    }

    public async Task<ServiceResult<bool>> DeleteMineAsync(int productId, int userId)
    {
        var review = await _db.Reviews
            .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);

        if (review == null)
            return ServiceResult<bool>.Fail("You haven't reviewed this product.", 404);

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    private Task<bool> ProductExistsAsync(int productId) =>
        _db.Products.AnyAsync(p => p.ProductId == productId);

    // True if the user has at least one delivered order containing this product
    private Task<bool> HasReceivedProductAsync(int productId, int userId) =>
        _db.OrderItems.AnyAsync(i =>
            i.ProductId == productId &&
            i.Order!.CustomerId == userId &&
            i.Order.Status == OrderStatus.Delivered);
}
