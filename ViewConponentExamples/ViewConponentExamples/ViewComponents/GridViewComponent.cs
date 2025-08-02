using Microsoft.AspNetCore.Mvc;
using ViewConponentExamples.Models;

namespace ViewConponentExamples.ViewComponents
{
    public class GridViewComponent : ViewComponent
    {
     public  async Task<IViewComponentResult> InvokeAsync(PersonGridModel grids)
        {
            
            //ViewData["Grid"] = person; //ViewData is used to pass data to the view component
            return View("Default",grids); //involed a partial view Views/Shared/Components/Grid/Default.cshtml
        }

     
    }
    
}
