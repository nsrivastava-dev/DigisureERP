using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace DigisureERP.UI.TagHelpers;

/// <summary>
/// Component-level security. Renders the element only when the current user has the
/// given permission/action; otherwise the element is suppressed entirely.
///
///   &lt;button asp-permission="MANAGE_USERS" asp-permission-op="Add"&gt;New&lt;/button&gt;
///
/// asp-permission-op defaults to View. Admins always pass.
/// </summary>
[HtmlTargetElement(Attributes = "asp-permission")]
public class PermissionTagHelper : TagHelper
{
    private readonly PermissionContext _perms;

    public PermissionTagHelper(PermissionContext perms) => _perms = perms;

    [HtmlAttributeName("asp-permission")]
    public string? Permission { get; set; }

    [HtmlAttributeName("asp-permission-op")]
    public PermissionAction Op { get; set; } = PermissionAction.View;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // Strip our markers so they never reach the rendered HTML.
        output.Attributes.RemoveAll("asp-permission");
        output.Attributes.RemoveAll("asp-permission-op");

        if (string.IsNullOrWhiteSpace(Permission)) return;
        if (!_perms.Has(Permission, Op))
            output.SuppressOutput();
    }
}
