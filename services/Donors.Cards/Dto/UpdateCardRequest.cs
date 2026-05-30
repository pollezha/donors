namespace Donors.Cards.Dto;
public sealed record UpdateCardRequest : CreateCardRequest
{
    public UpdateCardRequest(string Name, Donors.Shared.Storage.Models.DonorType DonorType)
        : base(Name, DonorType) { }
}
