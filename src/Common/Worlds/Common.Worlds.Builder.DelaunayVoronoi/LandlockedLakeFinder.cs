namespace Common.Worlds.Builder.DelaunayVoronoi;

internal class LandlockedLakeFinder : ILakeFinder {

	IReadOnlyList<IReadOnlySet<int>> ILakeFinder.Finder(
		ISize size,
		IVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> saltwater,
		IReadOnlySet<int> freshwater
	) {
		List<HashSet<int>> result = [];
		HashSet<int> visited = [];
		foreach( int cell in freshwater ) {
			// If we've never seen this freshwater cell before it will be part
			// of a lake we've never visited
			if( visited.Add( cell ) ) {
				// Start tracking the lake
				HashSet<int> lake = [];
				Queue<int> queue = [];
				queue.Enqueue( cell );
				while( queue.Count > 0 ) {
					int target = queue.Dequeue();
					// Any cell in the queue is part of the lake
					lake.Add( target );
					// Check the cells neighbours to see if they're also
					// freshwater and never seen before
					foreach( int neighbour in map.GetNeighbourIndices( target ) ) {
						if (visited.Add( neighbour ) ) {
							// If the neighbour cell is freshwater then it's
							// part of the lake and we need to explore _it's_
							// neighbours
							if( freshwater.Contains( neighbour ) ) {
								lake.Add( neighbour );
								queue.Enqueue( neighbour );
							}
						}
					}
				}
				result.Add( lake );
			}
		}

		return result;
	}
}
