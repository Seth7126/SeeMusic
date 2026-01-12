using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200015A RID: 346
	public static class CameraTypeUtility : Object
	{
		// Token: 0x06001313 RID: 4883 RVA: 0x000560DC File Offset: 0x000542DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736611, XrefRangeEnd = 736617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetName(this CameraRenderType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraTypeUtility.NativeMethodInfoPtr_GetName_Public_Static_String_CameraRenderType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0005612C File Offset: 0x0005432C
		// Note: this type is marked as 'beforefieldinit'.
		static CameraTypeUtility()
		{
			Il2CppClassPointerStore<CameraTypeUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "CameraTypeUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraTypeUtility>.NativeClassPtr);
			CameraTypeUtility.NativeFieldInfoPtr_s_CameraTypeNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraTypeUtility>.NativeClassPtr, "s_CameraTypeNames");
			CameraTypeUtility.NativeMethodInfoPtr_GetName_Public_Static_String_CameraRenderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraTypeUtility>.NativeClassPtr, 100665088);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public CameraTypeUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x00056184 File Offset: 0x00054384
		// (set) Token: 0x06001317 RID: 4887 RVA: 0x000561AF File Offset: 0x000543AF
		public unsafe static Il2CppStringArray s_CameraTypeNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CameraTypeUtility.NativeFieldInfoPtr_s_CameraTypeNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CameraTypeUtility.NativeFieldInfoPtr_s_CameraTypeNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000DC5 RID: 3525
		private static readonly IntPtr NativeFieldInfoPtr_s_CameraTypeNames;

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Static_String_CameraRenderType_0;
	}
}
