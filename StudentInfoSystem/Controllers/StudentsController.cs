using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using StudentInfoSystem.Models;

namespace StudentInfoSystem.Controllers
{
    public class StudentsController : Controller
    {
        [HttpGet]
        public ActionResult Crud(int? id)
        {
            var db = new StudentDbEntities();
            var oStudent = (from o in db.Students where o.StudentID == id select o).FirstOrDefault();
            oStudent = oStudent == null ? new Student() : oStudent;
            ViewData["List"] = db.Students.ToList();
            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "CourseName");
        return View(oStudent);
  }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crud(Student model, HttpPostedFileBase img)
        {
            string fileName = "";
            if (img != null)
            {
                fileName = img.FileName;
                string picture = System.IO.Path.GetFileName(img.FileName);
                string path = System.IO.Path.Combine(Server.MapPath("~/Picture"), picture);
                img.SaveAs(path);
            }
            var db = new StudentDbEntities();
            var oStudent = db.Students.Find(model.StudentID);
            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "CourseName");            if (oStudent == null)
            {
                #region insert
                model.Photo = "/Picture/" + fileName;
                db.Students.Add(model);
                #endregion
                ViewBag.Message = "Saves successfully.";
            }
            else
            {
                #region update
                oStudent.StudentName = model.StudentName;
                oStudent.Gender = model.Gender;
                oStudent.AdmissionDate = model.AdmissionDate;
                oStudent.Email = model.Email;
                oStudent.Age = model.Age;
                oStudent.CourseID = model.CourseID;
                oStudent.Photo = "/Picture/" + fileName;
                #endregion
                ViewBag.Message = "Updated successfully.";
            }
            db.SaveChanges();
            ViewData["List"] = db.Students.ToList();
            return RedirectToAction("Crud");
        }
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var db = new StudentDbEntities();
            var oStudent = (from o in db.Students where o.StudentID == id select o).FirstOrDefault();
            if (oStudent != null)
            {
                db.Students.Remove(oStudent);
                db.SaveChanges();
            }
            return RedirectToAction("Crud");
        }
    }
}
