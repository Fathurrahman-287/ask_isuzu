using Microsoft.AspNetCore.Mvc;
using ask_isuzu.Models;
using ask_isuzu.Models.UI;

namespace ask_isuzu.ViewComponents
{
    public class PaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(PaginationInfo paginationInfo)
        {
            return View(paginationInfo);
        }
    }
}