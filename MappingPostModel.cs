using Apartments.Controllers;
using Apartments.Core.DTOs;
using Apartments.Core.Entitise;
using Apartments.Models;
using AutoMapper;

namespace Apartments.Api
{
    public class MappingPostModel: Profile
    {
        public MappingPostModel()
        {
            CreateMap<ApartmentPostModel, apartment>().ReverseMap();

            CreateMap<BrokerPostModel, Broker>().ReverseMap();

            CreateMap<PatientPostModel, patient>().ReverseMap();


            CreateMap<Broker, BrokerDto>().ReverseMap();

            CreateMap<BrokerUpdateDto, Broker>();

            CreateMap<patient, PatientDto>().ReverseMap();





        }
    }
}
