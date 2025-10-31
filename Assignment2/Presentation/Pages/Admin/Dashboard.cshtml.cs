using BusinessLogic.Services;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly IArticleRepo _article;
        private readonly ICategoryRepo _category;
        private readonly ISystemAccountRepo _account;
        private readonly IHubContext<AppHub> _hub;

        public DashboardModel(
            IArticleRepo article, ICategoryRepo category,
            ISystemAccountRepo account, IHubContext<AppHub> hub)
        {
            _article = article;
            _category = category;
            _account = account;
            _hub = hub;
        }

        public async Task<IActionResult> OnGetDashboardSummary()
        {
            var articles = await _article.AllAsync();
            var accounts = await _account.AllAsync();
            var categories = await _category.AllAsync();

            var data = new
            {
                articles = articles.Count,
                accounts = accounts.Count,
                categories = categories.Count,
            };
            return new JsonResult(data);
        }
        public void OnGet()
        {
        }
    }
}
