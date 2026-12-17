namespace Common.Worlds.Builder.DelaunayVoronoi;

public interface ISaltwaterFinder {
	IReadOnlySet<int> Find(
		ISize size,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform
	);
}
