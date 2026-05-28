using Shop;

namespace Shop
{
    public interface IPlayerRepository
    {
        Player Load();
        void Save(Player player);
    }
}