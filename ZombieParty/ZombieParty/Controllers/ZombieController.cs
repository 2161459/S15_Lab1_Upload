using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZombieParty.Models;
using ZombieParty.Models.Data;
using ZombieParty.ViewModels;
using ZombieParty.Utility;

namespace ZombieParty.Controllers
{
    public class ZombieController : Controller
    {
        //private ZombiePartyDbContext _baseDonnees { get; set; }

        //public ZombieController(ZombiePartyDbContext baseDonnees)
        //{
        //    _baseDonnees = baseDonnees;
        //}
        private readonly ZombiePartyDbContext _baseDonnees; //Déclare une variable qui permet d'accéder aux informations sur l'environnement de l'application.

        private readonly IWebHostEnvironment _webHostEnvironment; //Demande à ASP.NET Core de fournir ce service au constructeur.

        public ZombieController(
            ZombiePartyDbContext baseDonnees,
            IWebHostEnvironment webHostEnvironment)
        {
            _baseDonnees = baseDonnees;

            _webHostEnvironment = webHostEnvironment; //Enregistre le service reçu dans la variable du contrôleur. C'est ce qu'on appelle l'injection de dépendances, comme avec ton DbContext.
        }



        public async Task<IActionResult> Index()
        {
            List<Zombie> zombiesList = await _baseDonnees.Zombies.OrderBy(z => z.Name).Include(z => z.ZombieType).ToListAsync();

            return View(zombiesList);
        }

        public async Task<IActionResult> StrongestZombies()
        {
            List<Zombie> zombiesList = await _baseDonnees.Zombies.Where(z => z.Point >= 8).OrderBy(z => z.Name).Include(z => z.ZombieType).ToListAsync();

            return View(zombiesList);
        }

        public async Task<IActionResult> Delete(int id)
        {
            Zombie? zombie = await _baseDonnees.Zombies.Include(z => z.ZombieType).FirstOrDefaultAsync(z => z.Id == id);
            if (zombie == null)
            {
                return NotFound();
            }

            return View(zombie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            Zombie? zombie = await _baseDonnees.Zombies.FindAsync(id);
            if (zombie == null)
            {
                return NotFound();
            }

            _baseDonnees.Zombies.Remove(zombie);
            await _baseDonnees.SaveChangesAsync();
            TempData["Success"] = $"Zombie {zombie.Name} terminated";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            ZombieVM zombieVM = new ZombieVM();
            zombieVM.Zombie = await _baseDonnees.Zombies.FindAsync(id);
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ZombieVM zombieVM)
        {
            //Si le modèle est valide le zombie est modifié et nous sommes redirigé vers index.
            if (ModelState.IsValid)
            {
                string webRootPath = _webHostEnvironment.WebRootPath;

                var files = HttpContext.Request.Form.Files;

                if (files.Count > 0)
                {
                    string fileName = Guid.NewGuid().ToString();

                    var uploads = Path.Combine(
                        webRootPath,
                        AppConstants.ImagePathZombiesCtrl
                    );

                    var extension =
                        Path.GetExtension(files[0].FileName);

                    using (var filesStreams = new FileStream(
                        Path.Combine(uploads, fileName + extension),
                        FileMode.Create))
                    {
                        files[0].CopyTo(filesStreams);
                    }

                    zombieVM.Zombie.Image = fileName + extension;
                }

                _baseDonnees.Zombies.Update(zombieVM.Zombie);
                await _baseDonnees.SaveChangesAsync();
                TempData["Success"] = $"Zombie {zombieVM.Zombie.Name} has been modified";
                return this.RedirectToAction("Index");
            }
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }

        public IActionResult Create()
        {
            ZombieVM zombieVM = new ZombieVM();
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZombieVM zombieVM)
        {
            //Si le modèle est valide le zombie est ajouté et nous sommes redirigé vers index.
            if (ModelState.IsValid)
            {
                // NOUVEAU : Gestion des images

                // Récupérer le chemin de wwwroot et permet de trouver l'emplacement du dossier wwwroot sur ton ordinateur.
                string webRootPath = _webHostEnvironment.WebRootPath;

                // Récupérer les fichiers envoyés
                var files = HttpContext.Request.Form.Files;

                // Vérifier si un fichier a été sélectionné
                if (files.Count > 0)
                {
                    // Générer un nom unique
                    string fileName = Guid.NewGuid().ToString();

                    // Construire le chemin de destination
                    var uploads = Path.Combine(
                        webRootPath, AppConstants.ImagePathZombiesCtrl);

                    // Récupérer l'extension du fichier
                    var extension = Path.GetExtension(files[0].FileName);

                    // Enregistrer le fichier dans wwwroot
                    using (var filesStreams = new FileStream(
                        Path.Combine(uploads, fileName + extension),
                        FileMode.Create))
                    {
                        files[0].CopyTo(filesStreams);
                    }

                    // Attribuer le nom de l'image au zombie
                    zombieVM.Zombie.Image = fileName + extension;
                }

                await _baseDonnees.Zombies.AddAsync(zombieVM.Zombie);
                await _baseDonnees.SaveChangesAsync();

                //TempData["Success"] = $"Zombie {zombieVM.Zombie.Name} added";\
                TempData[AppConstants.Success] = $"Zombie {zombieVM.Zombie.Name} added"; //Le $ devant la chaîne permet d'insérer la valeur d'une variable dans un texte.

                return this.RedirectToAction("Index");


            }
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }
    }
}
