using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileProviders;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FileItemController : Controller
    {
        private readonly FileItemRepository _fileItemRepository;
        private readonly FolderRepository _folderRepository;
        private readonly FileTypeRepository _fileTypeRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<GeneralHub> _generalHub;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public FileItemController(FileItemRepository fileItemRepository, FolderRepository folderRepository, FileTypeRepository fileTypeRepository, IMapper mapper, INotyfService notyf, UserManager<AppUser> userManager, IFileProvider fileProvider, IConfiguration config, IHubContext<GeneralHub> generalHub)
        {
            _fileItemRepository = fileItemRepository;
            _folderRepository = folderRepository;
            _fileTypeRepository = fileTypeRepository;
            _mapper = mapper;
            _notyf = notyf;
            _userManager = userManager;
            _generalHub = generalHub;
            _fileProvider = fileProvider;
            _config = config;
        }

        // Klasör dropdown'unu doldurur: yalnız verilen kullanıcının klasörleri (hata durumunda form tekrar açılırken de gerekir)
        private void FolderList(string userId)
        {
            var folders = _folderRepository.Where(s => s.UserId == userId).ToList();
            ViewBag.Folders = folders.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToList();
        }

        // wwwroot/uploads klasörünün diskteki yolu
        private string UploadsPath()
        {
            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            return rootFolder.First(x => x.Name == "uploads").PhysicalPath;
        }

        public async Task<IActionResult> Index()
        {
            var fileItems = await _fileItemRepository.GetAllAsync();
            var fileItemModels = _mapper.Map<List<FileItemModel>>(fileItems);

            foreach (var fileItem in fileItemModels)
            {
                var folder = await _folderRepository.GetByIdAsync(fileItem.FolderId);
                fileItem.FolderName = folder.Name;
                var owner = await _userManager.FindByIdAsync(fileItem.UserId);
                fileItem.OwnerName = owner.UserName;
            }
            return View(fileItemModels);
        }

        public IActionResult Add()
        {
            // Yönetici kendi adına, kendi klasörlerine yükler
            FolderList(_userManager.GetUserId(User));
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(FileItemModel model)
        {
            FolderList(_userManager.GetUserId(User));
            if (!ModelState.IsValid)
            {
                // Çok büyük dosyada (~28 MB üstü) form okunamaz, ModelState geçersiz olur
                _notyf.Error("Dosya Yüklenemedi! Dosya Boyutunu Kontrol Ediniz.");
                return View(model);
            }
            if (model.FolderId == 0)
            {
                _notyf.Error("Klasör Seçiniz!");
                return View(model);
            }
            if (model.UploadFile == null)
            {
                _notyf.Error("Yüklenecek Dosyayı Seçiniz!");
                return View(model);
            }

            // Uzantı FileTypes tablosunda var ve izinli (aktif) mi?
            var extension = Path.GetExtension(model.UploadFile.FileName).ToLower();
            if (_fileTypeRepository.Where(s => s.Extension == extension && s.IsActive).Count() == 0)
            {
                _notyf.Error("Bu Dosya Türüne İzin Verilmiyor! (" + extension + ")");
                return View(model);
            }

            // Boyut sınırı appsettings'ten okunur (MB)
            var maxSizeMB = _config.GetValue<int>("AppSettings:MaxFileSizeMB");
            if (model.UploadFile.Length > maxSizeMB * 1024L * 1024L)
            {
                _notyf.Error("Dosya Boyutu " + maxSizeMB + " MB Sınırını Aşamaz!");
                return View(model);
            }

            // Ad boş bırakılmışsa yüklenen dosyanın adı (uzantısız) kullanılır
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                model.Name = Path.GetFileNameWithoutExtension(model.UploadFile.FileName);
            }

            // Dosyayı Guid adla wwwroot/uploads'a kaydet
            var filename = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(UploadsPath(), filename);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                model.UploadFile.CopyTo(stream);
            }

            var fileItem = new FileItem();
            fileItem.Name = model.Name;
            fileItem.FileUrl = filename;
            fileItem.Extension = extension;
            fileItem.Size = model.UploadFile.Length;
            fileItem.FolderId = model.FolderId;
            // Dosyayı yükleyen, giriş yapan kullanıcıdır
            fileItem.UserId = _userManager.GetUserId(User);
            fileItem.IsActive = true;
            fileItem.Created = DateTime.Now;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.AddAsync(fileItem);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Yüklendi: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Yüklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            var fileItemModel = _mapper.Map<FileItemModel>(fileItem);
            // Dosya yalnız sahibinin klasörleri arasında taşınabilir
            FolderList(fileItem.UserId);
            return View(fileItemModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(FileItemModel model)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(model.Id);
            // Ad boş gelirse eski ad korunur
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                fileItem.Name = model.Name;
            }
            fileItem.FolderId = model.FolderId;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.UpdateAsync(fileItem);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Güncellendi: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            var fileItemModel = _mapper.Map<FileItemModel>(fileItem);
            return View(fileItemModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(FileItemModel model)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(model.Id);
            // Kayıt daha önce silinmişse (çift tıklama vb.) hata verme
            if (fileItem == null)
            {
                _notyf.Error("Kayıt Bulunamadı!");
                return RedirectToAction("Index");
            }
            await _fileItemRepository.DeleteAsync(model.Id);

            // Diskteki dosyayı da sil
            var filePath = Path.Combine(UploadsPath(), fileItem.FileUrl);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Silindi: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Silindi.");
            return RedirectToAction("Index");
        }
    }
}
