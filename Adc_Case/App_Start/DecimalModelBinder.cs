using System;
using System.Globalization;
using System.Web.Mvc;

public class DecimalModelBinder : IModelBinder
{
    public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
    {
        var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueProviderResult == null) return null;

        var value = valueProviderResult.AttemptedValue;

        if (string.IsNullOrWhiteSpace(value)) return null;

        // Virgül ve noktayı normalize et
        value = value.Replace(",", ".");

        decimal parsedValue;
        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedValue))
        {
            return parsedValue;
        }

        bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Geçerli bir sayı giriniz.");
        return null;
    }
}
