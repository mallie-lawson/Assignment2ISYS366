using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Assignment2ISYS366.Models;

namespace Assignment2ISYS366.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public PersonModel? Person { get; set; }

        public void OnGet()
        {
            _logger.LogInformation("Index OnGet");

            if(Person != null)
            {
                LogPerson();
            }
        }

        public IActionResult OnPost()
        {
            if (Person == null)
            {
                ModelState.AddModelError(string.Empty, "Person not provided or binding failed.");
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            LogPerson();

            return RedirectToPage("Privacy", new
            {
                Name = Person.Name,
                Age = Person.Age
            });
        }

        private void LogPerson()
        {
            _logger.LogInformation("Name={Name}", Person?.Name);
            _logger.LogInformation("Age={Age}", Person?.Age);
        }
    }
}
