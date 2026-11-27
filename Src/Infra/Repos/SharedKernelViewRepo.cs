using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SharedKernel.App.Abstractions.Repos;

namespace SharedKernel.Infra.Repos;

public class SharedKernelViewRepo<Vw, TDbContext>(
    TDbContext context,
    ILogger<SharedKernelViewRepo<Vw, TDbContext>> logger) :
    SharedKernelQueryRepo<Vw, TDbContext>(context, logger),
    ISharedKernelViewRepo<Vw>
    where Vw : class
    where TDbContext : DbContext;