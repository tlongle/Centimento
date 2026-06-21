using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Centimento.Models;
using Microsoft.AspNet.Identity;

namespace Centimento.Controllers
{
    [Authorize]
    public class ContasController : Controller
    {
        private centimento_dbEntities db = new centimento_dbEntities();

        // GET: Contas
        public async Task<ActionResult> Index()
        {
            string currentUserId = User.Identity.GetUserId();
            var contas = await db.Contas.Where(c => c.UserId == currentUserId).ToListAsync();
            return View(contas);
        }

        // GET: Contas/MasterDetail
        public async Task<ActionResult> MasterDetail()
        {
            string currentUserId = User.Identity.GetUserId();
            var contas = await db.Contas.Where(c => c.UserId == currentUserId).ToListAsync();
            return View(contas);
        }

        // GET: Contas/GetTransactionsForAccount?contaId=5
        [HttpGet]
        public async Task<JsonResult> GetTransactionsForAccount(int contaId)
        {
            string currentUserId = User.Identity.GetUserId();
            
            // Segurança em primeiro lugar: garante que a conta pertence mesmo a quem está logado!
            var conta = await db.Contas.FirstOrDefaultAsync(c => c.Id == contaId && c.UserId == currentUserId);
            if (conta == null)
            {
                return Json(new { data = new List<object>() }, JsonRequestBehavior.AllowGet);
            }

            var transacoes = await db.Transacaos
                .Where(t => t.ContaId == contaId)
                .Select(t => new
                {
                    t.Id,
                    t.Descricao,
                    t.Valor,
                    t.DataTransacao,
                    CategoriaNome = t.Categoria.Nome,
                    CategoriaTipo = t.Categoria.Tipo
                }).ToListAsync();

            var dataFormatada = transacoes.Select(t => new
            {
                t.Id,
                t.Descricao,
                t.CategoriaNome,
                CategoriaTipo = t.CategoriaTipo,
                // Se for Despesa, negamos o valor para o JS saber que tem de pintar a vermelho
                Valor = (string.Equals(t.CategoriaTipo, "Despesa", StringComparison.OrdinalIgnoreCase) ? -t.Valor : t.Valor).ToString("C"),
                DataTransacao = t.DataTransacao.ToString("dd/MM/yyyy")
            });

            return Json(new { data = dataFormatada }, JsonRequestBehavior.AllowGet);
        }

        // GET: Contas/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Conta conta = await db.Contas.FindAsync(id);
            if (conta == null)
            {
                return HttpNotFound();
            }

            string currentUserId = User.Identity.GetUserId();
            if (conta.UserId != currentUserId) return new HttpUnauthorizedResult();
            return View(conta);
        }

        // GET: Contas/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Contas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Nome")] Conta conta)
        {
            if (ModelState.IsValid)
            {
                conta.UserId = User.Identity.GetUserId();
                db.Contas.Add(conta);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(conta);
        }

        // GET: Contas/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Conta conta = await db.Contas.FindAsync(id);
            if (conta == null)
            {
                return HttpNotFound();
            }
            string currentUserId = User.Identity.GetUserId();
            if (conta.UserId != currentUserId) return new HttpUnauthorizedResult();
            return View(conta);
        }

        // POST: Contas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Nome,UserId")] Conta conta)
        {
            string currentUserId = User.Identity.GetUserId();
            if (conta.UserId != currentUserId) return new HttpUnauthorizedResult();

            if (ModelState.IsValid)
            {
                db.Entry(conta).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(conta);
        }

        // GET: Contas/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Conta conta = await db.Contas.FindAsync(id);
            if (conta == null)
            {
                return HttpNotFound();
            }
            string currentUserId = User.Identity.GetUserId();
            if (conta.UserId != currentUserId) return new HttpUnauthorizedResult();
            return View(conta);
        }

        // POST: Contas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Conta conta = await db.Contas.FindAsync(id);
            if (conta == null)
            {
                return HttpNotFound();
            }
            string currentUserId = User.Identity.GetUserId();
            if (conta.UserId != currentUserId) return new HttpUnauthorizedResult();

            db.Contas.Remove(conta);
            await db.SaveChangesAsync();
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
