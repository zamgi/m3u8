using System.Collections.Generic;
using System.Windows.Forms;

using m3u8.download.manager.Properties;

using M = System.Runtime.CompilerServices.MethodImplAttribute;
using O = System.Runtime.CompilerServices.MethodImplOptions;

namespace m3u8.download.manager.ui
{
    /// <summary>
    /// 
    /// </summary>
    internal class ItemComboBox_WebProxy : IItemComboBox
    {
        public const string EMPTY_PROXY = "-";

        private web_proxy_info _WebProxy;
        public ItemComboBox_WebProxy( in web_proxy_info wpi ) => _WebProxy = wpi;
        public ref readonly web_proxy_info WebProxy => ref _WebProxy;
        public string AsText()
        {
            var addr = _WebProxy.GetWebProxyAddressText();
            if ( addr == null ) return (EMPTY_PROXY);
            var (user, pass) = _WebProxy.Credentials;
            if ( !user.IsNullOrEmpty() )
            {
                addr += $",  /{user}@{pass}/";
            }
            return (addr);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    internal class ItemsHolder4ComboBox_4_WebProxy : IItemsHolder4ComboBox< ItemComboBox_WebProxy >
    {
        /// <summary>
        /// 
        /// </summary>
        private sealed class EqualityComparer : IEqualityComparer< web_proxy_info >//, IEqualityComparer< (string Username, string Password) >
        {
            public static EqualityComparer Inst { get; } = new EqualityComparer();
            private EqualityComparer() { }

            public static bool Equals( in web_proxy_info x, in web_proxy_info y )
                => (x.GetWebProxyAddressText() == y.GetWebProxyAddressText()) && Equals_Creds( x.Credentials, y.Credentials );

            public bool Equals( web_proxy_info x, web_proxy_info y )
                => (x.GetWebProxyAddressText() == y.GetWebProxyAddressText()) && Equals_Creds( x.Credentials, y.Credentials );

            public int GetHashCode( /*[DisallowNull]*/ web_proxy_info x ) 
                => (x.GetWebProxyAddressText()?.GetHashCode() ?? 0) ^ GetHashCode_Creds( x.Credentials );

            public static bool Equals_Creds( in (string Username, string Password) x, in (string Username, string Password) y )
            {
                var user_x = x.Username?.Trim() ?? string.Empty;
                var user_y = y.Username?.Trim() ?? string.Empty;
                if ( user_x == user_y )
                {
                    return ((x.Password?.Trim() ?? string.Empty) == (y.Password?.Trim() ?? string.Empty));
                }
                return (false);
            }
            public static int GetHashCode_Creds( in (string Username, string Password) x )
            {
                if ( !x.Username.IsNullOrWhiteSpace() )
                {
                    var user = x.Username.Trim();
                    var pass = x.Password?.Trim() ?? string.Empty;
                    return (user.GetHashCode() ^ pass.GetHashCode());
                }
                return (0);
            }
        }


        private Dictionary< web_proxy_info, int > _Dict;
        private List< web_proxy_info > _List;
        public ItemsHolder4ComboBox_4_WebProxy( IEnumerable< web_proxy_info > items )
        {
            _Dict = new Dictionary< web_proxy_info, int >( EqualityComparer.Inst );
            _List = new List< web_proxy_info >();

            _Dict.Add( web_proxy_info.Empty, _List.Count );
            _List.Add( web_proxy_info.Empty );

            if ( items != null )
            {
                foreach ( var t in items )
                {
                    if ( _Dict.TryAdd( t, _List.Count ) )
                    {
                        _List.Add( t );
                    }
                }
            }
        }

        public bool IsAllowDeleteItemInDropDownList( int index ) => !EqualityComparer.Equals( _List[ index ], web_proxy_info.Empty );

        public int Count => _List.Count;
        public ItemComboBox_WebProxy this[ int index ] => new ItemComboBox_WebProxy( _List[ index ] );
        public bool TryGet( int index, out ItemComboBox_WebProxy t )
        {
            var suc = (0 <= index) && (index < _List.Count);
            if ( suc /*&& _Dict.TryGetValue( _List[ index ] )*/ )
            {
                t = new ItemComboBox_WebProxy( _List[ index ] );
            }
            else
            {
                t = default;
            }
            return (suc);
        }
        public void Add( ItemComboBox_WebProxy t )
        {
            if ( !_Dict.TryAdd( t.WebProxy, _List.Count ) )
            {
                _List.Add( t.WebProxy );
            }
        }
        public void Clear()
        {
            _Dict.Clear();
            _List.Clear();
        }

        public bool Contains( ItemComboBox_WebProxy t ) => _Dict.ContainsKey( t.WebProxy );
        public IList< ItemComboBox_WebProxy > GetItems() => _List.SelectToList( s => new ItemComboBox_WebProxy( s ) );

        public int IndexOf( ItemComboBox_WebProxy t ) => _Dict.TryGetValue( t.WebProxy, out var idx ) ? idx : -1;
        public void Insert( int index, ItemComboBox_WebProxy t )
        {
            _Dict.Remove( t.WebProxy );
            _Dict.Add( t.WebProxy, index );
            _List.Insert( index, t.WebProxy );
            ReCalculateListIndexes();
        }

        public bool Remove( ItemComboBox_WebProxy t )
        {
            var suc = _Dict.Remove( t.WebProxy, out var index );
            if ( suc )
            {
                _List.RemoveAt( index );
                ReCalculateListIndexes();
            }
            return (suc);
        }
        public void RemoveAt( int index )
        {
            _Dict.Remove( _List[ index ] );
            _List.RemoveAt( index );
            ReCalculateListIndexes();
        }

        [M(O.AggressiveInlining)] private void ReCalculateListIndexes()
        {
            for ( var i = 0; i < _List.Count; i++ )
            {
                _Dict[ _List[ i ] ] = i;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    internal sealed class WebProxySuggestionsComboBox : ComboBoxExBase< ItemComboBox_WebProxy >
    {
        private Settings _Settings;
        public WebProxySuggestionsComboBox( IEnumerable< web_proxy_info > items, int itemsValuesMaxCount ) 
            : base( new ItemsHolder4ComboBox_4_WebProxy( items ), itemsValuesMaxCount ) => DropDownStyle = ComboBoxStyle.DropDownList;

        public WebProxySuggestionsComboBox( Settings settings )
            : this( Extensions.TryFromJSON< List< web_proxy_info > >( settings.WebProxySuggestionsJSON ), 
                                                                      settings.WebProxySuggestionsMaxCount  ) => _Settings = settings;
        public WebProxySuggestionsComboBox() : this( Settings.Default ) { }

        public void AddToHead( in web_proxy_info t, bool raiseOnSelectedValueChanged = false ) => base.AddToHead( new ItemComboBox_WebProxy( t ), raiseOnSelectedValueChanged );
        public void SetCurrentValue( in web_proxy_info t/*, bool raiseOnSelectedValueChanged = true*/ ) => base.SetCurrentValue( new ItemComboBox_WebProxy( t )/*, raiseOnSelectedValueChanged*/ );

        protected override void Dispose( bool disposing )
        {
            if ( _Settings != null ) _Settings.WebProxySuggestionsJSON = base.ItemsValues.GetItems().SelectToList( t => t.WebProxy ).ToJSON();

            base.Dispose( disposing );
        }
    }
}
