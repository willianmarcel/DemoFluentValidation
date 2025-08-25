using DemoFluent.Domain.Entities;

namespace DemoFluent.Domain.Interfaces
{
    /// <summary>
    /// Interface que define as operações de dados para a entidade Account.
    /// </summary>
    public interface IAccountRepository
    {
        /// <summary>
        /// Adiciona uma nova conta ao banco de dados.
        /// </summary>
        /// <param name="account">A entidade da conta.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        Task AddAsync(Account account, CancellationToken cancellationToken);

        /// <summary>
        /// Busca uma conta pelo seu ID.
        /// </summary>
        /// <param name="accountId">O ID da conta.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A entidade da conta ou null se não for encontrada.</returns>
        Task<Account?> FindByIdAsync(Guid accountId, CancellationToken cancellationToken);

        /// <summary>
        /// Verifica se uma conta com o ID especificado existe.
        /// </summary>
        /// <param name="accountId">O ID da conta.</param>
        /// <returns>True se a conta existir, caso contrário False.</returns>
        Task<bool> ExistsAsync(Guid accountId);

        /// <summary>
        /// Salva todas as mudanças feitas no contexto do banco de dados.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>True se as mudanças foram salvas com sucesso.</returns>
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
