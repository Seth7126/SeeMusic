using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.VirtualTexturing
{
	// Token: 0x0200000A RID: 10
	public static class Debugging
	{
		// Token: 0x06000016 RID: 22 RVA: 0x0000215F File Offset: 0x0000035F
		public static int GetNumHandles()
		{
			return Debugging.GetNumHandlesDelegateField();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000021F4 File Offset: 0x000003F4
		public static string GetInfoDump()
		{
			IntPtr intPtr = Debugging.GetInfoDumpDelegateField();
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002224 File Offset: 0x00000424
		public static bool debugTilesEnabled
		{
			get
			{
				return Debugging.get_debugTilesEnabledDelegateField();
			}
			set
			{
				Debugging.set_debugTilesEnabledDelegateField(value);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002240 File Offset: 0x00000440
		public static bool resolvingEnabled
		{
			get
			{
				return Debugging.get_resolvingEnabledDelegateField();
			}
			set
			{
				Debugging.set_resolvingEnabledDelegateField(value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002250 File Offset: 0x00000450
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000225C File Offset: 0x0000045C
		public static bool flushEveryTickEnabled
		{
			get
			{
				return Debugging.get_flushEveryTickEnabledDelegateField();
			}
			set
			{
				Debugging.set_flushEveryTickEnabledDelegateField(value);
			}
		}

		// Token: 0x04000007 RID: 7
		private static readonly Debugging.GetNumHandlesDelegate GetNumHandlesDelegateField = IL2CPP.ResolveICall<Debugging.GetNumHandlesDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::GetNumHandles");

		// Token: 0x04000008 RID: 8
		private static readonly Debugging.GetInfoDumpDelegate GetInfoDumpDelegateField = IL2CPP.ResolveICall<Debugging.GetInfoDumpDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::GetInfoDump");

		// Token: 0x04000009 RID: 9
		private static readonly Debugging.get_debugTilesEnabledDelegate get_debugTilesEnabledDelegateField = IL2CPP.ResolveICall<Debugging.get_debugTilesEnabledDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::get_debugTilesEnabled");

		// Token: 0x0400000A RID: 10
		private static readonly Debugging.set_debugTilesEnabledDelegate set_debugTilesEnabledDelegateField = IL2CPP.ResolveICall<Debugging.set_debugTilesEnabledDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::set_debugTilesEnabled");

		// Token: 0x0400000B RID: 11
		private static readonly Debugging.get_resolvingEnabledDelegate get_resolvingEnabledDelegateField = IL2CPP.ResolveICall<Debugging.get_resolvingEnabledDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::get_resolvingEnabled");

		// Token: 0x0400000C RID: 12
		private static readonly Debugging.set_resolvingEnabledDelegate set_resolvingEnabledDelegateField = IL2CPP.ResolveICall<Debugging.set_resolvingEnabledDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::set_resolvingEnabled");

		// Token: 0x0400000D RID: 13
		private static readonly Debugging.get_flushEveryTickEnabledDelegate get_flushEveryTickEnabledDelegateField = IL2CPP.ResolveICall<Debugging.get_flushEveryTickEnabledDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::get_flushEveryTickEnabled");

		// Token: 0x0400000E RID: 14
		private static readonly Debugging.set_flushEveryTickEnabledDelegate set_flushEveryTickEnabledDelegateField = IL2CPP.ResolveICall<Debugging.set_flushEveryTickEnabledDelegate>("UnityEngine.Rendering.VirtualTexturing.Debugging::set_flushEveryTickEnabled");

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000020 RID: 32
		private delegate int GetNumHandlesDelegate();

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000022 RID: 34
		private delegate IntPtr GetInfoDumpDelegate();

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000024 RID: 36
		private delegate bool get_debugTilesEnabledDelegate();

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000026 RID: 38
		private delegate void set_debugTilesEnabledDelegate(bool value);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000028 RID: 40
		private delegate bool get_resolvingEnabledDelegate();

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x0600002A RID: 42
		private delegate void set_resolvingEnabledDelegate(bool value);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x0600002C RID: 44
		private delegate bool get_flushEveryTickEnabledDelegate();

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x0600002E RID: 46
		private delegate void set_flushEveryTickEnabledDelegate(bool value);
	}
}
