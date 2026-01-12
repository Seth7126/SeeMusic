using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Scripting
{
	// Token: 0x02000C25 RID: 3109
	public static class GarbageCollector
	{
		// Token: 0x06003B68 RID: 15208 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_GCModeChanged(Action<GarbageCollector.Mode> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_GCModeChanged(Action<GarbageCollector.Mode> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06003B6A RID: 15210 RVA: 0x000B45B0 File Offset: 0x000B27B0
		// (set) Token: 0x06003B6B RID: 15211 RVA: 0x0000386C File Offset: 0x00001A6C
		public static GarbageCollector.Mode GCMode
		{
			get
			{
				return GarbageCollector.GetMode();
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x000B45C7 File Offset: 0x000B27C7
		public static void SetMode(GarbageCollector.Mode mode)
		{
			GarbageCollector.SetModeDelegateField(mode);
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x000B463F File Offset: 0x000B283F
		public static GarbageCollector.Mode GetMode()
		{
			return GarbageCollector.GetModeDelegateField();
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06003B6F RID: 15215 RVA: 0x000B464B File Offset: 0x000B284B
		public static bool isIncremental
		{
			get
			{
				return GarbageCollector.get_isIncrementalDelegateField();
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06003B70 RID: 15216 RVA: 0x000B4657 File Offset: 0x000B2857
		// (set) Token: 0x06003B71 RID: 15217 RVA: 0x000B4663 File Offset: 0x000B2863
		public static ulong incrementalTimeSliceNanoseconds
		{
			get
			{
				return GarbageCollector.get_incrementalTimeSliceNanosecondsDelegateField();
			}
			set
			{
				GarbageCollector.set_incrementalTimeSliceNanosecondsDelegateField(value);
			}
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x000B4673 File Offset: 0x000B2873
		public static bool CollectIncremental([Optional] ulong nanoseconds)
		{
			return GarbageCollector.CollectIncrementalDelegateField(nanoseconds);
		}

		// Token: 0x04002673 RID: 9843
		private static readonly GarbageCollector.SetModeDelegate SetModeDelegateField = IL2CPP.ResolveICall<GarbageCollector.SetModeDelegate>("UnityEngine.Scripting.GarbageCollector::SetMode");

		// Token: 0x04002674 RID: 9844
		private static readonly GarbageCollector.GetModeDelegate GetModeDelegateField = IL2CPP.ResolveICall<GarbageCollector.GetModeDelegate>("UnityEngine.Scripting.GarbageCollector::GetMode");

		// Token: 0x04002675 RID: 9845
		private static readonly GarbageCollector.get_isIncrementalDelegate get_isIncrementalDelegateField = IL2CPP.ResolveICall<GarbageCollector.get_isIncrementalDelegate>("UnityEngine.Scripting.GarbageCollector::get_isIncremental");

		// Token: 0x04002676 RID: 9846
		private static readonly GarbageCollector.get_incrementalTimeSliceNanosecondsDelegate get_incrementalTimeSliceNanosecondsDelegateField = IL2CPP.ResolveICall<GarbageCollector.get_incrementalTimeSliceNanosecondsDelegate>("UnityEngine.Scripting.GarbageCollector::get_incrementalTimeSliceNanoseconds");

		// Token: 0x04002677 RID: 9847
		private static readonly GarbageCollector.set_incrementalTimeSliceNanosecondsDelegate set_incrementalTimeSliceNanosecondsDelegateField = IL2CPP.ResolveICall<GarbageCollector.set_incrementalTimeSliceNanosecondsDelegate>("UnityEngine.Scripting.GarbageCollector::set_incrementalTimeSliceNanoseconds");

		// Token: 0x04002678 RID: 9848
		private static readonly GarbageCollector.CollectIncrementalDelegate CollectIncrementalDelegateField = IL2CPP.ResolveICall<GarbageCollector.CollectIncrementalDelegate>("UnityEngine.Scripting.GarbageCollector::CollectIncremental");

		// Token: 0x02000C26 RID: 3110
		public enum Mode
		{
			// Token: 0x0400267A RID: 9850
			Disabled,
			// Token: 0x0400267B RID: 9851
			Enabled,
			// Token: 0x0400267C RID: 9852
			Manual
		}

		// Token: 0x02000C27 RID: 3111
		// (Invoke) Token: 0x06003B74 RID: 15220
		private delegate void SetModeDelegate(GarbageCollector.Mode mode);

		// Token: 0x02000C28 RID: 3112
		// (Invoke) Token: 0x06003B76 RID: 15222
		private delegate GarbageCollector.Mode GetModeDelegate();

		// Token: 0x02000C29 RID: 3113
		// (Invoke) Token: 0x06003B78 RID: 15224
		private delegate bool get_isIncrementalDelegate();

		// Token: 0x02000C2A RID: 3114
		// (Invoke) Token: 0x06003B7A RID: 15226
		private delegate ulong get_incrementalTimeSliceNanosecondsDelegate();

		// Token: 0x02000C2B RID: 3115
		// (Invoke) Token: 0x06003B7C RID: 15228
		private delegate void set_incrementalTimeSliceNanosecondsDelegate(ulong value);

		// Token: 0x02000C2C RID: 3116
		// (Invoke) Token: 0x06003B7E RID: 15230
		private delegate bool CollectIncrementalDelegate(ulong nanoseconds);
	}
}
