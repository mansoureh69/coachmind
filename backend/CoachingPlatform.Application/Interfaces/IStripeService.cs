namespace CoachingPlatform.Application.Interfaces;

public interface IStripeService
{
    /// <summary>Creates a Stripe Connect Express onboarding link for a new coach.</summary>
    Task<string> CreateOnboardingLinkAsync(Guid coachId, string email, string returnUrl, CancellationToken ct = default);

    /// <summary>Creates a payment intent on the coach's connected account with platform fee.</summary>
    Task<string> CreatePaymentIntentAsync(
        string connectedAccountId,
        decimal amount,
        string currency,
        decimal platformFeeDecimal,
        CancellationToken ct = default);

    /// <summary>Creates a subscription for a coach's monthly plan.</summary>
    Task<string> CreateSubscriptionAsync(
        string customerId,
        string priceId,
        string connectedAccountId,
        CancellationToken ct = default);

    /// <summary>Parses and validates an incoming Stripe webhook event.</summary>
    object ConstructWebhookEvent(string json, string signature);
}
