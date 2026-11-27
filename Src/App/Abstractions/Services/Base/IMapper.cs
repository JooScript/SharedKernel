namespace SharedKernel.App.Abstractions.Services.Base;

public interface IMapper<Tb, Dto>
{
    Dto ToDto(Tb entity);

    Tb ToEntity(Dto dto);
}