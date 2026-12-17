namespace Common.Worlds.Builder.DelaunayVoronoi;

internal class NotSaltwaterFreshwaterFinder : IFreshwaterFinder {
	IReadOnlySet<int> IFreshwaterFinder.Create(
		ISize size,
		IVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> saltwater
	) {
		HashSet<int> freshwater = [];
		for( int cell = 0; cell < map.Cells.Length; cell++ ) {
			if( !landform.Contains( cell )
				&& !saltwater.Contains( cell )
			) {
				freshwater.Add( cell );
			}
		}

		return freshwater;
	}
}

