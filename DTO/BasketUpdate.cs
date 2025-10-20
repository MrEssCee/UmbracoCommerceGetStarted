namespace UmbracoCommerceGetStarted.DTO;

public class BasketUpdate
{
    public required OrderLineQuantity[] OrderLines { get; set; }
}