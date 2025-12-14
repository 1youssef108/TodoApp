using TodoWithSRPAndDIP.Models;
using TodoWithSRPAndDIP.ViewModels;

namespace TodoWithSRPAndDIP.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Status = vm.Status
            };
        }
    }
}
