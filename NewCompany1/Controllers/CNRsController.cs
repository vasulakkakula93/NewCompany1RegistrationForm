using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using NewCompany1.Models;

namespace NewCompany1.Controllers
{
    public class CNRsController : Controller
    {
        private ComapnyEntities db = new ComapnyEntities();

        // GET: CNRs
        public ActionResult Index()
        {
            return View(db.CNRs.ToList());
        }

        // GET: CNRs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CNR cNR = db.CNRs.Find(id);
            if (cNR == null)
            {
                return HttpNotFound();
            }
            return View(cNR);
        }

        // GET: CNRs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CNRs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CompanyName,CompanyRegistrationNo,Type,HouseNo,Street,Landmark,City,State,Country,zipcode,FirstName,MiddleName,LastName,UserName,Gender,DateOfBirth,Email,cid")] CNR cNR)
        {
            if (ModelState.IsValid)
            {
                db.CNRs.Add(cNR);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(cNR);
        }

        // GET: CNRs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CNR cNR = db.CNRs.Find(id);
            if (cNR == null)
            {
                return HttpNotFound();
            }
            return View(cNR);
        }

        // POST: CNRs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CompanyName,CompanyRegistrationNo,Type,HouseNo,Street,Landmark,City,State,Country,zipcode,FirstName,MiddleName,LastName,UserName,Gender,DateOfBirth,Email,cid")] CNR cNR)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cNR).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cNR);
        }

        // GET: CNRs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CNR cNR = db.CNRs.Find(id);
            if (cNR == null)
            {
                return HttpNotFound();
            }
            return View(cNR);
        }

        // POST: CNRs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CNR cNR = db.CNRs.Find(id);
            db.CNRs.Remove(cNR);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
