using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace RazorPagesDemo.TagHelpers;

// ============================================================================
// جلسه ۱۳: یک Tag Helper سفارشی برای نمایش نوار پیشرفت (Progress Bar)
// نحوه استفاده در صفحه:
//   <progress-bar value="75" max="100" label="پیشرفت دوره" color="success"></progress-bar>
// فعال‌سازی این Tag Helper در فایل Pages/_ViewImports.cshtml انجام شده است:
//   @addTagHelper *, RazorPagesDemo
// ============================================================================
[HtmlTargetElement("progress-bar")]
public class ProgressBarTagHelper : TagHelper
{
    // مقدار فعلی
    public int Value { get; set; }

    // بیشترین مقدار
    public int Max { get; set; } = 100;

    // برچسب نمایش داده شده در بالای نوار
    public string Label { get; set; } = string.Empty;

    // رنگ Bootstrap: success، primary، warning، danger و ...
    public string Color { get; set; } = "success";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // تگ سفارشی <progress-bar> را به یک <div> استاندارد Bootstrap تبدیل می‌کنیم.
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "mb-3");

        var percent = Max <= 0 ? 0 : Math.Clamp((int)Math.Round(Value * 100.0 / Max), 0, 100);

        // HtmlEncoder برای جلوگیری از تزریق کد (XSS) در مقادیر ورودی استفاده می‌شود.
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
