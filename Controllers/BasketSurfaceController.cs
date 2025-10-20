using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Website.Controllers;
using Umbraco.Commerce.Common.Validation;
using UmbracoCommerceGetStarted.DTO;
using UmbracoCommerceGetStarted.Interfaces;

namespace UmbracoCommerceGetStarted.Controllers;

public class BasketSurfaceController(
    IUmbracoContextAccessor umbracoContextAccessor,
    IUmbracoDatabaseFactory databaseFactory,
    ServiceContext services,
    AppCaches appCaches,
    IProfilingLogger profilingLogger,
    IPublishedUrlProvider publishedUrlProvider,
    IStoreServices storeService, ILogger<BasketSurfaceController> logger)
    : SurfaceController(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger,
        publishedUrlProvider)
{
    [HttpPost]
    public IActionResult AddToBasket(Basket basketModel)
    {
        if (!ModelState.IsValid)
            return CurrentUmbracoPage();

        try
        {
            storeService.AddToBasket(CurrentPage!, basketModel.ProductReference, 1);
            TempData["SuccessMessage"] = "Item added to basket";
        }
        catch (ValidationException ve)
        {
            ModelState.AddModelError("ItemOutOfStock", "Sorry this product is out of stock");
            logger.LogError(ve, "An error occurred. Please see the error log for more info [AddToBasket]");
            return CurrentUmbracoPage();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred. Please see the error log for more info [AddToBasket]");
            TempData["SuccessMessage"] = "Item could not be added to basket, please try again later.";
            return CurrentUmbracoPage();
        }

        return RedirectToCurrentUmbracoPage();
    }

    [HttpPost]
    public IActionResult UpdateBasket(BasketUpdate basketUpdateModel)
    {
        if (!ModelState.IsValid)
            return CurrentUmbracoPage();

        try
        {
            storeService.UpdateBasket(CurrentPage!, basketUpdateModel);
        }
        catch (ValidationException)
        {
            ModelState.AddModelError("UpdateBasket", "Sorry, stock is low, please try reducing the amount");

            return CurrentUmbracoPage();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred. Please see the error log for more info [UpdateBasket]");
        }

        TempData["SuccessMessage"] = "Basket updated";

        return RedirectToCurrentUmbracoPage();
    }

    [HttpGet]
    public IActionResult RemoveFromBasket(BasketItemRemove removeItemId)
    {
        if (!ModelState.IsValid)
            return CurrentUmbracoPage();

        try
        {
            storeService.RemoveFromBasket(CurrentPage!, removeItemId);
        }
        catch (ValidationException)
        {
            ModelState.AddModelError("Item in Basket", "Could not remove item from basket.");

            return CurrentUmbracoPage();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred. Please see the error log for more info [RemoveFromBasket]");
        }

        TempData["SuccessMessage"] = "Item removed from basket";

        return RedirectToCurrentUmbracoPage();
    }
}