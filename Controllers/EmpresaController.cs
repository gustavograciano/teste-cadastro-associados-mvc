using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Teste_Cadastro_Associados_MVC.Models;

namespace Teste_Cadastro_Associados_MVC.Controllers
{
 
    public class EmpresaController : Controller
    {
        private List<Empresa> empresas = new List<Empresa>();  // Simulação de dados em memória


        public ActionResult Index()
        {
            return View(empresas);
        }

        public ActionResult AdicionarEmpresa(Empresa empresa)
        {
            // Lógica para adicionar empresa ao banco de dados
            empresa.Id = empresas.Count + 1;
            empresas.Add(empresa);

            return RedirectToAction("Index");
        }

        public ActionResult EditarEmpresa(int id)
        {
            var empresa = empresas.FirstOrDefault(e => e.Id == id);
            return View(empresa);
        }

        [HttpPost]
        public ActionResult EditarEmpresa(Empresa empresa)
        {
            // Lógica para editar empresa no banco de dados
            var empresaExistente = empresas.FirstOrDefault(e => e.Id == empresa.Id);
            if (empresaExistente != null)
            {
                empresaExistente.Nome = empresa.Nome;
                empresaExistente.Cnpj = empresa.Cnpj;
            }

            return RedirectToAction("Index");
        }

        public ActionResult ExcluirEmpresa(int id)
        {
            // Lógica para excluir empresa do banco de dados
            var empresa = empresas.FirstOrDefault(e => e.Id == id);
            empresas.Remove(empresa);

            return RedirectToAction("Index");
        }
    }

}
