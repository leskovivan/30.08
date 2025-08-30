using Microsoft.AspNetCore.Mvc;

namespace WebApplication8.Components
{
    [ViewComponent]
    public class TimerViewComponent : ViewComponent
    {    
        public string Invoke()
        {
            return $"Current time:{DateTime.Now.ToString("hh:mm:ss")}";
        }
    }
}
