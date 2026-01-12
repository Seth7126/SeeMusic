using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Windows
{
	// Token: 0x02000C36 RID: 3126
	public static class CrashReporting
	{
		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06003C3C RID: 15420 RVA: 0x000B4D5C File Offset: 0x000B2F5C
		public static string crashReportFolder
		{
			get
			{
				IntPtr intPtr = CrashReporting.get_crashReportFolderDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0400267D RID: 9853
		private static readonly CrashReporting.get_crashReportFolderDelegate get_crashReportFolderDelegateField = IL2CPP.ResolveICall<CrashReporting.get_crashReportFolderDelegate>("UnityEngine.Windows.CrashReporting::get_crashReportFolder");

		// Token: 0x02000C37 RID: 3127
		// (Invoke) Token: 0x06003C3F RID: 15423
		private delegate IntPtr get_crashReportFolderDelegate();
	}
}
