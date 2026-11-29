using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test.ViewModels;
using test.Date;

namespace test.Controllers
{
    public class SupScriptionsController : Controller
    {
        private readonly AppDbcontext _context;

        public SupScriptionsController(AppDbcontext context)
        {

            _context = context;
        }

        public async Task<IActionResult> 
            Index()
        {
            var allSubscript = await _context.SubScriptitems.OrderBy(s => s.NextDueDate).ToListAsync();

            var action = allSubscript.Where(s => s.IsActive).ToList();

            var viewmodel = new DashboardViewModel
            {
                Supscriptions = allSubscript,
                ActiveSubscriptionsCount = action.Count,
                NextDueSupscribtion =
                action.FirstOrDefault(),
                MonthluEstimatedtotal = action.Sum(s => s.BillingCycle == "Yearly" ? s.Amount / 12m : s.Amount)
            };
            return View(viewmodel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(DashboardViewModel model)
        {
            if (ModelState.IsValid && model.NewSupscription is not null)
            {
                _context.SubScriptitems.Add(model.NewSupscription);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var all = await _context.SubScriptitems.OrderBy(s => s.NextDueDate).ToListAsync();
            var action = all.Where(s => s.IsActive).ToList();
            model.Supscriptions = all;
            model.ActiveSubscriptionsCount = action.Count;
            model.NextDueSupscribtion = action.FirstOrDefault();
            model.MonthluEstimatedtotal = action.Sum(s => s.BillingCycle == "Yearly" ? s.Amount / 12m : s.Amount);
            return View("index", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>ToggleActive(int Id)
        {
            var item = await _context.SubScriptitems.FindAsync(Id);
           
                if (item!=null)
                {
                    item.IsActive = !item.IsActive;
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));

            }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int Id)
        {
            var item = await _context.SubScriptitems.FindAsync(Id);
            if (item != null)
            {
                _context.SubScriptitems.Remove(item);
                await
                    _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }



        }


    }


