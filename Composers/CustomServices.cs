using Umbraco.Cms.Core.Composing;
using UmbracoCommerceGetStarted.Interfaces;
using UmbracoCommerceGetStarted.Services;

namespace UmbracoCommerceGetStarted.Composers
{
    public class CustomServices : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Services.AddTransient<IStoreServices, StoreServices>();
        }
    }
}
