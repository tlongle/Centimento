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
    public class TransacoesController : Controller
    {
        private centimento_dbEntities db = new centimento_dbEntities();

        // GET: Transacoes
        public async Task<ActionResult> Index()
        {
            string currentUserId = User.Identity.GetUserId();
            var transacaos = db.Transacaos
                .Include(t => t.Categoria)
                .Include(t => t.Conta)
                .Where(t => t.Conta.UserId == currentUserId);
            return View(await transacaos.ToListAsync());
        }

        // GET: Transacoes/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Transacao transacao = await db.Transacaos
                .Include(t => t.Categoria)
                .Include(t => t.Conta)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (transacao == null)
            {
                return HttpNotFound();
            }

            string currentUserId = User.Identity.GetUserId();
            if (transacao.Conta.UserId != currentUserId) return new HttpUnauthorizedResult();

            return View(transacao);
        }

        // GET: Transacoes/Create
        public async Task<ActionResult> Create(int? contaId)
        {
            string currentUserId = User.Identity.GetUserId();
            ViewBag.CategoriaId = new SelectList(await db.Categorias.ToListAsync(), "Id", "Nome");
            ViewBag.ContaId = new SelectList(await db.Contas.Where(c => c.UserId == currentUserId).ToListAsync(), "Id", "Nome", contaId);
            
            // Passamos a data de hoje por defeito para poupar cliques ao utilizador!
            var transacao = new Transacao { DataTransacao = DateTime.Today };
            return View(transacao);
        }

        // POST: Transacoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,ContaId,CategoriaId,Descricao,Valor,DataTransacao")] Transacao transacao)
        {
            string currentUserId = User.Identity.GetUserId();
            var conta = await db.Contas.FirstOrDefaultAsync(c => c.Id == transacao.ContaId && c.UserId == currentUserId);
            if (conta == null)
            {
                ModelState.AddModelError("ContaId", "Conta inválida ou não pertence ao utilizador.");
            }

            if (ModelState.IsValid)
            {
                db.Transacaos.Add(transacao);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.CategoriaId = new SelectList(await db.Categorias.ToListAsync(), "Id", "Nome", transacao.CategoriaId);
            ViewBag.ContaId = new SelectList(await db.Contas.Where(c => c.UserId == currentUserId).ToListAsync(), "Id", "Nome", transacao.ContaId);
            return View(transacao);
        }

        // GET: Transacoes/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Transacao transacao = await db.Transacaos.FindAsync(id);
            if (transacao == null)
            {
                return HttpNotFound();
            }

            string currentUserId = User.Identity.GetUserId();
            var conta = await db.Contas.FindAsync(transacao.ContaId);
            if (conta == null || conta.UserId != currentUserId)
            {
                return new HttpUnauthorizedResult();
            }

            ViewBag.CategoriaId = new SelectList(await db.Categorias.ToListAsync(), "Id", "Nome", transacao.CategoriaId);
            ViewBag.ContaId = new SelectList(await db.Contas.Where(c => c.UserId == currentUserId).ToListAsync(), "Id", "Nome", transacao.ContaId);
            return View(transacao);
        }

        // POST: Transacoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,ContaId,CategoriaId,Descricao,Valor,DataTransacao")] Transacao transacao)
        {
            string currentUserId = User.Identity.GetUserId();

            // Check ownership of the target transaction
            var transacaoOriginal = await db.Transacaos.Include(t => t.Conta).FirstOrDefaultAsync(t => t.Id == transacao.Id);
            if (transacaoOriginal == null || transacaoOriginal.Conta.UserId != currentUserId)
            {
                return new HttpUnauthorizedResult();
            }

            // Check ownership of the chosen account
            var conta = await db.Contas.FirstOrDefaultAsync(c => c.Id == transacao.ContaId && c.UserId == currentUserId);
            if (conta == null)
            {
                ModelState.AddModelError("ContaId", "Conta inválida ou não pertence ao utilizador.");
            }

            if (ModelState.IsValid)
            {
                db.Entry(transacaoOriginal).CurrentValues.SetValues(transacao);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.CategoriaId = new SelectList(await db.Categorias.ToListAsync(), "Id", "Nome", transacao.CategoriaId);
            ViewBag.ContaId = new SelectList(await db.Contas.Where(c => c.UserId == currentUserId).ToListAsync(), "Id", "Nome", transacao.ContaId);
            return View(transacao);
        }

        // GET: Transacoes/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Transacao transacao = await db.Transacaos
                .Include(t => t.Categoria)
                .Include(t => t.Conta)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (transacao == null)
            {
                return HttpNotFound();
            }

            string currentUserId = User.Identity.GetUserId();
            if (transacao.Conta.UserId != currentUserId) return new HttpUnauthorizedResult();

            return View(transacao);
        }

        // POST: Transacoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Transacao transacao = await db.Transacaos.Include(t => t.Conta).FirstOrDefaultAsync(t => t.Id == id);
            if (transacao == null)
            {
                return HttpNotFound();
            }

            string currentUserId = User.Identity.GetUserId();
            if (transacao.Conta.UserId != currentUserId) return new HttpUnauthorizedResult();

            db.Transacaos.Remove(transacao);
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

        [HttpGet]
        public async Task<JsonResult> GetTransacoesData()
        {
            string currentId = User.Identity.GetUserId();

            var transacoes = await db.Transacaos
                .Where(t => t.Conta.UserId == currentId)
                .Select(t => new
                {
                    Id = t.Id,
                    Descricao = t.Descricao,
                    Valor = t.Valor,
                    DataTransacao = t.DataTransacao,
                    ContaNome = t.Conta.Nome,
                    CategoriaNome = t.Categoria.Nome,
                    CategoriaTipo = t.Categoria.Tipo
                }).ToListAsync();

            // Formata os dados para o formato que a DataTable do jQuery espera receber
            var dataFormatada = transacoes.Select(t => new
            {
                t.Id,
                t.Descricao,
                t.ContaNome,
                t.CategoriaNome,
                CategoriaTipo = t.CategoriaTipo,
                // Se for Despesa, convertemos para negativo (o Javascript depois faz o resto da magia)
                Valor = (string.Equals(t.CategoriaTipo, "Despesa", StringComparison.OrdinalIgnoreCase) ? -t.Valor : t.Valor).ToString("C"),
                DataTransacao = t.DataTransacao.ToString("dd/MM/yyyy")
            });

            return Json(new { data = dataFormatada }, JsonRequestBehavior.AllowGet);
        }
    }
}
