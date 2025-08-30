using Microsoft.AspNetCore.Mvc;
using WebApplication8.Models;

namespace WebApplication8.Components
{
    public class TopScoresViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var data = UserScore.SampleData()
                                .OrderByDescending(u => u.Score)
                                .Take(10)
                                .ToList();

            return View(data);
        }
    }
}
