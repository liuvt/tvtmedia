using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;

namespace TVTMedia.Services.Interfaces;
public interface ICartService
{
    event Action? Changed;

    IReadOnlyList<CartLine> Items { get; }
    CartSummaryDto Summary { get; }

    void Add(CartAddDto dto);
    void SetQty(CartSetQtyDto dto);
    void Remove(CartRemoveDto dto);
    void Clear();
}