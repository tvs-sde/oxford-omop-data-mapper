using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory;

internal class OxfordClinicalObservationsRespiratoryTransformHostedService(
    IHostApplicationLifetime appLifetime,
    ILogger<FinalHostedService> logger,
    OxfordClinicalObservationsRespiratoryTransformer transformer) : FinalHostedService(appLifetime, logger)
{
    protected override Task RunTask(CancellationToken cancellationToken) => transformer.Transform(cancellationToken);
}