using AutoMapper;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly FolderRepository _folderRepository;
        private readonly FileItemRepository _fileItemRepository;
        private readonly IMapper _mapper;

        public AdminController(UserRepository userRepository, FolderRepository folderRepository, FileItemRepository fileItemRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _folderRepository = folderRepository;
            _fileItemRepository = fileItemRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var folders = await _folderRepository.GetAllAsync();
            var fileItems = await _fileItemRepository.GetAllAsync();

            // Toplam kullanılan alan (bayt)
            long totalSize = 0;
            foreach (var fileItem in fileItems)
            {
                totalSize += fileItem.Size;
            }

            ViewBag.UserCount = users.Count;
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
