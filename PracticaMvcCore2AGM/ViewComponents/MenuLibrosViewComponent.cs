using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2AGM.Repositories;

namespace PracticaMvcCore2AGM.ViewComponents
{
    public class MenuLibrosViewComponent : ViewComponent
    {
        private RepositoryLibros repo;

        public MenuLibrosViewComponent(RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<string> generos = await this.repo.GetGenerosAsync();
            return View(generos);
        }
    }
}
