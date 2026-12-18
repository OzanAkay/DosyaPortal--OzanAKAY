using System.Diagnostics;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.FileProviders;

namespace DosyaPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly UserManager<AppUser> _userManager;
        private readonly FolderRepository _folderRepository;
        private readonly IHubContext<GeneralHub> _generalHub;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly FileItemRepository _fileItemRepository;

        public HomeController(ILogger<HomeController> logger, INotyfService notyf, IFileProvider fileProvider, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, FileItemRepository fileItemRepository, FolderRepository folderRepository, IHubContext<GeneralHub> generalHub)
        {
            _logger = logger;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _userManager = userManager;
            _folderRepository = folderRepository;
            _generalHub = generalHub;
            _signInManager = signInManager;
            _fileItemRepository = fileItemRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlı Değildir!");
                return View(model);
            }

            // PhotoUrl claim'i girişten ÖNCE eklenir ki ilk girişin çerezinde de olsun (yoksa bir kez eklenir)
            var claims = await _userManager.GetClaimsAsync(user);
            if (claims.FirstOrDefault(c => c.Type == "PhotoUrl") == null)
            {
                await _userManager.AddClaimAsync(user, new Claim("PhotoUrl", user.PhotoUrl));
            }

            // Son parametre true: hatalı denemeler sayılır, 3'te hesap kilitlenir
            var signInResult = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, true);

            if (signInResult.Succeeded)
            {
                // Admin yönetim paneline, diğerleri kullanıcı paneline gider
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Panel");
            }
            if (signInResult.IsLockedOut)
            {
                // Pasif üye süresiz kilitlidir
                if (user.LockoutEnd == DateTimeOffset.MaxValue)
                {
                    _notyf.Error("Üyeliğiniz Pasif Durumdadır!");
                    return View(model);
                }
                _notyf.Error("Kullanıcı Girişi " + user.LockoutEnd.Value.ToLocalTime() + " kadar kısıtlanmıştır!");
                return View(model);
            }
            _notyf.Error("Geçersiz Kullanıcı Adı veya Parola Başarısız Giriş Sayısı :" + await _userManager.GetAccessFailedCountAsync(user) + "/3");
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.Password != model.PasswordConfirm)
            {
                _notyf.Error("Parola ve Parola Tekrar Aynı Değildir!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                // Fotoğraf yalnızca resim olabilir
                var extension = Path.GetExtension(model.PhotoFile.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    _notyf.Error("Fotoğraf .jpg veya .png Olmalıdır!");
                    return View(model);
                }
                photoUrl = Guid.NewGuid().ToString() + extension;
            }

            var user = new AppUser();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhotoUrl = photoUrl;
            var identityResult = await _userManager.CreateAsync(user, model.Password);

            if (!identityResult.Succeeded)
            {
                // Hatalar ErrorDescription sayesinde Türkçe gelir (kayıtlı kullanıcı adı, parola kuralları ...)
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            // Fotoğrafı Guid adla wwwroot/userPhotos'a kaydet (kayıt başarılı olduktan sonra)
            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath, photoUrl);
                using (var stream = new FileStream(photoPath, FileMode.Create))
                {
                    model.PhotoFile.CopyTo(stream);
                }
            }

            // Kayıt olan herkes Uye rolündedir
            await _userManager.AddToRoleAsync(user, "Uye");

            await GeneralHub.SendStats(_generalHub, _userManager, _folderRepository, _fileItemRepository, "Yeni Üye Kaydoldu: " + user.UserName);
            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // Paylaşım linki sayfası (herkese açık): token geçerli ve dosya çöpte değilse indirme düğmesi
        public async Task<IActionResult> Share(string id)
        {
            // Token yoksa (null) sorgu token'sız dosyaları bulmasın
            if (id == null)
            {
                return View();
            }
            var fileItem = _fileItemRepository.Where(s => s.ShareToken == id && s.IsDeleted == false).FirstOrDefault();
            if (fileItem == null)
            {
                return View();
            }
            var owner = await _userManager.FindByIdAsync(fileItem.UserId);
            var fileItemModel = new FileItemModel();
            fileItemModel.Name = fileItem.Name;
            fileItemModel.Extension = fileItem.Extension;
            fileItemModel.FileUrl = fileItem.FileUrl;
            fileItemModel.Size = fileItem.Size;
            fileItemModel.OwnerName = owner.FullName;
            return View(fileItemModel);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
