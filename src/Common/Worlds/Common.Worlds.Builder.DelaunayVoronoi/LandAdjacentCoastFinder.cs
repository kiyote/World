namespace Common.Worlds.Builder.DelaunayVoronoi;

internal sealed class LandAdjacentCoastFinder : ICoastFinder {
	IReadOnlySet<int> ICoastFinder.Find(
		ISize size,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> saltwater
	) {
		HashSet<int> coast = [];
		foreach( int land in landform ) {
			foreach( int neighbour in map.GetNeighbourIndices( land ) ) {
				if( saltwater.Contains( neighbour ) ) {
					coast.Add( neighbour );
				}
			}
		}

		return coast;
	}
}
