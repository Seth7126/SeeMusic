using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000050 RID: 80
	public class ShadowCasterGroup2DManager : Object
	{
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0001B03C File Offset: 0x0001923C
		public unsafe static List<ShadowCasterGroup2D> shadowCasterGroups
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725276, XrefRangeEnd = 725278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_get_shadowCasterGroups_Public_Static_get_List_1_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ShadowCasterGroup2D>>(intPtr3) : null;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001B084 File Offset: 0x00019284
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725296, RefRangeEnd = 725297, XrefRangeStart = 725278, XrefRangeEnd = 725296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CacheValues()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_CacheValues_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001B0B8 File Offset: 0x000192B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725297, XrefRangeEnd = 725306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddShadowCasterGroupToList(ShadowCasterGroup2D shadowCaster, List<ShadowCasterGroup2D> list)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_AddShadowCasterGroupToList_Public_Static_Void_ShadowCasterGroup2D_List_1_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001B11C File Offset: 0x0001931C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725306, XrefRangeEnd = 725310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveShadowCasterGroupFromList(ShadowCasterGroup2D shadowCaster, List<ShadowCasterGroup2D> list)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_RemoveShadowCasterGroupFromList_Public_Static_Void_ShadowCasterGroup2D_List_1_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001B180 File Offset: 0x00019380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725310, XrefRangeEnd = 725320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CompositeShadowCaster2D FindTopMostCompositeShadowCaster(ShadowCaster2D shadowCaster)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_FindTopMostCompositeShadowCaster_Private_Static_CompositeShadowCaster2D_ShadowCaster2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CompositeShadowCaster2D>(intPtr3) : null;
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001B1E0 File Offset: 0x000193E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725354, RefRangeEnd = 725355, XrefRangeStart = 725320, XrefRangeEnd = 725354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AddToShadowCasterGroup(ShadowCaster2D shadowCaster, ref ShadowCasterGroup2D shadowCasterGroup)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(shadowCasterGroup);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_AddToShadowCasterGroup_Public_Static_Boolean_ShadowCaster2D_byref_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			shadowCasterGroup = ((intPtr4 == 0) ? null : new ShadowCasterGroup2D(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001B270 File Offset: 0x00019470
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725362, RefRangeEnd = 725364, XrefRangeStart = 725355, XrefRangeEnd = 725362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveFromShadowCasterGroup(ShadowCaster2D shadowCaster, ShadowCasterGroup2D shadowCasterGroup)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shadowCasterGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_RemoveFromShadowCasterGroup_Public_Static_Void_ShadowCaster2D_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001B2D4 File Offset: 0x000194D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 725388, RefRangeEnd = 725391, XrefRangeStart = 725364, XrefRangeEnd = 725388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddGroup(ShadowCasterGroup2D group)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_AddGroup_Public_Static_Void_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001B320 File Offset: 0x00019520
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 725400, RefRangeEnd = 725404, XrefRangeStart = 725391, XrefRangeEnd = 725400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveGroup(ShadowCasterGroup2D group)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr_RemoveGroup_Public_Static_Void_ShadowCasterGroup2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001B36C File Offset: 0x0001956C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShadowCasterGroup2DManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCasterGroup2DManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001B3B8 File Offset: 0x000195B8
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowCasterGroup2DManager()
		{
			Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowCasterGroup2DManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr);
			ShadowCasterGroup2DManager.NativeFieldInfoPtr_s_ShadowCasterGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, "s_ShadowCasterGroups");
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_get_shadowCasterGroups_Public_Static_get_List_1_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663866);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_CacheValues_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663867);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_AddShadowCasterGroupToList_Public_Static_Void_ShadowCasterGroup2D_List_1_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663868);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_RemoveShadowCasterGroupFromList_Public_Static_Void_ShadowCasterGroup2D_List_1_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663869);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_FindTopMostCompositeShadowCaster_Private_Static_CompositeShadowCaster2D_ShadowCaster2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663870);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_AddToShadowCasterGroup_Public_Static_Boolean_ShadowCaster2D_byref_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663871);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_RemoveFromShadowCasterGroup_Public_Static_Void_ShadowCaster2D_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663872);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_AddGroup_Public_Static_Void_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663873);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr_RemoveGroup_Public_Static_Void_ShadowCasterGroup2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663874);
			ShadowCasterGroup2DManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCasterGroup2DManager>.NativeClassPtr, 100663875);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShadowCasterGroup2DManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001B4C4 File Offset: 0x000196C4
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0001B4EF File Offset: 0x000196EF
		public unsafe static List<ShadowCasterGroup2D> s_ShadowCasterGroups
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowCasterGroup2DManager.NativeFieldInfoPtr_s_ShadowCasterGroups, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShadowCasterGroup2D>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowCasterGroup2DManager.NativeFieldInfoPtr_s_ShadowCasterGroups, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeFieldInfoPtr_s_ShadowCasterGroups;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowCasterGroups_Public_Static_get_List_1_ShadowCasterGroup2D_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_CacheValues_Public_Static_Void_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_AddShadowCasterGroupToList_Public_Static_Void_ShadowCasterGroup2D_List_1_ShadowCasterGroup2D_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_RemoveShadowCasterGroupFromList_Public_Static_Void_ShadowCasterGroup2D_List_1_ShadowCasterGroup2D_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_FindTopMostCompositeShadowCaster_Private_Static_CompositeShadowCaster2D_ShadowCaster2D_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_AddToShadowCasterGroup_Public_Static_Boolean_ShadowCaster2D_byref_ShadowCasterGroup2D_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromShadowCasterGroup_Public_Static_Void_ShadowCaster2D_ShadowCasterGroup2D_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_AddGroup_Public_Static_Void_ShadowCasterGroup2D_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGroup_Public_Static_Void_ShadowCasterGroup2D_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
