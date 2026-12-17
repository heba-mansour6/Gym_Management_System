
using Gym_Management_System.Contexts;
using Gym_Management_System.IRepositories;
using Gym_Management_System.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository _planRepository)
        {
            this._planRepository = _planRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);

            return View(plans);
        }
    }
}
