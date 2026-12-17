using Kiyote.Buffers;
using Kiyote.Geometry;
using Kiyote.Geometry.DelaunayVoronoi;
using Kiyote.Geometry.Rasterizers;

namespace Common.Worlds.Builder.DelaunayVoronoi.Tests;

[TestFixture]
internal sealed class LakeFinderIntegrationTests {

	private ILandformBuilder _landformBuilder;
	private ISaltwaterFinder _saltwaterBuilder;
	private IFreshwaterFinder _freshwaterBuilder;
	private ITectonicPlateBuilder _tectonicPlateBuilder;
	private ILakeFinder _builder;
	private IBufferFactory _bufferFactory;
	private IRasterizer _rasterizer;

	private IServiceProvider _provider;
	private IServiceScope _scope;
	private string _folder;

	[OneTimeSetUp]
	public void OneTimeSetUp() {
		_folder = Path.Combine( Path.GetTempPath(), "world", nameof( LakeFinderIntegrationTests ) );
		Directory.CreateDirectory( _folder );
		var services = new ServiceCollection();
		services.AddRaggedBuffers();
		services.AddDelaunayVoronoiWorldBuilder();

		_provider = services.BuildServiceProvider();
	}

	[OneTimeTearDown]
	public void OneTimeTearDown() {
		Directory.Delete( _folder, true );
	}

	[SetUp]
	public void SetUp() {
		_scope = _provider.CreateScope();

		_bufferFactory = _scope.ServiceProvider.GetRequiredService<IBufferFactory>();
		_rasterizer = _scope.ServiceProvider.GetRequiredService<IRasterizer>();

		_landformBuilder = _scope.ServiceProvider.GetRequiredService<ILandformBuilder>();
		_saltwaterBuilder = _scope.ServiceProvider.GetRequiredService<ISaltwaterFinder>();
		_freshwaterBuilder = _scope.ServiceProvider.GetRequiredService<IFreshwaterFinder>();
		_tectonicPlateBuilder = _scope.ServiceProvider.GetRequiredService<ITectonicPlateBuilder>();

		_builder = new LandlockedLakeFinder(
		);
	}

	[TearDown]
	public void TearDown() {
		_scope.Dispose();
	}

	[Test]
	[Ignore( "Used to visualize output for inspection." )]
	public async Task Visualize() {
		ISize size = new Point( 1000, 1000 );
		TectonicPlates tectonicPlates = _tectonicPlateBuilder.Create( size );
		Landform landform = await _landformBuilder.CreateAsync( size, tectonicPlates, TestContext.CurrentContext.CancellationToken );
		IReadOnlySet<int> saltwater = _saltwaterBuilder.Find( size, landform.Map, landform.Cells );
		IReadOnlySet<int> freshwater = _freshwaterBuilder.Create( size, landform.Map, landform.Cells, saltwater );
		IReadOnlyList<IReadOnlySet<int>> lakes = _builder.Finder( size, landform.Map, landform.Cells, saltwater, freshwater );

		IBuffer<float> buffer = _bufferFactory.Create<float>( size.Width, size.Height, 0.0f );

		foreach( int cell in landform.Cells ) {
			_rasterizer.Rasterize( landform.Map.GetCellVertices( cell ), ( int x, int y ) => {
				buffer[x, y] = 0.3f;
			} );
		}

		foreach( int cell in freshwater ) {
			_rasterizer.Rasterize( landform.Map.GetCellVertices( cell ), ( int x, int y ) => {
				buffer[x, y] = 0.5f;
			} );
		}

		foreach( IReadOnlySet<int> lake in lakes) {
			foreach( int cell in lake ) {
				_rasterizer.Rasterize( landform.Map.GetCellVertices( cell ), ( int x, int y ) => {
					buffer[x, y] = 1.0f;
				} );
			}
		}

		foreach( Edge edge in landform.Map.Edges ) {
			_rasterizer.Rasterize( edge.A, edge.B, ( int x, int y ) => {
				buffer[x, y] = 0.2f;
			} );
		}

		IBufferWriter<float> writer = new ImageBufferWriter( _bufferFactory, Path.Combine( _folder, "lakes.png" ) );
		await writer.WriteAsync( buffer );
	}
}
