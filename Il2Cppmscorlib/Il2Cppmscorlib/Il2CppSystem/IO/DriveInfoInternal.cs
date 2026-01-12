using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x02000755 RID: 1877
	public static class DriveInfoInternal : Object
	{
		// Token: 0x06005BE5 RID: 23525 RVA: 0x001F4B10 File Offset: 0x001F2D10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1365974, RefRangeEnd = 1365975, XrefRangeStart = 1365961, XrefRangeEnd = 1365974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetLogicalDrives()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DriveInfoInternal.NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005BE6 RID: 23526 RVA: 0x001F4B57 File Offset: 0x001F2D57
		// Note: this type is marked as 'beforefieldinit'.
		static DriveInfoInternal()
		{
			Il2CppClassPointerStore<DriveInfoInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "DriveInfoInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DriveInfoInternal>.NativeClassPtr);
			DriveInfoInternal.NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DriveInfoInternal>.NativeClassPtr, 100675629);
		}

		// Token: 0x06005BE7 RID: 23527 RVA: 0x0000215C File Offset: 0x0000035C
		public DriveInfoInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CC6 RID: 19654
		private static readonly IntPtr NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0;
	}
}
