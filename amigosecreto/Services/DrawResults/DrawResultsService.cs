using amigosecreto.DTOs.DrawResults;
using amigosecreto.Entities;
using amigosecreto.Interfaces.DrawResults;
using AutoMapper;

namespace amigosecreto.Services.DrawResults;

public class DrawResultsService(IDrawResultsRepository repository, IMapper mapper) : IDrawResultsService

{
    private readonly IDrawResultsRepository _repository = repository;
    private readonly IMapper _mapper = mapper;

    public async Task<bool> AddDrawResult(CreateDrawResultsDto dto)
    {
        var shuffled = dto.Users.OrderBy(x => Guid.NewGuid()).ToList();
        if (shuffled.Count < 2) return false;

        var results = new List<DrawResult>();
        for (int i = 0; i < shuffled.Count; i++)
        {
            var giverId = shuffled[i];
            var receiverId = shuffled[(i + 1) % shuffled.Count];

            results.Add(new DrawResult
            {
                DrawId = dto.DrawId, // ou DrawId se você tiver entidade Draw separada
                GiverId = giverId.UserId,
                ReceiverId = receiverId.UserId,
            });
            await _repository.AddDrawResult(results.Last());
        }

        return true;
    }

    public async Task<List<DrawResult>> GetDrawResultsByDrawId(int drawId)
    {
        return await _repository.GetDrawResultsByDrawId(drawId);
    }
}