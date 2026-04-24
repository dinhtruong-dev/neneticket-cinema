using neneticket_backend.DTO;
using neneticket_backend.DTO.Cinemas;
using neneticket_backend.Models;

public class CinemaService : ICinemaService
{
    private readonly ICinemaRepository _repo;

    public CinemaService(ICinemaRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CinemaDto>> GetAllAsync()
    {
        var cinemas = await _repo.GetAllAsync();

        return cinemas.Select(c => new CinemaDto
        {
            Id = c.Id,
            Name = c.Name,
            Branches = c.Branches?.Select(b => new CinemaBranchDto
            {
                Id = b.Id,
                Name = b.Name,
                Address = b.Address,
                City = b.City
            }).ToList() ?? new List<CinemaBranchDto>()
        });
    }

    public async Task<CinemaDto?> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdAsync(id);
        if (c == null) return null;

        return new CinemaDto
        {
            Id = c.Id,
            Name = c.Name,
            Branches = c.Branches?.Select(b => new CinemaBranchDto
            {
                Id = b.Id,
                Name = b.Name,
                Address = b.Address,
                City = b.City
            }).ToList() ?? new List<CinemaBranchDto>()
        };
    }

    public async Task<CinemaDto> CreateAsync(CreateCinemaDto dto)
    {
        var cinema = new Cinema
        {
            Name = dto.Name
        };

        await _repo.AddAsync(cinema);
        await _repo.SaveChangesAsync();

        return new CinemaDto
        {
            Id = cinema.Id,
            Name = cinema.Name,
            Branches = new List<CinemaBranchDto>()
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateCinemaDto dto)
    {
        var cinema = await _repo.GetByIdAsync(id);
        if (cinema == null) return false;

        cinema.Name = dto.Name;
        cinema.UpdatedAt = DateTime.Now;

        _repo.Update(cinema);
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var cinema = await _repo.GetByIdAsync(id);
        if (cinema == null) return false;

        cinema.IsActive = false;
        cinema.UpdatedAt = DateTime.Now;

        _repo.Update(cinema);
        return await _repo.SaveChangesAsync();
    }
}