using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Services;

public sealed class RoomExpirationService : BackgroundService
{
    private static readonly TimeSpan ScanInterval = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan IdleLifetime = TimeSpan.FromHours(12);
    private static readonly TimeSpan EmptyGrace = TimeSpan.FromMinutes(15);

    private readonly IServiceProvider _services;
    private readonly ILogger<RoomExpirationService> _logger;

    public RoomExpirationService(IServiceProvider services, ILogger<RoomExpirationService> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(ScanInterval, stoppingToken);
                PurgeExpiredRooms();
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Room expiration scan failed.");
            }
        }
    }

    private void PurgeExpiredRooms()
    {
        using var scope = _services.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<IRoomStore>();
        var now = DateTimeOffset.UtcNow;

        foreach (var code in store.RoomCodes.ToList())
        {
            if (!store.TryGetRoom(code, out var room) || room is null)
            {
                continue;
            }

            lock (room)
            {
                var allAway = room.Participants.Count == 0 ||
                              room.Participants.All(p => p.ConnectionCount == 0);
                if (allAway && room.LastActivityAt + EmptyGrace < now)
                {
                    store.RemoveRoom(code);
                    _logger.LogInformation("Removed empty room {RoomCode}", code);
                    continue;
                }

                if (room.LastActivityAt + IdleLifetime < now)
                {
                    store.RemoveRoom(code);
                    _logger.LogInformation("Removed idle room {RoomCode}", code);
                }
            }
        }
    }
}