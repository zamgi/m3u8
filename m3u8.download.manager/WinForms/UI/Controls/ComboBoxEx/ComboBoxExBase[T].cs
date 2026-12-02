using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

using m3u8.download.manager;
using m3u8.download.manager.infrastructure;

using M = System.Runtime.CompilerServices.MethodImplAttribute;
using O = System.Runtime.CompilerServices.MethodImplOptions;

namespace System.Windows.Forms
{
    /// <summary>
    /// 
    /// </summary>
    internal static class WinApi
    {
        public delegate bool EnumWindowsProc( IntPtr hWnd, IntPtr lParam );

        /// <summary>
        /// 
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public RECT( in Rectangle rc ) => new RECT() { left = rc.Left, top = rc.Top, right = rc.Right, bottom = rc.Bottom };

            public int left;
            public int top;
            public int right;
            public int bottom;

            public int Height => bottom - top;
            public int Width => right - left;
        }

        /// <summary>
        /// 
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        private const string USER32_DLL = "user32.dll";
        [DllImport(USER32_DLL)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool EnumChildWindows( IntPtr hwndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam );
        [DllImport(USER32_DLL)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool GetClientRect( IntPtr hWnd, out RECT rc );
        [DllImport(USER32_DLL)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool GetCursorPos( out POINT pt );
        [DllImport(USER32_DLL)] public static extern int MapWindowPoints( IntPtr hWndFrom, IntPtr hWndTo, ref POINT pt, int cPoints );
        [DllImport(USER32_DLL)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool InvalidateRect( [In] IntPtr hWnd, [In] IntPtr rect, [In] int bErase );
        [DllImport(USER32_DLL)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool InvalidateRect( [In] IntPtr hWnd, [In] ref RECT rect, [In] int bErase );
        [DllImport(USER32_DLL)] public static extern IntPtr WindowFromDC( [In] IntPtr hDC );
        [DllImport(USER32_DLL)] public static extern IntPtr SetCursor( [In] IntPtr hCursor );

        public const int WM_PASTE       = 0x0302;
        public const int EM_SETSEL      = 0x00B1;
        public const int WM_PAINT       = 0x000F;
        public const int WM_MOUSEMOVE   = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP   = 0x0202;
        //public const int MK_LBUTTON     = 0x0001;

        public static POINT GetMousePos( IntPtr hWnd, in Point mousePt )
        {
            //var suc = GetCursorPos( out var pt ); Debug.Assert( suc );
            var pt = new POINT() { x = mousePt.X, y = mousePt.Y };
            var res = MapWindowPoints( IntPtr.Zero, hWnd, ref pt, 1 );
            return (pt);
        }
        public static bool InvalidateRect( IntPtr hWnd, bool eraseBackground = true ) => InvalidateRect( hWnd, IntPtr.Zero, bErase: eraseBackground ? 1 : 0 );
        public static bool InvalidateRect( IntPtr hWnd, in Rectangle rc, bool eraseBackground = true )
        {
            var rect = new RECT( rc );
            return (InvalidateRect( hWnd, ref rect, bErase: eraseBackground ? 1 : 0 ));
        }
        public static ushort LOWORD( int x ) => (ushort) x;
        public static ushort HIWORD( int x ) => (ushort) (x >> 16);
        public static int GET_X_LPARAM( IntPtr lp ) => ((int) (short) LOWORD( lp.ToInt32() ));
        public static int GET_Y_LPARAM( IntPtr lp ) => ((int) (short) HIWORD( lp.ToInt32() ));
        public static (int x, int y) GET_XY_LPARAM( IntPtr lp ) => (GET_X_LPARAM( lp ), GET_Y_LPARAM( lp ));
    }

    /// <summary>
    /// 
    /// </summary>
    internal interface IItemComboBox
    {
        string AsText();
    }
    /// <summary>
    /// 
    /// </summary>
    internal interface IItemsHolder4ComboBox< T > where T : IItemComboBox
    {
        IList< T > GetItems();
        int Count { get; }
        T this[ int index ] { get; }
        bool IsAllowDeleteItemInDropDownList( int index );
        bool TryGet( int index, out T t );
        void Add( T t );
        bool Contains( T t );
        int IndexOf( T t );
        bool Remove( T t );
        void RemoveAt( int index );
        void Insert( int index, T t );        
        void Clear();
    }

    /// <summary>
    /// 
    /// </summary>
    internal abstract class ComboBoxExBase< T > : ComboBox where T : IItemComboBox
    {
        /// <summary>
        /// 
        /// </summary>
        public event EventHandler OnClearMenuItemClick;
        /// <summary>
        /// 
        /// </summary>
        public event EventHandler ClearButtonClick;

        public const int DEFAULT_MaxDropDownItems = 25;

        #region [.Bitmaps/Icons as base64-strings.]
        private static string Resource_Bitmap_Undo => @"iVBORw0KGgoAAAANSUhEUgAAACQAAAAkCAYAAADhAJiYAAAAAXNSR0IArs4c6QAAAARnQU1BAACx
jwv8YQUAAAElSURBVFhH7dQ/S0JhFIDxm1EO0RJBtDU2tUVEW18h3PwAfYIc2iUSoa2lNYKmoNaG
aGgXF7eCahMUWqSingNeOBze+39ROA/8cPC9h6NXb+R5nufNWVvT15npFTO11B/yLLWJY9ygjzF+
MMEHnnCOQ9RQOlkobak93OEX8dks72hhBYXTg/RS67iGfr+oTxyhUHaILNWA3Ab7XuwLPTzjBW8I
nYtdYgm5Cg0IGaKDXSzCJt9oE48IXf+AOjILXax94wyryNsB5Bu0s26xgNTsRZZ86jIt4wp23glS
sxdYVZ9TF9Dz5DGxjcT04SRVlpJbJL8fPe8eiemDaaostYER9LwdBNOHslRZ6hR6VhvB9KE8yi61
hgG62Efmv83zPM/z5qMo+gfy+MBaSkkUWAAAAABJRU5ErkJggg==";

        private static string Resource_BitmapIcon_SortAsc => @"iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACx
jwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAA2SURBVDhPYxgF+EHCggP/oUzSAUgzDEOFiAfI
mkk2BJtmGIYqwQ3+//7wnxCGKh0FwwkwMAAANulPIlqIupUAAAAASUVORK5CYII=";

        private static string Resource_BitmapIcon_Delete => @"iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAABGdBTUEAALGPC/xhBQAAArpJREFU
OE9j+P//P0UYQkAAIxAzQzE2AJJnA2IOIGYCCdTX1yMMSNHSMn/e2/30aEb6Vnlubv5weXnGy23N
DM/7uxlMhYQYFbi4hI/GRu88U5j33IyPzwGohQnZAJbn3R3P/xw/8P/X4b3/t6UkHZDh5BS0MzFi
tDM2YpTn4hI5npZy6NuOTf+/rlv2f2ds1EugHi5kA5i3R0Xu+LZ+xf+fW9b+/7Ft/f8NMdGHpNg5
ROS4uESPpSQd/rp++f9P86f/fz25+/9UM5N9QD2cKF4AOltwc2jwwU9zp/7/tmjW/89L5v1fHhx0
9FBC/NHPi+f8fz+h4/+zpur/My3MjomwsEgCtTCiGKDNz88IdLbQak/3w6/bGv5/6Gz5/66/6/+7
iT3/X9WW/79fkPV/mqEBWLMyKxsoQFED8VhqKoOFsjKjFAeH2Hxrq2NPczP/P83J+P84I+X/7bjo
//1aWqeEWVhkgEqZNjq7gPWgGHArJwdsADDAxDf5+R27ExX1/7qP9/8r7h7/z7u4/J9ibHxKiJlZ
FqiUab2jE1gPigGgqAIGmNih0NAjDzIz/1/z8vp/ws7+/0k7u/9n7e3+n/f0/D9JT++EIBOTrBIL
C0Y6AGs+GBJy5F5q2v8rHh7/j9jY/O+QVzgFxKcPm5n9Pw7EJx0c/vdqap0SYGKSB+lBNoB9n6/v
3ttJSf8vAp17yNLqf5eC4nGgn2WBzpZrlZY5uVdf//9BPb3/Rywt/zfJyR0G6uFFNoDrpJvby9P2
9v/3m5qCbAZplgaKg5zKBLRRrkFc4tQOdY3/29XU/k8Ul3gDFBdCNoDZgpfXdbaq6qtWWdkDIM2g
qAKF9nonJwYlFlYmfqCzywUFD3ULC7/RYmEJAOphRQlEIABlIl4g5gJicDyjAZBrQPJCQMwKEoAb
AGKQg/fv388AAHMhfFDSYX7PAAAAAElFTkSuQmCC";

        private static string ToBase64String( Image img )
        {
            byte[] bytes;
            using ( var ms = new System.IO.MemoryStream() )
            {
                var format = (img.RawFormat.Guid == ImageFormat.Icon.Guid) ? ImageFormat.Png : img.RawFormat;
                img.Save( ms, format );
                ms.Flush();
                bytes = ms.ToArray();
            }

            var base64String = Convert.ToBase64String( bytes, Base64FormattingOptions.InsertLineBreaks );
            return (base64String);
        }
        private static Image FromBase64String( string base64String )
        {
            var bytes = Convert.FromBase64String( base64String );
            using var ms = new MemoryStream( bytes );
            var img = Image.FromStream( ms, useEmbeddedColorManagement: true, validateImageData: true );
            return (img);
        }
        #endregion

        #region [.cctor().]
        private static Image _UndoImage, _SortAscImage, _DeleteImage;
        static ComboBoxExBase()
        {
            //var undo_Base64String     = ToBase64String( _Resources_.undo );
            //var sort_asc_Base64String = ToBase64String( _Resources_.sort_asc );
            //var delete_Base64String   = ToBase64String( _Resources_.delete );

            _UndoImage    = FromBase64String( Resource_Bitmap_Undo );
            _SortAscImage = FromBase64String( Resource_BitmapIcon_SortAsc );
            _DeleteImage  = FromBase64String( Resource_BitmapIcon_Delete );
        }
        #endregion

        #region [.field's.]
        private bool                  _SkipOnSelectedValueChanged;
        private IItemsHolder4ComboBox< T > _ItemsValues;
        private int                   _ItemsValuesMaxCount;
        #endregion

        public IItemsHolder4ComboBox< T > ItemsValues => _ItemsValues;

        #region [.ctor().]
        protected ComboBoxExBase( IItemsHolder4ComboBox< T > itemsValues, int itemsValuesMaxCount, bool allowClearHistoryMenu = true )
        {
            if ( this.DesignMode ) return;

            this.FlatStyle        = FlatStyle.Flat;
            this.MaxDropDownItems = DEFAULT_MaxDropDownItems;
            this.DrawMode         = DrawMode.OwnerDrawFixed;

            _ItemsValues         = itemsValues;
            _ItemsValuesMaxCount = itemsValuesMaxCount;

            #region [.context-menu.]
            if ( allowClearHistoryMenu )
            {
                var contextMenu = new ContextMenuStrip();
                    contextMenu.SuspendLayout();
                    contextMenu.Opening += ContextMenu_Opening;
                var sortMenuItem = new ToolStripMenuItem() { Text = "Sort history", Image = _SortAscImage /*_Resources_.sort_asc*/ };
                sortMenuItem.Click += new EventHandler( SortMenuItem_Click );
                var clearMenuItem = new ToolStripMenuItem() { Text = "Clear history", Image = _DeleteImage /*_Resources_.delete*/ };
                    clearMenuItem.Click += new EventHandler( ClearMenuItem_Click );
                    contextMenu.Items.AddRange( [ sortMenuItem, clearMenuItem ] );
                this.ContextMenuStrip = contextMenu;
                    contextMenu.ResumeLayout( false );
            }
            #endregion

            Refill();
        }
        #endregion

        #region [.EditNativeWindow. kill-obtruding-text-selection-in-edit-of-combobox & more.]
        /// <summary>
        /// 
        /// </summary>
        private sealed class EditNativeWindow : NativeWindow
        {
            private ComboBoxExBase< T > _Parent;
            public EditNativeWindow( ComboBoxExBase< T > parent ) => _Parent = parent;
            public static void _AssignHandle_( ComboBoxExBase< T > parent, IntPtr hWnd ) => (new EditNativeWindow( parent )).AssignHandle( hWnd );

            protected override void WndProc( ref Message m )
            {
                switch ( m.Msg )
                {
                    case WinApi.WM_PASTE: 
                        var text         = Clipboard.GetText();
                        var text_trimmed = PathnameCleaner.CleanPathnameAndFilename( text?.Trim() );

                        var t = (Start: _Parent.SelectionStart, Length: _Parent.SelectionLength);
                        var old_text = _Parent.Text;
                        var new_text = old_text.Substring( 0, t.Start ) + text_trimmed + old_text.Substring( t.Start + t.Length );
                        if ( new_text != old_text )
                        {
                            _Parent.Text = new_text;
                            _Parent.SelectionStart = t.Start + text_trimmed.Length;

                            return;
                        }
                        break;

                    case WinApi.EM_SETSEL:
                        if ( !_Parent.Focused && (m.LParam != IntPtr.Zero) )
                        {
                            m.LParam = IntPtr.Zero;
                        }
                        break;

                    case WinApi.WM_PAINT:
                        if ( _Parent.Text.IsNullOrEmpty() )
                        {
                            if ( !_Parent.PlaceHolderText.IsNullOrEmpty() )
                            {
                                base.WndProc( ref m );

                                DrawPlaceHolderText( m.HWnd );
                                m.Result = IntPtr.Zero;
                                return;
                            }
                        }
                        else if ( _Parent.DrawClearButton )
                        {
                            base.WndProc( ref m );

                            DrawClearButton( m.HWnd );
                            m.Result = IntPtr.Zero;
                            return;
                        }
                        break;

                    case WinApi.WM_MOUSEMOVE:
                        if ( _Parent.DrawClearButton && !_Parent.Text.IsNullOrEmpty() )
                        {
                            var pt = WinApi.GetMousePos( m.HWnd, Control.MousePosition );
                            var rc = GetClearButtonRect( m.HWnd );

                            var inClearButton = rc.Contains( pt.x, pt.y );
                            if ( inClearButton != _LastMouseMove_InClearButton )
                            {
                                _LastMouseMove_InClearButton = inClearButton;
                                WinApi.InvalidateRect( m.HWnd );
                            }
                            if ( inClearButton )
                            {
                                _Parent.Cursor = Cursors.Arrow;
                            }
                            //_Parent.Cursor = inClearButton ? Cursors.Arrow : Cursors.IBeam;
                        }
                        break;

                    case WinApi.WM_LBUTTONDOWN:
                        if ( _Parent.DrawClearButton && !_Parent.Text.IsNullOrEmpty() )
                        {
                            var pt = WinApi.GetMousePos( m.HWnd, Control.MousePosition );
                            var rc = GetClearButtonRect( m.HWnd );

                            _IsPushed_ClearButton = rc.Contains( pt.x, pt.y );
                            if ( _IsPushed_ClearButton )
                            {
                                if ( !_Parent.Focused )
                                {
                                    _Parent.Focus();
                                }

                                base.WndProc( ref m );

                                WinApi.InvalidateRect( m.HWnd );
                                m.Result = IntPtr.Zero;
                                return;
                            }
                        }
                        break;

                    case WinApi.WM_LBUTTONUP:
                        if ( _IsPushed_ClearButton && _Parent.DrawClearButton && !_Parent.Text.IsNullOrEmpty() )
                        {
                            _IsPushed_ClearButton = false;

                            var pt = WinApi.GetMousePos( m.HWnd, Control.MousePosition );
                            var rc = GetClearButtonRect( m.HWnd );

                            var inClearButton = rc.Contains( pt.x, pt.y );
                            if ( inClearButton )
                            {               
                                base.WndProc( ref m );

                                _Parent.ClearText();
                                WinApi.InvalidateRect( m.HWnd );

                                m.Result = IntPtr.Zero;
                                return;
                            }
                        }
                        break;
                }
                base.WndProc( ref m );
            }

            private bool _LastMouseMove_InClearButton;
            private bool _IsPushed_ClearButton;
            private void DrawPlaceHolderText( IntPtr hWnd )
            {
                using ( var gr = Graphics.FromHwnd( hWnd ) )
                {
                    gr.DrawString( _Parent.PlaceHolderText, _Parent.Font, Brushes.Silver, 1, 1 );
                }
            }
            private void DrawClearButton( IntPtr hWnd )
            {
                var pt = WinApi.GetMousePos( hWnd, Control.MousePosition );
                var rc = GetClearButtonRect( hWnd );

                _LastMouseMove_InClearButton = rc.Contains( pt.x, pt.y );
                if ( _LastMouseMove_InClearButton && _IsPushed_ClearButton ) rc.Offset( 1, 1 );
                var br = _LastMouseMove_InClearButton ? Brushes.Black : Brushes.Silver;

                //DrawClearButton_Routine( handle, br, rc );
                using ( var gr  = Graphics.FromHwnd( hWnd ) )
                using ( var pen = new Pen( br, 2 ) )
                {
                    gr.DrawLine( pen, rc.X, rc.Y     , rc.Right, rc.Bottom );
                    gr.DrawLine( pen, rc.X, rc.Bottom, rc.Right, rc.Y );
                }
            }
            //private void DrawClearButton_Routine( IntPtr handle, Brush br, in RectangleF rc )
            //{
            //    using ( var gr  = Graphics.FromHwnd( handle ) )
            //    using ( var pen = new Pen( br, 2 ) )
            //    {
            //        gr.DrawLine( pen, rc.X, rc.Y     , rc.Right, rc.Bottom );
            //        gr.DrawLine( pen, rc.X, rc.Bottom, rc.Right, rc.Y );
            //    }
            //}
            private static RectangleF GetClearButtonRect( IntPtr hWnd )
            {
                var suc = WinApi.GetClientRect( hWnd, out var rc ); Debug.Assert( suc );

                var rect  = new RectangleF( rc.left + (rc.Width - rc.Height + 4), rc.top + 4, rc.Height - 8, rc.Height - 8 );
                return (rect);
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            WinApi.EnumChildWindows( this.Handle, EnumWindowsProc_Routine, IntPtr.Zero );
        }
        private bool EnumWindowsProc_Routine( IntPtr hWnd, IntPtr lParam )
        {
            EditNativeWindow._AssignHandle_( this, hWnd );

            return (true);
        }
        #endregion

        protected virtual bool Fill_ItemsValues( IItemsHolder4ComboBox< T > itemsValues ) => false;
        protected override void CreateHandle()
        {
            base.CreateHandle();
            if ( Fill_ItemsValues( _ItemsValues ) )
            {
                Refill();
                SetCurrentValueEmpty();
            }
        }
        protected override void OnResize( EventArgs e )
        {
            base.OnResize( e );

            this.Invalidate();
        }
        protected override void OnSelectedValueChanged( EventArgs e )
        {
            if ( !_SkipOnSelectedValueChanged )
            {
                base.OnSelectedValueChanged( e );
            }
        }


        private DropdownNativeWindow _DropdownNativeWindow;
        protected override void OnDrawItem( DrawItemEventArgs e )
        {
            //if ( (this.DropDownStyle == ComboBoxStyle.DropDownList) && e.State.HasFlag( DrawItemState.Selected ) && e.State.HasFlag( DrawItemState.ComboBoxEdit ) )
            //{
            //    using var bkbr = new SolidBrush( this.BackColor /*e.BackColor*/ );
            //    e.Graphics.FillRectangle( bkbr, e.Bounds );
            //}
            //else
            //{
            e.DrawBackground();
            //}
            e.DrawFocusRectangle();

            if ( e.Index < 0 ) return;
            var itemText = this.Items[ e.Index ]?.ToString();
            if ( itemText.IsNullOrEmpty() ) return;

            var gr = e.Graphics;

            #region [.init DropdownNativeWindow.]
            var hDC = gr.GetHdc();
            var hWnd = WinApi.WindowFromDC( hDC ); Debug.Assert( hWnd != IntPtr.Zero );
            gr.ReleaseHdc( hDC );

            if ( _DropdownNativeWindow == null )
            {
                _DropdownNativeWindow = DropdownNativeWindow._AssignHandle_( this, hWnd, _UndoImage /*_Resources_.undo*/, this.Items.Count );
            }
            else if ( _DropdownNativeWindow.Handle != hWnd )
            {
                Debug.WriteLine( $"_DropdownNativeWindow.Handle={_DropdownNativeWindow.Handle}, hWnd={hWnd}" );
                _DropdownNativeWindow.ReleaseHandle();
                _DropdownNativeWindow.AssignHandle( hWnd );                
            }
            #endregion

            var isAllowDeleteItemInDropDownList = _ItemsValues.IsAllowDeleteItemInDropDownList( e.Index );
            var itemBounds      = e.Bounds;
            var isMarkAsDeleted = isAllowDeleteItemInDropDownList && _DropdownNativeWindow.IsMarkAsDeleted( e.Index );
            var foreColor       = isMarkAsDeleted ? (e.State.HasFlag( DrawItemState.Selected ) ? ControlPaint.Dark( e.ForeColor, 0.001f ) : Color.Silver) : e.ForeColor;
            PaintDropdownItem( gr, foreColor, e.Font, itemBounds, isMarkAsDeleted, itemText );

            if ( isAllowDeleteItemInDropDownList && e.State.HasFlag( DrawItemState.Selected ) && !e.State.HasFlag( DrawItemState.ComboBoxEdit ) )
            {
                _DropdownNativeWindow.DrawClearButton( itemBounds, e.Index, e.ForeColor, e.BackColor, e.Font );
            }
            else
            {
                WinApi.InvalidateRect( hWnd, itemBounds );
            }
        }
        private void PaintDropdownItem( Graphics gr, Color foreColor, Font font, in Rectangle itemBounds, bool isMarkAsDeleted, int itemIndex )
                  => PaintDropdownItem( gr, foreColor, font, itemBounds, isMarkAsDeleted, this.Items[ itemIndex ]?.ToString() );
        private void PaintDropdownItem( Graphics gr, Color foreColor, Font font, in Rectangle itemBounds, bool isMarkAsDeleted, string itemText )
        {
            using ( var br    = new SolidBrush( foreColor /*isMarkAsDeleted ? ControlPaint.Dark( foreColor, 0.001f ) : foreColor*/ ) )
            using ( var nfont = new Font( font, isMarkAsDeleted ? FontStyle.Strikeout : FontStyle.Regular ) )
            {
                gr.DrawString( itemText, nfont, br, itemBounds );
            }
        }
        protected override void OnDropDown( EventArgs e )
        {
            base.OnDropDown( e );
            _DropdownNativeWindow?.SetItemsCount( this.Items.Count );
        }
        protected override void OnDropDownClosed( EventArgs e )
        {
            base.OnDropDownClosed( e );
            if ( _DropdownNativeWindow != null )
            {
                _DropdownNativeWindow.ResetItemBounds();
                
                var removedItemIndecies = _DropdownNativeWindow.GetMarkAsDeletedItemIndexes().ToList();
                if ( removedItemIndecies.Any() )
                {
                    if ( this.DropDownStyle == ComboBoxStyle.DropDownList )
                    {
                        removedItemIndecies.Sort( (x, y) => y.CompareTo( x ) );

                        var t = this.GetCurrentValue();
                        foreach ( var itemIndex in removedItemIndecies )
                        {
                            var isAllow = _ItemsValues.IsAllowDeleteItemInDropDownList( itemIndex );
                            if ( !isAllow ) continue;

                            //only for debug.
                            var itemText = this.Items[ itemIndex ]?.ToString();

                            _ItemsValues.RemoveAt( itemIndex );

                            _SkipOnSelectedValueChanged = true;
                            {
                                this.Items.RemoveAt( itemIndex );
                            }
                            _SkipOnSelectedValueChanged = false;

                            Debug.WriteLine( $"RemoveItemFromDropdownList: {itemIndex} => '{itemText}'" );
                        }
                        this.SetCurrentValue( t );
                    }
                    else
                    {
                        var selectedText = this.Text;
                        foreach ( var itemIndex in removedItemIndecies )
                        {                            
                            var itemText = this.Items[ itemIndex ]?.ToString();
                            Remove( itemText );

                            Debug.WriteLine( $"RemoveItemFromDropdownList: {itemIndex} => '{itemText}'" );
                        }
                        this.Text = selectedText;
                    }
                }
            }

            /*if ( this.DropDownStyle == ComboBoxStyle.DropDownList ) ?*/ this.Invalidate( invalidateChildren: true );
        }
        //private void RemoveItemFromDropdownList( int itemIndex )
        //{
        //    var selectedText = this.Text;
        //    var itemText = this.Items[ itemIndex ]?.ToString();
        //    Remove( itemText );
        //    this.Text = selectedText;
        //
        //    Debug.WriteLine( $"RemoveItemFromDropdownList: {itemIndex} => '{itemText}'" );
        //}

        #region [.DropdownNativeWindow.]
        /// <summary>
        /// 
        /// </summary>
        private sealed class DropdownNativeWindow : NativeWindow
        {
            private ComboBoxExBase< T > _Parent;
            public DropdownNativeWindow( ComboBoxExBase< T > parent )
            {
                _Parent = parent;
                ResetItemBounds();
            }
            public static DropdownNativeWindow _AssignHandle_( ComboBoxExBase< T > parent, IntPtr hWnd, Image undoImg, int itemCount )
            {
                var nw = new DropdownNativeWindow( parent ) { _UndoImg = undoImg };
                nw.AssignHandle( hWnd );
                nw.SetItemsCount( itemCount );
                return (nw);
            }

            private Rectangle _ItemBounds;
            private int       _ItemIndex;
            private bool[]    _ItemIndex2DelState;
            private Color     _ForeColor;
            private Color     _BackColor;
            private Font      _Font;
            private Image     _UndoImg;
            public void DrawClearButton( in Rectangle itemBounds, int itemIndex, Color foreColor, Color backColor, Font font )
            {
                _ItemBounds = itemBounds;
                _ItemIndex  = itemIndex;
                _ForeColor  = foreColor;
                _BackColor  = backColor;
                _Font       = font;
                DrawClearButton( this.Handle );
            }
            public void ResetItemBounds() => _ItemBounds = new Rectangle(-100_000, -100_000, 0, 0); //_ItemBounds = Rectangle.Empty;
            public void SetItemsCount( int itemCount ) => _ItemIndex2DelState = new bool[ itemCount ];
            public bool IsMarkAsDeleted( int itemIndex ) => _ItemIndex2DelState[ itemIndex ];
            public IEnumerable< int > GetMarkAsDeletedItemIndexes()
            {
                for ( var i = _ItemIndex2DelState.Length - 1; 0 <= i; i-- )
                {
                    if ( _ItemIndex2DelState[ i ] )
                    {
                        yield return (i);
                    }
                }
            }

            protected override void WndProc( ref Message m )
            {
                int x, y;
                RectangleF rc;
                switch ( m.Msg )
                {
                    case WinApi.WM_PAINT:
                        base.WndProc( ref m );
                        DrawClearButton( m.HWnd );
                        m.Result = IntPtr.Zero;
                        return;

                    case WinApi.WM_MOUSEMOVE:
                        {                            
                            (x, y) = WinApi.GET_XY_LPARAM( m.LParam );
                            rc = GetClearButtonRect();

                            var inClearButton = rc.Contains( x, y );
                            if ( inClearButton != _LastMouseMove_InClearButton )
                            {
                                _LastMouseMove_InClearButton = inClearButton;
                                DrawClearButton( m.HWnd, GetClearButtonRect4Draw( rc ), mouseCursorInButton: inClearButton );
                            }
                            if ( inClearButton )
                            {
                                WinApi.SetCursor( Cursors.Arrow.Handle );
                            }
                        }
                        break;

                    case WinApi.WM_LBUTTONDOWN:
                        {                            
                            (x, y) = WinApi.GET_XY_LPARAM( m.LParam );
                            rc = GetClearButtonRect();

                            _IsPushed_ClearButton = rc.Contains( x, y );
                            if ( _IsPushed_ClearButton )
                            {
                                if ( !_Parent.Focused ) _Parent.Focus();

                                base.WndProc( ref m );

                                DrawClearButton( m.HWnd, GetClearButtonRect4Draw( rc ), mouseCursorInButton: true );
                                m.Result = IntPtr.Zero;
                                return;
                            }
                        }
                        break;

                    case WinApi.WM_LBUTTONUP:
                        if ( _IsPushed_ClearButton)
                        {
                            _IsPushed_ClearButton = false;

                            (x, y) = WinApi.GET_XY_LPARAM( m.LParam );
                            rc = GetClearButtonRect();

                            var inClearButton = rc.Contains( x, y );
                            if ( inClearButton )
                            {
                                //_Parent._SkipOnSelectedValueChanged = true;
                                //{
                                    //base.WndProc( ref m );                                    
                                    var isMarkAsDeleted = (_ItemIndex2DelState[ _ItemIndex ] = !_ItemIndex2DelState[ _ItemIndex ]);
                                    Debug.WriteLine( $"WM_LBUTTONUP, is_deleted: {isMarkAsDeleted}" );
                                    //------_Parent.DroppedDown = false;
                                    //------_Parent.RemoveItemFromDropdownList( _ItemIndex );                                    
                                //}
                                //_Parent._SkipOnSelectedValueChanged = false;
                                
                                using ( var gr    = Graphics.FromHwnd( m.HWnd ) )
                                using ( var brush = new SolidBrush( _BackColor ) )
                                {
                                    gr.FillRectangle( brush, _ItemBounds );
                                    var foreColor = isMarkAsDeleted ? ControlPaint.Dark( _ForeColor, 0.001f ) : _ForeColor;
                                    _Parent.PaintDropdownItem( gr, foreColor, _Font, _ItemBounds, isMarkAsDeleted, _ItemIndex );
                                    DrawClearButton( gr, GetClearButtonRect4Draw( rc ), mouseCursorInButton: true );
                                }

                                m.Result = IntPtr.Zero;
                                return;
                            }
                        }
                        break;
                }
                base.WndProc( ref m );
            }

            private bool _LastMouseMove_InClearButton;
            private bool _IsPushed_ClearButton;
            private void DrawClearButton( IntPtr hWnd, bool eraseBackground = true )
            {                
                var pt = WinApi.GetMousePos( hWnd, Control.MousePosition );
                var rc = GetClearButtonRect4Draw( GetClearButtonRect() );
                var mouseCursorInButton = rc.Contains( pt.x, pt.y ); 

                DrawClearButton( hWnd, rc, mouseCursorInButton, eraseBackground );
            }
            private void DrawClearButton( IntPtr hWnd, in RectangleF buttonRect, bool mouseCursorInButton, bool eraseBackground = true )
            {
                using ( var gr = Graphics.FromHwnd( hWnd ) )
                {
                    DrawClearButton( gr, buttonRect, mouseCursorInButton, eraseBackground );
                }
            }
            private void DrawClearButton( Graphics gr, RectangleF buttonRect, bool mouseCursorInButton, bool eraseBackground = true )
            {
                _LastMouseMove_InClearButton = mouseCursorInButton;
                if ( _LastMouseMove_InClearButton && _IsPushed_ClearButton ) buttonRect.Offset( 1, 1 );

                if ( eraseBackground ) EraseClearButton( gr, buttonRect );
                if ( _ItemIndex < 0 || _ItemIndex2DelState.Length <= _ItemIndex ) return;

                //var brush = _LastMouseMove_InClearButton ? Brushes.Black : Brushes.Silver;
                using ( var brush = new SolidBrush( _LastMouseMove_InClearButton ? _ForeColor : ControlPaint.Dark( _ForeColor, 0.001f ) ) )
                using ( var pen = new Pen( brush, 2 ) )
                {
                    var is_deleted = _ItemIndex2DelState[ _ItemIndex ];
                    if ( is_deleted )
                    {
                        //gr.DrawArc( pen, buttonRect, 60, -200 );
                        buttonRect.Inflate( 1, 1 );
                        gr.FillRectangle( Brushes.White, buttonRect );
                        gr.DrawImage( _UndoImg, buttonRect );
                    }
                    else
                    {
                        buttonRect.Inflate( -1, -1 );
                        gr.DrawLine( pen, buttonRect.X, buttonRect.Y, buttonRect.Right, buttonRect.Bottom );
                        gr.DrawLine( pen, buttonRect.X, buttonRect.Bottom, buttonRect.Right, buttonRect.Y );
                    }
                }
            }
            private void EraseClearButton( Graphics gr, RectangleF buttonRect )
            {
                buttonRect.Inflate( 2, 2 );
                using var brush = new SolidBrush( _BackColor );
                {
                    gr.FillRectangle( brush, buttonRect );
                }
            }
            //private RectangleF GetClearButtonRect( )
            //{
            //    const int PAD = 3; //4; //
            //    return (new RectangleF( _ItemBounds.Left + (_ItemBounds.Width - _ItemBounds.Height + PAD), 
            //                            _ItemBounds.Top + PAD, 
            //                            _ItemBounds.Height - 2*PAD, 
            //                            _ItemBounds.Height - 2*PAD ));
            //}
            private RectangleF GetClearButtonRect()
            {
                //const int PAD = 3; //4; //
                return (new RectangleF( _ItemBounds.Left + (_ItemBounds.Width - _ItemBounds.Height /* + pad*/),
                                        _ItemBounds.Top /* + pad*/,
                                        _ItemBounds.Height /* - 2*pad*/,
                                        _ItemBounds.Height /* - 2*pad*/ ));
            }
            [M(O.AggressiveInlining)] private static RectangleF GetClearButtonRect4Draw( in RectangleF rc )
            {
                const int PAD = 3; //4; //
                return (new RectangleF( rc.Left + PAD,
                                        rc.Top  + PAD,
                                        rc.Height - 2*PAD,
                                        rc.Height - 2*PAD ));
            }
        }
        #endregion

        [DefaultValue(false), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool   SkipAddToList   { get; set; }
        public string PlaceHolderText { get; set; }
        public bool   DrawClearButton { get; set; } = true;

        private bool TryGetItem( string val, out T t, out int idx )
        {
            var idx_0 = -1;
            t = _ItemsValues.GetItems().FirstOrDefault( t => 
            {
                idx_0++;
                var is_equal = (string.Compare( t.AsText(), val, StringComparison.InvariantCultureIgnoreCase ) == 0);
                return (is_equal); /*t.AsText() == val*/
            });
            idx = idx_0;
            return (t != null);
        }

        public void   Refill( bool selectFirstItem = false )
        {
            _SkipOnSelectedValueChanged = true;
            {
                this.Items.Clear();

                CutToMaxCount();

                foreach ( var item in _ItemsValues.GetItems() )
                {
                    //if ( !item.AsText().IsNullOrWhiteSpace() )
                    this.Items.Add( item.AsText() );
                }
                if ( selectFirstItem && (0 < this.Items.Count) )
                {
                    this.SelectedIndex = 0;
                }
            }
            _SkipOnSelectedValueChanged = false;
        }
        public void   Refill( IEnumerable< T > strings )
        {
            _ItemsValues.Clear();
            if ( strings != null )
            {
                foreach ( var val in strings )
                {
                    _ItemsValues.Add( val );
                }
            }
            Refill();
        }
        public void   AddToHead( T t, bool raiseOnSelectedValueChanged = false )
        {
            string val;
            if ( SkipAddToList || (val = t.AsText()).IsNullOrWhiteSpace() )
            {
                return;
            }

            _SkipOnSelectedValueChanged = true;
            {
                //if ( _ItemsValues.Contains( t ) ) _ItemsValues.Remove( t );
                var suc = _ItemsValues.Remove( t );
                _ItemsValues.Insert( 0, t );

                var idx = this.Items.IndexOf( val );
                if ( idx != -1 )
                {
                    this.Items.RemoveAt( idx );
                }
                this.Items.Insert( 0, val );
                this.SelectedIndex = 0;
            }
            _SkipOnSelectedValueChanged = false;

            if ( raiseOnSelectedValueChanged )
            {
                base.OnSelectedValueChanged( EventArgs.Empty );
            }
        }
        private void  AddToHead( string val, bool raiseOnSelectedValueChanged = false )
        {
            if ( SkipAddToList || val.IsNullOrWhiteSpace() )
            {
                return;
            }

            if ( !TryGetItem( val, out var t, out var idx_1 ) )
            {
                return;
            }
            
            //if ( _ItemsValues.Contains( t ) ) _ItemsValues.Remove( t );
            _ItemsValues.RemoveAt( idx_1 ); //_ItemsValues.Remove( t );
            _ItemsValues.Insert( 0, t );

            _SkipOnSelectedValueChanged = true;
            {
                var idx = this.Items.IndexOf( val );
                if ( idx != -1 ) this.Items.RemoveAt( idx );
                this.Items.Insert( 0, val );
                this.SelectedIndex = 0;
            }
            _SkipOnSelectedValueChanged = false;

            if ( raiseOnSelectedValueChanged )
            {
                base.OnSelectedValueChanged( EventArgs.Empty );
            }
        }
        public void   Remove( T t )
        {
            var val = t.AsText();
            if ( val.IsNullOrWhiteSpace() )
            {
                return;
            }

            //if ( _ItemsValues.Contains( t ) ) _ItemsValues.Remove( t );
            var suc = _ItemsValues.Remove( t );

            _SkipOnSelectedValueChanged = true;
            {
                var idx = this.Items.IndexOf( val );
                if ( idx != -1 )
                {
                    this.Items.RemoveAt( idx );
                }
            }
            _SkipOnSelectedValueChanged = false;
        }
        private void  Remove( string val )
        {
            if ( val.IsNullOrWhiteSpace() )
            {
                return;
            }

            if ( !TryGetItem( val, out var t, out var idx_1 ) )
            {
                return;
            }
            //if ( _ItemsValues.Contains( t ) ) _ItemsValues.Remove( t );
            _ItemsValues.RemoveAt( idx_1 ); //_ItemsValues.Remove( t );

            _SkipOnSelectedValueChanged = true;
            {
                var idx = this.Items.IndexOf( val );
                if ( idx != -1 )
                {
                    this.Items.RemoveAt( idx );
                }
            }
            _SkipOnSelectedValueChanged = false;
        }
        public void   Remove( IEnumerable< T > vals )
        {
            foreach ( var t in vals )
            {
                Remove( t );
            }
        }
        //---public string GetHeadValue() => ((0 < this.Items.Count) ? ((string) this.Items[ 0 ]) : null);
        public T GetCurrentValue() => (this.SelectedIndex != -1) && _ItemsValues.TryGet( this.SelectedIndex,out var t ) ? t : default;
                                 //=> (this.SelectedIndex != -1) ? _ItemsValues[ this.SelectedIndex ] : default;
        public string GetCurrentTextValue() => this.Text.Trim();
        public void   SetCurrentTextValue( string t ) => this.Text = t;
        public void   SetCurrentValue( T t/*, bool raiseOnSelectedValueChanged = true*/ )
        {
            //_SkipOnSelectedValueChanged = !raiseOnSelectedValueChanged;
            this.Text = t?.AsText();
            //_SkipOnSelectedValueChanged = false;
        }
        public void   SetCurrentValue( IEnumerable< T > vals, string separator ) => this.Text = string.Join( separator, vals.Select( t => t.AsText() ) );
        public void   SetCurrentValueEmpty() { this.SelectedIndex = -1; this.Text = string.Empty; }
        public void   ClearText()
        {
            this.Text = null;
            ClearButtonClick?.Invoke( this, EventArgs.Empty );
        }
        //public (int cnt_1, int cnt_2) GetCounts() => (_ItemsValues.Count, this.Items.Count);

        private void CutToMaxCount()
        {
            while ( _ItemsValuesMaxCount < _ItemsValues.Count )
            {
                _ItemsValues.RemoveAt( _ItemsValues.Count - 1 );
            }
            
            while ( _ItemsValuesMaxCount < this.Items.Count )
            {
                this.Items.RemoveAt( this.Items.Count - 1 );
            }            
        }
        private void ContextMenu_Opening( object sender, CancelEventArgs e ) => e.Cancel = (this.Items.Count == 0);

        protected virtual void Before_ClearMenuItemClick() { }
        private void SortMenuItem_Click( object sender, EventArgs e )
        {
            Before_ClearMenuItemClick();

            var items = _ItemsValues.GetItems().ToList( _ItemsValues.Count );
            items.Sort( (x, y) => string.Compare( x.AsText(), y.AsText(), StringComparison.InvariantCultureIgnoreCase ) );
            Refill( items );
        }
        private void ClearMenuItem_Click( object sender, EventArgs e )
        {
            Before_ClearMenuItemClick();

            var val = GetCurrentTextValue();// GetHeadValue();

            _SkipOnSelectedValueChanged = true;
            {
                _ItemsValues.Clear();
                this.Items.Clear();
            }
            _SkipOnSelectedValueChanged = false;

            AddToHead( val );

            if ( Fill_ItemsValues( _ItemsValues ) )
            {
                Refill();
                SetCurrentValueEmpty();
            }

            OnClearMenuItemClick?.Invoke( sender, e );
        }
    }
}
