using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000055 RID: 85
	public static class ComponentUtility : Object
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x0001CF1C File Offset: 0x0001B11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726068, XrefRangeEnd = 726076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUniversalCamera(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentUtility.NativeMethodInfoPtr_IsUniversalCamera_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001CF74 File Offset: 0x0001B174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726076, XrefRangeEnd = 726084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUniversalLight(Light light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentUtility.NativeMethodInfoPtr_IsUniversalLight_Public_Static_Boolean_Light_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001CFCC File Offset: 0x0001B1CC
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentUtility()
		{
			Il2CppClassPointerStore<ComponentUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ComponentUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentUtility>.NativeClassPtr);
			ComponentUtility.NativeMethodInfoPtr_IsUniversalCamera_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentUtility>.NativeClassPtr, 100663912);
			ComponentUtility.NativeMethodInfoPtr_IsUniversalLight_Public_Static_Boolean_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentUtility>.NativeClassPtr, 100663913);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ComponentUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeMethodInfoPtr_IsUniversalCamera_Public_Static_Boolean_Camera_0;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeMethodInfoPtr_IsUniversalLight_Public_Static_Boolean_Light_0;
	}
}
