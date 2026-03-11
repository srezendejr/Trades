using System.ComponentModel.DataAnnotations;

namespace Trades.Entities.Enum
{
    public enum EnumClientSector
    {
        [Display(Name = "Public")]
        Public = 1,
        [Display(Name = "Private")]
        Private = 2
    }
}
