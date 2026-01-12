using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200007D RID: 125
	public class GUIDebugger
	{
		// Token: 0x06000713 RID: 1811 RVA: 0x000202CF File Offset: 0x0001E4CF
		public static void LogLayoutEntry(Rect rect, int left, int right, int top, int bottom, GUIStyle style)
		{
			GUIDebugger.LogLayoutEntry_Injected(ref rect, left, right, top, bottom, style);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000202DF File Offset: 0x0001E4DF
		public static void LogLayoutGroupEntry(Rect rect, int left, int right, int top, int bottom, GUIStyle style, bool isVertical)
		{
			GUIDebugger.LogLayoutGroupEntry_Injected(ref rect, left, right, top, bottom, style, isVertical);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000202F1 File Offset: 0x0001E4F1
		public static void LogLayoutEndGroup()
		{
			GUIDebugger.LogLayoutEndGroupDelegateField();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00020367 File Offset: 0x0001E567
		public static void LogBeginProperty(string targetTypeAssemblyQualifiedName, string path, Rect position)
		{
			GUIDebugger.LogBeginProperty_Injected(targetTypeAssemblyQualifiedName, path, ref position);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00020372 File Offset: 0x0001E572
		public static void LogEndProperty()
		{
			GUIDebugger.LogEndPropertyDelegateField();
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0002037E File Offset: 0x0001E57E
		public static bool active
		{
			get
			{
				return GUIDebugger.get_activeDelegateField();
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0002038A File Offset: 0x0001E58A
		public static void LogLayoutEntry_Injected(ref Rect rect, int left, int right, int top, int bottom, GUIStyle style)
		{
			GUIDebugger.LogLayoutEntry_InjectedDelegateField(ref rect, left, right, top, bottom, IL2CPP.Il2CppObjectBaseToPtr(style));
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000203B3 File Offset: 0x0001E5B3
		public static void LogLayoutGroupEntry_Injected(ref Rect rect, int left, int right, int top, int bottom, GUIStyle style, bool isVertical)
		{
			GUIDebugger.LogLayoutGroupEntry_InjectedDelegateField(ref rect, left, right, top, bottom, IL2CPP.Il2CppObjectBaseToPtr(style), isVertical);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000203E0 File Offset: 0x0001E5E0
		public static void LogBeginProperty_Injected(string targetTypeAssemblyQualifiedName, string path, ref Rect position)
		{
			GUIDebugger.LogBeginProperty_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(targetTypeAssemblyQualifiedName), IL2CPP.ManagedStringToIl2Cpp(path), ref position);
		}

		// Token: 0x04000481 RID: 1153
		private static readonly GUIDebugger.LogLayoutEndGroupDelegate LogLayoutEndGroupDelegateField = IL2CPP.ResolveICall<GUIDebugger.LogLayoutEndGroupDelegate>("UnityEngine.GUIDebugger::LogLayoutEndGroup");

		// Token: 0x04000482 RID: 1154
		private static readonly GUIDebugger.LogEndPropertyDelegate LogEndPropertyDelegateField = IL2CPP.ResolveICall<GUIDebugger.LogEndPropertyDelegate>("UnityEngine.GUIDebugger::LogEndProperty");

		// Token: 0x04000483 RID: 1155
		private static readonly GUIDebugger.get_activeDelegate get_activeDelegateField = IL2CPP.ResolveICall<GUIDebugger.get_activeDelegate>("UnityEngine.GUIDebugger::get_active");

		// Token: 0x04000484 RID: 1156
		private static readonly GUIDebugger.LogLayoutEntry_InjectedDelegate LogLayoutEntry_InjectedDelegateField = IL2CPP.ResolveICall<GUIDebugger.LogLayoutEntry_InjectedDelegate>("UnityEngine.GUIDebugger::LogLayoutEntry_Injected");

		// Token: 0x04000485 RID: 1157
		private static readonly GUIDebugger.LogLayoutGroupEntry_InjectedDelegate LogLayoutGroupEntry_InjectedDelegateField = IL2CPP.ResolveICall<GUIDebugger.LogLayoutGroupEntry_InjectedDelegate>("UnityEngine.GUIDebugger::LogLayoutGroupEntry_Injected");

		// Token: 0x04000486 RID: 1158
		private static readonly GUIDebugger.LogBeginProperty_InjectedDelegate LogBeginProperty_InjectedDelegateField = IL2CPP.ResolveICall<GUIDebugger.LogBeginProperty_InjectedDelegate>("UnityEngine.GUIDebugger::LogBeginProperty_Injected");

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x0600071E RID: 1822
		private delegate void LogLayoutEndGroupDelegate();

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x06000720 RID: 1824
		private delegate void LogEndPropertyDelegate();

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x06000722 RID: 1826
		private delegate bool get_activeDelegate();

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x06000724 RID: 1828
		private delegate void LogLayoutEntry_InjectedDelegate(IntPtr rect, int left, int right, int top, int bottom, IntPtr style);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x06000726 RID: 1830
		private delegate void LogLayoutGroupEntry_InjectedDelegate(IntPtr rect, int left, int right, int top, int bottom, IntPtr style, bool isVertical);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x06000728 RID: 1832
		private delegate void LogBeginProperty_InjectedDelegate(IntPtr targetTypeAssemblyQualifiedName, IntPtr path, IntPtr position);
	}
}
