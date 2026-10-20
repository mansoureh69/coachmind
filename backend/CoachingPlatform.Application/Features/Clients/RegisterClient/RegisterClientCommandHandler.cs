using CoachingPlatform.Application.Common;
using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;
using MediatR;

namespace CoachingPlatform.Application.Features.Clients.RegisterClient;

internal sealed class RegisterClientCommandHandler(
    IClientRepository clientRepository,
    ITenantContext tenantContext,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterClientCommand, Result<RegisterClientResponse>>
{
    public async Task<Result<RegisterClientResponse>> Handle(
        RegisterClientCommand request,
        CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.Current;
        var email = new Email(request.Email);

        var existing = await clientRepository.GetByEmailAsync(tenantId, email, cancellationToken);
        if (existing is not null)
            return Result<RegisterClientResponse>.Failure("A client with this email already exists for this coach.");

        var client = Client.Register(tenantId, email, request.FullName, request.ClerkUserId);
        await clientRepository.AddAsync(client, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RegisterClientResponse>.Success(new RegisterClientResponse(client.Id, email.Value));
    }
}
