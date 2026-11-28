using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace LocacaoMidias.Infrastructure;

/// <summary>
/// Por padrão o ASP.NET Core converte "" em null ao fazer o binding de strings.
/// Isso quebraria chamadas como <c>model.Nome.Trim()</c> nos controllers. Mantendo "" o
/// atributo [Required] continua rejeitando o valor, mas sem NullReferenceException.
/// </summary>
public sealed class KeepEmptyStringsMetadataProvider : IDisplayMetadataProvider
{
    public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
    {
        if (context.Key.ModelType == typeof(string))
        {
            context.DisplayMetadata.ConvertEmptyStringToNull = false;
        }
    }
}
