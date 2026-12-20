using System.Collections.Generic;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.LiveTv;
using MediaBrowser.Model.Entities;
using Xunit;

namespace Letterboxd.Tests;

public class LetterboxdExternalUrlProviderTests
{
    private readonly LetterboxdExternalUrlProvider _provider = new();

    [Fact]
    public void Name_DefaultsToLetterboxd_WhenPluginNotInitialized()
    {
        Assert.Equal("Letterboxd", _provider.Name);
    }

    [Fact]
    public void GetExternalUrls_ReturnsTmdbUrl_ForMovieWithTmdbId()
    {
        var movie = new Movie
        {
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Tmdb.ToString()] = "603"
            }
        };

        var urls = _provider.GetExternalUrls(movie);

        Assert.Equal(["https://letterboxd.com/tmdb/603"], urls);
    }

    [Fact]
    public void GetExternalUrls_PrefersTmdbOverImdb_WhenBothPresent()
    {
        var movie = new Movie
        {
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Tmdb.ToString()] = "603",
                [MetadataProvider.Imdb.ToString()] = "tt0133093"
            }
        };

        var urls = _provider.GetExternalUrls(movie);

        Assert.Equal(["https://letterboxd.com/tmdb/603"], urls);
    }

    [Fact]
    public void GetExternalUrls_FallsBackToImdb_WhenTmdbMissing()
    {
        var movie = new Movie
        {
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Imdb.ToString()] = "tt0133093"
            }
        };

        var urls = _provider.GetExternalUrls(movie);

        Assert.Equal(["https://letterboxd.com/imdb/tt0133093"], urls);
    }

    [Fact]
    public void GetExternalUrls_ReturnsUrl_ForLiveTvMovieProgram()
    {
        var program = new LiveTvProgram
        {
            IsMovie = true,
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Tmdb.ToString()] = "603"
            }
        };

        var urls = _provider.GetExternalUrls(program);

        Assert.Equal(["https://letterboxd.com/tmdb/603"], urls);
    }

    [Fact]
    public void GetExternalUrls_ReturnsEmpty_ForNonMovieLiveTvProgram()
    {
        var program = new LiveTvProgram
        {
            IsMovie = false,
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Tmdb.ToString()] = "603"
            }
        };

        var urls = _provider.GetExternalUrls(program);

        Assert.Empty(urls);
    }

    [Fact]
    public void GetExternalUrls_ReturnsEmpty_ForSeries()
    {
        var series = new Series
        {
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Tmdb.ToString()] = "1396"
            }
        };

        var urls = _provider.GetExternalUrls(series);

        Assert.Empty(urls);
    }

    [Fact]
    public void GetExternalUrls_ReturnsEmpty_WhenNoSupportedProviderIds()
    {
        var movie = new Movie();

        var urls = _provider.GetExternalUrls(movie);

        Assert.Empty(urls);
    }
}
