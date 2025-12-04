using GestionApprovisionnements.Data;
using GestionApprovisionnements.Models;
using GestionApprovisionnements.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionApprovisionnements.Controllers
{
    public class ApprovisionnementsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 5;

        public ApprovisionnementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(ApprovisionnementListViewModel model)
        {
            model.Page = model.Page < 1 ? 1 : model.Page;

            var query = _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.Lignes)
                    .ThenInclude(l => l.Article)
                .AsQueryable();

            if (model.DateDebut.HasValue)
            {
                query = query.Where(a => a.DateApprovisionnement >= model.DateDebut.Value);
            }

            if (model.DateFin.HasValue)
            {
                query = query.Where(a => a.DateApprovisionnement <= model.DateFin.Value);
            }

            query = model.TriPar switch
            {
                "date_asc" => query.OrderBy(a => a.DateApprovisionnement),
                "date_desc" => query.OrderByDescending(a => a.DateApprovisionnement),
                "montant_asc" => query.OrderBy(a => a.MontantTotal),
                "montant_desc" => query.OrderByDescending(a => a.MontantTotal),
                "reference" => query.OrderBy(a => a.Reference),
                _ => query.OrderByDescending(a => a.DateApprovisionnement)
            };

            var statsQuery = query;
            model.TotalApprovisionnements = await statsQuery.SumAsync(a => a.MontantTotal);
            model.NombreApprovisionnements = await statsQuery.CountAsync();

            var fournisseurStats = await statsQuery
                .GroupBy(a => new { a.FournisseurId, a.Fournisseur!.Nom })
                .Select(g => new
                {
                    Nom = g.Key.Nom,
                    Total = g.Sum(a => a.MontantTotal)
                })
                .OrderByDescending(f => f.Total)
                .FirstOrDefaultAsync();

            if (fournisseurStats != null)
            {
                model.FournisseurPrincipal = fournisseurStats.Nom;
                model.MontantFournisseurPrincipal = fournisseurStats.Total;
                model.PourcentageFournisseurPrincipal = model.TotalApprovisionnements > 0
                    ? Math.Round(fournisseurStats.Total / model.TotalApprovisionnements * 100, 1)
                    : 0;
            }

            model.TotalItems = await query.CountAsync();
            model.TotalPages = (int)Math.Ceiling(model.TotalItems / (double)PageSize);
            model.PageSize = PageSize;

            model.Approvisionnements = await query
                .Skip((model.Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new ApprovisionnementCreateViewModel
            {
                DateApprovisionnement = DateTime.Today,
                Fournisseurs = new SelectList(
                    await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(),
                    "Id", "Nom"),
                Articles = new SelectList(
                    await _context.Articles.OrderBy(a => a.Nom).ToListAsync(),
                    "Id", "Nom")
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ApprovisionnementCreateViewModel viewModel)
        {
            if (viewModel.Lignes == null || !viewModel.Lignes.Any())
            {
                ModelState.AddModelError("", "Veuillez ajouter au moins un article.");
            }

            if (ModelState.IsValid)
            {
                var annee = DateTime.Now.Year;
                var dernierNumero = await _context.Approvisionnements
                    .Where(a => a.Reference.StartsWith($"APP-{annee}-"))
                    .Select(a => a.Reference)
                    .OrderByDescending(r => r)
                    .FirstOrDefaultAsync();

                int numero = 1;
                if (!string.IsNullOrEmpty(dernierNumero))
                {
                    var parts = dernierNumero.Split('-');
                    if (parts.Length == 3 && int.TryParse(parts[2], out int lastNum))
                    {
                        numero = lastNum + 1;
                    }
                }

                var approvisionnement = new Approvisionnement
                {
                    Reference = $"APP-{annee}-{numero:D3}",
                    DateApprovisionnement = viewModel.DateApprovisionnement,
                    FournisseurId = viewModel.FournisseurId,
                    Observations = viewModel.Observations,
                    Statut = StatutApprovisionnement.EnAttente
                };

                decimal montantTotal = 0;
                foreach (var ligne in viewModel.Lignes ?? new List<LigneApprovisionnementViewModel>())
                {
                    var ligneAppro = new LigneApprovisionnement
                    {
                        ArticleId = ligne.ArticleId,
                        Quantite = ligne.Quantite,
                        PrixUnitaire = ligne.PrixUnitaire
                    };
                    approvisionnement.Lignes.Add(ligneAppro);
                    montantTotal += ligne.Quantite * ligne.PrixUnitaire;
                }

                approvisionnement.MontantTotal = montantTotal;

                _context.Approvisionnements.Add(approvisionnement);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Approvisionnement créé avec succès.";
                return RedirectToAction(nameof(Index));
            }

            viewModel.Fournisseurs = new SelectList(
                await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(),
                "Id", "Nom", viewModel.FournisseurId);
            viewModel.Articles = new SelectList(
                await _context.Articles.OrderBy(a => a.Nom).ToListAsync(),
                "Id", "Nom");

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var approvisionnement = await _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.Lignes)
                    .ThenInclude(l => l.Article)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (approvisionnement == null)
                return NotFound();

            return View(approvisionnement);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var approvisionnement = await _context.Approvisionnements
                .Include(a => a.Lignes)
                    .ThenInclude(l => l.Article)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (approvisionnement == null)
                return NotFound();

            var viewModel = new ApprovisionnementCreateViewModel
            {
                Id = approvisionnement.Id,
                DateApprovisionnement = approvisionnement.DateApprovisionnement,
                FournisseurId = approvisionnement.FournisseurId,
                Reference = approvisionnement.Reference,
                Observations = approvisionnement.Observations,
                Lignes = approvisionnement.Lignes.Select(l => new LigneApprovisionnementViewModel
                {
                    Id = l.Id,
                    ArticleId = l.ArticleId,
                    ArticleNom = l.Article?.Nom,
                    Quantite = l.Quantite,
                    PrixUnitaire = l.PrixUnitaire
                }).ToList(),
                Fournisseurs = new SelectList(
                    await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(),
                    "Id", "Nom", approvisionnement.FournisseurId),
                Articles = new SelectList(
                    await _context.Articles.OrderBy(a => a.Nom).ToListAsync(),
                    "Id", "Nom")
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ApprovisionnementCreateViewModel viewModel)
        {
            if (id != viewModel.Id)
                return NotFound();

            if (viewModel.Lignes == null || !viewModel.Lignes.Any())
            {
                ModelState.AddModelError("", "Veuillez ajouter au moins un article.");
            }

            if (ModelState.IsValid)
            {
                var approvisionnement = await _context.Approvisionnements
                    .Include(a => a.Lignes)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (approvisionnement == null)
                    return NotFound();

                approvisionnement.DateApprovisionnement = viewModel.DateApprovisionnement;
                approvisionnement.FournisseurId = viewModel.FournisseurId;
                approvisionnement.Observations = viewModel.Observations;

                _context.LignesApprovisionnement.RemoveRange(approvisionnement.Lignes);

                decimal montantTotal = 0;
                foreach (var ligne in viewModel.Lignes ?? new List<LigneApprovisionnementViewModel>())
                {
                    var ligneAppro = new LigneApprovisionnement
                    {
                        ApprovisionnementId = id,
                        ArticleId = ligne.ArticleId,
                        Quantite = ligne.Quantite,
                        PrixUnitaire = ligne.PrixUnitaire
                    };
                    _context.LignesApprovisionnement.Add(ligneAppro);
                    montantTotal += ligne.Quantite * ligne.PrixUnitaire;
                }

                approvisionnement.MontantTotal = montantTotal;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Approvisionnement modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }

            viewModel.Fournisseurs = new SelectList(
                await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(),
                "Id", "Nom", viewModel.FournisseurId);
            viewModel.Articles = new SelectList(
                await _context.Articles.OrderBy(a => a.Nom).ToListAsync(),
                "Id", "Nom");

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var approvisionnement = await _context.Approvisionnements.FindAsync(id);
            if (approvisionnement != null)
            {
                _context.Approvisionnements.Remove(approvisionnement);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Approvisionnement supprimé avec succès.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatut(int id, StatutApprovisionnement statut)
        {
            var approvisionnement = await _context.Approvisionnements.FindAsync(id);
            if (approvisionnement != null)
            {
                approvisionnement.Statut = statut;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Statut mis à jour avec succès.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetArticlePrix(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound();

            return Json(new { prixUnitaire = article.PrixUnitaire });
        }
    }
}
