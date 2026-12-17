using System.Numerics;

namespace Common.Worlds.Builder.DelaunayVoronoi;

public sealed record TectonicPlates(
	IVoronoi Plates,
	IReadOnlyDictionary<int, Vector2> Velocity
);
