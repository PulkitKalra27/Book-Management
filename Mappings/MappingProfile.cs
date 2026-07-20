using AutoMapper;
using Book_Management.Models;
using Book_Management.ViewModel;
namespace Book_Management.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BookProductViewModel, BookProduct>()
                .ForMember(
                dest=> dest.AuthorID,
                opt => opt.MapFrom((src, dest) =>
                {
                    if (!string.IsNullOrWhiteSpace(src.AuthorID) && int.TryParse(src.AuthorID, out int parsedId))
                    {
                        return parsedId;
                    }
                    return 0;
                })

                );
        }

    }
}
