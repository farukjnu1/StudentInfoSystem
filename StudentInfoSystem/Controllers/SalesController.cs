using StudentInfoSystem.Models;
using StudentInfoSystem.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentInfoSystem.Controllers
{
    public class SalesController : Controller
    {
        // GET: Sales
        public ActionResult Index()
        {
            return View();
        }
       public JsonResult Get()
        {
            var db = new StudentDbEntities();
            var listSM = db.SaleMasters.ToList();
            return Json(listSM, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetById(long id)
        {
            VmSale oSale = null;
            var db = new StudentDbEntities();
            var oSM = db.SaleMasters.Where(x => x.SaleId == id).FirstOrDefault();
            if (oSM != null)
            {
                oSale = new VmSale();
                oSale.CreateDate = oSM.CreateDate;
                oSale.CustomerAddress = oSM.CustomerAddress;
                oSale.CustomerName = oSM.CustomerName;
                oSale.SaleId = oSM.SaleId;
                var listSaleDetail = new List<VmSale.VmSaleDetail>();
                var listSD = db.SaleDetails.Where(x => x.SaleId == id).ToList();
                foreach (var oSD in listSD)
                {
                    var oSaleDetail = new VmSale.VmSaleDetail();
                    oSaleDetail.Price = oSD.Price;
                    oSaleDetail.ProductName = oSD.ProductName;
                    oSaleDetail.Qty = oSD.Qty;
                    oSaleDetail.SaleDetailId = oSD.SaleDetailId;
                    oSaleDetail.SaleId = oSD.SaleId;
                    listSaleDetail.Add(oSaleDetail);
                }
                oSale.SaleDetails = listSaleDetail;
            }
            return Json(oSale, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Add(VmSale sm)
        {
            string message = "No action."; bool resstate = false; object resdata = null;
            using (var db = new StudentDbEntities())
            {
                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        var oSaleMaster = new SaleMaster();
                        oSaleMaster.CreateDate = sm.CreateDate;
                        oSaleMaster.CustomerAddress = sm.CustomerAddress;
                        oSaleMaster.CustomerName = sm.CustomerName;
                        db.SaleMasters.Add(oSaleMaster);
                        db.SaveChanges();
                        var listSaleDetail = new List<SaleDetail>();
                        foreach (var oSD in sm.SaleDetails)
                        {
                            var oSaleDetail = new SaleDetail();
                            oSaleDetail.Price = oSD.Price;
                            oSaleDetail.ProductName = oSD.ProductName;
                            oSaleDetail.Qty = oSD.Qty;
                            oSaleDetail.SaleDetailId = oSD.SaleDetailId;
                            oSaleDetail.SaleId = oSaleMaster.SaleId;
                            listSaleDetail.Add(oSaleDetail);
                        }
                        db.SaleDetails.AddRange(listSaleDetail);
                        db.SaveChanges();
                        tran.Commit();
                        message = "Added successfully.";
                        resstate = true;
                    }
                    catch
                    {
                        tran.Rollback();
                        message = "Addition failed.";
                        resstate = false;
                    }
                }
            }
            resdata = new { message, resstate };
            return Json(resdata);
        }

        [HttpPost]
        public JsonResult Update(VmSale sm)
        {
            string message = "No action."; bool resstate = false; object resdata = null;
            using (var db = new StudentDbEntities())
            {
                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        var oSaleMaster = db.SaleMasters.Where(x => x.SaleId == sm.SaleId).FirstOrDefault();
                        if (oSaleMaster != null)
                        {
                            oSaleMaster.CreateDate = sm.CreateDate;
                            oSaleMaster.CustomerAddress = sm.CustomerAddress;
                            oSaleMaster.CustomerName = sm.CustomerName;
                            oSaleMaster.SaleId = sm.SaleId;
                            var listSaleDetailRem = db.SaleDetails.Where(x => x.SaleId == sm.SaleId).ToList();
                            db.SaleDetails.RemoveRange(listSaleDetailRem);
                            db.SaveChanges();
                            var listSaleDetail = new List<SaleDetail>();
                            foreach (var oSD in sm.SaleDetails)
                            {
                                var oSaleDetail = new SaleDetail();
                                oSaleDetail.Price = oSD.Price;
                                oSaleDetail.ProductName = oSD.ProductName;
                                oSaleDetail.Qty = oSD.Qty;
                                oSaleDetail.SaleDetailId = oSD.SaleDetailId;
                                oSaleDetail.SaleId = oSD.SaleId;
                                listSaleDetail.Add(oSaleDetail);
                            }
                            db.SaleDetails.AddRange(listSaleDetail);
                            db.SaveChanges();
                            tran.Commit();
                            message = "Updated successfully.";
                            resstate = true;
                        }
                    }
                    catch
                    {
                        tran.Rollback();
                        message = "Addition failed.";
                        resstate = false;
                    }
                }
            }
            resdata = new { message, resstate };
            return Json(resdata);
        }

        [HttpPost]
        public JsonResult Remove(long id)
        {
            string message = "No action."; bool resstate = false; object resdata = null;
            using (var db = new StudentDbEntities())
            {
                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        var oSaleMaster = db.SaleMasters.Where(x => x.SaleId == id).FirstOrDefault();
                        if (oSaleMaster != null)
                        {
                            var listSaleDetailRem = db.SaleDetails.Where(x => x.SaleId == id).ToList();
                            db.SaleDetails.RemoveRange(listSaleDetailRem);
                            db.SaleMasters.Remove(oSaleMaster);
                            db.SaveChanges();
                            tran.Commit();
                            message = "Delete successfully.";
                            resstate = true;
                        }
                    }
                    catch
                    {
                        tran.Rollback();
                        message = "Addition failed.";
                        resstate = false;
                    }
                }
            }
            resdata = new { message, resstate };
            return Json(resdata);
        }

    }
}