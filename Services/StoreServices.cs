using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Commerce.Common.Validation;
using Umbraco.Commerce.Core.Api;
using Umbraco.Commerce.Core.Models;
using Umbraco.Commerce.Core.Services;
using Umbraco.Commerce.Extensions;
using UmbracoCommerceGetStarted.DTO;
using UmbracoCommerceGetStarted.Interfaces;

namespace UmbracoCommerceGetStarted.Services;

public class StoreServices(
    IUmbracoCommerceApi commerceApi, 
    ILogger<IStoreService> logger) : IStoreServices
{
    public StoreReadOnly? GetStore(IPublishedContent page, string alias, Fallback fallback)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(alias);

        return page.Value<StoreReadOnly>(alias, fallback: fallback);
    }

    public void AddToBasket(IPublishedContent currentPage, string reference, decimal quantity)
    {
        commerceApi.Uow.Execute(uow =>
        {
            var store = GetStore(currentPage!);

            if (store == null) return;

            try
            {
                var order = commerceApi.GetOrCreateCurrentOrder(store.Id)
                    .AsWritable(uow)
                    .AddProduct(reference, 1);

                commerceApi.SaveOrder(order);

                uow.Complete();
            }

            catch (ValidationException ve)
            {
                throw new ValidationException(ve.Errors);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred. Object was null.");
            }
        });
    }

    public void RemoveFromBasket(IPublishedContent currentPage, BasketItemRemove removeItemId)
    {
        commerceApi.Uow.Execute(uow =>
        {
            var store = GetStore(currentPage!);

            if (store == null) return;

            try
            {
                var order = commerceApi.GetOrCreateCurrentOrder(store.Id)
                                .AsWritable(uow)
                                .RemoveOrderLine(removeItemId.OrderLineId);

                commerceApi.SaveOrder(order);

                uow.Complete();
            }
            catch (ArgumentNullException ane)
            {
                throw new ArgumentNullException(ane.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred. Object was null.");
            }
        });
    }

    public void UpdateBasket(IPublishedContent currentPage, BasketUpdate basketUpdateModel)
    {
        commerceApi.Uow.Execute(uow =>
        {
            var store = GetStore(currentPage!);

            if (store == null) return;
            try
            {
                var order = commerceApi.GetOrCreateCurrentOrder(store.Id)
                    .AsWritable(uow);

                foreach (var orderLine in basketUpdateModel.OrderLines)
                {
                    order.WithOrderLine(orderLine.OrderId)
                        .SetQuantity(orderLine.Quantity);
                }

                commerceApi.SaveOrder(order);
                uow.Complete();
            }
            catch (ArgumentNullException ane)
            {
                throw new ArgumentNullException(ane.Message);
            }
            catch (ValidationException ve)
            {
                throw new ValidationException(ve.Errors);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred. Object was null.");
            }
        });
    }

    private StoreReadOnly? GetStore(IPublishedContent currentPage)
    {
        return GetStore(currentPage, "store", fallback: Fallback.ToAncestors);
    }
}