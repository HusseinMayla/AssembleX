using AutoMapper;
using AssembleX.Core.DTOs;
using AssembleX.Core.Entities;
using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Exceptions;
using AssembleX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Managers
{
    public class ReviewManager : IReviewManager
    {
        private readonly IRepository<ComponentReview, ApplicationDbContext> _reviewRepo;
        private readonly IRepository<Component, ApplicationDbContext> _componentRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ReviewManager> _logger;

        public ReviewManager(
            IRepository<ComponentReview, ApplicationDbContext> reviewRepo,
            IRepository<Component, ApplicationDbContext> componentRepo,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ReviewManager> logger)
        {
            _reviewRepo = reviewRepo;
            _componentRepo = componentRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ComponentReviewDto> AddReviewAsync(ComponentReviewCreateDto dto, string userId, string userName)
        {
            var component = await _componentRepo.GetByIdAsync(dto.ComponentId);
            if (component == null)
            {
                throw new EntityNotFoundException(nameof(Component), dto.ComponentId);
            }

            var review = _mapper.Map<ComponentReview>(dto);
            review.UserId = userId;
            review.UserName = string.IsNullOrWhiteSpace(userName) ? "Verified Buyer" : userName;
            review.CreatedAtUtc = DateTime.UtcNow;

            await _reviewRepo.InsertAsync(review);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Review added for component ID {ComponentId} by user {UserId}", dto.ComponentId, userId);
            return _mapper.Map<ComponentReviewDto>(review);
        }

        public async Task<List<ComponentReviewDto>> GetComponentReviewsAsync(int componentId)
        {
            var reviews = await _reviewRepo.GetAll(asNoTracking: true)
                .Include(r => r.Component)
                .Where(r => r.ComponentId == componentId)
                .OrderByDescending(r => r.CreatedAtUtc)
                .ToListAsync();

            return _mapper.Map<List<ComponentReviewDto>>(reviews);
        }

        public async Task<List<ComponentReviewDto>> GetUserReviewsAsync(string userId)
        {
            var reviews = await _reviewRepo.GetAll(asNoTracking: true)
                .Include(r => r.Component)
                    .ThenInclude(c => c.Category)
                .Include(r => r.Component)
                    .ThenInclude(c => c.Manufacturer)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAtUtc)
                .ToListAsync();

            return _mapper.Map<List<ComponentReviewDto>>(reviews);
        }

        public async Task DeleteReviewAsync(int reviewId, string userId, bool isAdmin = false)
        {
            var review = await _reviewRepo.GetByIdAsync(reviewId);
            if (review == null)
            {
                throw new EntityNotFoundException(nameof(ComponentReview), reviewId);
            }

            if (!isAdmin && review.UserId != userId)
            {
                throw new BusinessRuleValidationException("You can only delete your own reviews.");
            }

            await _reviewRepo.DeleteAsync(review);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Review ID {Id} deleted", reviewId);
        }
    }

    public class RetailerListingManager : IRetailerListingManager
    {
        private readonly IRepository<RetailerListing, ApplicationDbContext> _listingRepo;
        private readonly IRepository<Component, ApplicationDbContext> _componentRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<RetailerListingManager> _logger;

        public RetailerListingManager(
            IRepository<RetailerListing, ApplicationDbContext> listingRepo,
            IRepository<Component, ApplicationDbContext> componentRepo,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<RetailerListingManager> logger)
        {
            _listingRepo = listingRepo;
            _componentRepo = componentRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<RetailerListingDto>> GetListingsByComponentIdAsync(int componentId)
        {
            var listings = await _listingRepo.GetAll(asNoTracking: true)
                .Include(r => r.Component)
                .Where(r => r.ComponentId == componentId)
                .OrderBy(r => r.CurrentPrice)
                .ToListAsync();

            return _mapper.Map<List<RetailerListingDto>>(listings);
        }

        public async Task<RetailerListingDto> CreateListingAsync(RetailerListingCreateDto dto)
        {
            var component = await _componentRepo.GetByIdAsync(dto.ComponentId);
            if (component == null)
            {
                throw new EntityNotFoundException(nameof(Component), dto.ComponentId);
            }

            var listing = _mapper.Map<RetailerListing>(dto);
            listing.LastCheckedUtc = DateTime.UtcNow;

            await _listingRepo.InsertAsync(listing);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Retailer listing '{Retailer}' created for component ID {ComponentId}", dto.RetailerName, dto.ComponentId);
            return _mapper.Map<RetailerListingDto>(listing);
        }

        public async Task UpdateListingAsync(RetailerListingUpdateDto dto)
        {
            var listing = await _listingRepo.GetByIdAsync(dto.Id);
            if (listing == null)
            {
                throw new EntityNotFoundException(nameof(RetailerListing), dto.Id);
            }

            _mapper.Map(dto, listing);
            listing.LastCheckedUtc = DateTime.UtcNow;

            await _listingRepo.UpdateAsync(listing);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Retailer listing ID {Id} updated", dto.Id);
        }

        public async Task DeleteListingAsync(int id)
        {
            var listing = await _listingRepo.GetByIdAsync(id);
            if (listing == null)
            {
                throw new EntityNotFoundException(nameof(RetailerListing), id);
            }

            await _listingRepo.DeleteAsync(listing);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Retailer listing ID {Id} deleted", id);
        }
    }
}
