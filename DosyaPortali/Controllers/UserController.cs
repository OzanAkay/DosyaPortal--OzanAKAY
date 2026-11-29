using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using NETCore.Encrypt.Extensions;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public UserController(UserRepository userRepository, IMapper mapper, IConfiguration config, INotyfService notyf, IFileProvider fileProvider)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _config = config;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        // Giriş yapan kullanıcının Id'si (çerezdeki NameIdentifier claim'i)
        private int CurrentUserId()
        {
            return int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        }

        // wwwroot/userPhotos klasörünün diskteki yolu
        private string PhotosPath()
        {
            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            return rootFolder.First(x => x.Name == "userPhotos").PhysicalPath;
        }

        // Diskteki profil fotoğrafını siler (varsayılan no-img.png silinmez)
        private void DeletePhoto(string photoUrl)
        {
            if (photoUrl != "no-img.png")
            {
                var photoPath = Path.Combine(PhotosPath(), photoUrl);
                if (System.IO.File.Exists(photoPath))
                {
                    System.IO.File.Delete(photoPath);
                }
            }
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            return View(userModels);
        }

        public IActionResult Add()
        {
            return View(new UserModel { IsActive = true, Role = "Uye" });
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.Role != "Admin" && model.Role != "Uye")
            {
                _notyf.Error("Geçersiz Yetki!");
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

            var user = new User();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.Password = MD5Hash(model.Password);
            user.Role = model.Role;
            user.PhotoUrl = "no-img.png";
            user.IsActive = model.IsActive;
            user.Created = DateTime.Now;
            user.Updated = DateTime.Now;
            await _userRepository.AddAsync(user);
            _notyf.Success("Üye Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            // Güncelleme formunda parola alanı yok
            ModelState.Remove("Password");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.Role != "Admin" && model.Role != "Uye")
            {
                _notyf.Error("Geçersiz Yetki!");
                return View(model);
            }
            // Yönetici kendi yetkisini düşürüp veya kendini pasif yapıp panelden çıkmasın
            if (model.Id == CurrentUserId() && (model.Role != "Admin" || !model.IsActive))
            {
                _notyf.Error("Kendi Yetkinizi veya Durumunuzu Değiştiremezsiniz!");
                return View(model);
            }
            // Kendisi hariç aynı kullanıcı adı / e-posta var mı?
            if (_userRepository.Where(s => s.UserName == model.UserName && s.Id != model.Id).Count() > 0)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email && s.Id != model.Id).Count() > 0)
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(model.Id);
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);
            _notyf.Success("Üye Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            // Kayıt daha önce silinmişse (çift tıklama vb.) hata verme
            if (user == null)
            {
                _notyf.Error("Kayıt Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (user.Role == "Admin")
            {
                _notyf.Error("Yönetici Üye Silinemez!");
                return RedirectToAction("Index");
            }

            await _userRepository.DeleteAsync(model.Id);
            DeletePhoto(user.PhotoUrl);
            _notyf.Success("Üye Silindi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Profile()
        {
            // Kullanıcı kullanıcı adıyla değil Id ile bulunur (kullanıcı adı değişse de bozulmaz)
            var user = await _userRepository.GetByIdAsync(CurrentUserId());
            var userModel = _mapper.Map<RegisterModel>(user);
            userModel.Password = "";
            ViewBag.PhotoUrl = user.PhotoUrl;
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(RegisterModel model)
        {
            var user = await _userRepository.GetByIdAsync(CurrentUserId());
            ViewBag.PhotoUrl = user.PhotoUrl;

            // Parola isteğe bağlı: boş bırakılırsa eski parola korunur
            ModelState.Remove("Password");
            ModelState.Remove("PasswordConfirm");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.Password != model.PasswordConfirm)
            {
                _notyf.Error("Parola ve Parola Tekrar Aynı Değildir!");
                return View(model);
            }
            if (_userRepository.Where(s => s.UserName == model.UserName && s.Id != user.Id).Count() > 0)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email && s.Id != user.Id).Count() > 0)
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            // Yeni fotoğraf seçilmişse kaydet, eskisini sil; seçilmemişse mevcut fotoğraf kalır
            var photoUrl = user.PhotoUrl;
            if (model.PhotoFile != null)
            {
                var extension = Path.GetExtension(model.PhotoFile.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    _notyf.Error("Fotoğraf .jpg veya .png Olmalıdır!");
                    return View(model);
                }

                var filename = Guid.NewGuid().ToString() + extension;
                var photoPath = Path.Combine(PhotosPath(), filename);
                using (var stream = new FileStream(photoPath, FileMode.Create))
                {
                    model.PhotoFile.CopyTo(stream);
                }
                DeletePhoto(user.PhotoUrl);
                photoUrl = filename;
            }

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhotoUrl = photoUrl;
            if (!string.IsNullOrEmpty(model.Password))
            {
                user.Password = MD5Hash(model.Password);
            }
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);

            // Çerezdeki bilgiler (ad, fotoğraf) eskidi: oturumu kapat, yeniden giriş yapılsın
            await HttpContext.SignOutAsync();
            _notyf.Success("Bilgileriniz Güncellendi. Yeniden Oturum Açınız.");
            return RedirectToAction("Login", "Home");
        }

        // private: action olmasın, adresten çağrılamasın
        private string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var password = pass + salt;
            var hashed = password.MD5();
            return hashed;
        }
    }
}
