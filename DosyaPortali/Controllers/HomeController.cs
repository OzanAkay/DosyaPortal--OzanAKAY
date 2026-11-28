using System.Diagnostics;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using NETCore.Encrypt.Extensions;

namespace DosyaPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserRepository _userRepository;
        private readonly IConfiguration _config;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public HomeController(ILogger<HomeController> logger, UserRepository userRepository, IConfiguration config, INotyfService notyf, IFileProvider fileProvider)
        {
            _logger = logger;
            _userRepository = userRepository;
            _config = config;
            _notyf = notyf;
            _fileProvider = fileProvider;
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
            var hashedpass = MD5Hash(model.Password);
            var user = _userRepository.Where(s => s.UserName == model.UserName && s.Password == hashedpass && s.IsActive == true).SingleOrDefault();

            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            List<Claim> claims = new List<Claim>() {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl),
                new Claim("Email", user.Email),
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            AuthenticationProperties properties = new AuthenticationProperties()
            {
                AllowRefresh = true,
                IsPersistent = model.KeepMe
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

            // Admin yönetim paneline, üye ana sayfaya gider
            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Index", "Home");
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
            if (_userRepository.Where(s => s.UserName == model.UserName).Count() > 0)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email).Count() > 0)
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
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

                // Fotoğrafı Guid adla wwwroot/userPhotos'a kaydet
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var filename = Guid.NewGuid().ToString() + extension;
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath, filename);
                using (var stream = new FileStream(photoPath, FileMode.Create))
                {
                    model.PhotoFile.CopyTo(stream);
                }
                photoUrl = filename;
            }

            var hashedpass = MD5Hash(model.Password);
            var user = new User();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Password = hashedpass;
            user.Email = model.Email;
            user.PhotoUrl = photoUrl;
            user.Role = "Uye";
            user.IsActive = true;
            user.Created = DateTime.Now;
            user.Updated = DateTime.Now;
            await _userRepository.AddAsync(user);

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // private: action olmasın, adresten çağrılamasın
        private string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var password = pass + salt;
            var hashed = password.MD5();
            return hashed;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
