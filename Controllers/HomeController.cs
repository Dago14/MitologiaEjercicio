using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitologiaEjercicio.Models.Entities;
using MitologiaEjercicio.Models.ViewModels;

namespace MitologiaEjercicio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            MitologiaMexicanaContext context = new();
            IndexViewModel vm = new();
            vm.Civilizaciones = context.Civilizaciones
            .OrderBy(x => EF.Functions.Random())
            .Take(3)
            .Select(x => new Informacion
              {
                 Nombre = x.Nombre, 
                 Descripcion = x.Descripcion
              });




            return View(vm);
        }

        public IActionResult Civilizaciones()
        {
            MitologiaMexicanaContext context = new();
            CivilizacionesViewModel vm = new();
            vm.ListaCivilizacion = context.Civilizaciones
            .OrderBy(x => x.Nombre)
            .Select(x => new Civilizacion
            {
                Nombre = x.Nombre,
                Periodo = (x.PeriodoInicio < 0 ? $"{x.PeriodoInicio} a.C." : $"{x.PeriodoInicio} a.C.") + " - " +
                  (x.PeriodoFin < 0 ? $"{x.PeriodoFin} a.C." : $"{x.PeriodoFin} a.C."),
                Region = x.Region,
                Capital = x.Capital,
                Lengua = x.Lengua,
                Descripcion = x.Descripcion,

                
            });

            return View(vm);
        }

        public IActionResult Dioses(string? id)
        {
            MitologiaMexicanaContext context = new();
            DiosesViewModel vm = new();
            if (id != null)
            {
                vm = context.Civilizaciones.Include(x => x.CivilizacionDios).Where(x => x.Nombre == id).Select(x => new DiosesViewModel
                {
                    CivilizacionSeleccionada = x.Nombre,
                    ListaCivilaciones = context.Civilizaciones.Select(y => y.Nombre).ToList(),
                    ListaDioses = x.CivilizacionDios.Select(cd => new DiosesModel
                    {
                        Id = cd.IdDiosNavigation.Id,
                        NombreLocal = cd.NombreLocal,
                        Civilizacion = cd.IdCivilizacionNavigation.Nombre,
                        Descripcion = cd.IdDiosNavigation.Descripcion,
                        Dominio = cd.IdDiosNavigation.Dominio,
                        Genero = cd.IdDiosNavigation.Genero

                    }).ToList()
                }).First();
            }
            else
            {
                vm = context.Civilizaciones.Include(x => x.CivilizacionDios).Select(x => new DiosesViewModel
                {
                   CivilizacionSeleccionada = x.Nombre,
                    ListaCivilaciones = context.Civilizaciones.Select(y => y.Nombre).ToList(),
                    ListaDioses = x.CivilizacionDios.Select(cd => new DiosesModel
                    {
                        Id = cd.IdDiosNavigation.Id,
                        NombreLocal = cd.NombreLocal,
                        Civilizacion = cd.IdCivilizacionNavigation.Nombre,
                        Descripcion = cd.IdDiosNavigation.Descripcion,
                        Dominio = cd.IdDiosNavigation.Dominio,
                        Genero = cd.IdDiosNavigation.Genero
                    }).ToList()
                }).First();
            }

            return View(vm);
        }
    }

}

