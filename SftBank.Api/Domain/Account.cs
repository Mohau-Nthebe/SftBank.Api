namespace SftBank.Api.Domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public sealed class Account
{
    [Key]
    public long Id { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; }

}