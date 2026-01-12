using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000CE RID: 206
	public static class EnvironmentHelpers : Object
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x0002F20C File Offset: 0x0002D40C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWindowsVistaOrAbove()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentHelpers.NativeMethodInfoPtr_IsWindowsVistaOrAbove_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0002F24D File Offset: 0x0002D44D
		// Note: this type is marked as 'beforefieldinit'.
		static EnvironmentHelpers()
		{
			Il2CppClassPointerStore<EnvironmentHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "EnvironmentHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentHelpers>.NativeClassPtr);
			EnvironmentHelpers.NativeMethodInfoPtr_IsWindowsVistaOrAbove_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentHelpers>.NativeClassPtr, 100664387);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0000257C File Offset: 0x0000077C
		public EnvironmentHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_IsWindowsVistaOrAbove_Internal_Static_Boolean_0;
	}
}
