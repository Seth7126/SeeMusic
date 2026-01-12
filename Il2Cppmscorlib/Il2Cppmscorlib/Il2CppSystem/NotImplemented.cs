using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000175 RID: 373
	public static class NotImplemented : Object
	{
		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x0007AC24 File Offset: 0x00078E24
		public unsafe static Exception ByDesign
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1255836, RefRangeEnd = 1255854, XrefRangeStart = 1255832, XrefRangeEnd = 1255836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotImplemented.NativeMethodInfoPtr_get_ByDesign_Internal_Static_get_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0007AC6B File Offset: 0x00078E6B
		// Note: this type is marked as 'beforefieldinit'.
		static NotImplemented()
		{
			Il2CppClassPointerStore<NotImplemented>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "NotImplemented");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotImplemented>.NativeClassPtr);
			NotImplemented.NativeMethodInfoPtr_get_ByDesign_Internal_Static_get_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotImplemented>.NativeClassPtr, 100666458);
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0000215C File Offset: 0x0000035C
		public NotImplemented(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011F6 RID: 4598
		private static readonly IntPtr NativeMethodInfoPtr_get_ByDesign_Internal_Static_get_Exception_0;
	}
}
