using AutoMapper;
using Restaurant.Application.Models.Client;
using Restaurant.Application.Models.Reservation;
using Restaurant.Application.Models.Table;
using Restaurant.WebHost.Requests.Clients;
using Restaurant.WebHost.Requests.Reservations;
using Restaurant.WebHost.Responses.Clients;
using Restaurant.WebHost.Responses.Reservations;
using Restaurant.WebHost.Responses.Tables;

namespace Restaurant.WebHost.Mapping;

public class PresentationProfile : Profile
{
    public PresentationProfile()
    {
        CreateMap<ClientModel, ClientResponse>();
        CreateMap<TableModel, TableResponse>();
        CreateMap<ReservationModel, ReservationResponse>();

        CreateMap<CreateClientRequest, CreateClientModel>();
        CreateMap<CreateReservationRequest, CreateReservationModel>();
    }
}
