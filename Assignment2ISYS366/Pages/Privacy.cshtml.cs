using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Assignment2ISYS366.Models;

namespace Assignment2ISYS366.Pages
{
    public class PrivacyModel : PageModel
    {
        private readonly ILogger<PrivacyModel> _logger;

        public PrivacyModel(ILogger<PrivacyModel> logger)
        {
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public PersonModel? Person { get; set; }

        public void OnGet()
        {
            _logger.LogInformation("Privacy OnGet");
            LogPerson();
        }

        public void OnPost()
        {
            _logger.LogInformation("Privacy OnPost");
            LogPerson();
        }

        private void LogPerson()
        {
            if (Person != null)
            {
                _logger.LogInformation("Received Name: {Name}", Person.Name);
                _logger.LogInformation("Received Age: {Age}", Person.Age);
            }
        }
    }

}
