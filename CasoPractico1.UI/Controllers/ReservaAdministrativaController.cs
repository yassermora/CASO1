using System.Web.Mvc;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ReservaAdministrativa;
using CasoPractico1.LogicaDeNegocio.Citas.ReservaAdministrativa;

namespace CasoPractico1.Controllers
{
	public class ReservaAdministrativaController : Controller
	{
		private IReservaAdministrativaLN _laLogica;

		public ReservaAdministrativaController()
		{
			_laLogica = new ReservaAdministrativaLN();
		}

		public ActionResult Index(int? idServicio)
		{
			var laLista = _laLogica.Obtener(idServicio);
			ViewBag.IdServicio = idServicio;
			return View(laLista);
		}
	}
}