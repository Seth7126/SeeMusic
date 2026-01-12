using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200012A RID: 298
	public class SharedDecalEntityManager : Object
	{
		// Token: 0x060010C6 RID: 4294 RVA: 0x0004C560 File Offset: 0x0004A760
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 734614, RefRangeEnd = 734615, XrefRangeStart = 734574, XrefRangeEnd = 734614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalEntityManager Get()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_Get_Public_DecalEntityManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecalEntityManager>(intPtr3) : null;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0004C5B8 File Offset: 0x0004A7B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734615, XrefRangeEnd = 734642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(DecalEntityManager decalEntityManager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalEntityManager);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_Release_Public_Void_DecalEntityManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0004C614 File Offset: 0x0004A814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734642, XrefRangeEnd = 734670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0004C658 File Offset: 0x0004A858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734670, XrefRangeEnd = 734672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDecalAdd(DecalProjector decalProjector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalProjector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalAdd_Private_Void_DecalProjector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0004C6B4 File Offset: 0x0004A8B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734672, XrefRangeEnd = 734674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDecalRemove(DecalProjector decalProjector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalProjector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalRemove_Private_Void_DecalProjector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0004C710 File Offset: 0x0004A910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734674, XrefRangeEnd = 734676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDecalPropertyChange(DecalProjector decalProjector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalProjector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalPropertyChange_Private_Void_DecalProjector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0004C76C File Offset: 0x0004A96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734676, XrefRangeEnd = 734679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDecalMaterialChange(DecalProjector decalProjector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalProjector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalMaterialChange_Private_Void_DecalProjector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0004C7C8 File Offset: 0x0004A9C8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SharedDecalEntityManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedDecalEntityManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0004C814 File Offset: 0x0004AA14
		// Note: this type is marked as 'beforefieldinit'.
		static SharedDecalEntityManager()
		{
			Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "SharedDecalEntityManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr);
			SharedDecalEntityManager.NativeFieldInfoPtr_m_DecalEntityManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, "m_DecalEntityManager");
			SharedDecalEntityManager.NativeFieldInfoPtr_m_ReferenceCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, "m_ReferenceCounter");
			SharedDecalEntityManager.NativeMethodInfoPtr_Get_Public_DecalEntityManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664912);
			SharedDecalEntityManager.NativeMethodInfoPtr_Release_Public_Void_DecalEntityManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664913);
			SharedDecalEntityManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664914);
			SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalAdd_Private_Void_DecalProjector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664915);
			SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalRemove_Private_Void_DecalProjector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664916);
			SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalPropertyChange_Private_Void_DecalProjector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664917);
			SharedDecalEntityManager.NativeMethodInfoPtr_OnDecalMaterialChange_Private_Void_DecalProjector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664918);
			SharedDecalEntityManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedDecalEntityManager>.NativeClassPtr, 100664919);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public SharedDecalEntityManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0004C90C File Offset: 0x0004AB0C
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0004C940 File Offset: 0x0004AB40
		public unsafe DecalEntityManager m_DecalEntityManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedDecalEntityManager.NativeFieldInfoPtr_m_DecalEntityManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedDecalEntityManager.NativeFieldInfoPtr_m_DecalEntityManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0004C968 File Offset: 0x0004AB68
		// (set) Token: 0x060010D3 RID: 4307 RVA: 0x0004C990 File Offset: 0x0004AB90
		public unsafe int m_ReferenceCounter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedDecalEntityManager.NativeFieldInfoPtr_m_ReferenceCounter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedDecalEntityManager.NativeFieldInfoPtr_m_ReferenceCounter)) = value;
			}
		}

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalEntityManager;

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeFieldInfoPtr_m_ReferenceCounter;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_DecalEntityManager_0;

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_DecalEntityManager_0;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000C17 RID: 3095
		private static readonly IntPtr NativeMethodInfoPtr_OnDecalAdd_Private_Void_DecalProjector_0;

		// Token: 0x04000C18 RID: 3096
		private static readonly IntPtr NativeMethodInfoPtr_OnDecalRemove_Private_Void_DecalProjector_0;

		// Token: 0x04000C19 RID: 3097
		private static readonly IntPtr NativeMethodInfoPtr_OnDecalPropertyChange_Private_Void_DecalProjector_0;

		// Token: 0x04000C1A RID: 3098
		private static readonly IntPtr NativeMethodInfoPtr_OnDecalMaterialChange_Private_Void_DecalProjector_0;

		// Token: 0x04000C1B RID: 3099
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
