using System.Security.Claims;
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
    // Üye arayüzü: giriş yapan herkes (Admin ve Uye) kendi dosyalarını yönetir
    [Authorize]
    public class PanelController : Controller
    {
        private readonly FileItemRepository _fileItemRepository;
        private readonly FolderRepository _folderRepository;
        private readonly FileTypeRepository _fileTypeRepository;
        private readonly SharedFileRepository _sharedFileRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IHubContext<GeneralHub> _generalHub;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public PanelController(FileItemRepository fileItemRepository, FolderRepository folderRepository, FileTypeRepository fileTypeRepository, SharedFileRepository sharedFileRepository, IMapper mapper, INotyfService notyf, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IFileProvider fileProvider, IConfiguration config, IHubContext<GeneralHub> generalHub)
        {
            _fileItemRepository = fileItemRepository;
            _folderRepository = folderRepository;
            _fileTypeRepository = fileTypeRepository;
            _sharedFileRepository = sharedFileRepository;
            _mapper = mapper;
            _notyf = notyf;
            _userManager = userManager;
            _signInManager = signInManager;
            _generalHub = generalHub;
            _fileProvider = fileProvider;
            _config = config;
        }

        // Giriş yapan kullanıcının Id'si
        private string CurrentUserId()
        {
            return _userManager.GetUserId(User);
        }

        // Kullanıcının bütün dosyalarının toplam boyutu (çöp kutusundakiler dahil: kalıcı silinince yer açılır)
        private long UsedSize()
        {
            var userId = CurrentUserId();
            var fileItems = _fileItemRepository.Where(s => s.UserId == userId).ToList();
            long totalSize = 0;
            foreach (var fileItem in fileItems)
            {
                totalSize += fileItem.Size;
            }
            return totalSize;
        }

        // Sol menüdeki kota göstergesinin bilgileri
        private void QuotaInfo()
        {
            ViewBag.UsedSize = UsedSize();
            ViewBag.QuotaMB = _config.GetValue<int>("AppSettings:QuotaMB");
        }

        // Klasör dropdown'u: yalnız kendi klasörleri
        private void FolderList()
        {
            var userId = CurrentUserId();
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

        // Başkasının (veya olmayan) kaydına erişim denemesi
        private IActionResult NoPermission()
        {
            _notyf.Error("Bu İşlem İçin Yetkiniz Yok!");
            return RedirectToAction("Index");
        }

        // Dosyalarım: üstte klasörler, altta (çöpte olmayan) dosyalar; folderId verilirse o klasörün dosyaları, q verilirse adında q geçen dosyalar
        public async Task<IActionResult> Index(int? folderId, string q)
        {
            var userId = CurrentUserId();
            if (folderId != null)
            {
                var folder = await _folderRepository.GetByIdAsync(folderId.Value);
                if (folder == null || folder.UserId != userId)
                {
                    return NoPermission();
                }
                ViewBag.FolderName = folder.Name;
            }

            var folders = _folderRepository.Where(s => s.UserId == userId).ToList();
            var folderModels = _mapper.Map<List<FolderModel>>(folders);
            foreach (var folderModel in folderModels)
            {
                folderModel.FileCount = _fileItemRepository.Where(s => s.FolderId == folderModel.Id && s.IsDeleted == false).Count();
            }
            ViewBag.Folders = folderModels;
            ViewBag.FolderId = folderId;
            ViewBag.Q = q;

            var query = _fileItemRepository.Where(s => s.UserId == userId && s.IsDeleted == false);
            // Arama: Contains SQL'de LIKE olur (büyük/küçük harf fark etmez)
            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(s => s.Name.Contains(q));
            }
            var fileItems = query.ToList();
            if (folderId != null)
            {
                fileItems = fileItems.Where(s => s.FolderId == folderId).ToList();
            }
            var fileItemModels = _mapper.Map<List<FileItemModel>>(fileItems);
            foreach (var fileItem in fileItemModels)
            {
                fileItem.FolderName = folders.First(x => x.Id == fileItem.FolderId).Name;
            }
            QuotaInfo();
            return View(fileItemModels);
        }

        public IActionResult FolderAdd()
        {
            QuotaInfo();
            return View(new FolderModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> FolderAdd(FolderModel model)
        {
            QuotaInfo();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // Aynı ad yalnız kendi klasörlerinde aranır
            var userId = CurrentUserId();
            if (_folderRepository.Where(s => s.Name == model.Name && s.UserId == userId).Count() > 0)
            {
                _notyf.Error("Girilen Klasör Adı Kayıtlıdır!");
                return View(model);
            }

            var folder = _mapper.Map<Folder>(model);
            folder.UserId = userId;
            folder.IsActive = true;
            folder.Created = DateTime.Now;
            folder.Updated = DateTime.Now;
            await _folderRepository.AddAsync(folder);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Klasör Eklendi: " + folder.Name + " (" + User.Identity.Name + ")");
            _notyf.Success("Klasör Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> FolderUpdate(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            if (folder == null || folder.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            var folderModel = _mapper.Map<FolderModel>(folder);
            QuotaInfo();
            return View(folderModel);
        }

        [HttpPost]
        public async Task<IActionResult> FolderUpdate(FolderModel model)
        {
            var folder = await _folderRepository.GetByIdAsync(model.Id);
            if (folder == null || folder.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            QuotaInfo();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // Kendi klasörlerinde, kendisi hariç aynı adlı klasör var mı?
            if (_folderRepository.Where(s => s.Name == model.Name && s.UserId == folder.UserId && s.Id != model.Id).Count() > 0)
            {
                _notyf.Error("Girilen Klasör Adı Kayıtlıdır!");
                return View(model);
            }

            folder.Name = model.Name;
            folder.Updated = DateTime.Now;
            await _folderRepository.UpdateAsync(folder);
            _notyf.Success("Klasör Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> FolderDelete(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            if (folder == null || folder.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            var folderModel = _mapper.Map<FolderModel>(folder);
            QuotaInfo();
            return View(folderModel);
        }

        [HttpPost]
        public async Task<IActionResult> FolderDelete(FolderModel model)
        {
            var folder = await _folderRepository.GetByIdAsync(model.Id);
            if (folder == null || folder.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            // İçinde dosya (çöp kutusundakiler dahil) olan klasör silinmez
            if (_fileItemRepository.Where(s => s.FolderId == model.Id).Count() > 0)
            {
                _notyf.Error("İçinde Dosya Bulunan Klasör Silinemez! (Çöp Kutusu Dahil)");
                return RedirectToAction("Index");
            }

            await _folderRepository.DeleteAsync(model.Id);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Klasör Silindi: " + folder.Name + " (" + User.Identity.Name + ")");
            _notyf.Success("Klasör Silindi.");
            return RedirectToAction("Index");
        }

        public IActionResult Upload(int? folderId)
        {
            FolderList();
            QuotaInfo();
            // Klasör sayfasından gelindiyse o klasör seçili gelir
            var model = new FileItemModel();
            if (folderId != null)
            {
                model.FolderId = folderId.Value;
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(FileItemModel model)
        {
            FolderList();
            QuotaInfo();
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
            // Seçilen klasör kendi klasörü mü?
            var folder = await _folderRepository.GetByIdAsync(model.FolderId);
            if (folder == null || folder.UserId != CurrentUserId())
            {
                return NoPermission();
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

            // Kota: kullanılan alan (çöp dahil) + yeni dosya, kotayı aşamaz
            var quotaMB = _config.GetValue<int>("AppSettings:QuotaMB");
            var usedSize = UsedSize();
            if (usedSize + model.UploadFile.Length > quotaMB * 1024L * 1024L)
            {
                var freeMB = (quotaMB * 1024L * 1024L - usedSize) / 1048576.0;
                _notyf.Error("Kota Aşıldı! Kalan Alan: " + freeMB.ToString("0.0") + " MB");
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
            fileItem.UserId = CurrentUserId();
            fileItem.IsActive = true;
            fileItem.Created = DateTime.Now;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.AddAsync(fileItem);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Yüklendi: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Yüklendi.");
            return RedirectToAction("Index", new { folderId = model.FolderId });
        }

        public async Task<IActionResult> Rename(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId() || fileItem.IsDeleted)
            {
                return NoPermission();
            }
            var fileItemModel = _mapper.Map<FileItemModel>(fileItem);
            FolderList();
            QuotaInfo();
            return View(fileItemModel);
        }

        [HttpPost]
        public async Task<IActionResult> Rename(FileItemModel model)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(model.Id);
            if (fileItem == null || fileItem.UserId != CurrentUserId() || fileItem.IsDeleted)
            {
                return NoPermission();
            }
            // Taşınacak klasör de kendi klasörü olmalı
            var folder = await _folderRepository.GetByIdAsync(model.FolderId);
            if (folder == null || folder.UserId != CurrentUserId())
            {
                return NoPermission();
            }

            // Ad boş gelirse eski ad korunur
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                fileItem.Name = model.Name;
            }
            fileItem.FolderId = model.FolderId;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.UpdateAsync(fileItem);
            _notyf.Success("Dosya Güncellendi.");
            return RedirectToAction("Index");
        }

        // Çöpe at: dosya silinmez, IsDeleted işaretlenir (geri alınabilir)
        [HttpPost]
        public async Task<IActionResult> Trash(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            fileItem.IsDeleted = true;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.UpdateAsync(fileItem);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Çöp Kutusuna Taşındı: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Çöp Kutusuna Taşındı.");
            return RedirectToAction("Index");
        }

        public IActionResult TrashList()
        {
            var userId = CurrentUserId();
            var fileItems = _fileItemRepository.Where(s => s.UserId == userId && s.IsDeleted == true).ToList();
            var fileItemModels = _mapper.Map<List<FileItemModel>>(fileItems);
            QuotaInfo();
            return View(fileItemModels);
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            fileItem.IsDeleted = false;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.UpdateAsync(fileItem);
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Geri Yüklendi: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Geri Yüklendi.");
            return RedirectToAction("TrashList");
        }

        public async Task<IActionResult> DeletePermanent(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            var fileItemModel = _mapper.Map<FileItemModel>(fileItem);
            QuotaInfo();
            return View(fileItemModel);
        }

        // Kalıcı sil: diskten ve veritabanından (paylaşım kayıtları cascade ile silinir)
        [HttpPost]
        public async Task<IActionResult> DeletePermanent(FileItemModel model)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(model.Id);
            if (fileItem == null || fileItem.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            await _fileItemRepository.DeleteAsync(model.Id);

            var filePath = Path.Combine(UploadsPath(), fileItem.FileUrl);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Dosya Kalıcı Olarak Silindi: " + fileItem.Name + fileItem.Extension + " (" + User.Identity.Name + ")");
            _notyf.Success("Dosya Kalıcı Olarak Silindi.");
            return RedirectToAction("TrashList");
        }

        // Paylaşım linki: token yoksa üretir, varsa kaldırır (/Home/Share/{token})
        [HttpPost]
        public async Task<IActionResult> ShareLink(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId() || fileItem.IsDeleted)
            {
                return NoPermission();
            }
            if (fileItem.ShareToken == null)
            {
                fileItem.ShareToken = Guid.NewGuid().ToString();
                _notyf.Success("Paylaşım Linki Oluşturuldu.");
            }
            else
            {
                fileItem.ShareToken = null;
                _notyf.Success("Paylaşım Linki Kaldırıldı.");
            }
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.UpdateAsync(fileItem);
            return RedirectToAction("Index", new { folderId = fileItem.FolderId });
        }

        // Dosyanın mevcut paylaşımlarını (kime paylaşıldığı) ViewBag'e koyar
        private async Task ShareList(FileItem fileItem)
        {
            var sharedFiles = _sharedFileRepository.Where(s => s.FileItemId == fileItem.Id).ToList();
            var sharedFileModels = _mapper.Map<List<SharedFileModel>>(sharedFiles);
            foreach (var sharedFileModel in sharedFileModels)
            {
                var user = await _userManager.FindByIdAsync(sharedFileModel.UserId);
                sharedFileModel.UserName = user.UserName;
                sharedFileModel.FullName = user.FullName;
            }
            ViewBag.Shares = sharedFileModels;
            ViewBag.FileName = fileItem.Name + fileItem.Extension;
        }

        public async Task<IActionResult> ShareUser(int id)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId() || fileItem.IsDeleted)
            {
                return NoPermission();
            }
            await ShareList(fileItem);
            QuotaInfo();
            return View(new SharedFileModel { FileItemId = id });
        }

        [HttpPost]
        public async Task<IActionResult> ShareUser(SharedFileModel model)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(model.FileItemId);
            if (fileItem == null || fileItem.UserId != CurrentUserId() || fileItem.IsDeleted)
            {
                return NoPermission();
            }
            await ShareList(fileItem);
            QuotaInfo();
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kişi önce kullanıcı adıyla, bulunamazsa e-postayla aranır
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(model.UserName);
            }
            if (user == null)
            {
                _notyf.Error("Kullanıcı Bulunamadı!");
                return View(model);
            }
            if (user.Id == CurrentUserId())
            {
                _notyf.Error("Dosyayı Kendinizle Paylaşamazsınız!");
                return View(model);
            }
            if (_sharedFileRepository.Where(s => s.FileItemId == fileItem.Id && s.UserId == user.Id).Count() > 0)
            {
                _notyf.Error("Dosya Bu Kullanıcıyla Zaten Paylaşılmış!");
                return View(model);
            }

            var sharedFile = new SharedFile();
            sharedFile.FileItemId = fileItem.Id;
            sharedFile.UserId = user.Id;
            sharedFile.IsActive = true;
            sharedFile.Created = DateTime.Now;
            sharedFile.Updated = DateTime.Now;
            await _sharedFileRepository.AddAsync(sharedFile);
            _notyf.Success("Dosya " + user.UserName + " ile Paylaşıldı.");
            return RedirectToAction("ShareUser", new { id = fileItem.Id });
        }

        // Paylaşımı kaldır: yalnız dosyanın sahibi kaldırabilir
        [HttpPost]
        public async Task<IActionResult> ShareRemove(int id)
        {
            var sharedFile = await _sharedFileRepository.GetByIdAsync(id);
            if (sharedFile == null)
            {
                return NoPermission();
            }
            var fileItem = await _fileItemRepository.GetByIdAsync(sharedFile.FileItemId);
            if (fileItem.UserId != CurrentUserId())
            {
                return NoPermission();
            }
            await _sharedFileRepository.DeleteAsync(id);
            _notyf.Success("Paylaşım Kaldırıldı.");
            return RedirectToAction("ShareUser", new { id = fileItem.Id });
        }

        // Benimle Paylaşılanlar: çöpteki dosyalar görünmez, sadece indirilebilir
        public async Task<IActionResult> SharedWithMe()
        {
            var userId = CurrentUserId();
            var sharedFiles = _sharedFileRepository.Where(s => s.UserId == userId).ToList();
            var sharedFileModels = new List<SharedFileModel>();
            foreach (var sharedFile in sharedFiles)
            {
                var fileItem = await _fileItemRepository.GetByIdAsync(sharedFile.FileItemId);
                if (fileItem.IsDeleted)
                {
                    continue;
                }
                var owner = await _userManager.FindByIdAsync(fileItem.UserId);
                var sharedFileModel = _mapper.Map<SharedFileModel>(sharedFile);
                sharedFileModel.FileName = fileItem.Name;
                sharedFileModel.Extension = fileItem.Extension;
                sharedFileModel.FileUrl = fileItem.FileUrl;
                sharedFileModel.Size = fileItem.Size;
                sharedFileModel.OwnerName = owner.FullName;
                sharedFileModels.Add(sharedFileModel);
            }
            QuotaInfo();
            return View(sharedFileModels);
        }

        // Yıldızla / yıldızı kaldır; basılan sayfaya (Dosyalarım, Son Dosyalar, Yıldızlı) geri döner
        [HttpPost]
        public async Task<IActionResult> ToggleStar(int id, string returnAction)
        {
            var fileItem = await _fileItemRepository.GetByIdAsync(id);
            if (fileItem == null || fileItem.UserId != CurrentUserId() || fileItem.IsDeleted)
            {
                return NoPermission();
            }
            fileItem.IsStarred = !fileItem.IsStarred;
            fileItem.Updated = DateTime.Now;
            await _fileItemRepository.UpdateAsync(fileItem);
            _notyf.Success(fileItem.IsStarred ? "Dosya Yıldızlandı." : "Yıldız Kaldırıldı.");

            // Yalnız bu iki sayfaya dönülür, başka adrese yönlendirilmez
            if (returnAction == "Starred" || returnAction == "Recent")
            {
                return RedirectToAction(returnAction);
            }
            return RedirectToAction("Index", new { folderId = fileItem.FolderId });
        }

        // Kendi (çöpte olmayan) dosyalarını klasör adıyla modele çevirir
        private List<FileItemModel> FileItemModels(List<FileItem> fileItems)
        {
            var userId = CurrentUserId();
            var folders = _folderRepository.Where(s => s.UserId == userId).ToList();
            var fileItemModels = _mapper.Map<List<FileItemModel>>(fileItems);
            foreach (var fileItem in fileItemModels)
            {
                fileItem.FolderName = folders.First(x => x.Id == fileItem.FolderId).Name;
            }
            return fileItemModels;
        }

        public IActionResult Starred()
        {
            var userId = CurrentUserId();
            var fileItems = _fileItemRepository.Where(s => s.UserId == userId && s.IsStarred && s.IsDeleted == false).ToList();
            QuotaInfo();
            return View(FileItemModels(fileItems));
        }

        // Son Dosyalar: en son yüklenen 10 dosya
        public IActionResult Recent()
        {
            var userId = CurrentUserId();
            var fileItems = _fileItemRepository.Where(s => s.UserId == userId && s.IsDeleted == false).OrderByDescending(s => s.Created).Take(10).ToList();
            QuotaInfo();
            return View(FileItemModels(fileItems));
        }

        // wwwroot/userPhotos klasörünün tam yolu
        private string PhotosPath()
        {
            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            return rootFolder.First(x => x.Name == "userPhotos").PhysicalPath;
        }

        // Identity hatalarını (Türkçe, ErrorDescription) bildirim olarak gösterir
        private void ShowErrors(IdentityResult identityResult)
        {
            foreach (var item in identityResult.Errors)
            {
                ModelState.AddModelError("", item.Description);
                _notyf.Error(item.Description);
            }
        }

        // Profil: ad, kullanıcı adı, e-posta, fotoğraf (Admin ve Uye)
        public async Task<IActionResult> Profile()
        {
            // Giriş yapan kullanıcı Id ile bulunur (kullanıcı adı değişse de bozulmaz)
            var user = await _userManager.FindByIdAsync(CurrentUserId());
            var userModel = _mapper.Map<RegisterModel>(user);
            ViewBag.PhotoUrl = user.PhotoUrl;
            QuotaInfo();
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(RegisterModel model)
        {
            var user = await _userManager.FindByIdAsync(CurrentUserId());
            ViewBag.PhotoUrl = user.PhotoUrl;
            QuotaInfo();

            // Parola bu formda yok: ayrı sayfada (ChangePassword) değiştirilir
            ModelState.Remove("Password");
            ModelState.Remove("PasswordConfirm");
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Yeni fotoğraf seçilmişse yeni Guid adı; seçilmemişse mevcut fotoğraf kalır
            var oldPhotoUrl = user.PhotoUrl;
            var photoUrl = user.PhotoUrl;
            if (model.PhotoFile != null)
            {
                var extension = Path.GetExtension(model.PhotoFile.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    _notyf.Error("Fotoğraf .jpg veya .png Olmalıdır!");
                    return View(model);
                }
                photoUrl = Guid.NewGuid().ToString() + extension;
            }

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhotoUrl = photoUrl;
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                ShowErrors(identityResult);
                return View(model);
            }

            if (model.PhotoFile != null)
            {
                using (var stream = new FileStream(Path.Combine(PhotosPath(), photoUrl), FileMode.Create))
                {
                    model.PhotoFile.CopyTo(stream);
                }
                // Eski fotoğraf diskten silinir (varsayılan no-img.png silinmez)
                if (oldPhotoUrl != "no-img.png" && System.IO.File.Exists(Path.Combine(PhotosPath(), oldPhotoUrl)))
                {
                    System.IO.File.Delete(Path.Combine(PhotosPath(), oldPhotoUrl));
                }

                // Topbar'daki fotoğraf claim'i de güncellenir
                var claims = await _userManager.GetClaimsAsync(user);
                var photoClaim = claims.FirstOrDefault(c => c.Type == "PhotoUrl");
                if (photoClaim == null)
                {
                    await _userManager.AddClaimAsync(user, new Claim("PhotoUrl", photoUrl));
                }
                else
                {
                    await _userManager.ReplaceClaimAsync(user, photoClaim, new Claim("PhotoUrl", photoUrl));
                }
            }

            // Çerezdeki bilgiler (ad, fotoğraf) eskidi: oturumu kapat, yeniden giriş yapılsın
            await _signInManager.SignOutAsync();
            _notyf.Success("Bilgileriniz Güncellendi. Yeniden Oturum Açınız.");
            return RedirectToAction("Login", "Home");
        }

        public IActionResult ChangePassword()
        {
            QuotaInfo();
            return View();
        }

        // Parola değişikliği: mevcut parola doğrulanır (ChangePasswordAsync)
        [HttpPost]
        public async Task<IActionResult> ChangePassword(PasswordModel model)
        {
            QuotaInfo();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.Password != model.PasswordConfirm)
            {
                _notyf.Error("Yeni Parola ve Yeni Parola Tekrar Aynı Değildir!");
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(CurrentUserId());
            var identityResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.Password);
            if (!identityResult.Succeeded)
            {
                ShowErrors(identityResult);
                return View(model);
            }

            await _signInManager.SignOutAsync();
            _notyf.Success("Parolanız Değiştirildi. Yeniden Oturum Açınız.");
            return RedirectToAction("Login", "Home");
        }
    }
}
