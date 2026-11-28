using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FileTypeController : Controller
    {
        private readonly FileTypeRepository _fileTypeRepository;
        private readonly IMapper _mapper;
        ResultModel _result = new ResultModel();

        public FileTypeController(FileTypeRepository fileTypeRepository, IMapper mapper)
        {
            _fileTypeRepository = fileTypeRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List()
        {
            var fileTypes = await _fileTypeRepository.GetAllAsync();
            var fileTypeModels = _mapper.Map<List<FileTypeModel>>(fileTypes);
            return Json(fileTypeModels);
        }

        public async Task<IActionResult> GetById(int id)
        {
            var fileType = await _fileTypeRepository.GetByIdAsync(id);
            var fileTypeModel = _mapper.Map<FileTypeModel>(fileType);
            return Json(fileTypeModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdate(FileTypeModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                _result.Status = false;
                _result.Message = "Tür Adı Giriniz!";
                return Json(_result);
            }
            if (string.IsNullOrWhiteSpace(model.Extension))
            {
                _result.Status = false;
                _result.Message = "Uzantı Giriniz!";
                return Json(_result);
            }

            // Uzantı hep ".pdf" biçiminde tutulur: boşluk yok, küçük harf, başında nokta
            var extension = model.Extension.Trim().ToLower();
            if (!extension.StartsWith("."))
            {
                extension = "." + extension;
            }

            if (model.Id == 0)
            {
                if (_fileTypeRepository.Where(s => s.Extension == extension).Count() > 0)
                {
                    _result.Status = false;
                    _result.Message = "Girilen Uzantı Kayıtlıdır!";
                    return Json(_result);
                }

                var fileType = _mapper.Map<FileType>(model);
                fileType.Extension = extension;
                fileType.Created = DateTime.Now;
                fileType.Updated = DateTime.Now;
                await _fileTypeRepository.AddAsync(fileType);
                _result.Status = true;
                _result.Message = "Dosya Türü Eklendi";
            }
            else
            {
                var fileType = await _fileTypeRepository.GetByIdAsync(model.Id);
                if (fileType == null)
                {
                    _result.Status = false;
                    _result.Message = "Kayıt Bulunamadı!";
                    return Json(_result);
                }
                // Kendisi hariç aynı uzantı var mı?
                if (_fileTypeRepository.Where(s => s.Extension == extension && s.Id != model.Id).Count() > 0)
                {
                    _result.Status = false;
                    _result.Message = "Girilen Uzantı Kayıtlıdır!";
                    return Json(_result);
                }

                fileType.Name = model.Name;
                fileType.Extension = extension;
                fileType.IsActive = model.IsActive;
                fileType.Updated = DateTime.Now;
                await _fileTypeRepository.UpdateAsync(fileType);
                _result.Status = true;
                _result.Message = "Dosya Türü Güncellendi";
            }

            return Json(_result);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var fileType = await _fileTypeRepository.GetByIdAsync(id);
            if (fileType == null)
            {
                _result.Status = false;
                _result.Message = "Kayıt Bulunamadı!";
                return Json(_result);
            }

            await _fileTypeRepository.DeleteAsync(id);
            _result.Status = true;
            _result.Message = "Dosya Türü Silindi";
            return Json(_result);
        }
    }
}
