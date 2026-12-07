using System.Text.Json;
using Microsoft.Extensions.Logging;
using SearchEngineTools.Models;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors;

namespace SearchEngineTools.PropertyEditors
{
    public sealed class SeoSettingsIndexValueFactory(ILogger<SeoSettingsIndexValueFactory> logger) : IPropertyIndexValueFactory
    {
        public static string TitleFieldName(string propertyAlias) => propertyAlias + "Title";
        public static string DescriptionFieldName(string propertyAlias) => propertyAlias + "Description";

        public IEnumerable<IndexValue> GetIndexValues(IProperty property, string? culture, string? segment, bool published, IEnumerable<string> availableCultures, IDictionary<Guid, IContentType> contentTypeDictionary)
        {
            if ( property.GetValue(culture, segment, published) is not string json || string.IsNullOrEmpty(json)) { return []; }
            SeoSettingsProperty? value;

            try
            {
                value = JsonSerializer.Deserialize<SeoSettingsProperty>(json);
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Invalid SEO Settings JSON on property {Alias}; Data not indexed.", property.Alias);
                return [];
            }

            if (value is null) { return []; }

            return
            [
                new IndexValue { Culture = culture, FieldName = TitleFieldName(property.Alias), Values = [value.Title?.Trim()] },
                new IndexValue { Culture = culture, FieldName = DescriptionFieldName(property.Alias), Values = [value.MetaDescription?.Trim()] },
            ];
        }
    }
}
