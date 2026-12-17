namespace Common.Worlds.Builder.DelaunayVoronoi;

public interface ILakeFinder {

	IReadOnlyList<IReadOnlySet<int>> Finder(
		ISize size,
		IVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> saltwater,
		IReadOnlySet<int> freshwater
	);
}
