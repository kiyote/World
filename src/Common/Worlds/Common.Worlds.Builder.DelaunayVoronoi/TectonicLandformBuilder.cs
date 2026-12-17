namespace Common.Worlds.Builder.DelaunayVoronoi;

internal class TectonicLandformBuilder : ILandformBuilder {

	/// <summary>
	/// The number of rough cells either horizontally or vertically across the
	/// map, using whichever dimension is smaller.
	/// </summary>
	/// <remarks>
	/// The size of these rough cells will be proportional to the size of the
	/// map divided by the number of cells.
	/// </remarks>
	public const int RoughCellCount = 8;

	public const int MinimumCellSize = 5;

	public const float MinimumDensity = 0.5f;
	public const float MaximumDensity = 0.8f;

	private readonly IRandom _random;
	private readonly IVoronoiBuilder _voronoiBuilder;
	private readonly ISearchableVoronoiFactory _searchableVoronoiFactory;

	public TectonicLandformBuilder(
		IRandom random,
		IVoronoiBuilder voronoiBuilder,
		ISearchableVoronoiFactory searchableVoronoiFactory
	) {
		_random = random;
		_voronoiBuilder = voronoiBuilder;
		_searchableVoronoiFactory = searchableVoronoiFactory;
	}

	Task<Landform> ILandformBuilder.CreateAsync(
		ISize size,
		TectonicPlates tectonicPlates,
		CancellationToken cancellationToken
	) {
		HashSet<int> cells;
		IVoronoi landform;
		float terrainDensity;
		int monitorStage = 1;
		do {
			cancellationToken.ThrowIfCancellationRequested();

			// Find all the cells that fall on the edges of the tectonic plates
			int cellSize = Math.Min( size.Width, size.Height ) / RoughCellCount;
			cells = [];
			landform = _voronoiBuilder.Create( size, cellSize );
			foreach( Edge edge in tectonicPlates.Plates.Edges ) {
				if( ( _random.NextFloat() > 0.5f ) ) {
					for( int cell = 0; cell < landform.Cells.Length; cell++ ) {
						if( !landform.Cells[cell].IsOpen
							&& landform.ExportPolygon( cell ).HasIntersection( edge )
						) {
							cells.Add( cell );
						}
					}
				}
			}

			while( cellSize >= ( MinimumCellSize * 3 ) ) {
				cellSize /= 3;
				monitorStage += 1;
				IVoronoi previousLandform = landform;
				landform = _voronoiBuilder.Create( size, cellSize );
				ISearchableVoronoi searchableLandform = _searchableVoronoiFactory.Create( landform, size );

				HashSet<int> newCells = [];
				foreach( int cell in cells ) {
					IReadOnlyList<int> landformCells = searchableLandform.Search( previousLandform.Cells[cell].BoundingBox );
					Polygon previousPolygon = previousLandform.ExportPolygon( cell );
					foreach( int newCell in landformCells ) {
						if( !landform.Cells[newCell].IsOpen
							&& landform.ExportPolygon( newCell ).HasOverlap( previousPolygon )
						) {
							newCells.Add( newCell );
						}
					}
				}

				cells = newCells;
			}

			terrainDensity = (float)cells.Count / landform.Cells.Length;

		} while( terrainDensity < MinimumDensity
			|| terrainDensity > MaximumDensity
		);

		return Task.FromResult( new Landform(
			cells.ToHashSet(),
			_searchableVoronoiFactory.Create( landform, size )
		) );
	}
}
