using Infra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Mappers
{
    public class ExpenseMappers
    {
        public static ExpenseEntity MapToExpenseEntity(UpdateExpenseRequest updateExpenseRequest)
        {
            return new ExpenseEntity
            {
                Id = updateExpenseRequest.Id,
                Description = updateExpenseRequest.Description,
                Amount = updateExpenseRequest.Amount,
                Date = DateTime.UtcNow 
            };
        }
    }
}
