using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoCommerceGetStarted.DTO;

namespace UmbracoCommerceGetStarted.Interfaces;

public interface IStoreServices
{
    void AddToBasket(IPublishedContent currentPage, string reference, decimal quantity);
    void RemoveFromBasket(IPublishedContent currentPage, BasketItemRemove removeItemId);
    void UpdateBasket(IPublishedContent currentPage, BasketUpdate basketUpdateModel);
}
