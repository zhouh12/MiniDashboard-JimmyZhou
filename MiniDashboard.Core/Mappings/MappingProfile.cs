using AutoMapper;
using MiniDashboard.Core.Models;
using MiniDashboard.Infrastructure.Entities;

namespace MiniDashboard.Core.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookDto>().ReverseMap();
    }
}
