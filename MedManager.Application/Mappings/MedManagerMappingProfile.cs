using AutoMapper;
using MedManager.Application.DTOs.Categories;
using MedManager.Application.DTOs.Medications;
using MedManager.Application.DTOs.Users;
using MedManager.Domain.Entities;

namespace MedManager.Application.Mappings
{
    public sealed class MedManagerMappingProfile : Profile
    {
        public MedManagerMappingProfile()
        {
            CreateMap<User, GetUserDto>();
            CreateMap<Medication, GetMedicationDto>();
            CreateMap<Category, GetCategoryDto>();
        }
    }
}
