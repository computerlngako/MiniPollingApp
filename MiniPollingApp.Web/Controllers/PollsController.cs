using Microsoft.AspNetCore.Mvc;
using MiniPollingApp.Infrastructure.Entities;
using MiniPollingApp.Services.Services;

namespace MiniPollingApp.Web.Controllers
{
    public class PollsController : Controller
    {
        private readonly IPollService _pollService;

        public PollsController(IPollService pollService)
        {
            _pollService = pollService;
        }

        public IActionResult Index()
        {
            var polls = _pollService.GetAllPolls();
            return View(polls);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Poll poll, string OptionsInput)
        {
            if (!ModelState.IsValid) return View(poll);

            // Parse comma-separated options
            poll.Options = OptionsInput.Split(',')
                                       .Select(o => new PollOption { Text = o.Trim() })
                                       .ToList();

            _pollService.CreatePoll(poll);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vote(int pollId, int optionId)
        {
            _pollService.Vote(pollId, optionId);
            return RedirectToAction(nameof(Results), new { id = pollId });
        }

        public IActionResult Results(int id)
        {
            var poll = _pollService.GetPollById(id);
            if (poll == null) return NotFound();
            return View(poll);
        }
    }
}
