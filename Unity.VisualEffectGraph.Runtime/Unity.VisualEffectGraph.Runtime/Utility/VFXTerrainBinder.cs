using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000034 RID: 52
	public class VFXTerrainBinder : VFXBinderBase
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00010810 File Offset: 0x0000EA10
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0001085C File Offset: 0x0000EA5C
		public unsafe string Property
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTerrainBinder.NativeMethodInfoPtr_get_Property_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139456, XrefRangeEnd = 1139459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTerrainBinder.NativeMethodInfoPtr_set_Property_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000108B8 File Offset: 0x0000EAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139459, XrefRangeEnd = 1139461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXTerrainBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00010908 File Offset: 0x0000EB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139461, XrefRangeEnd = 1139462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTerrainBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001094C File Offset: 0x0000EB4C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1139503, RefRangeEnd = 1139506, XrefRangeStart = 1139462, XrefRangeEnd = 1139503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSubProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTerrainBinder.NativeMethodInfoPtr_UpdateSubProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00010990 File Offset: 0x0000EB90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139506, XrefRangeEnd = 1139519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXTerrainBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00010A04 File Offset: 0x0000EC04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139519, XrefRangeEnd = 1139539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXTerrainBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00010A68 File Offset: 0x0000EC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139539, XrefRangeEnd = 1139551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXTerrainBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00010AC0 File Offset: 0x0000ECC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139551, XrefRangeEnd = 1139556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXTerrainBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTerrainBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00010B0C File Offset: 0x0000ED0C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXTerrainBinder()
		{
			Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXTerrainBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr);
			VFXTerrainBinder.NativeFieldInfoPtr_m_Property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, "m_Property");
			VFXTerrainBinder.NativeFieldInfoPtr_Terrain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, "Terrain");
			VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Bounds_center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, "Terrain_Bounds_center");
			VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Bounds_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, "Terrain_Bounds_size");
			VFXTerrainBinder.NativeFieldInfoPtr_Terrain_HeightMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, "Terrain_HeightMap");
			VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, "Terrain_Height");
			VFXTerrainBinder.NativeMethodInfoPtr_get_Property_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663575);
			VFXTerrainBinder.NativeMethodInfoPtr_set_Property_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663576);
			VFXTerrainBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663577);
			VFXTerrainBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663578);
			VFXTerrainBinder.NativeMethodInfoPtr_UpdateSubProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663579);
			VFXTerrainBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663580);
			VFXTerrainBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663581);
			VFXTerrainBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663582);
			VFXTerrainBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTerrainBinder>.NativeClassPtr, 100663583);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXTerrainBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00010C68 File Offset: 0x0000EE68
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00010C9C File Offset: 0x0000EE9C
		public unsafe ExposedProperty m_Property
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_m_Property);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_m_Property), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00010CC4 File Offset: 0x0000EEC4
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		public unsafe Terrain Terrain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00010D20 File Offset: 0x0000EF20
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00010D54 File Offset: 0x0000EF54
		public unsafe ExposedProperty Terrain_Bounds_center
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Bounds_center);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Bounds_center), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00010D7C File Offset: 0x0000EF7C
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00010DB0 File Offset: 0x0000EFB0
		public unsafe ExposedProperty Terrain_Bounds_size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Bounds_size);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Bounds_size), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00010DD8 File Offset: 0x0000EFD8
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00010E0C File Offset: 0x0000F00C
		public unsafe ExposedProperty Terrain_HeightMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_HeightMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_HeightMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00010E34 File Offset: 0x0000F034
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00010E68 File Offset: 0x0000F068
		public unsafe ExposedProperty Terrain_Height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Height);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTerrainBinder.NativeFieldInfoPtr_Terrain_Height), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_m_Property;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_Terrain;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_Terrain_Bounds_center;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_Terrain_Bounds_size;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_Terrain_HeightMap;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_Terrain_Height;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_get_Property_Public_get_String_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_set_Property_Public_set_Void_String_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSubProperties_Private_Void_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
