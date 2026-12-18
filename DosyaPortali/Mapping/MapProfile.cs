using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.ViewModels;

namespace DosyaPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<AppUser, UserModel>().ReverseMap();
            CreateMap<AppUser, RegisterModel>().ReverseMap();
            CreateMap<AppRole, RoleModel>().ReverseMap();
            CreateMap<Folder, FolderModel>().ReverseMap();
            CreateMap<FileType, FileTypeModel>().ReverseMap();
            CreateMap<FileItem, FileItemModel>().ReverseMap();
            CreateMap<SharedFile, SharedFileModel>().ReverseMap();
        }
    }
}
