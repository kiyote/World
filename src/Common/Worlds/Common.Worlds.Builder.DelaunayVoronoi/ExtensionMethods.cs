using Kiyote.Mathematics.Noises;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Common.Worlds.Builder.DelaunayVoronoi;

public static class ExtensionMethods {

	public static IServiceCollection AddDelaunayVoronoiWorldBuilder(
		this IServiceCollection services
	) {
		services.AddRandomization();
		services.AddGeometry();

		// Kiyote.Code registers the noise factory as a singleton, but it uses scoped IRandom.
		ServiceDescriptor noiseFactory = new ServiceCollection().AddNoise()
			.Single( descriptor => descriptor.ServiceType == typeof( INoisyEdgeFactory ) );
		services.TryAddScoped( noiseFactory.ServiceType, noiseFactory.ImplementationType! );

		services.TryAddScoped<ILandformBuilder, TectonicLandformBuilder>();
		services.TryAddScoped<IWorldMapGenerator, VoronoiWorldMapGenerator>();
		services.TryAddScoped<IVoronoiBuilder, VoronoiBuilder>();
		services.TryAddSingleton<ISaltwaterFinder, MapEdgeSaltwaterFinder>();
		services.TryAddSingleton<IFreshwaterFinder, NotSaltwaterFreshwaterFinder>();
		services.TryAddSingleton<ILakeFinder, LandlockedLakeFinder>();
		services.TryAddSingleton<ICoastFinder, LandAdjacentCoastFinder>();

		services.TryAddScoped<ITectonicPlateBuilder, TectonicPlateBuilder>();
		services.TryAddSingleton<IInlandDistanceFinder, LinearInlandDistanceFinder>();
		services.TryAddScoped<IElevationBuilder, MountainousElevationBuilder>();
		services.TryAddSingleton<IElevationScaler, ExponentialElevationScaler>();

		return services;
	}
}
