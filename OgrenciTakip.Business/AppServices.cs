using OgrenciTakip.Business.Services;

namespace OgrenciTakip.Business;

// UI'ın kullanacağı servislerin paketi.
public sealed record AppServices(
    IAuthService Auth,
    IUserService Users,
    ICatalogService Catalog,
    IStudyService Study,
    IStudentService Students);
