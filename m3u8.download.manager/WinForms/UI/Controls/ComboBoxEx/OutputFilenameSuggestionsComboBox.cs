using System.Collections.Generic;
using System.Windows.Forms;

using m3u8.download.manager.Properties;

namespace m3u8.download.manager.ui
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class OutputFilenameSuggestionsComboBox : ComboBoxEx_String
    {
        private Settings _Settings;
        public OutputFilenameSuggestionsComboBox( Settings settings )
            : base( Extensions.TryFromJSON< List< string > >( settings.OutputFilenameSuggestionsJSON ),
                                                              settings.OutputFilenameSuggestionsMaxCount ) => _Settings = settings;
        public OutputFilenameSuggestionsComboBox() : this( Settings.Default ) { }

        protected override void Dispose( bool disposing )
        {
            if ( _Settings != null ) _Settings.OutputFilenameSuggestionsJSON = base.ItemsValues.GetItems().SelectToList( t => t.Text ).ToJSON();

            base.Dispose( disposing );
        }
    }
}
