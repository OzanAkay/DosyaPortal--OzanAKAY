using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FolderController : Controller
    {
        private readonly FolderRepository _folderRepository;
        private readonly FileItemRepository _fileItemRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly UserManager<AppUser> _userManager;

        public FolderController(FolderRepository folderRepository, FileItemRepository fileItemRepository, IMapper mapper, INotyfService notyf, UserManager<AppUser> userManager)
        {
            _folderRepository = folderRepository;
            _fileItemRepository = fileItemRepository;
            _mapper = mapper;
            _notyf = notyf;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var folders = await _folderRepository.GetAllAsync();
            var folderModels = _mapper.Map<List<FolderModel>>(folders);
            // Her klasörün içindeki dosya sayısı
            foreach (var folderModel in folderModels)
            {
                folderModel.FileCount = _fileItemRepository.Where(s => s.FolderId == folderModel.Id).Count();
                var owner = await _userManager.FindByIdAsync(folderModel.UserId);
                folderModel.OwnerName = owner.UserName;
            }
            return View(folderModels);
        }

        public IActionResult Add()
        {
            return View(new FolderModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(FolderModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // Klasörü oluşturan, giriş yapan kullanıcıdır; aynı ad yalnız kendi klasörlerinde aranır
            var userId = _userManager.GetUserId(User);
            if (_folderRepository.Where(s => s.Name == model.Name && s.UserId == userId).Count() > 0)
            {
                _notyf.Error("Girilen Klasör Adı Kayıtlıdır!");
                return View(model);
            }

            var folder = _mapper.Map<Folder>(model);
            folder.UserId = userId;
            folder.Created = DateTime.Now;
            folder.Updated = DateTime.Now;
            await _folderRepository.AddAsync(folder);
            _notyf.Success("Klasör Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            var folderModel = _mapper.Map<FolderModel>(folder);
            return View(folderModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(FolderModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var folder = await _folderRepository.GetByIdAsync(model.Id);
            // Klasör sahibinin klasörlerinde, kendisi hariç aynı adlı klasör var mı?
            if (_folderRepository.Where(s => s.Name == model.Name && s.UserId == folder.UserId && s.Id != model.Id).Count() > 0)
            {
                _notyf.Error("Girilen Klasör Adı Kayıtlıdır!");
                return View(model);
            }

            folder.Name = model.Name;
            folder.IsActive = model.IsActive;
            folder.Updated = DateTime.Now;
            await _folderRepository.UpdateAsync(folder);
            _notyf.Success("Klasör Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            var folderModel = _mapper.Map<FolderModel>(folder);
            return View(folderModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(FolderModel model)
        {
            // Kayıt daha önce silinmişse (çift tıklama vb.) hata verme
            var folder = await _folderRepository.GetByIdAsync(model.Id);
            if (folder == null)
            {
                _notyf.Error("Kayıt Bulunamadı!");
                return RedirectToAction("Index");
            }

            // İçinde dosya olan klasör silinmez
            if (_fileItemRepository.Where(s => s.FolderId == model.Id).Count() > 0)
            {
                _notyf.Error("İçinde Dosya Bulunan Klasör Silinemez!");
                return RedirectToAction("Index");
            }

            await _folderRepository.DeleteAsync(model.Id);
            _notyf.Success("Klasör Silindi.");
            return RedirectToAction("Index");
        }
    }
}
