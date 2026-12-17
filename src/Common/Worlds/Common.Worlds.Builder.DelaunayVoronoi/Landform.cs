namespace Common.Worlds.Builder.DelaunayVoronoi;

internal class Landform {

	public Landform(
		IReadOnlySet<int> cells,
		ISearchableVoronoi map
	) {
		Cells = cells;
		Map = map;
	}

	public IReadOnlySet<int> Cells { get; }

	public ISearchableVoronoi Map { get; }
}
