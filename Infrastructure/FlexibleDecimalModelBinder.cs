using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LocacaoMidias.Infrastructure;

/// <summary>
/// Model binder para campos decimais que aceita tanto ponto (inputs HTML number)
/// quanto vírgula (padrão pt-BR).
/// </summary>
public sealed class FlexibleDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);

        var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueProviderResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);
        var rawValue = valueProviderResult.FirstValue?.Trim();

        if (string.IsNullOrEmpty(rawValue))
        {
            return Task.CompletedTask;
        }

        var culture = ResolveCulture(rawValue);
        if (decimal.TryParse(rawValue, NumberStyles.Number, culture, out var parsed))
        {
            bindingContext.Result = ModelBindingResult.Success(parsed);
            return Task.CompletedTask;
        }

        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            $"O valor '{rawValue}' não é um número decimal válido.");

        return Task.CompletedTask;
    }

    private static CultureInfo ResolveCulture(string value)
    {
        var lastComma = value.LastIndexOf(',');
        var lastDot = value.LastIndexOf('.');

        if (lastComma >= 0 && lastDot >= 0)
        {
            return lastComma > lastDot
                ? CultureInfo.GetCultureInfo("pt-BR")
                : CultureInfo.InvariantCulture;
        }

        return lastComma >= 0
            ? CultureInfo.GetCultureInfo("pt-BR")
            : CultureInfo.InvariantCulture;
    }
}

/// <summary>
/// Provider que registra <see cref="FlexibleDecimalModelBinder"/> para decimal e decimal?.
/// </summary>
public sealed class FlexibleDecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var modelType = context.Metadata.UnderlyingOrModelType;
        if (modelType == typeof(decimal))
        {
            return new FlexibleDecimalModelBinder();
        }

        return null;
    }
}
