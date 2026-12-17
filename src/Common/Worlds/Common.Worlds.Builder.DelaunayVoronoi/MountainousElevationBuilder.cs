using System.Numerics;
using Kiyote.Mathematics.Noises;

namespace Common.Worlds.Builder.DelaunayVoronoi;

internal class MountainousElevationBuilder : IElevationBuilder {

	private readonly INoisyEdgeFactory _noisyEdgeFactory;

	public MountainousElevationBuilder(
		INoisyEdgeFactory noisyEdgeFactory
	) {
		_noisyEdgeFactory = noisyEdgeFactory;
	}

	Task<IReadOnlyDictionary<int, float>> IElevationBuilder.CreateAsync(
		ISize size,
		TectonicPlates tectonicPlates,
		ISearchableVoronoi map,
		IReadOnlySet<int> landform,
		IReadOnlyDictionary<int, float> inlandDistance,
		CancellationToken cancellationToken
	) {
		Dictionary<int, float> result = [];

		float minimumIntensity = float.MaxValue;
		float maximumIntensity = float.MinValue;
		Dictionary<Edge, float> collidingEdges = [];
		Dictionary<Edge, Edge> controls = [];
		HashSet<Edge> mountainEdges = [];  // Dedupes processed edges
		IVoronoi plates = tectonicPlates.Plates;

		// Find the cells where plates are colliding and those will be our
		// mountain ranges
		foreach( KeyValuePair<int, Vector2> plate in tectonicPlates.Velocity ) {

			cancellationToken.ThrowIfCancellationRequested();

			ReadOnlySpan<int> neighbours = plates.GetNeighbourIndices( plate.Key );
			foreach( int neighbour in neighbours ) {
				float dot = Vector2.Dot( plate.Value, tectonicPlates.Velocity[neighbour] );
				if( dot < 0.0f ) {
					// These are colliding plates, so find their shared edges
					float intensity = Math.Abs( dot );
					Polygon sourcePolygon = plates.ExportPolygon( plate.Key );
					Polygon targetPolygon = plates.ExportPolygon( neighbour );
					foreach( Edge source in sourcePolygon.Edges ) {
						foreach( Edge target in targetPolygon.Edges ) {
							if( 
								!mountainEdges.Contains( source )
								&& !mountainEdges.Contains( target )
								&& source.IsEquivalentTo( target )
							) {
								mountainEdges.Add( source );
								mountainEdges.Add( target );
								if( intensity < minimumIntensity ) {
									minimumIntensity = intensity;
								}
								if( intensity > maximumIntensity ) {
									maximumIntensity = intensity;
								}
								if( collidingEdges.TryGetValue( source, out float value ) ) {
									intensity = Math.Max( intensity, value );
								}
								collidingEdges[source] = intensity;
								controls[source] = new Edge( plates.Points[plate.Key], plates.Points[neighbour] );
							}
						}
					}
				}
			}
		}

		// Normalize the intensity from 2->4
		foreach( KeyValuePair<Edge, float> entry in collidingEdges ) {
			collidingEdges[entry.Key] = ( ( ( entry.Value - minimumIntensity ) / maximumIntensity ) + 1.0f ) * 2.0f;
		}

		float minimumElevation = float.MaxValue;
		float maximumElevation = float.MinValue;
		Queue<int> currentQueue = [];
		HashSet<int> visited = [];
		foreach( KeyValuePair<Edge, float> item in collidingEdges ) {
			Edge edge = item.Key;
			float intensity = item.Value;
			float magnitude = edge.Magnitude();
			Edge control = controls[edge];
			int controlSpan = Math.Max( Math.Abs( control.A.X - control.B.X ), Math.Abs( control.A.Y - control.B.Y ) );
			int levels = 0;
			// With amplitude 0.5, a split may be only a quarter of the control span from an endpoint.
			// Require at least two integer units on either side, allowing for the span to halve each level.
			for( int span = controlSpan; levels < 4 && span >= 8; span /= 2 ) {
				levels++;
			}

			if( magnitude > 32 && levels > 0 ) {
				NoisyEdge noisyEdge = _noisyEdgeFactory.Create( edge, control, 0.5f, levels );

				IReadOnlyList<int> cells = map.Search( edge.GetBoundingBox() );

				foreach( int cell in cells ) {

					cancellationToken.ThrowIfCancellationRequested();

					Polygon polygon = map.ExportPolygon( cell );
					foreach( Edge noiseEdge in noisyEdge.Noise ) {
						if( polygon.HasIntersection( noiseEdge )
							&& inlandDistance.TryGetValue( cell, out float distance )
						) {
							float elevation = distance * intensity;
							if( elevation < minimumElevation ) {
								minimumElevation = elevation;
							}
							if( elevation > maximumElevation ) {
								maximumElevation = elevation;
							}
							result[cell] = elevation;

							visited.Add( cell );
							foreach( int neighbour in map.GetNeighbourIndices( cell ) ) {
								currentQueue.Enqueue( neighbour );
							}
						}
					}
				}
			} else {
				IReadOnlyList<int> cells = map.Search( edge.GetBoundingBox() );

				foreach( int cell in cells ) {

					cancellationToken.ThrowIfCancellationRequested();

					if( map.ExportPolygon( cell ).HasIntersection( edge )
						&& inlandDistance.TryGetValue( cell, out float distance )
					) {
						float elevation = distance * intensity;
						if( elevation < minimumElevation ) {
							minimumElevation = elevation;
						}
						if( elevation > maximumElevation ) {
							maximumElevation = elevation;
						}
						result[cell] = elevation;

						visited.Add( cell );
						foreach( int neighbour in map.GetNeighbourIndices( cell ) ) {
							currentQueue.Enqueue( neighbour );
						}
					}
				}

			}
		}

		Queue<int> newQueue = [];
		do {
			while( currentQueue.Count > 0 ) {
				int currentCell = currentQueue.Dequeue();
				if( visited.Add( currentCell ) ) {
					if( inlandDistance.TryGetValue( currentCell, out float elevation ) ) {
						foreach( int neighbour in map.GetNeighbourIndices( currentCell ) ) {
							currentQueue.Enqueue( neighbour );

							if( result.TryGetValue( neighbour, out float neighbourElevation ) ) {
								elevation = ( elevation + neighbourElevation ) / 2.0f;
							}
						}
						result[currentCell] = elevation;
					}
				}
			}
			currentQueue = newQueue;
			newQueue = [];

			cancellationToken.ThrowIfCancellationRequested();

		} while( currentQueue.Count > 0 );

		return Task.FromResult<IReadOnlyDictionary<int, float>>( result);
	}
}
