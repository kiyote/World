namespace Common.Worlds.Builder.DelaunayVoronoi;

internal sealed class LinearInlandDistanceFinder : IInlandDistanceFinder {
	Task<IReadOnlyDictionary<int, float>> IInlandDistanceFinder.CreateAsync(
		ISize size,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlySet<int> coast,
		CancellationToken cancellationToken
	) {
		Dictionary<int, float> result = [];
		HashSet<int> visited = [];
		float currentElevation = 1.0f;
		Queue<int> currentQueue = [];

		// Find all of the land adjacent to the coastline and set it to 1
		foreach( int coastCell in coast ) {

			cancellationToken.ThrowIfCancellationRequested();

			ReadOnlySpan<int> neighbours = map.GetNeighbourIndices( coastCell );
			foreach( int neighbourCell in neighbours ) {
				if( !result.ContainsKey( neighbourCell )
					&& landform.Contains( neighbourCell )
				) {
					if( visited.Add( neighbourCell ) ) {
						result[neighbourCell] = currentElevation;
						currentQueue.Enqueue( neighbourCell );
					}
				}
			}
		}

		// For every land cell discovered, iterate over them finding their
		// neighbour cells, and setting their distance to the ocean equal to
		// the current distance, or the distance already calculated, whichever
		// is smaller
		Queue<int> newQueue = [];
		do {
			currentElevation += 1.0F;
			while( currentQueue.Count > 0 ) {

				cancellationToken.ThrowIfCancellationRequested();

				int cell = currentQueue.Dequeue();
				foreach( int neighbour in map.GetNeighbourIndices( cell ) ) {
					if( landform.Contains( neighbour )
						&& !visited.Contains( neighbour )
					) {
						newQueue.Enqueue( neighbour );
						if( result.TryGetValue( neighbour, out float target ) ) {
							result[neighbour] = Math.Min( target, currentElevation );
						} else {
							result[neighbour] = currentElevation;
						}
						visited.Add( neighbour );
					}
				}
			}
			currentQueue = newQueue;
			newQueue = [];
		} while( currentQueue.Count > 0 );

		return Task.FromResult<IReadOnlyDictionary<int, float>>( result );
	}
}
