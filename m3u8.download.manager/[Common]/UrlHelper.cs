using System;
using System.Linq;

namespace m3u8.download.manager
{
    /// <summary>
    /// 
    /// </summary>
    internal static partial class UrlHelper
    {
        public static bool TryGetUrl( string urlText, out (Uri Url, Exception Error) t )
        {
            try
            {
                var url = new Uri( urlText );
                if ( (url.Scheme != Uri.UriSchemeHttp) && (url.Scheme != Uri.UriSchemeHttps) )
                {
                    throw (new ArgumentException( $"Only '{Uri.UriSchemeHttp}' and '{Uri.UriSchemeHttps}' schemes are allowed.", nameof(url) ));
                }
                t = (url, null);
                return (true);
            }
            catch ( Exception ex )
            {
                t = (null, ex);
                return (false);
            }
        }
        
        public static bool TryParseWebProxyUrl( string webProxyUrlWithScheme, out web_proxy_info webProxyInfo, out Exception error )
        {
            if ( !webProxyUrlWithScheme.IsNullOrEmpty() )
            {
                var suc = Uri.TryCreate( webProxyUrlWithScheme, UriKind.Absolute, out var url );
                if ( suc )
                {
                    try
                    {
                        url = new Uri( webProxyUrlWithScheme );
                        var is_http = (url.Scheme == Uri.UriSchemeHttp);
                        if ( !is_http && (url.Scheme != web_proxy_info.UriSchemeSocks5) )
                        {
                            throw (new ArgumentException( $"Only '{Uri.UriSchemeHttp}' and '{web_proxy_info.UriSchemeSocks5}' schemes are allowed.", nameof(webProxyUrlWithScheme) ));
                        }
                        webProxyInfo = new web_proxy_info()
                        {
                            //Url         = url,
                            Hostname    = url.Host,
                            Port        = (url.Port != -1) ? url.Port : null,
                            UrlType     = is_http ? WebProxyUrlEnumType.Http : WebProxyUrlEnumType.Socks5,
                            UseWebProxy = true,
                        };
                        error = default;
                        return (true);
                    }
                    catch ( Exception ex )
                    {
                        (webProxyInfo, error) = (/*default*/web_proxy_info.Empty, ex);
                        return (false);
                    }
                }
            }

            (webProxyInfo, error) = (/*default*/web_proxy_info.Empty, default);
            return (false);
        }

        public static bool TryParseHostnameAndPort( string hostnameAndPortRaw, out (string Hostname, int? Port, Exception Error) t, bool ignorePortErrors = true )
        {
            if ( !hostnameAndPortRaw.IsNullOrEmpty() )
            {
                try
                {
                    var i = hostnameAndPortRaw.LastIndexOf(':');
                    string hostname;
                    int?   port;
                    if ( i != -1 )
                    {
                        var portText = hostnameAndPortRaw.Substring( i + 1 );
                        var portSuc  = int.TryParse( portText, out var portInt ) && (0 < portInt) && (portInt <= 0XFFFF);
                        if ( ignorePortErrors )
                        {
                            hostname = hostnameAndPortRaw.Substring( 0, i );
                            port     = portSuc ? portInt : null;
                        }
                        else
                        {
                            if ( portSuc )
                            {
                                port     = portInt;
                                hostname = hostnameAndPortRaw.Substring( 0, i );
                            }
                            else
                            {
                                port     = null;
                                hostname = null;
                            }
                        }
                    }
                    else
                    {
                        hostname = hostnameAndPortRaw;
                        port     = null;
                    }

                    t = (hostname, port, default);
                    return (hostname != null);
                }
                catch ( Exception ex )
                {
                    t = (default, default, ex);
                    return (false);
                }
            }

            t = default;
            return (false);
        }

        public static bool IsLookLikeUrl( string text )
        {
            var suc = (text != null) &&
                      (text.StartsWith_Ex( "http://" ) || text.StartsWith_Ex( "https://" )) /*&&
                      text.Split( '?' ).First().Split( '.' ).LastOrDefault().EqualIgnoreCase( "m3u8" )*/;
            return (suc);
        }
        public static bool IsLookLikeM3u8Url( string text )
        {
            var suc = (text != null) &&
                      (text.StartsWith_Ex( "http://" ) || text.StartsWith_Ex( "https://" )) &&
                      text.Split( '?' ).First().Split( '.' ).LastOrDefault().EqualIgnoreCase( "m3u8" );
            return (suc);
        }
        public static bool IsEndWithM3u8Extension( string text ) => (text != null) && text.EndsWith_Ex( ".m3u8" );
    }
}
