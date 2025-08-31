
namespace PointProducer.API.Services
{
    public class PointProducerService : IHostedService, IDisposable
    {
        private readonly ILogger<PointProducerService> _logger;
        private readonly PointPublisherService _pointPublisherService;
        private Timer? _timer;

        public PointProducerService(
            ILogger<PointProducerService> logger, 
            PointPublisherService pointPublisherService)
        {
            _logger = logger;
            _pointPublisherService = pointPublisherService;
        }

        // Uygulama başladığında bu metod çalışır
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Point Producer Service Started.");

            // Timer'ı başlatıyoruz. 5 saniye sonra ilk kez çalışacak ve her 5 saniyede bir tekrar edecek.
            _timer = new Timer(DoWork, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));

            return Task.CompletedTask;
        }

        // Timer tarafından çağrılan metod
        private void DoWork(object? state)
        {
            var random = new Random();
            var pointId = random.Next(1, 101); // 1-100 arası rastgele PointId
            var x = Math.Round(random.NextDouble() * 100, 2); // 0-100 arası rastgele X koordinatı
            var y = Math.Round(random.NextDouble() * 100, 2); // 0-100 arası rastgele Y koordinatı

            try
            {
                _logger.LogInformation("Publishing a new point: PointId={PointId}, X={X}, Y={Y}", pointId, x, y);
                _pointPublisherService.PublishPointChangeAsync(pointId, x, y).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish point change message.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Point Producer Service is stopping.");
            _timer?.Change(Timeout.Infinite, 0); // Timer'ı durdur
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
