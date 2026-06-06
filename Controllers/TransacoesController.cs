using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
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
        public ActionResult Index()
        {
            var transacaos = db.Transacaos.Include(t => t.Categoria).Include(t => t.Conta);
            return View(transacaos.ToList());
        }

        // GET: Transacoes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Transacao transacao = db.Transacaos.Find(id);
            if (transacao == null)
            {
                return HttpNotFound();
            }
            return View(transacao);
        }

        // GET: Transacoes/Create
        public ActionResult Create()
        {
            ViewBag.CategoriaId = new SelectList(db.Categorias, "Id", "Nome");
            ViewBag.ContaId = new SelectList(db.Contas, "Id", "Nome");
            return View();
        }

        // POST: Transacoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,ContaId,CategoriaId,Descricao,Valor,DataTransacao")] Transacao transacao)
        {
            if (ModelState.IsValid)
            {
                db.Transacaos.Add(transacao);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoriaId = new SelectList(db.Categorias, "Id", "Nome", transacao.CategoriaId);
            ViewBag.ContaId = new SelectList(db.Contas, "Id", "Nome", transacao.ContaId);
            return View(transacao);
        }

        // GET: Transacoes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Transacao transacao = db.Transacaos.Find(id);
            if (transacao == null)
            {
                return HttpNotFound();
            }
            ViewBag.CategoriaId = new SelectList(db.Categorias, "Id", "Nome", transacao.CategoriaId);
            ViewBag.ContaId = new SelectList(db.Contas, "Id", "Nome", transacao.ContaId);
            return View(transacao);
        }

        // POST: Transacoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ContaId,CategoriaId,Descricao,Valor,DataTransacao")] Transacao transacao)
        {
            if (ModelState.IsValid)
            {
                db.Entry(transacao).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CategoriaId = new SelectList(db.Categorias, "Id", "Nome", transacao.CategoriaId);
            ViewBag.ContaId = new SelectList(db.Contas, "Id", "Nome", transacao.ContaId);
            return View(transacao);
        }

        // GET: Transacoes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Transacao transacao = db.Transacaos.Find(id);
            if (transacao == null)
            {
                return HttpNotFound();
            }
            return View(transacao);
        }

        // POST: Transacoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Transacao transacao = db.Transacaos.Find(id);
            db.Transacaos.Remove(transacao);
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

        [HttpGet]
        public JsonResult GetTransacoesData()
        {
            // dar fetch do userId
            string currentId = User.Identity.GetUserId();

            // fetch apenas das suas transações
            var transacoes = db.Transacaos
                .Where(t => t.Conta.UserId == currentId)
                .Select(t => new
                {
                    Id = t.Id,
                    Descricao = t.Descricao,
                    Valor = t.Valor,
                    DataTransacao = t.DataTransacao,
                    ContaNome = t.Conta.Nome,
                    CategoriaNome = t.Categoria.Nome
                }).ToList();

            var dataFormatada = transacoes.Select(t => new
            {
                t.Id,
                t.Descricao,
                t.ContaNome,
                t.CategoriaNome,
                Valor = t.Valor.ToString("C"),
                DataTransacao = t.DataTransacao.ToString("dd/MM/yyyy")
            });

            return Json(new {data = dataFormatada}, JsonRequestBehavior.AllowGet);
        }
    }
}
