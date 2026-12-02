using System.Collections.Generic;
using System.Windows.Forms;

using m3u8.download.manager.Properties;

namespace m3u8.download.manager.ui
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class OutputDirectorySuggestionsComboBox : ComboBoxEx_String
    {
        private Settings _Settings;
        public OutputDirectorySuggestionsComboBox( Settings settings )
            : base( Extensions.TryFromJSON< List< string > >( settings.OutputDirectorySuggestionsJSON ),
                                                              settings.OutputDirectorySuggestionsMaxCount ) => _Settings = settings;
        public OutputDirectorySuggestionsComboBox() : this( Settings.Default ) { }

        protected override void Dispose( bool disposing )
        {
            if ( _Settings != null ) _Settings.OutputDirectorySuggestionsJSON = base.ItemsValues.GetItems().SelectToList( t => t.Text ).ToJSON();

            base.Dispose( disposing );
        }
    }
}
