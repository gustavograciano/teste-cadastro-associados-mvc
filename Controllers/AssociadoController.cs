
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Teste_Cadastro_Associados_MVC.Models;

namespace Teste_Cadastro_Associados_MVC.Controllers
{
  
    public class AssociadoController : Controller
    {
        private List<Associado> associados = new List<Associado>();  // Simulação de dados em memória

        public ActionResult Index()
        {
            return View(associados);
        }

        public ActionResult AdicionarAssociado(Associado associado)
        {
            // Lógica para adicionar associado ao banco de dados
            associado.Id = associados.Count + 1;
            associados.Add(associado);

            return RedirectToAction("Index");
        }

        public ActionResult EditarAssociado(int id)
        {
            var associado = associados.FirstOrDefault(a => a.Id == id);
            return View(associado);
        }

        [HttpPost]
        public ActionResult EditarAssociado(Associado associado)
        {
            // Lógica para editar associado no banco de dados
            var associadoExistente = associados.FirstOrDefault(a => a.Id == associado.Id);
            if (associadoExistente != null)
            {
                associadoExistente.Nome = associado.Nome;
                associadoExistente.Cpf = associado.Cpf;
                associadoExistente.DataNascimento = associado.DataNascimento;
            }

            return RedirectToAction("Index");
        }

        public ActionResult ExcluirAssociado(int id)
        {
            // Lógica para excluir associado do banco de dados
            var associado = associados.FirstOrDefault(a => a.Id == id);
            associados.Remove(associado);

            return RedirectToAction("Index");
        }
    }

}
