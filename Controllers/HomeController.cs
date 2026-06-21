using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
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

        public async Task<ActionResult> Index()
        {
            string atualUserId = User.Identity.GetUserId();
            var contas = await db.Contas.Where(c => c.UserId == atualUserId).ToListAsync();
            var transacoes = await db.Transacaos
                .Include(t => t.Categoria)
                .Where(t => t.Conta.UserId == atualUserId)
                .ToListAsync();
            
            // Calcula o saldo real: subtrai as despesas e soma as receitas.
            // O sum() normal ia somar tudo e dar um valor errado!
            decimal balancoTotal = transacoes.Any() 
                ? transacoes.Sum(t => string.Equals(t.Categoria.Tipo, "Despesa", StringComparison.OrdinalIgnoreCase) ? -t.Valor : t.Valor)
                : 0;
            int transacoesTotais = transacoes.Count();

            // Saca as últimas 5 transações para mostrar no widget do Dashboard
            var transacoesRecentes = transacoes
                .OrderByDescending(t => t.DataTransacao)
                .ThenByDescending(t => t.Id)
                .Take(5)
                .ToList();

            // passar o sumário desta info toda para a view
            ViewBag.BalancoTotal = balancoTotal;
            ViewBag.TransacoesTotais = transacoesTotais;
            ViewBag.ContasTotais = contas.Count();
            ViewBag.TransacoesRecentes = transacoesRecentes;

            return View();
        }

        // call asincrona para a "donut" chart - a copiar a dollarwise mesmo :P
        [HttpGet]
        public async Task<JsonResult> GetChartData()
        {
            string atualUserId = User.Identity.GetUserId();

            // agrupar as transações por categoria e somar os valores
            var categoriaData = await db.Transacaos
                .Where(t => t.Conta.UserId == atualUserId)
                .GroupBy(t => t.Categoria.Nome)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Total = g.Sum(t => t.Valor)
                }).ToListAsync();
            return Json(categoriaData, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { db.Dispose(); }
            base.Dispose(disposing);
        }
    }
}