namespace Common.Worlds.Builder.DelaunayVoronoi;

public interface ICoastFinder {

	IReadOnlySet<int> Find(
		ISize size,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> saltwater
	);
}
