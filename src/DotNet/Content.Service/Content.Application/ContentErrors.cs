using BuildingBlocks.Core.Domain.Shared;

namespace Content.Application;

public static class ContentErrors
{
    public static readonly Error InvalidCampaign = new("Content.InvalidCampaign", "The campaign is invalid.");
    public static readonly Error CampaignNotFound = new("Content.Campaign.NotFound", "The campaign was not found.");
}
