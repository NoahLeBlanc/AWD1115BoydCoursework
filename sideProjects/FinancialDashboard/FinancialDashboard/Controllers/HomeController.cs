using FinancialDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinancialDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;

        public HomeController( ApplicationDbContext context )
        {
            this.context = context;
        }

        public void ProgressYear( string? UserId )
        {
            if (UserId == null) return;

            var investments = context.Investments
                .Where(l => l.UserId == UserId)
                .Include(i => i.EarningMethod)
                .ToList();

            foreach (var investment in investments)
            {
                investment.InvestmentValue += investment.EarningMethod?
                    .CalculateEarnings(
                        investment.InvestmentAmount,
                        investment.InvestmentLengthInYears
                    ) ?? 0;

                context.Investments.Update(investment);
            }

            context.SaveChanges();
        }

        public IActionResult Index()
        {
            var username = User.Identity?.Name;

            var viewModel = new HomeViewModel
            {
                EarningMethods = context.EarningMethods.ToList(),
                Investments = context.Investments.ToList()
            };

            ViewBag.Balance = context.Users
                .Where(u => u.UserName == username)
                .Select(u => u.Balance)
                .FirstOrDefault();

            return View(viewModel);
        }

        public IActionResult PlaceInvestment()
        {
            var viewModel = new PlaceInvestmentViewModel
            {
                EarningMethods = context.EarningMethods.ToList()
            };

            return View(viewModel);
        }

        public IActionResult Deposit()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Deposit( decimal amount )
        {
            var username = User.Identity?.Name;

            var user = context.Users
                .FirstOrDefault(u => u.UserName == username);

            if (user != null)
            {
                user.Balance += amount;
                context.Users.Update(user);
                await context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}