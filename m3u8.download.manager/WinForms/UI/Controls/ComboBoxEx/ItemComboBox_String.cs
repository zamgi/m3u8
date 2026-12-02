using System.Collections.Generic;

using m3u8.download.manager;

using M = System.Runtime.CompilerServices.MethodImplAttribute;
using O = System.Runtime.CompilerServices.MethodImplOptions;

namespace System.Windows.Forms
{
    /// <summary>
    /// 
    /// </summary>
    internal class ItemComboBox_String : IItemComboBox
    {
        public ItemComboBox_String( string val ) => Text = val;
        public string Text { get; init; }
        public string AsText() => Text;
    }

    /// <summary>
    /// 
    /// </summary>
    internal class ItemsHolder4ComboBox_4_Strings : IItemsHolder4ComboBox< ItemComboBox_String >
    {
        private Dictionary< string, int > _Dict;
        private List< string > _List;
        public ItemsHolder4ComboBox_4_Strings( IEnumerable< string > items )
        {
            _Dict = new Dictionary< string, int >();
            _List = new List< string >();

            //_Dict.Add( web_proxy_info.Empty, _List.Count );
            //_List.Add( web_proxy_info.Empty );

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

        public bool IsAllowDeleteItemInDropDownList( int index ) => true;

        public int Count => _List.Count;
        public ItemComboBox_String this[ int index ] => new ItemComboBox_String( _List[ index ] );
        public bool TryGet( int index, out ItemComboBox_String t )
        {
            var suc = (0 <= index) && (index < _List.Count);
            if ( suc /*&& _Dict.TryGetValue( _List[ index ] )*/ )
            {
                t = new ItemComboBox_String( _List[ index ] );
            }
            else
            {
                t = default;
            }
            return (suc);
        }
        public void Add( ItemComboBox_String t )
        {
            if ( !_Dict.TryAdd( t.Text, _List.Count ) )
            {
                _List.Add( t.Text );
            }
        }
        public void Clear()
        {
            _Dict.Clear();
            _List.Clear();
        }

        public bool Contains( ItemComboBox_String t ) => _Dict.ContainsKey( t.Text );
        public IList<ItemComboBox_String> GetItems() => _List.SelectToList( s => new ItemComboBox_String( s ) );

        public int IndexOf( ItemComboBox_String t ) => _Dict.TryGetValue( t.Text, out var idx ) ? idx : -1;
        public void Insert( int index, ItemComboBox_String t )
        {
            _Dict.Remove( t.Text );
            _Dict.Add( t.Text, index );
            _List.Insert( index, t.Text );
            ReCalculateListIndexes();
        }

        public bool Remove( ItemComboBox_String t )
        {
            var suc = _Dict.Remove( t.Text, out var index );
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

}
