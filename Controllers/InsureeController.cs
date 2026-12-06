using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using CarInsurance.Data;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureeController : Controller
    {
        private readonly InsuranceDbContext db = new InsuranceDbContext();

        public ActionResult Index()
        {
            return View(db.Insurees.OrderBy(insuree => insuree.LastName)
                .ThenBy(insuree => insuree.FirstName).ToList());
        }

        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var insuree = db.Insurees.Find(id.Value);
            if (insuree == null)
            {
                return HttpNotFound();
            }

            return View(insuree);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Insuree insuree)
        {
            ValidateDateOfBirth(insuree);

            if (!ModelState.IsValid)
            {
                return View(insuree);
            }

            // The quote is calculated on the server; no submitted quote value is trusted.
            insuree.Quote = QuoteCalculator.Calculate(insuree, DateTime.Today);
            db.Insurees.Add(insuree);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var insuree = db.Insurees.Find(id.Value);
            if (insuree == null)
            {
                return HttpNotFound();
            }

            return View(insuree);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id)
        {
            var insuree = db.Insurees.Find(id);
            if (insuree == null)
            {
                return HttpNotFound();
            }

            var editableProperties = new[]
            {
                "FirstName", "LastName", "EmailAddress", "DateOfBirth", "CarYear",
                "CarMake", "CarModel", "DUI", "SpeedingTickets", "CoverageType"
            };

            if (TryUpdateModel(insuree, "", editableProperties))
            {
                ValidateDateOfBirth(insuree);
                if (ModelState.IsValid)
                {
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            return View(insuree);
        }

        public ActionResult Delete(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var insuree = db.Insurees.Find(id.Value);
            if (insuree == null)
            {
                return HttpNotFound();
            }

            return View(insuree);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var insuree = db.Insurees.Find(id);
            if (insuree == null)
            {
                return HttpNotFound();
            }

            db.Insurees.Remove(insuree);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Admin()
        {
            var quotes = db.Insurees.OrderBy(insuree => insuree.LastName)
                .ThenBy(insuree => insuree.FirstName).ToList();
            return View(quotes);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }

        private void ValidateDateOfBirth(Insuree insuree)
        {
            if (insuree.DateOfBirth.HasValue && insuree.DateOfBirth.Value.Date > DateTime.Today)
            {
                ModelState.AddModelError("DateOfBirth", "Date of birth cannot be in the future.");
            }
        }
    }
}
