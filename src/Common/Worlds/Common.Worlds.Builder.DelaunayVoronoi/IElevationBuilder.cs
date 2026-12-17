namespace Common.Worlds.Builder.DelaunayVoronoi;

public interface IElevationBuilder {

	Task<IReadOnlyDictionary<int, float>> CreateAsync(
		ISize size,
		TectonicPlates tectonicPlates,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlyDictionary<int, float> inlandDistance,
		CancellationToken cancellationToken
	);
}
