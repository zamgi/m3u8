using System.Collections.Generic;

using m3u8.download.manager;

using M = System.Runtime.CompilerServices.MethodImplAttribute;
using O = System.Runtime.CompilerServices.MethodImplOptions;

namespace System.Windows.Forms
{
    /// <summary>
    /// 
    /// </summary>
    internal class ComboBoxEx_String : ComboBoxExBase< ItemComboBox_String >
    {
        public ComboBoxEx_String( IEnumerable< string > items, int itemsValuesMaxCount )
            : base( new ItemsHolder4ComboBox_4_Strings( items ), itemsValuesMaxCount ) { }

        public void AddToHead( string t, bool raiseOnSelectedValueChanged = false ) => base.AddToHead( new ItemComboBox_String( t ), raiseOnSelectedValueChanged );
        //public void SetCurrentValue( string t ) => base.SetCurrentValue(  );
    }
}
