using Microsoft.AspNetCore.Mvc;
using Web.UI.Models;

namespace Web.UI.Controllers
{
    public class BlogController : Controller
    {
        // /blog
        public IActionResult Index()
        {
            List<PostItemViewModel> posts = new List<PostItemViewModel>();
            for (int i = 1; i < 10; i++)
            {
                posts.Add(new PostItemViewModel
                {
                    Id = i,
                    Title = $"Post Title {i}",
                    Content = $"This is the content of post {i}.",
                    CoverImage = $"https://picsum.photos/800/450?random={i}",
                    AuthorName = $"Author {i % 4 + 1}",
                    Tags = new string[] { "Tag1", "Tag2" },
                    CategoryName = $"Category {i % 3 + 1}"
                });
            }
            return View(posts);
        }

        // /blog/details/5
        public IActionResult Details(int id)
        {
            // Sahte post detay verisi oluşturuluyor.
            PostDetailViewModel post = new PostDetailViewModel
            {
                Id = id,
                Title = $"Post Title {id}",
                Content = $"This is the content of post {id}.",
                CoverImage = $"https://picsum.photos/800/450?random={id}",
                ImageGalery = new string[]
                {
                    $"https://picsum.photos/800/450?random={id + 1}",
                    $"https://picsum.photos/800/450?random={id + 2}",
                    $"https://picsum.photos/800/450?random={id + 3}"
                },
                AuthorName = $"Author {id % 4 + 1}",
                Tags = new string[] { "Tag1", "Tag2" },
                CategoryName = $"Category {id % 3 + 1}",
                PublishedDate = DateTime.Now.AddDays(-id)
            };
            return View(post);
        }
    }
}
