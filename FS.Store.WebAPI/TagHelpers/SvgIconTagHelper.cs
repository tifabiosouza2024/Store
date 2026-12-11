using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FS.Store.WebAPI.TagHelpers
{
    [HtmlTargetElement("svg-icon")]
    public class SvgIconTagHelper : TagHelper
    {
        private readonly IWebHostEnvironment _environment;

        public SvgIconTagHelper(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HtmlAttributeName("name")]
        public string Name { get; set; } = string.Empty;

        [HtmlAttributeName("class")]
        public string? CssClass { get; set; }

        [HtmlAttributeName("width")]
        public int Width { get; set; } = 24;

        [HtmlAttributeName("height")]
        public int Height { get; set; } = 24;

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var path = Path.Combine(
                _environment.WebRootPath,
                "img",
                "svg_icons",
                $"{Name}.svg"
            );

            if (File.Exists(path))
            {
                var svg = await File.ReadAllTextAsync(path);

                output.TagName = null;
                output.Content.SetHtmlContent(svg);
            }
            else
            {
                output.TagName = "i";
                output.TagMode = TagMode.StartTagAndEndTag;
                output.Attributes.Clear();
                output.Content.Clear();
                output.Attributes.SetAttribute("class", $"bi bi-{Name} {CssClass}".Trim());
            }

        }
    }
}
