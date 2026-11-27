namespace SharedKernel.App.Abstractions.Repos;

public interface ISharedKernelViewRepo<Vw> : ISharedKernelQueryRepo<Vw>
    where Vw : class;
