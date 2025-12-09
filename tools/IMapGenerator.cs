using tanks_xyz.state;

namespace tanks_xyz.tools
{
    internal interface IMapGenerator
    {
        GameMap GenerateMap(int level);
    }
}