using Microsoft.AspNetCore.Mvc.Razor;

namespace TeAyudo.Models;

public abstract class LayoutRazorPage<TModel> : RazorPage<TModel>
{
    protected LayoutRazorPage()
    {
        Layout = "_Layout";
    }
}
