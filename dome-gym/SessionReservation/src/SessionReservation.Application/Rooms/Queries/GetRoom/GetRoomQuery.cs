using ErrorOr;

using MediatR;
using SessionReservation.Domain.RoomsAggregate;

namespace SessionReservation.Application.Rooms.Queries.GetRoom;

public record GetRoomQuery(
    Guid GymId,
    Guid RoomId) : IRequest<ErrorOr<Room>>;