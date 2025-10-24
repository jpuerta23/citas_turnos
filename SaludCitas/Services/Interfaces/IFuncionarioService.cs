using System.Collections.Generic;
using System.Threading.Tasks;
using SaludCitas.Models;

namespace SaludCitas.Services.Interfaces
{
    public interface IFuncionarioService
    {
        Task<IEnumerable<Funcionario>> GetAllAsync();
        Task<Funcionario> GetByIdAsync(int id);
        Task<Funcionario> CreateAsync(Funcionario funcionario);
        Task<bool> UpdateAsync(Funcionario funcionario);
        Task<bool> DeleteAsync(int id);
    }
}