namespace Common.Worlds.Builder.DelaunayVoronoi;

internal sealed class MapEdgeSaltwaterFinder : ISaltwaterFinder {

	IReadOnlySet<int> ISaltwaterFinder.Find(
		ISize size,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform
	) {
		int start = -1;
		bool foundStart = false;

		// Find a cell along the top of the map that isn't land
		Rect topEdge = new Rect( 0, 0, size.Width, 1 );
		IReadOnlyList<int> edgeCells = map.Search( topEdge );
		foreach( int cell in edgeCells ) {
			if( !landform.Contains( cell ) ) {
				foundStart = true;
				start = cell;
				break;
			}
		}

		if( !foundStart ) {
			// TODO: Search the other edges before barfing
			throw new InvalidOperationException( "Unable to find non-land at top edge of map." );
		}

		HashSet<int> saltwater = [];

		Queue<int> queue = new Queue<int>();
		queue.Enqueue( start );

		HashSet<int> visited = [];
		while( queue.Count != 0 ) {
			// From the starting cell, check to see if we've been here before...
			int cell = queue.Dequeue();
			if( visited.Add( cell ) ) {
				// Now add every neighbour of the cell if it's not land
				foreach( int neighbour in map.GetNeighbourIndices( cell ) ) {
					if( !landform.Contains( neighbour ) ) {
						queue.Enqueue( neighbour );
					}
				}
				// We know this cell isn't land, so it's saltwater
				saltwater.Add( cell );
			}
		}

		return saltwater;
	}
}

