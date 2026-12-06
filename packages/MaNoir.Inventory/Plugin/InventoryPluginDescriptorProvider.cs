using MaNoir.Core.Contracts.Models.Contributions;
using MaNoir.Core.Contracts.Models.Authorization;
using System.Collections.Generic;

namespace MaNoir.Inventory;

public static class InventoryPluginDescriptorProvider
{
    public const string PluginId = "inventory";
    public const string RepositoryUrl = "https://github.com/manoir-app/Manoir.Inventory";
    public const string AdminUiAccessZoneId = "inventory.admin-ui";

    /// <summary>The application domain of possessions and storage ("Maison").</summary>
    public const string HomeDomainId = "home";

    /// <summary>The application domain of the stock of consumables ("Cuisine").</summary>
    public const string KitchenDomainId = "kitchen";

    public static PluginDescriptor Create(string version)
    {
        string resolvedVersion = string.IsNullOrWhiteSpace(version) ? "0.0.0" : version;

        return new PluginDescriptor()
        {
            Id = PluginId,
            Label = "Inventory",
            Version = resolvedVersion,
            Description = "Household stock and possessions: consumables, assets, and their storage.",
            Publisher = "MaNoir",
            RepositoryUrl = RepositoryUrl,
            DependencyRepositoryUrls = [],
            AccessZones =
            [
                new AccessZoneDefinition()
                {
                    Id = AdminUiAccessZoneId,
                    Label = "Inventory administration",
                    Description = "Access to the Inventory administration pages."
                }
            ],
            // Keep in sync with catalog.contributions in manoir.plugin.yaml, and with the domains of the front pages.
            // The stock of consumables is used in the kitchen; possessions and storage belong to the home.
            Contributions =
            [
                PagesContribution(
                    "inventory.admin.pages",
                    "Inventory",
                    "Inventory administration pages: possessions and storage.",
                    HomeDomainId,
                    [
                        Page("Inventory", "Overview", "/overview", "Overview", "Vue d'ensemble"),
                        Page("Possessions", "Assets", "/possessions/assets", "Assets and equipment", "Biens et equipements"),
                        Page("Organisation", "Containers", "/organisation/containers", "Storage locations", "Rangements"),
                        Page("Organisation", "Categories", "/organisation/categories", "Categories", "Categories"),
                    ]),
                PagesContribution(
                    "inventory.stock.pages",
                    "Stock",
                    "Stock of consumables: products, low stock and expiring.",
                    KitchenDomainId,
                    [
                        Page("Stock", "Products", "/stock/products", "Products", "Produits"),
                        Page("Stock", "LowStock", "/stock/low", "Low stock and expiring", "Stock bas et peremptions"),
                    ]),
            ],
        };
    }

    private static ContributionDefinition PagesContribution(string id, string label, string description, string domainId, List<AdminUiPageDefinition> pages)
    {
        return new ContributionDefinition()
        {
            Id = id,
            Kind = ContributionKind.AdminUiPage,
            Label = label,
            Description = description,
            CanCreateInstances = false,
            CanInstallMultipleTimes = false,
            Tags = ["inventory"],
            AdminUi = new AdminUiContributionDefinitionData()
            {
                Domains = [domainId],
                AccessZoneId = AdminUiAccessZoneId,
                RequiredAccessLevel = AccessLevel.Read,
                Pages = pages
            }
        };
    }

    private static AdminUiPageDefinition Page(string category, string name, string relativePath, string labelEn, string labelFr)
    {
        return new AdminUiPageDefinition()
        {
            Category = category,
            Name = name,
            RelativePath = relativePath,
            Labels = new Dictionary<string, string>()
            {
                ["en"] = labelEn,
                ["fr-FR"] = labelFr
            }
        };
    }
}
