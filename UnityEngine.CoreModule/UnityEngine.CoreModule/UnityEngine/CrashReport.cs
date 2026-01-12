using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000A92 RID: 2706
	public sealed class CrashReport
	{
		// Token: 0x060036C3 RID: 14019 RVA: 0x0000386C File Offset: 0x00001A6C
		public static int Compare(CrashReport c1, CrashReport c2)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void PopulateReports()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060036C5 RID: 14021 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Il2CppReferenceArray<CrashReport> reports
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060036C6 RID: 14022 RVA: 0x0000386C File Offset: 0x00001A6C
		public static CrashReport lastReport
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000AF72C File Offset: 0x000AD92C
		public static void RemoveAll()
		{
			Il2CppReferenceArray<CrashReport> reports = CrashReport.reports;
			for (int i = 0; i < reports.Length; i++)
			{
				CrashReport crashReport = reports[i];
				crashReport.Remove();
			}
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x0000386C File Offset: 0x00001A6C
		public void Remove()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000AF75C File Offset: 0x000AD95C
		public static Il2CppStringArray GetReports()
		{
			IntPtr intPtr = CrashReport.GetReportsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000AF7BC File Offset: 0x000AD9BC
		public static string GetReportData(string id, out double secondsSinceUnixEpoch)
		{
			IntPtr intPtr = CrashReport.GetReportDataDelegateField(IL2CPP.ManagedStringToIl2Cpp(id), out secondsSinceUnixEpoch);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000AF7ED File Offset: 0x000AD9ED
		public static bool RemoveReport(string id)
		{
			return CrashReport.RemoveReportDelegateField(IL2CPP.ManagedStringToIl2Cpp(id));
		}

		// Token: 0x04002458 RID: 9304
		private static readonly CrashReport.GetReportsDelegate GetReportsDelegateField = IL2CPP.ResolveICall<CrashReport.GetReportsDelegate>("UnityEngine.CrashReport::GetReports");

		// Token: 0x04002459 RID: 9305
		private static readonly CrashReport.GetReportDataDelegate GetReportDataDelegateField = IL2CPP.ResolveICall<CrashReport.GetReportDataDelegate>("UnityEngine.CrashReport::GetReportData");

		// Token: 0x0400245A RID: 9306
		private static readonly CrashReport.RemoveReportDelegate RemoveReportDelegateField = IL2CPP.ResolveICall<CrashReport.RemoveReportDelegate>("UnityEngine.CrashReport::RemoveReport");

		// Token: 0x02000A93 RID: 2707
		// (Invoke) Token: 0x060036CE RID: 14030
		private delegate IntPtr GetReportsDelegate();

		// Token: 0x02000A94 RID: 2708
		// (Invoke) Token: 0x060036D0 RID: 14032
		private delegate IntPtr GetReportDataDelegate(IntPtr id, [Out] IntPtr secondsSinceUnixEpoch);

		// Token: 0x02000A95 RID: 2709
		// (Invoke) Token: 0x060036D2 RID: 14034
		private delegate bool RemoveReportDelegate(IntPtr id);
	}
}
