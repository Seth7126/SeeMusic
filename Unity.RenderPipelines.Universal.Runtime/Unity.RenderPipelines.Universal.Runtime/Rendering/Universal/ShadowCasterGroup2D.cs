using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200004F RID: 79
	public class ShadowCasterGroup2D : MonoBehaviour
	{
		// Token: 0x06000547 RID: 1351 RVA: 0x0001ACC8 File Offset: 0x00018EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725257, XrefRangeEnd = 725262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CacheValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShadowCasterGroup2D.NativeMethodInfoPtr_CacheValues_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001AD18 File Offset: 0x00018F18
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ShadowCaster2D> GetShadowCasters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2D.NativeMethodInfoPtr_GetShadowCasters_Public_List_1_ShadowCaster2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ShadowCaster2D>>(intPtr3) : null;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001AD70 File Offset: 0x00018F70
		[CallerCount(0)]
		public unsafe int GetShadowGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2D.NativeMethodInfoPtr_GetShadowGroup_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001ADC0 File Offset: 0x00018FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725262, XrefRangeEnd = 725273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster2D);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2D.NativeMethodInfoPtr_RegisterShadowCaster2D_Public_Void_ShadowCaster2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001AE1C File Offset: 0x0001901C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725273, XrefRangeEnd = 725276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster2D);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2D.NativeMethodInfoPtr_UnregisterShadowCaster2D_Public_Void_ShadowCaster2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0001AE78 File Offset: 0x00019078
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShadowCasterGroup2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2D.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001AEC4 File Offset: 0x000190C4
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowCasterGroup2D()
		{
			Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowCasterGroup2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr);
			ShadowCasterGroup2D.NativeFieldInfoPtr_m_ShadowGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, "m_ShadowGroup");
			ShadowCasterGroup2D.NativeFieldInfoPtr_m_ShadowCasters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, "m_ShadowCasters");
			ShadowCasterGroup2D.NativeMethodInfoPtr_CacheValues_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, 100663860);
			ShadowCasterGroup2D.NativeMethodInfoPtr_GetShadowCasters_Public_List_1_ShadowCaster2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, 100663861);
			ShadowCasterGroup2D.NativeMethodInfoPtr_GetShadowGroup_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, 100663862);
			ShadowCasterGroup2D.NativeMethodInfoPtr_RegisterShadowCaster2D_Public_Void_ShadowCaster2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, 100663863);
			ShadowCasterGroup2D.NativeMethodInfoPtr_UnregisterShadowCaster2D_Public_Void_ShadowCaster2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, 100663864);
			ShadowCasterGroup2D.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2D>.NativeClassPtr, 100663865);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00002FC4 File Offset: 0x000011C4
		public ShadowCasterGroup2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001AF94 File Offset: 0x00019194
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001AFBC File Offset: 0x000191BC
		public unsafe int m_ShadowGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCasterGroup2D.NativeFieldInfoPtr_m_ShadowGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCasterGroup2D.NativeFieldInfoPtr_m_ShadowGroup)) = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001AFE0 File Offset: 0x000191E0
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x0001B014 File Offset: 0x00019214
		public unsafe List<ShadowCaster2D> m_ShadowCasters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCasterGroup2D.NativeFieldInfoPtr_m_ShadowCasters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShadowCaster2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCasterGroup2D.NativeFieldInfoPtr_m_ShadowCasters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowGroup;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCasters;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_CacheValues_Internal_Virtual_New_Void_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowCasters_Public_List_1_ShadowCaster2D_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowGroup_Public_Int32_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_RegisterShadowCaster2D_Public_Void_ShadowCaster2D_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterShadowCaster2D_Public_Void_ShadowCaster2D_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
