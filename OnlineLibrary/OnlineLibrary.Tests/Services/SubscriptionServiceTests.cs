using Moq;
using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Services;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Enums;
using OnlineLibrary.Domain.Interfaces;

namespace OnlineLibrary.Tests.Services;

/// <summary>
/// Модульні тести для сервісу підписок SubscriptionService.
/// </summary>
public class SubscriptionServiceTests
{
    private readonly Mock<ISubscriptionRepository> _subscriptionRepoMock = new();
    private readonly SubscriptionService _subscriptionService;

    public SubscriptionServiceTests()
    {
        _subscriptionService = new SubscriptionService(_subscriptionRepoMock.Object);
    }

    [Fact]
    public async Task SubscribeAsync_ShouldApplyAnnualDiscount_WhenDurationIs12Months()
    {
        _subscriptionRepoMock.Setup(r => r.GetActiveByUserIdAsync(1))
            .ReturnsAsync((Subscription?)null);

        var dto = new CreateSubscriptionDto(UserId: 1, PlanType: SubscriptionPlanType.Standard, DurationMonths: 12);
        var result = await _subscriptionService.SubscribeAsync(dto);

        // 199 * 12 * 0.85 = 2029.80
        Assert.Equal(2029.80m, result.Price);
        Assert.Equal(SubscriptionStatus.Active, result.Status);
        _subscriptionRepoMock.Verify(r => r.AddAsync(It.IsAny<Subscription>()), Times.Once);
    }

    [Fact]
    public async Task SubscribeAsync_ShouldCancelPreviousActiveSubscription_WhenSubscribingAgain()
    {
        var oldSubscription = new Subscription
        {
            Id = 5,
            UserId = 1,
            PlanType = SubscriptionPlanType.Standard,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow.AddDays(-10),
            EndDate = DateTime.UtcNow.AddDays(20)
        };

        _subscriptionRepoMock.Setup(r => r.GetActiveByUserIdAsync(1))
            .ReturnsAsync(oldSubscription);

        var dto = new CreateSubscriptionDto(UserId: 1, PlanType: SubscriptionPlanType.Premium, DurationMonths: 1);
        var result = await _subscriptionService.SubscribeAsync(dto);

        Assert.Equal(SubscriptionStatus.Cancelled, oldSubscription.Status);
        Assert.Equal(349m, result.Price);
        _subscriptionRepoMock.Verify(r => r.UpdateAsync(oldSubscription), Times.Once);
        _subscriptionRepoMock.Verify(r => r.AddAsync(It.IsAny<Subscription>()), Times.Once);
    }

    [Fact]
    public async Task SubscribeAsync_ShouldThrow_WhenDurationIsInvalid()
    {
        var dto = new CreateSubscriptionDto(UserId: 1, PlanType: SubscriptionPlanType.Premium, DurationMonths: 24);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _subscriptionService.SubscribeAsync(dto));
    }
}
