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
    public class AdminController : Controller
    {
        private readonly FolderRepository _folderRepository;
        private readonly FileItemRepository _fileItemRepository;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(FolderRepository folderRepository, FileItemRepository fileItemRepository, IMapper mapper, UserManager<AppUser> userManager)
        {
            _folderRepository = folderRepository;
            _fileItemRepository = fileItemRepository;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var folders = await _folderRepository.GetAllAsync();
            var fileItems = await _fileItemRepository.GetAllAsync();

            // Toplam kullanılan alan (bayt)
            long totalSize = 0;
            foreach (var fileItem in fileItems)
            {
                totalSize += fileItem.Size;
            }

            ViewBag.UserCount = _userManager.Users.Count();
            ViewBag.FolderCount = folders.Count;
            ViewBag.FileCount = fileItems.Count;
            ViewBag.TotalSize = totalSize;

            // Son yüklenen 5 dosya (en yeni önce)
            var lastFiles = fileItems.OrderByDescending(x => x.Created).Take(5).ToList();
            var lastFileModels = _mapper.Map<List<FileItemModel>>(lastFiles);
            foreach (var fileItem in lastFileModels)
            {
                var folder = await _folderRepository.GetByIdAsync(fileItem.FolderId);
                fileItem.FolderName = folder.Name;
            }
            return View(lastFileModels);
        }
    }
}
