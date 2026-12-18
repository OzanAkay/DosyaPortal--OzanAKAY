using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;

        public RoleController(IMapper mapper, INotyfService notyf, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _mapper = mapper;
            _notyf = notyf;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var roleModels = _mapper.Map<List<RoleModel>>(roles);
            // Her yetkideki üye sayısı
            foreach (var roleModel in roleModels)
            {
                var users = await _userManager.GetUsersInRoleAsync(roleModel.Name);
                roleModel.UserCount = users.Count;
            }
            return View(roleModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (await _roleManager.RoleExistsAsync(model.Name))
            {
                _notyf.Error("Girilen Yetki Kayıtlıdır!");
                return View(model);
            }

            var identityResult = await _roleManager.CreateAsync(new AppRole { Name = model.Name });
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }
            _notyf.Success("Yetki Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var roleModel = _mapper.Map<RoleModel>(role);
            return View(roleModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            // Kayıt daha önce silinmişse (çift tıklama vb.) hata verme
            if (role == null)
            {
                _notyf.Error("Kayıt Bulunamadı!");
                return RedirectToAction("Index");
            }
            // Uygulama bu iki yetkiye bağlı çalışır ([Authorize(Roles = "Admin")], kayıtta "Uye")
            if (role.Name == "Admin" || role.Name == "Uye")
            {
                _notyf.Error("Admin ve Uye Yetkileri Silinemez!");
                return RedirectToAction("Index");
            }
            var users = await _userManager.GetUsersInRoleAsync(role.Name);
            if (users.Count > 0)
            {
                _notyf.Error("Üyesi Olan Yetki Silinemez!");
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            _notyf.Success("Yetki Silindi.");
            return RedirectToAction("Index");
        }
    }
}
