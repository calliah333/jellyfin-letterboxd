using System;
using System.Collections.Generic;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.LiveTv;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;

namespace Letterboxd;

/// <summary>
/// External URL provider for Letterboxd.
/// </summary>
public class LetterboxdExternalUrlProvider : IExternalUrlProvider
{
    private const string DefaultLinkName = "Letterboxd";

    /// <inheritdoc />
    public string Name
    {
        get
        {
            var configuredName = Plugin.Instance?.Configuration.LinkName;
            return string.IsNullOrWhiteSpace(configuredName) ? DefaultLinkName : configuredName;
        }
    }

    /// <inheritdoc />
    public IEnumerable<string> GetExternalUrls(BaseItem item)
    {
        if (item is not Movie && (item is not LiveTvProgram tvProgram || !tvProgram.IsMovie))
        {
            yield break;
        }

        if (item.TryGetProviderId(MetadataProvider.Tmdb, out var tmdbId) && !string.IsNullOrWhiteSpace(tmdbId))
        {
            yield return $"https://letterboxd.com/tmdb/{Uri.EscapeDataString(tmdbId.Trim())}";
            yield break;
        }

        if (item.TryGetProviderId(MetadataProvider.Imdb, out var imdbId) && !string.IsNullOrWhiteSpace(imdbId))
        {
            yield return $"https://letterboxd.com/imdb/{Uri.EscapeDataString(imdbId.Trim())}";
        }
    }
}
