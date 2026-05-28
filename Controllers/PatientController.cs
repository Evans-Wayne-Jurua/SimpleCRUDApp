using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SimpleCRUDAppEvansJ.Models;

namespace SimpleCRUDAppEvansJ.Controllers
{
    public class PatientController : Controller
    {
        PatientBatch2DBEntities myPatients = new PatientBatch2DBEntities();
        // GET: Patient

        //in the index, we are going to display all the patients in our database,
        //so we need to create a list of patients and then pass that list to the view
        public ActionResult Index()
        {
            var displayMyPatientsData = myPatients.patient_tbl.ToList();
            return View(displayMyPatientsData);
        }

        //To add a new patient to the db
        [HttpGet]
        public ActionResult AddNewPatient()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ToAddNewPatient(patient_tbl modelThatInsertsDataForPatient)
        {
            myPatients.patient_tbl.Add(modelThatInsertsDataForPatient);
            myPatients.SaveChanges();
            TempData["successMessage"] = "Patient Added Successfully";
            return RedirectToAction("Index");
        }
    }
}