using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine.XR.Provider
{
	// Token: 0x02000089 RID: 137
	public static class XRStats
	{
		// Token: 0x06000275 RID: 629 RVA: 0x00007E04 File Offset: 0x00006004
		public static bool TryGetStat(IntegratedSubsystem xrSubsystem, string tag, out float value)
		{
			return XRStats.TryGetStat_Internal(xrSubsystem.m_Ptr, tag, out value);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00007E23 File Offset: 0x00006023
		public static bool TryGetStat_Internal(IntPtr ptr, string tag, out float value)
		{
			return XRStats.TryGetStat_InternalDelegateField(ptr, IL2CPP.ManagedStringToIl2Cpp(tag), out value);
		}

		// Token: 0x040001AC RID: 428
		private static readonly XRStats.TryGetStat_InternalDelegate TryGetStat_InternalDelegateField = IL2CPP.ResolveICall<XRStats.TryGetStat_InternalDelegate>("UnityEngine.XR.Provider.XRStats::TryGetStat_Internal");

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x06000279 RID: 633
		private delegate bool TryGetStat_InternalDelegate(IntPtr ptr, IntPtr tag, [Out] IntPtr value);
	}
}
