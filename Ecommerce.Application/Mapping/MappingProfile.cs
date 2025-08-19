using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Ecommerce.Application.DTOs;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(d => d.Email, _ => _.Ignore())      // decrypted in service
                .ForMember(d => d.FullName, _ => _.Ignore())
                .ForMember(d => d.Role, _ => _.MapFrom(s => s.Role.ToString()));

            // Not mapping RegisterDto -> User directly because of hashing/encryption (done in service)
        }
    }
}
