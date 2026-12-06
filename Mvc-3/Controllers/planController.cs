using Microsoft.AspNetCore.Mvc;
using Mvc_3.Repositories;

namespace Mvc_3.Controllers
{
    public class planController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public planController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planRepository.GetAllPlansAsync(cancellationToken);
            return View(plans);
        }

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan id.";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.isactive)
            {
                TempData["ErrorMessage"] = "Inactive plans can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            var hasMemberships = await _membershipRepository.AnyAsync(m => m.planid == id, cancellationToken);
            if (hasMemberships)
            {
                TempData["ErrorMessage"] = "This plan has memberships, so it can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        #endregion
    }
}
