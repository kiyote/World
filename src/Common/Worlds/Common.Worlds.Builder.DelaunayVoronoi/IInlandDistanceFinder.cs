namespace Common.Worlds.Builder.DelaunayVoronoi;

public interface IInlandDistanceFinder {

	Task<IReadOnlyDictionary<int, float>> CreateAsync(
		ISize size,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> coast,
		CancellationToken cancellationToken
	);
}
