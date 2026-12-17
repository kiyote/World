namespace Common.Worlds.Builder.DelaunayVoronoi;

public interface IFreshwaterFinder {
	IReadOnlySet<int> Create(
		ISize size,
		IVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> saltwater
	);
}
