using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public UserController(IMapper mapper, INotyfService notyf, IFileProvider fileProvider, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _userManager = userManager;
            _signInManager = signInManager;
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

        // Identity hatalarını (Türkçe, ErrorDescription) bildirim olarak gösterir
        private void ShowErrors(IdentityResult identityResult)
        {
            foreach (var item in identityResult.Errors)
            {
                ModelState.AddModelError("", item.Description);
                _notyf.Error(item.Description);
            }
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            foreach (var userModel in userModels)
            {
                var user = users.First(x => x.Id == userModel.Id);
                userModel.Role = await _userManager.IsInRoleAsync(user, "Admin") ? "Admin" : "Uye";
                // Kilit tarihi yoksa veya geçmişse aktif
                userModel.IsActive = user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.Now;
            }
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

            var user = new AppUser();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhotoUrl = "no-img.png";
            var identityResult = await _userManager.CreateAsync(user, model.Password);
            if (!identityResult.Succeeded)
            {
                ShowErrors(identityResult);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, model.Role);
            // Pasif üye süresiz kilitlenir
            if (!model.IsActive)
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            }
            _notyf.Success("Üye Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            userModel.IsActive = user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.Now;
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            // Güncelleme formunda parola ve yetki alanı yok (yetkiler rol ekranından)
            ModelState.Remove("Password");
            ModelState.Remove("Role");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // Yönetici kendini pasif yapıp panelden çıkmasın
            if (model.Id == _userManager.GetUserId(User) && !model.IsActive)
            {
                _notyf.Error("Kendi Durumunuzu Değiştiremezsiniz!");
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            // UpdateAsync kayıtlı kullanıcı adı / e-posta kontrolünü kendisi yapar
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                ShowErrors(identityResult);
                return View(model);
            }

            if (model.IsActive)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            }
            _notyf.Success("Üye Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            // Kayıt daha önce silinmişse (çift tıklama vb.) hata verme
            if (user == null)
            {
                _notyf.Error("Kayıt Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                _notyf.Error("Yönetici Üye Silinemez!");
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);
            DeletePhoto(user.PhotoUrl);
            _notyf.Success("Üye Silindi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Profile()
        {
            // Giriş yapan kullanıcı Id ile bulunur (kullanıcı adı değişse de bozulmaz)
            var user = await _userManager.FindByIdAsync(_userManager.GetUserId(User));
            var userModel = _mapper.Map<RegisterModel>(user);
            ViewBag.PhotoUrl = user.PhotoUrl;
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(RegisterModel model)
        {
            var user = await _userManager.FindByIdAsync(_userManager.GetUserId(User));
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

            // Yeni parola Identity kurallarına uymazsa hiçbir şey değişmez
            if (!string.IsNullOrEmpty(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!passwordResult.Succeeded)
                {
                    ShowErrors(passwordResult);
                    return View(model);
                }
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
                DeletePhoto(oldPhotoUrl);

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
    }
}
