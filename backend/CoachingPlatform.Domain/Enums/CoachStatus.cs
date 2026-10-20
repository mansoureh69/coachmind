namespace CoachingPlatform.Domain.Enums;

public enum CoachStatus
{
    Pending = 0,      // Registered, awaiting Stripe onboarding
    Active = 1,       // Stripe onboarded, accepting clients
    Suspended = 2,    // Payment/policy issue
    Inactive = 3      // Soft-offboarded
}
