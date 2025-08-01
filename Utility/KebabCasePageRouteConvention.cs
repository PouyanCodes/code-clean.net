
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Code.Clean.net.RazorPages.Utility
{
    public class KebabCasePageRouteConvention : IPageRouteModelConvention
    {
        public void Apply(PageRouteModel model)
        {
            foreach (var selector in model.Selectors)
            {
                if (selector.AttributeRouteModel?.Template is not null)
                {
                    selector.AttributeRouteModel.Template = ToKebabCase(selector.AttributeRouteModel.Template);
                }
            }
        }

        private string ToKebabCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Contains('-'))
                return input;

            var segments = input.Split('/');

            for (int i = 0; i < segments.Length; i++)
                segments[i] = Regex.Replace(segments[i], @"([a-z0-9])([A-Z])", "$1-$2").ToLower();

            return string.Join("/", segments);
        }
    }
}
