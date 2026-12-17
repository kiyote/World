using BenchmarkDotNet.Attributes;
using Kiyote.Geometry;
using Kiyote.Mathematics.Randomization;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Worlds.Builder.DelaunayVoronoi.Benchmarks;

[MemoryDiagnoser(false)]
public class BuilderBenchmarks {

	private readonly ISize _size;
	private ServiceProvider _provider = null!;
	private IServiceScope _scope = null!;
	/*
	private readonly ISearchableVoronoi _map;
	private readonly IReadOnlySet<int> _landform;
	private readonly IReadOnlySet<int> _saltwater;
	private readonly IReadOnlySet<int> _freshwater;
	private readonly IReadOnlyList<IReadOnlySet<int>> _lakes;
	*/

	private IVoronoiBuilder _voronoiBuilder = null!;
	/*
	private readonly ISaltwaterBuilder _saltwaterBuilder;
	private readonly IFreshwaterBuilder _freshwaterBuilder;
	private readonly ILakeBuilder _lakeBuilder;
	private readonly ICoastBuilder _coastBuilder;
	*/

	public BuilderBenchmarks() {
		_size = new Point( 500, 500 );
	}

	[GlobalSetup]
	public void Setup() {
		var services = new ServiceCollection();
		services.AddDelaunayVoronoiWorldBuilder();
		_provider = services.BuildServiceProvider( validateScopes: true );
		_scope = _provider.CreateScope();
		_voronoiBuilder = _scope.ServiceProvider.GetRequiredService<IVoronoiBuilder>();
		/*
		_saltwaterBuilder = provider.GetRequiredService<ISaltwaterBuilder>();
		_freshwaterBuilder = provider.GetRequiredService<IFreshwaterBuilder>();
		_lakeBuilder = provider.GetRequiredService<ILakeBuilder>();
		_coastBuilder = provider.GetRequiredService<ICoastBuilder>();
		*/

		IRandom random = _scope.ServiceProvider.GetRequiredService<IRandom>();
		random.Reinitialise( 0x78901234 );
		/*
		_landform = _landformBuilder.Create( _size, out _map );
		_saltwater = _saltwaterBuilder.Create( _size, _map, _landform );
		_freshwater = _freshwaterBuilder.Create( _size, _map, _landform, _saltwater );
		_lakes = _lakeBuilder.Create( _size, _map, _landform, _saltwater, _freshwater );
		*/
	}

	[GlobalCleanup]
	public void Cleanup() {
		_scope.Dispose();
		_provider.Dispose();
	}

	[Benchmark]
	public void VoronoiBuilder() {
		_voronoiBuilder.Create( _size, 20 );
	}

    /*
	[Benchmark]
	public void LandformBuilder() {
		_landformBuilder.Create( _size, out ISearchableVoronoi _ );
	}

	[Benchmark]
	public void SaltwaterBuilder() {
		_saltwaterBuilder.Create( _size, _map, _landform );
	}

	[Benchmark]
	public void FreshwaterBuilder() {
		_freshwaterBuilder.Create( _size, _map, _landform, _saltwater );
	}

	[Benchmark]
	public void LakeBuilder() {
		_lakeBuilder.Create( _size, _map, _landform, _saltwater, _freshwater );
	}

	[Benchmark]
	public void CoastBuilder() {
		_coastBuilder.Create( _size, _map, _landform, _saltwater );
	}
	*/
}

