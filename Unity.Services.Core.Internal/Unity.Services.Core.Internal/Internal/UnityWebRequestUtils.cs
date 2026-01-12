using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Networking;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000053 RID: 83
	public static class UnityWebRequestUtils : Object
	{
		// Token: 0x060001FA RID: 506 RVA: 0x0000AD04 File Offset: 0x00008F04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161167, RefRangeEnd = 1161169, XrefRangeStart = 1161166, XrefRangeEnd = 1161167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasSucceeded(this UnityWebRequest self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestUtils.NativeMethodInfoPtr_HasSucceeded_Public_Static_Boolean_UnityWebRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000AD5C File Offset: 0x00008F5C
		// Note: this type is marked as 'beforefieldinit'.
		static UnityWebRequestUtils()
		{
			Il2CppClassPointerStore<UnityWebRequestUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "UnityWebRequestUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityWebRequestUtils>.NativeClassPtr);
			UnityWebRequestUtils.NativeMethodInfoPtr_HasSucceeded_Public_Static_Boolean_UnityWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestUtils>.NativeClassPtr, 100663476);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002E68 File Offset: 0x00001068
		public UnityWebRequestUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_HasSucceeded_Public_Static_Boolean_UnityWebRequest_0;
	}
}
