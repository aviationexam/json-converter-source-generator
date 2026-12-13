// ReSharper disable once CheckNamespace
namespace Aviationexam.GeneratedJsonConverters.Attributes;

// ReSharper disable once InvalidXmlDocComment
/// <summary>
/// When placed on an enum, indicates that generator should not report missing <see cref="EnumJsonConverterAttribute" />
/// </summary>
[System.AttributeUsage(System.AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
#if AVI_EJC_SOURCE_GENERATOR
// The generator finds this attribute by name. Its copy has no System.Text.Json reference, so a net8.0 or net9.0 host can load the generator
public sealed class DisableEnumJsonConverterAttribute : System.Attribute;
#else
public sealed class DisableEnumJsonConverterAttribute : System.Text.Json.Serialization.JsonAttribute;
#endif
