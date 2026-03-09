using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MvcCorePaginacionRegistros.Models;
using MvcCorePaginacionRegistros.Repositories;

namespace MvcCorePaginacionRegistros.Controllers
{
    public class PaginacionController : Controller
    {
        private RepositoryHospital repo;

        public PaginacionController(RepositoryHospital repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult>
            RegistroVistaDepartamento(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros = await
                this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            //PRIMERO = 1
            //ULTIMO = 4
            //ANTERIOR = posicion - 1
            //SIGUIENTE = posicion + 1
            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }
            ViewData["ULTIMO"] = numRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            VistaDepartamento departamento =
                await this.repo.GetVistaDepartamentoAsync(posicion.Value);
            return View(departamento);
        }

        public async Task<IActionResult>
            GrupoVistaDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros =
                await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<VistaDepartamento> departamentos =
                await this.repo.GetGrupoVistaDepartamentoAsync
                (posicion.Value);
            return View(departamentos);
        }

        public async Task<IActionResult>
            GrupoDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros =
                await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<Departamento> departamentos =
                await this.repo.GetGrupoDepartamentosAsync
                (posicion.Value);
            return View(departamentos);
        }

        public async Task<IActionResult> PaginarGrupoEmpleados(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numRegistros = await repo.GetEmpleadosCountAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<Empleado> empleados = await repo.GetGrupoEmpleadosAsync(posicion.Value);
            return View(empleados);
        }

        public async Task<IActionResult> EmpleadosOficio(long? posicion, string oficio)
        {
            if (posicion == null)
            {
                posicion = 1;
                return View();
            }
            else
            {
                ModelEmpleadoOficio model = await repo.GetGrupoEmpleadosOficioAsync(posicion.Value, oficio);
                long numRegistros = model.NumRegistros;
                ViewData["REGISTROS"] = numRegistros;
                ViewData["OFICIO"] = oficio;
                return View(model.Empleados);
            }
        }

        public async Task<IActionResult> Details(long? posicion, int iddept)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            Departamento dept = await repo.FindDepartamentoAsync(iddept);
            ModelEmpleadoOficio model = await repo.GetEmpleadosPaginacion1Async(posicion.Value, iddept);
            ViewData["REGISTROS"] = model.NumRegistros;
            ViewData["EMPLEADOS"] = model.Empleados;

            long siguiente = posicion.Value + 1;
            if (siguiente > model.NumRegistros)
            {
                siguiente = model.NumRegistros;
            }
            long anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["ULTIMO"] = model.NumRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;

            ViewData["NUMPAGINA"] = posicion;

            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> EmpleadosOficio(string oficio)
        {
            if (!oficio.IsNullOrEmpty())
            {
                ModelEmpleadoOficio model = await repo.GetGrupoEmpleadosOficioAsync(1, oficio);
                long numRegistros = model.NumRegistros;
                ViewData["REGISTROS"] = numRegistros;
                ViewData["OFICIO"] = oficio;
                return View(model.Empleados);
            }
            else
            {
                return View();
            }
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
