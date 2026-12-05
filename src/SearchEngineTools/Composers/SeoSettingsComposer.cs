using Microsoft.Extensions.DependencyInjection;
using SearchEngineTools.PropertyEditors;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace SearchEngineTools.Composers
{
    public class SeoSettingsComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder) => builder.Services.AddSingleton<SeoSettingsIndexValueFactory>();
    }
}
