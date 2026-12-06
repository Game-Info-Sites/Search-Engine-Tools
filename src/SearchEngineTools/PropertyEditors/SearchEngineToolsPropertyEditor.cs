using Umbraco.Cms.Core.PropertyEditors;

namespace SearchEngineTools.PropertyEditors
{
    [DataEditor(Constants.ContentDates, ValueEditorIsReusable = true, ValueType = "JSON")]
    public class ContentDatesPropertyEditor(IDataValueEditorFactory dataValueEditorFactory) : DataEditor(dataValueEditorFactory);

    [DataEditor(Constants.SeoSettings, ValueEditorIsReusable = true, ValueType = "JSON")]
    public class SeoSettingsPropertyEditor(IDataValueEditorFactory dataValueEditorFactory, SeoSettingsIndexValueFactory indexValueFactory) : DataEditor(dataValueEditorFactory)
    {
        public override IPropertyIndexValueFactory PropertyIndexValueFactory => indexValueFactory;
    }
}
