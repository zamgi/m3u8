using System;
using System.Collections.Generic;
using System.IO;

using m3u8.client;

using _RowPropertiesChanged_ = m3u8.download.manager.models.DownloadListModel.RowPropertiesChangedEventHandler;
using M                      = System.Runtime.CompilerServices.MethodImplAttribute;
using O                      = System.Runtime.CompilerServices.MethodImplOptions;

namespace m3u8.download.manager.models
{
    /// <summary>
    /// 
    /// </summary>
    internal enum DownloadStatus
    {
        Created,
        Started,
        Running,
        Wait,
        Paused,
        Canceled,
        Finished,
        FinishedReplaced,
        Error,
    }

    /// <summary>
    /// 
    /// </summary>
    internal sealed class DownloadRow : RowBase< DownloadRow >
    {
        public const string DownloadParts_DownloadBytesLength_PROP_NAME = "DownloadParts-&-DownloadBytesLength";

        /// <summary>
        /// 
        /// </summary>
        public delegate void DownloadStatusChangedDelegate( DownloadRow row, DownloadStatus prevStatus, DownloadStatus newStatus );

        private TimeSpan               _FinitaElapsed;
        private TimeSpan               _PausedOrWaitElapsed;
        private long                   _DownloadBytesLength_BeforeRunning;
        private _RowPropertiesChanged_ _RowPropertiesChanged;

        internal DownloadRow( DownloadRow_Definer_1 t, DownloadListModel model, _RowPropertiesChanged_ rowPropertiesChanged ) : base( model )
        {
            _RowPropertiesChanged = rowPropertiesChanged ?? throw (new ArgumentNullException( nameof(rowPropertiesChanged) ));

            Status                   = DownloadStatus.Created;
            CreatedOrStartedDateTime = DateTime.Now;
            Url                      = t.Url;
            RequestHeaders           = t.RequestHeaders;
            WebProxyInfo             = t.WebProxyInfo;
            Timeout                  = t.Timeout;
            AttemptRequestCount      = t.AttemptRequestCount;
            OutputFileName           = t.OutputFileName;
            OutputDirectory          = t.OutputDirectory;

            Log = new LogListModel();
        }
        internal DownloadRow( DownloadRow_Definer_2 t, DownloadListModel model, _RowPropertiesChanged_ rowPropertiesChanged ) : this( (DownloadRow_Definer_1) t, model, rowPropertiesChanged )
        {
            IsLiveStream                 = t.IsLiveStream;
            LiveStreamMaxFileSizeInBytes = t.LiveStreamMaxFileSizeInBytes;
        }
        internal DownloadRow( DownloadRow_Definer_3 t , DownloadListModel model, _RowPropertiesChanged_ rowPropertiesChanged ) : this( (DownloadRow_Definer_1) t, model, rowPropertiesChanged )
        {
            //---Status                       = DownloadStatus.Created; //t.Status;
            CreatedOrStartedDateTime     = t.CreatedOrStartedDateTime;// DateTime.Now;
            IsLiveStream                 = t.IsLiveStream;
            LiveStreamMaxFileSizeInBytes = t.LiveStreamMaxFileSizeInBytes;

            switch ( t.Status )
            {
                case DownloadStatus.FinishedReplaced:
                    Status              = DownloadStatus.FinishedReplaced;
                    _FinitaElapsed      = t.FinitaElapsed.GetValueOrDefault( TimeSpan.Zero );
                    DownloadBytesLength = t.DownloadBytesLength.GetValueOrDefault( 0 );
                    break;

                case DownloadStatus.Finished:
                    Status         = DownloadStatus.Finished;
                    _FinitaElapsed = t.FinitaElapsed.GetValueOrDefault( TimeSpan.Zero );
                    break;
            }
        }
        private DownloadRow( DownloadRow r, IEnumerable< LogRow > rows = null ) : base( r.Model )
        {
            _RowPropertiesChanged = r._RowPropertiesChanged ?? throw (new ArgumentNullException( nameof(r._RowPropertiesChanged) ));

            Status                             = r.Status;
            CreatedOrStartedDateTime           = r.CreatedOrStartedDateTime;
            Url                                = r.Url;
            OutputFileName                     = r.OutputFileName;
            OutputDirectory                    = r.OutputDirectory;
            IsLiveStream                       = r.IsLiveStream;
            LiveStreamMaxFileSizeInBytes       = r.LiveStreamMaxFileSizeInBytes;
            TotalParts                         = r.TotalParts;
            FailedDownloadParts                = r.FailedDownloadParts;
            SuccessDownloadParts               = r.SuccessDownloadParts;
            DownloadBytesLength                = r.DownloadBytesLength;
            VeryFirstOutputFullFileName        = r.VeryFirstOutputFullFileName;
            _InstantSpeedInMbps                = r._InstantSpeedInMbps;
            _FinitaElapsed                     = r._FinitaElapsed;
            _PausedOrWaitElapsed               = r._PausedOrWaitElapsed;
            _DownloadBytesLength_BeforeRunning = r._DownloadBytesLength_BeforeRunning;
            RequestHeaders                     = r.RequestHeaders;
            WebProxyInfo                       = r.WebProxyInfo;
            Timeout                            = r.Timeout;
            AttemptRequestCount                = r.AttemptRequestCount;

            //Log = rows.AnyEx() ? new LogListModel( rows ) : new LogListModel( r.Log );
            Log = rows.AnyEx() ? new LogListModel( rows ) : new LogListModel();
        }
        internal void _Remove_RowPropertiesChangedEventHandler() => _RowPropertiesChanged = null;

        public DownloadStatusChangedDelegate OnDownloadStatusChanged;

        public DateTime       CreatedOrStartedDateTime    { [M(O.AggressiveInlining)] get; private set; }
        public string         Url                         { [M(O.AggressiveInlining)] get; private set; }
        public string         OutputFileName              { [M(O.AggressiveInlining)] get; private set; }
        public string         OutputDirectory             { [M(O.AggressiveInlining)] get; private set; }
        public string         VeryFirstOutputFullFileName { [M(O.AggressiveInlining)] get; private set; }

        public int            TotalParts                  { [M(O.AggressiveInlining)] get; private set; }
        public int            SuccessDownloadParts        { [M(O.AggressiveInlining)] get; private set; }
        public int            FailedDownloadParts         { [M(O.AggressiveInlining)] get; private set; }
        public long           DownloadBytesLength         { [M(O.AggressiveInlining)] get; private set; }
        public DownloadStatus Status                      { [M(O.AggressiveInlining)] get; private set; }
        
        private double?       _InstantSpeedInMbps;

        public bool           IsLiveStream                 { [M(O.AggressiveInlining)] get; private set; }
        public long           LiveStreamMaxFileSizeInBytes { [M(O.AggressiveInlining)] get; private set; }
        private DateTime?     _CreatedOrStartedDateTime_4_LastPartOfLiveStream;

        public IDictionary< string, string > RequestHeaders { [M(O.AggressiveInlining)] get; private set; }
        public web_proxy_info WebProxyInfo { [M(O.AggressiveInlining)] get; private set; }

        public TimeSpan? Timeout             { [M(O.AggressiveInlining)] get; private set; }
        public int?      AttemptRequestCount { [M(O.AggressiveInlining)] get; private set; }

        public LogListModel Log { [M(O.AggressiveInlining)] get; }

        public string   GetOutputFullFileName() => Path.Combine( OutputDirectory, OutputFileName );
        public string[] GetOutputFullFileNames()
        {
            var outputFullFileName = GetOutputFullFileName();
            if ( !VeryFirstOutputFullFileName.IsNullOrEmpty() && (outputFullFileName != VeryFirstOutputFullFileName) )
            {
                return ([ VeryFirstOutputFullFileName, outputFullFileName ]);
            }
            return ([ outputFullFileName ]);
        }
        public void     SaveVeryFirstOutputFullFileName( string outputFullFileName ) => VeryFirstOutputFullFileName = outputFullFileName;
        public string   SaveVeryFirstOutputFullFileName() => VeryFirstOutputFullFileName = GetOutputFullFileName();

        public void SetOutputFileName ( string outputFileName )
        {
            if ( OutputFileName != outputFileName )
            {
                OutputFileName = outputFileName;
                _RowPropertiesChanged?.Invoke( this, nameof(OutputFileName) );
            }
        }
        public void SetOutputDirectory( string outputDirectory )
        {
            if ( OutputDirectory != outputDirectory )
            {
                OutputDirectory = outputDirectory;
                _RowPropertiesChanged?.Invoke( this, nameof(OutputDirectory) );
            }
        }
        public void SetTotalParts( int totalParts )
        {
            if ( (0 < totalParts) && (TotalParts != totalParts) )
            {
                TotalParts = totalParts;
                _RowPropertiesChanged?.Invoke( this, nameof(TotalParts) );
            }
        }
        public void SetLiveStreamMaxFileSizeInBytes( long liveStreamMaxFileSizeInBytes )
        {
            if ( LiveStreamMaxFileSizeInBytes != liveStreamMaxFileSizeInBytes )
            {
                LiveStreamMaxFileSizeInBytes = liveStreamMaxFileSizeInBytes;
                _RowPropertiesChanged?.Invoke( this, nameof(LiveStreamMaxFileSizeInBytes) );
            }
        }
        public void SetWebProxyInfo( in web_proxy_info webProxyInfo ) => WebProxyInfo = webProxyInfo;
        public void SetTimeout( TimeSpan? timeout ) => Timeout = timeout;
        public void SetAttemptRequestCount( int? attemptRequestCount ) => AttemptRequestCount = attemptRequestCount;

        public DownloadRow CreateCopy( bool resetVeryFirstOutputFullFileName = true )
        {
            var copyRow = new DownloadRow( this );
            if ( resetVeryFirstOutputFullFileName ) copyRow.VeryFirstOutputFullFileName = null;
            return (copyRow);
        }
        public DownloadRow Add2ModelFinishedCopy( DateTime createDateTime, IReadOnlyList< LogRow > logRows, DownloadRow rowSaveState )
        {
            var row = new DownloadRow( this, logRows );
            row.CreatedOrStartedDateTime = createDateTime;
            row.SetStatus( DownloadStatus.Finished );

            row.TotalParts           -= rowSaveState.TotalParts;
            row.SuccessDownloadParts -= rowSaveState.SuccessDownloadParts;
            row.FailedDownloadParts  -= rowSaveState.FailedDownloadParts;
            //row.DownloadBytesLength  -= rowSaveState.DownloadBytesLength;
            row.VeryFirstOutputFullFileName = null;

            ((DownloadListModel) this.Model).AddRow( row );

            return (row);
        }
        public void StartNewPartOfLiveStream( IReadOnlyList< LogRow > logRows4Removing )
        {
            //---Log.Clear();
            Log.RemoveRows( logRows4Removing );
            _CreatedOrStartedDateTime_4_LastPartOfLiveStream = DateTime.Now;
        }

        public bool Update( DownloadRow_Definer_2 t )
        {
            var allowed = !Status.IsRunningOrPaused();
            if ( allowed )
            {
                Url                 = t.Url;
                RequestHeaders      = t.RequestHeaders;
                WebProxyInfo        = t.WebProxyInfo;
                Timeout             = t.Timeout;
                AttemptRequestCount = t.AttemptRequestCount;
                //OutputFileName    = t.OutputFileName;
                //OutputDirectory   = t.OutputDirectory;
                IsLiveStream        = t.IsLiveStream;
                LiveStreamMaxFileSizeInBytes = t.LiveStreamMaxFileSizeInBytes;
            }
            return (allowed);
        }
        public bool Update( in (string Url, IDictionary< string, string > RequestHeaders, 
                                web_proxy_info WebProxyInfo, TimeSpan? Timeout, int? AttemptRequestCount,
                                /*string OutputFileName, string OutputDirectory,*/ long LiveStreamMaxFileSizeInBytes) t )
        {
            var allowed = !Status.IsRunningOrPaused();
            if ( allowed )
            {
                Url                 = t.Url;
                RequestHeaders      = t.RequestHeaders;
                WebProxyInfo        = t.WebProxyInfo;
                Timeout             = t.Timeout;
                AttemptRequestCount = t.AttemptRequestCount;
                //OutputFileName    = t.OutputFileName;
                //OutputDirectory   = t.OutputDirectory;
                //IsLiveStream      = t.IsLiveStream;
                if ( this.IsLiveStream ) LiveStreamMaxFileSizeInBytes = t.LiveStreamMaxFileSizeInBytes;
            }
            return (allowed);
        }

        [M(O.AggressiveInlining)] internal void SetDownloadResponseStepParams( in m3u8_processor.ResponseStepActionParams p )
        {
            var call__RowPropertiesChanged = false;
            lock ( this )
            {
                //if ( 0 < p.BytesLength )
                //{
                    var sdp = Math.Min( TotalParts, p.SuccessReceivedPartCount );
                    var fdp = Math.Min( TotalParts, p.FailedReceivedPartCount  );
                    if ( (SuccessDownloadParts != sdp) || (FailedDownloadParts != fdp) )
                    {
                        SuccessDownloadParts = sdp;
                        FailedDownloadParts  = fdp;
                        //--DownloadBytesLength += p.BytesLength;

                        call__RowPropertiesChanged = true;
                    }
                //}

                //if ( _InstantSpeedInMbps != p.InstantSpeedInMbps )
                //{
                //    _InstantSpeedInMbps = p.InstantSpeedInMbps;
                //    call__RowPropertiesChanged = true;
                //}
            }
            if ( call__RowPropertiesChanged )
            {
                _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
            }
        }
        [M(O.AggressiveInlining)] internal void SetDownloadPartStepParams( in i_m3u8_client.DownloadPartStepActionParams p, bool raiseRowPropertiesChangedEvent )
        {
            if ( raiseRowPropertiesChangedEvent )
            {
                var call__RowPropertiesChanged = false;
                lock ( this )
                {
                    if ( 0 < p.BytesReaded )
                    {
                        DownloadBytesLength += p.BytesReaded;
                        call__RowPropertiesChanged = true;
                    }

                    if ( _InstantSpeedInMbps != p.InstantSpeedInMbps )
                    {
                        _InstantSpeedInMbps = p.InstantSpeedInMbps;
                        call__RowPropertiesChanged = true;
                    }
                }
                if ( call__RowPropertiesChanged )
                {
                    _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
                }
            }
            else
            {
                lock ( this )
                {
                    DownloadBytesLength += p.BytesReaded;
                    _InstantSpeedInMbps = p.InstantSpeedInMbps;
                }
            }
        }
        [M(O.AggressiveInlining)] internal void SetDownloadResponseStepParams_Error()
        {
            lock ( this )
            {
                TotalParts++;
                FailedDownloadParts++;
            }
            _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
        }
        [M(O.AggressiveInlining)] internal void SetDownloadResponseStepParams( long part_size_in_bytes, long total_in_bytes, double? instantSpeedInMbps )
        {
            lock ( this )
            {
                TotalParts++;
                SuccessDownloadParts++;
                DownloadBytesLength = total_in_bytes;

                if ( _InstantSpeedInMbps != instantSpeedInMbps ) _InstantSpeedInMbps = instantSpeedInMbps;
            }
            _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
        }
        internal void RestoreDownloadParams_WhenStartDownloads( long downloadBytesLength, int successDownloadParts )
        {
            var call__RowPropertiesChanged = false;
            lock ( this )
            {
                if ( SuccessDownloadParts != successDownloadParts )
                {
                    SuccessDownloadParts = successDownloadParts;
                    call__RowPropertiesChanged = true;
                }
                if ( DownloadBytesLength != downloadBytesLength )
                {
                    DownloadBytesLength = downloadBytesLength;
                    call__RowPropertiesChanged = true;
                }
            }
            if ( call__RowPropertiesChanged )
            {
                _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
            }
        }
        internal void RestoreDownloadParams_WithChangeStatus( long downloadBytesLength, int totalParts, int successDownloadParts )
        {
            lock ( this )
            {
                TotalParts           = totalParts;
                SuccessDownloadParts = successDownloadParts;
                DownloadBytesLength  = downloadBytesLength;

                if ( (SuccessDownloadParts + FailedDownloadParts) == TotalParts )
                {
                    SetStatus( (FailedDownloadParts == 0) ? DownloadStatus.Finished : DownloadStatus.Error );
                }
                else
                {
                    SetStatus( DownloadStatus.Canceled );
                }
                _FinitaElapsed = default;
            }
            _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
        }
        internal void ClearRestoredDownloadParams_WithChangeStatus()
        {
            lock ( this )
            {
                TotalParts           = 0;
                SuccessDownloadParts = 0;
                DownloadBytesLength  = 0;
                _FinitaElapsed       = default;

                SetStatus( DownloadStatus.Created );
            }
            _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
        }
        internal void SetDownloadBytesLength( long downloadBytesLength )
        {
            var call__RowPropertiesChanged = false;
            lock ( this )
            {
                if ( DownloadBytesLength != downloadBytesLength )
                {
                    DownloadBytesLength = downloadBytesLength;
                    call__RowPropertiesChanged = true;
                }
            }
            if ( call__RowPropertiesChanged )
            {
                _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
            }
        }
        internal void MakeFinishedReplaced( string convertedFileName, long downloadBytesLength, bool makeUrlFake = true )
        {
            this.SetOutputFileName ( Path.GetFileName     ( convertedFileName ) );
            this.SetOutputDirectory( Path.GetDirectoryName( convertedFileName ) );
            this.VeryFirstOutputFullFileName = null;

            const DownloadStatus newStatus = DownloadStatus.FinishedReplaced;
            DownloadStatus prevStatus;
            lock ( this )
            {
                if ( makeUrlFake )
                {
                    ((DownloadListModel) this.Model).RemoveUrl( Url );
                    Url = "[no-url]";
                }
                TotalParts           = 0;
                SuccessDownloadParts = 0;
                DownloadBytesLength  = downloadBytesLength;

                //_FinitaElapsed = default;
                SetStatus_Routine( newStatus, out prevStatus );
            }

            OnDownloadStatusChanged?.Invoke( this, prevStatus, newStatus );
            _RowPropertiesChanged?.Invoke( this, nameof(Status) );
            _RowPropertiesChanged?.Invoke( this, DownloadParts_DownloadBytesLength_PROP_NAME );
        }

        [M(O.AggressiveInlining)] public void SetStatus( DownloadStatus newStatus )
        {
            bool call__Fire_PropertyChanged_Events;
            DownloadStatus prevStatus;
            lock ( this )
            {
                call__Fire_PropertyChanged_Events = SetStatus_Routine( newStatus, out prevStatus );
            }
            if ( call__Fire_PropertyChanged_Events )
            {
                OnDownloadStatusChanged?.Invoke( this, prevStatus, newStatus );
                _RowPropertiesChanged?.Invoke( this, nameof(Status) );
            }
        }
        [M(O.AggressiveInlining)] public void SetStatus( DownloadStatus newStatus, Func< DownloadRow, bool > canSetStatus )
        {
            bool call__Fire_PropertyChanged_Events;
            DownloadStatus prevStatus = default;
            lock ( this )
            {
                call__Fire_PropertyChanged_Events = canSetStatus( this ) && SetStatus_Routine( newStatus, out prevStatus );
            }
            if ( call__Fire_PropertyChanged_Events )
            {
                OnDownloadStatusChanged?.Invoke( this, prevStatus, newStatus );
                _RowPropertiesChanged?.Invoke( this, nameof(Status) );
            }
        }
        [M(O.AggressiveInlining)] private bool SetStatus_Routine( DownloadStatus newStatus, out DownloadStatus prevStatus )
        {
            if ( (prevStatus = Status) != newStatus )
            {
                switch ( newStatus )
                {
                    case DownloadStatus.Started:
                        _DownloadBytesLength_BeforeRunning = this.DownloadBytesLength = 0;
                        CreatedOrStartedDateTime           = DateTime.Now;
                        _InstantSpeedInMbps                = null;
                        break;

                    case DownloadStatus.Running:
                        _DownloadBytesLength_BeforeRunning = this.DownloadBytesLength;
                        CreatedOrStartedDateTime           = DateTime.Now;
                        _InstantSpeedInMbps                = null;
                        break;

                    case DownloadStatus.Canceled:
                    case DownloadStatus.Error:
                    case DownloadStatus.Finished:
                        _FinitaElapsed = (DateTime.Now - CreatedOrStartedDateTime);
                        break;

                    case DownloadStatus.Paused:
                    case DownloadStatus.Wait:
                        _PausedOrWaitElapsed = (DateTime.Now - CreatedOrStartedDateTime);
                        break;
                }

                Status = newStatus;
                return (true);
            }                
            return (false);
        }

        [M(O.AggressiveInlining)] public void ChangeStartedDateTime_IfRunningOrStarted( DateTime dt )
        {
            lock ( this )
            {
                switch ( Status )
                {
                    case DownloadStatus.Started: case DownloadStatus.Running:
                        CreatedOrStartedDateTime = dt;
                        _DownloadBytesLength_BeforeRunning = this.DownloadBytesLength;
                        break;

                    default: return;
                }
            }
            _RowPropertiesChanged?.Invoke( this, nameof(CreatedOrStartedDateTime) );
        }

        [M(O.AggressiveInlining)] public TimeSpan GetElapsed()
        {
            switch ( Status )
            {
                case DownloadStatus.Canceled:
                case DownloadStatus.Error:
                case DownloadStatus.Finished:
                case DownloadStatus.FinishedReplaced:
                    return (_FinitaElapsed);

                default:
                    return (DateTime.Now - CreatedOrStartedDateTime);
            }
        }
        [M(O.AggressiveInlining)] public TimeSpan GetElapsed4SpeedMeasurement()
        {
            switch ( Status )
            {
                case DownloadStatus.Canceled:
                case DownloadStatus.Error:
                case DownloadStatus.Finished:                
                    return (_FinitaElapsed);

                case DownloadStatus.FinishedReplaced:
                    return (TimeSpan.Zero);

                case DownloadStatus.Paused:
                case DownloadStatus.Wait:
                    return (_PausedOrWaitElapsed);

                default:
                    return (DateTime.Now - (IsLiveStream ? _CreatedOrStartedDateTime_4_LastPartOfLiveStream.GetValueOrDefault( CreatedOrStartedDateTime ) : CreatedOrStartedDateTime));
            }
        }
        [M(O.AggressiveInlining)] public long GetDownloadBytesLengthAfterLastRun()
        {
            lock ( this )
            {
                return (this.DownloadBytesLength - _DownloadBytesLength_BeforeRunning);
            }
        }
        [M(O.AggressiveInlining)] public double? GetInstantSpeedInMbps()
        {
            lock ( this )
            {
                return (_InstantSpeedInMbps);
            }
        }

        public override string ToString() => $"{Status}, {(IsLiveStream ? "(LiveStream), " : null)}'{GetOutputFullFileName()}'";
    }

    /// <summary>
    /// 
    /// </summary>
    internal class DownloadRow_Definer_1
    {
        required public string Url { get; init; }
        required public IDictionary< string, string > RequestHeaders { get; init; }
        required public web_proxy_info WebProxyInfo   { get; init; }
        required public TimeSpan? Timeout             { get; init; }
        required public int?      AttemptRequestCount { get; init; }
        required public string    OutputFileName      { get; init; }
        required public string    OutputDirectory     { get; init; }

        public static DownloadRow_Definer_1 Create( 
            string url, IDictionary< string, string > requestHeaders, 
            in web_proxy_info webProxyInfo, in (TimeSpan timeout, int attemptRequestCountByPart) z,
            string outputFileName, string outputDirectory )
        => new DownloadRow_Definer_1()
        {
            Url                 = url,
            RequestHeaders      = requestHeaders,
            OutputFileName      = outputFileName,
            OutputDirectory     = outputDirectory,
            WebProxyInfo        = webProxyInfo,
            Timeout             = z.timeout,
            AttemptRequestCount = z.attemptRequestCountByPart,
        };
#if DEBUG
        public static DownloadRow_Definer_1 Create( 
            string url, //IDictionary< string, string > requestHeaders, 
            //in web_proxy_info webProxyInfo, in (TimeSpan timeout, int attemptRequestCountByPart)? z,
            string outputFileName, string outputDirectory )
        => new DownloadRow_Definer_1()
        {
            Url                 = url,
            RequestHeaders      = null, //requestHeaders,
            OutputFileName      = outputFileName,
            OutputDirectory     = outputDirectory,
            WebProxyInfo        = web_proxy_info.Empty, //webProxyInfo, //
            Timeout             = null, //z?.timeout,
            AttemptRequestCount = null, //z?.attemptRequestCountByPart,
        };
#endif
    }
    /// <summary>
    /// 
    /// </summary>
    internal class DownloadRow_Definer_2 : DownloadRow_Definer_1
    {
        required public bool IsLiveStream                 { get; init; }
        required public long LiveStreamMaxFileSizeInBytes { get; init; }

        public static DownloadRow_Definer_2 Create(
            string url, IDictionary< string, string > requestHeaders, 
            in web_proxy_info webProxyInfo, TimeSpan? timeout, int? attemptRequestCount,
            string outputFileName, string outputDirectory, 
            bool isLiveStream, long liveStreamMaxFileSizeInBytes )
        => new DownloadRow_Definer_2()
        {
            Url                 = url,
            RequestHeaders      = requestHeaders,
            WebProxyInfo        = webProxyInfo,
            Timeout             = timeout,
            AttemptRequestCount = attemptRequestCount,
            OutputFileName      = outputFileName,
            OutputDirectory     = outputDirectory,
            IsLiveStream        = isLiveStream,
            LiveStreamMaxFileSizeInBytes = liveStreamMaxFileSizeInBytes
        };
    }

    /// <summary>
    /// 
    /// </summary>
    [Flags] internal enum ExternalProgRunnerStatusTypeEnum
    {
        None         = 0x0,
        FFmpeg       = 0x1,
        ExternalProg = 0x2,
    }
    /// <summary>
    /// 
    /// </summary>
    internal class DownloadRow_Definer_3 : DownloadRow_Definer_2
    {
        required public DateTime       CreatedOrStartedDateTime { get; init; }
        required public DownloadStatus Status                   { get; init; }
        required public long?          DownloadBytesLength      { get; init; }
        required public TimeSpan?      FinitaElapsed            { get; init; }
        required public ExternalProgRunnerStatusTypeEnum ExternalProgRunnerStatus { get; init; }        
    }
}
