using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Weltraum.Core.Models.Abstraction
{
    class DatabaseModel
    {
        [Column("id")][Key] public Guid Id { get; protected set; } = Guid.NewGuid();
    }
}