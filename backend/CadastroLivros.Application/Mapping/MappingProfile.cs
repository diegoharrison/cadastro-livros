using AutoMapper;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Domain.Entities;
using CadastroLivrosAPI.Application.Requests;

namespace CadastroLivrosAPI.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AssuntoRequest, Assunto>()
                .ForMember(dest => dest.LivroAssuntos, opt => opt.Ignore());
            CreateMap<AutorRequest, Autor>()
                .ForMember(dest => dest.LivroAutores, opt => opt.Ignore());
            CreateMap<LivroRequest, Livro>()
                .ForMember(dest => dest.LivroAutores, opt => opt.Ignore())
                .ForMember(dest => dest.LivroAssuntos, opt => opt.Ignore());
            CreateMap<LivroAutorRequest, LivroAutor>()
               .ForMember(dest => dest.Livro, opt => opt.Ignore())
               .ForMember(dest => dest.Autor, opt => opt.Ignore());
            CreateMap<LivroAssuntoRequest, LivroAssunto>()
               .ForMember(dest => dest.Livro, opt => opt.Ignore())
               .ForMember(dest => dest.Assunto, opt => opt.Ignore());
            CreateMap<Autor, AutorDto>().ReverseMap();
            CreateMap<Livro, LivroDto>().ReverseMap();
            CreateMap<AssuntoDto, Assunto>().ReverseMap();
            CreateMap<LivroAssunto, LivroAssuntoDto>().ReverseMap();
            CreateMap<LivroAutor, LivroAutorDto>().ReverseMap();            
        }
    }
}