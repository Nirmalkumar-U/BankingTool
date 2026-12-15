using FinPilot.Library.Dto.MutualFunds;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IMutualFundsDomain
    {
        Task<HttpResponseMessage> GetAllMutualFunds(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetUserInvestmentProfile(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetAllMutualFundsInDB(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetAllUserInvestment(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveSchemes(List<string> codes, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> InsertUserInvestment(InsertUserInvestmentRequest request, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> InsertDailyMutualFundValue(CancellationToken cancellationToken = default);
    }

    public class MutualFundsDomain(IMutualFundsService mutualFundsService) : IMutualFundsDomain
    {
        private readonly IMutualFundsService _mutualFundsService = mutualFundsService;

        public async Task<HttpResponseMessage> GetAllMutualFunds(CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.GetAllMutualFunds(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetUserInvestmentProfile(CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.GetUserInvestmentProfile(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetAllMutualFundsInDB(CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.GetAllMutualFundsInDB(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetAllUserInvestment(CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.GetAllUserInvestment(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> SaveSchemes(List<string> codes, CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.SaveSchemes(codes, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> InsertUserInvestment(InsertUserInvestmentRequest request, CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.InsertUserInvestment(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> InsertDailyMutualFundValue(CancellationToken cancellationToken = default)
        {
            return await _mutualFundsService.InsertDailyMutualFundValue(cancellationToken).ConfigureAwait(false);
        }
    }
}
