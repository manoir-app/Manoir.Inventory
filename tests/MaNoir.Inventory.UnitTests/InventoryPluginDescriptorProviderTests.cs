using MaNoir.Core.Contracts.Models.Contributions;
using System.Linq;

namespace MaNoir.Inventory.UnitTests;

[TestClass]
public sealed class InventoryPluginDescriptorProviderTests
{
    [TestMethod]
    public void Create_ShouldPutTheStockInTheKitchenAndTheRestInTheHome()
    {
        PluginDescriptor descriptor = InventoryPluginDescriptorProvider.Create("1.0.0");

        string[] PathsIn(string domain) => descriptor.Contributions
            .Where(contribution => contribution.AdminUi.Domains.Contains(domain))
            .SelectMany(contribution => contribution.AdminUi.Pages)
            .Select(page => page.RelativePath)
            .ToArray();

        CollectionAssert.AreEqual(new[] { "/stock/products", "/stock/low" }, PathsIn("kitchen"));
        CollectionAssert.AreEqual(new[] { "/overview", "/possessions/assets", "/organisation/containers", "/organisation/categories" }, PathsIn("home"));
        Assert.IsTrue(descriptor.Contributions.All(contribution => contribution.AdminUi.Domains.Count == 1));
    }
}
