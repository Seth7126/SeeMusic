using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Analytics
{
	// Token: 0x02000002 RID: 2
	public static class AnalyticsCommon
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002067 File Offset: 0x00000267
		public static bool ugsAnalyticsEnabled
		{
			get
			{
				return AnalyticsCommon.ugsAnalyticsEnabledInternal;
			}
			set
			{
				AnalyticsCommon.ugsAnalyticsEnabledInternal = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002071 File Offset: 0x00000271
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000209D File Offset: 0x0000029D
		public static bool ugsAnalyticsEnabledInternal
		{
			get
			{
				return AnalyticsCommon.get_ugsAnalyticsEnabledInternalDelegateField();
			}
			set
			{
				AnalyticsCommon.set_ugsAnalyticsEnabledInternalDelegateField(value);
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly AnalyticsCommon.get_ugsAnalyticsEnabledInternalDelegate get_ugsAnalyticsEnabledInternalDelegateField = IL2CPP.ResolveICall<AnalyticsCommon.get_ugsAnalyticsEnabledInternalDelegate>("UnityEngine.Analytics.AnalyticsCommon::get_ugsAnalyticsEnabledInternal");

		// Token: 0x04000002 RID: 2
		private static readonly AnalyticsCommon.set_ugsAnalyticsEnabledInternalDelegate set_ugsAnalyticsEnabledInternalDelegateField = IL2CPP.ResolveICall<AnalyticsCommon.set_ugsAnalyticsEnabledInternalDelegate>("UnityEngine.Analytics.AnalyticsCommon::set_ugsAnalyticsEnabledInternal");

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000007 RID: 7
		private delegate bool get_ugsAnalyticsEnabledInternalDelegate();

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000009 RID: 9
		private delegate void set_ugsAnalyticsEnabledInternalDelegate(bool value);
	}
}
