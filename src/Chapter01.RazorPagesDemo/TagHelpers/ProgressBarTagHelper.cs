using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace RazorPagesDemo.TagHelpers;

// ============================================================================
// Session 13: A custom Tag Helper for displaying a Progress Bar
// Usage in a page:
//   <progress-bar value="75" max="100" label="Course progress" color="success"></progress-bar>
// This Tag Helper is enabled in the Pages/_ViewImports.cshtml file:
//   @addTagHelper *, RazorPagesDemo
// ============================================================================
[HtmlTargetElement("progress-bar")]
public class ProgressBarTagHelper : TagHelper
{
    // Current value
    public int Value { get; set; }

    // Maximum value
    public int Max { get; set; } = 100;

    // Label displayed above the bar
    public string Label { get; set; } = string.Empty;

    // Bootstrap color: success, primary, warning, danger, etc.
    public string Color { get; set; } = "success";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // Convert the custom <progress-bar> tag into a standard Bootstrap <div>.
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "mb-3");

        var percent = Max <= 0 ? 0 : Math.Clamp((int)Math.Round(Value * 100.0 / Max), 0, 100);

        // HtmlEncoder is used to prevent code injection (XSS) in input values.
        var safeLabel = HtmlEncoder.Default.Encode(Label);
        var safeColor = HtmlEncoder.Default.Encode(Color);

        output.Content.SetHtmlContent($"""
            <div class="d-flex justify-content-between small mb-1">
                <span>{safeLabel}</span>
                <span>{percent}%</span>
            </div>
            <div class="progress" role="progressbar" aria-valuenow="{percent}" aria-valuemin="0" aria-valuemax="100">
                <div class="progress-bar bg-{safeColor}" style="width:{percent}%"></div>
            </div>
            """);
    }
}
