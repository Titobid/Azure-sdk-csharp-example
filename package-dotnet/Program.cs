using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Storage;
using Azure.ResourceManager.Storage.Models;

class Program
{
    static async Task Main()
    {
        
        string subscriptionId = "b71091e7-b286-4cee-9aad-d95451d1e865";
        string resourceGroupName = "my-sdk-rg";
        string location = "canadacentral";
        string storageAccountName = "helloworld1234dt"; 

       
        var credential = new DefaultAzureCredential();
        var armClient = new ArmClient(credential, subscriptionId);

        // 2. Create resource group
        var subscription = armClient.GetSubscriptionResource(
            SubscriptionResource.CreateResourceIdentifier(subscriptionId));

        var rgOperation = await subscription.GetResourceGroups()
            .CreateOrUpdateAsync(
                Azure.WaitUntil.Completed,
                resourceGroupName,
                new ResourceGroupData(location));

        var resourceGroup = rgOperation.Value;
        Console.WriteLine($"Resource group: {resourceGroup.Data.Name}");

        // 3. Create storage account (for blobs)
        var storageAccounts = resourceGroup.GetStorageAccounts();

        var createParams = new StorageAccountCreateOrUpdateContent(
            new StorageSku(StorageSkuName.StandardLrs),
            StorageKind.StorageV2,
            location);

        var storageOperation = await storageAccounts.CreateOrUpdateAsync(
            Azure.WaitUntil.Completed,
            storageAccountName,
            createParams);

        var storageAccount = storageOperation.Value;
        Console.WriteLine($"Storage account: {storageAccount.Data.Name}");
        Console.WriteLine($"Blob endpoint: {storageAccount.Data.PrimaryEndpoints.BlobUri}");
        
    }
}
