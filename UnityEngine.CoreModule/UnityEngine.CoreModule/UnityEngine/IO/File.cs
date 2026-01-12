using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.IO
{
	// Token: 0x02000C7A RID: 3194
	public static class File
	{
		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x000B52B0 File Offset: 0x000B34B0
		public static ulong totalOpenCalls
		{
			get
			{
				return File.GetTotalOpenCalls();
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06003CA0 RID: 15520 RVA: 0x000B52C8 File Offset: 0x000B34C8
		public static ulong totalCloseCalls
		{
			get
			{
				return File.GetTotalCloseCalls();
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x000B52E0 File Offset: 0x000B34E0
		public static ulong totalReadCalls
		{
			get
			{
				return File.GetTotalReadCalls();
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x000B52F8 File Offset: 0x000B34F8
		public static ulong totalWriteCalls
		{
			get
			{
				return File.GetTotalWriteCalls();
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x000B5310 File Offset: 0x000B3510
		public static ulong totalSeekCalls
		{
			get
			{
				return File.GetTotalSeekCalls();
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x000B5328 File Offset: 0x000B3528
		public static ulong totalZeroSeekCalls
		{
			get
			{
				return File.GetTotalZeroSeekCalls();
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x000B5340 File Offset: 0x000B3540
		public static ulong totalFilesOpened
		{
			get
			{
				return File.GetTotalFilesOpened();
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x000B5358 File Offset: 0x000B3558
		public static ulong totalFilesClosed
		{
			get
			{
				return File.GetTotalFilesClosed();
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x000B5370 File Offset: 0x000B3570
		public static ulong totalBytesRead
		{
			get
			{
				return File.GetTotalBytesRead();
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x000B5388 File Offset: 0x000B3588
		public static ulong totalBytesWritten
		{
			get
			{
				return File.GetTotalBytesWritten();
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06003CAA RID: 15530 RVA: 0x000B53AC File Offset: 0x000B35AC
		// (set) Token: 0x06003CA9 RID: 15529 RVA: 0x000B539F File Offset: 0x000B359F
		public static bool recordZeroSeeks
		{
			get
			{
				return File.GetRecordZeroSeeks();
			}
			set
			{
				File.SetRecordZeroSeeks(value);
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x000B53C4 File Offset: 0x000B35C4
		// (set) Token: 0x06003CAC RID: 15532 RVA: 0x000B53DB File Offset: 0x000B35DB
		public static ThreadIORestrictionMode MainThreadIORestrictionMode
		{
			get
			{
				return File.GetMainThreadFileIORestriction();
			}
			set
			{
				File.SetMainThreadFileIORestriction(value);
			}
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x000B53E5 File Offset: 0x000B35E5
		public static void SetRecordZeroSeeks(bool enable)
		{
			File.SetRecordZeroSeeksDelegateField(enable);
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x000B54D7 File Offset: 0x000B36D7
		public static bool GetRecordZeroSeeks()
		{
			return File.GetRecordZeroSeeksDelegateField();
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x000B54E3 File Offset: 0x000B36E3
		public static ulong GetTotalOpenCalls()
		{
			return File.GetTotalOpenCallsDelegateField();
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x000B54EF File Offset: 0x000B36EF
		public static ulong GetTotalCloseCalls()
		{
			return File.GetTotalCloseCallsDelegateField();
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x000B54FB File Offset: 0x000B36FB
		public static ulong GetTotalReadCalls()
		{
			return File.GetTotalReadCallsDelegateField();
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x000B5507 File Offset: 0x000B3707
		public static ulong GetTotalWriteCalls()
		{
			return File.GetTotalWriteCallsDelegateField();
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x000B5513 File Offset: 0x000B3713
		public static ulong GetTotalSeekCalls()
		{
			return File.GetTotalSeekCallsDelegateField();
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x000B551F File Offset: 0x000B371F
		public static ulong GetTotalZeroSeekCalls()
		{
			return File.GetTotalZeroSeekCallsDelegateField();
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x000B552B File Offset: 0x000B372B
		public static ulong GetTotalFilesOpened()
		{
			return File.GetTotalFilesOpenedDelegateField();
		}

		// Token: 0x06003CB7 RID: 15543 RVA: 0x000B5537 File Offset: 0x000B3737
		public static ulong GetTotalFilesClosed()
		{
			return File.GetTotalFilesClosedDelegateField();
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x000B5543 File Offset: 0x000B3743
		public static ulong GetTotalBytesRead()
		{
			return File.GetTotalBytesReadDelegateField();
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x000B554F File Offset: 0x000B374F
		public static ulong GetTotalBytesWritten()
		{
			return File.GetTotalBytesWrittenDelegateField();
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x000B555B File Offset: 0x000B375B
		public static void SetMainThreadFileIORestriction(ThreadIORestrictionMode mode)
		{
			File.SetMainThreadFileIORestrictionDelegateField(mode);
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x000B556B File Offset: 0x000B376B
		public static ThreadIORestrictionMode GetMainThreadFileIORestriction()
		{
			return File.GetMainThreadFileIORestrictionDelegateField();
		}

		// Token: 0x04002761 RID: 10081
		private static readonly File.SetRecordZeroSeeksDelegate SetRecordZeroSeeksDelegateField = IL2CPP.ResolveICall<File.SetRecordZeroSeeksDelegate>("UnityEngine.IO.File::SetRecordZeroSeeks");

		// Token: 0x04002762 RID: 10082
		private static readonly File.GetRecordZeroSeeksDelegate GetRecordZeroSeeksDelegateField = IL2CPP.ResolveICall<File.GetRecordZeroSeeksDelegate>("UnityEngine.IO.File::GetRecordZeroSeeks");

		// Token: 0x04002763 RID: 10083
		private static readonly File.GetTotalOpenCallsDelegate GetTotalOpenCallsDelegateField = IL2CPP.ResolveICall<File.GetTotalOpenCallsDelegate>("UnityEngine.IO.File::GetTotalOpenCalls");

		// Token: 0x04002764 RID: 10084
		private static readonly File.GetTotalCloseCallsDelegate GetTotalCloseCallsDelegateField = IL2CPP.ResolveICall<File.GetTotalCloseCallsDelegate>("UnityEngine.IO.File::GetTotalCloseCalls");

		// Token: 0x04002765 RID: 10085
		private static readonly File.GetTotalReadCallsDelegate GetTotalReadCallsDelegateField = IL2CPP.ResolveICall<File.GetTotalReadCallsDelegate>("UnityEngine.IO.File::GetTotalReadCalls");

		// Token: 0x04002766 RID: 10086
		private static readonly File.GetTotalWriteCallsDelegate GetTotalWriteCallsDelegateField = IL2CPP.ResolveICall<File.GetTotalWriteCallsDelegate>("UnityEngine.IO.File::GetTotalWriteCalls");

		// Token: 0x04002767 RID: 10087
		private static readonly File.GetTotalSeekCallsDelegate GetTotalSeekCallsDelegateField = IL2CPP.ResolveICall<File.GetTotalSeekCallsDelegate>("UnityEngine.IO.File::GetTotalSeekCalls");

		// Token: 0x04002768 RID: 10088
		private static readonly File.GetTotalZeroSeekCallsDelegate GetTotalZeroSeekCallsDelegateField = IL2CPP.ResolveICall<File.GetTotalZeroSeekCallsDelegate>("UnityEngine.IO.File::GetTotalZeroSeekCalls");

		// Token: 0x04002769 RID: 10089
		private static readonly File.GetTotalFilesOpenedDelegate GetTotalFilesOpenedDelegateField = IL2CPP.ResolveICall<File.GetTotalFilesOpenedDelegate>("UnityEngine.IO.File::GetTotalFilesOpened");

		// Token: 0x0400276A RID: 10090
		private static readonly File.GetTotalFilesClosedDelegate GetTotalFilesClosedDelegateField = IL2CPP.ResolveICall<File.GetTotalFilesClosedDelegate>("UnityEngine.IO.File::GetTotalFilesClosed");

		// Token: 0x0400276B RID: 10091
		private static readonly File.GetTotalBytesReadDelegate GetTotalBytesReadDelegateField = IL2CPP.ResolveICall<File.GetTotalBytesReadDelegate>("UnityEngine.IO.File::GetTotalBytesRead");

		// Token: 0x0400276C RID: 10092
		private static readonly File.GetTotalBytesWrittenDelegate GetTotalBytesWrittenDelegateField = IL2CPP.ResolveICall<File.GetTotalBytesWrittenDelegate>("UnityEngine.IO.File::GetTotalBytesWritten");

		// Token: 0x0400276D RID: 10093
		private static readonly File.SetMainThreadFileIORestrictionDelegate SetMainThreadFileIORestrictionDelegateField = IL2CPP.ResolveICall<File.SetMainThreadFileIORestrictionDelegate>("UnityEngine.IO.File::SetMainThreadFileIORestriction");

		// Token: 0x0400276E RID: 10094
		private static readonly File.GetMainThreadFileIORestrictionDelegate GetMainThreadFileIORestrictionDelegateField = IL2CPP.ResolveICall<File.GetMainThreadFileIORestrictionDelegate>("UnityEngine.IO.File::GetMainThreadFileIORestriction");

		// Token: 0x02000C7B RID: 3195
		// (Invoke) Token: 0x06003CBD RID: 15549
		private delegate void SetRecordZeroSeeksDelegate(bool enable);

		// Token: 0x02000C7C RID: 3196
		// (Invoke) Token: 0x06003CBF RID: 15551
		private delegate bool GetRecordZeroSeeksDelegate();

		// Token: 0x02000C7D RID: 3197
		// (Invoke) Token: 0x06003CC1 RID: 15553
		private delegate ulong GetTotalOpenCallsDelegate();

		// Token: 0x02000C7E RID: 3198
		// (Invoke) Token: 0x06003CC3 RID: 15555
		private delegate ulong GetTotalCloseCallsDelegate();

		// Token: 0x02000C7F RID: 3199
		// (Invoke) Token: 0x06003CC5 RID: 15557
		private delegate ulong GetTotalReadCallsDelegate();

		// Token: 0x02000C80 RID: 3200
		// (Invoke) Token: 0x06003CC7 RID: 15559
		private delegate ulong GetTotalWriteCallsDelegate();

		// Token: 0x02000C81 RID: 3201
		// (Invoke) Token: 0x06003CC9 RID: 15561
		private delegate ulong GetTotalSeekCallsDelegate();

		// Token: 0x02000C82 RID: 3202
		// (Invoke) Token: 0x06003CCB RID: 15563
		private delegate ulong GetTotalZeroSeekCallsDelegate();

		// Token: 0x02000C83 RID: 3203
		// (Invoke) Token: 0x06003CCD RID: 15565
		private delegate ulong GetTotalFilesOpenedDelegate();

		// Token: 0x02000C84 RID: 3204
		// (Invoke) Token: 0x06003CCF RID: 15567
		private delegate ulong GetTotalFilesClosedDelegate();

		// Token: 0x02000C85 RID: 3205
		// (Invoke) Token: 0x06003CD1 RID: 15569
		private delegate ulong GetTotalBytesReadDelegate();

		// Token: 0x02000C86 RID: 3206
		// (Invoke) Token: 0x06003CD3 RID: 15571
		private delegate ulong GetTotalBytesWrittenDelegate();

		// Token: 0x02000C87 RID: 3207
		// (Invoke) Token: 0x06003CD5 RID: 15573
		private delegate void SetMainThreadFileIORestrictionDelegate(ThreadIORestrictionMode mode);

		// Token: 0x02000C88 RID: 3208
		// (Invoke) Token: 0x06003CD7 RID: 15575
		private delegate ThreadIORestrictionMode GetMainThreadFileIORestrictionDelegate();
	}
}
