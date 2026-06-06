using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Centimento.Models;
using Microsoft.AspNet.Identity;

namespace Centimento.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private centimento_dbEntities db = new centimento_dbEntities();

        public ActionResult Index()
        {
            string atualUserId = User.Identity.GetUserId();
            var contas = db.Contas.Where(c => c.UserId == atualUserId).ToList();
            var transacoes = db.Transacaos.Where(t => t.Conta.UserId == atualUserId).ToList();
            decimal balancoTotal = transacoes.Sum(t => t.Valor);
            int transacoesTotais = transacoes.Count();

            // passar o sumário desta info toda para a view

            ViewBag.BalancoTotal = balancoTotal;
            ViewBag.TransacoesTotais = transacoesTotais;
            ViewBag.ContasTotais = contas.Count();

            return View();
        }

        // call asincrona para a "donut" chart - a copiar a dollarwise mesmo :P

        [HttpGet]
        public JsonResult GetDonutData()
        {
            string atualUserId = User.Identity.GetUserId();

            // agrupar as transações por categoria e somar os valores
            var categoriaData = db.Transacaos
                .Where(t => t.Conta.UserId == atualUserId)
                .GroupBy(t => t.Categoria.Nome)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Total = g.Sum(t => t.Valor)
                }).ToList();
            return Json(categoriaData, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) {db.Dispose();}
            base.Dispose(disposing);
        }
    }
}