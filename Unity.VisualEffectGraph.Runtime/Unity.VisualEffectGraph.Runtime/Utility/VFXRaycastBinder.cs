using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000031 RID: 49
	public class VFXRaycastBinder : VFXBinderBase
	{
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000F788 File Offset: 0x0000D988
		// (set) Token: 0x06000356 RID: 854 RVA: 0x0000F7D4 File Offset: 0x0000D9D4
		public unsafe string TargetPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_get_TargetPosition_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139241, XrefRangeEnd = 1139244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_set_TargetPosition_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000F830 File Offset: 0x0000DA30
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0000F87C File Offset: 0x0000DA7C
		public unsafe string TargetNormal
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_get_TargetNormal_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139244, XrefRangeEnd = 1139247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_set_TargetNormal_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000F8D8 File Offset: 0x0000DAD8
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000F924 File Offset: 0x0000DB24
		public unsafe string TargetHit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_get_TargetHit_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_set_TargetHit_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000F980 File Offset: 0x0000DB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139247, XrefRangeEnd = 1139249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXRaycastBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139249, XrefRangeEnd = 1139250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000FA14 File Offset: 0x0000DC14
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1139271, RefRangeEnd = 1139275, XrefRangeStart = 1139250, XrefRangeEnd = 1139271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSubProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr_UpdateSubProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000FA58 File Offset: 0x0000DC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139275, XrefRangeEnd = 1139287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXRaycastBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000FACC File Offset: 0x0000DCCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139287, XrefRangeEnd = 1139304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXRaycastBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000FB30 File Offset: 0x0000DD30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139304, XrefRangeEnd = 1139325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXRaycastBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000FB88 File Offset: 0x0000DD88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139325, XrefRangeEnd = 1139341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXRaycastBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRaycastBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000FBD4 File Offset: 0x0000DDD4
		// Note: this type is marked as 'beforefieldinit'.
		static VFXRaycastBinder()
		{
			Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXRaycastBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr);
			VFXRaycastBinder.NativeFieldInfoPtr_m_TargetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "m_TargetPosition");
			VFXRaycastBinder.NativeFieldInfoPtr_m_TargetNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "m_TargetNormal");
			VFXRaycastBinder.NativeFieldInfoPtr_m_TargetHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "m_TargetHit");
			VFXRaycastBinder.NativeFieldInfoPtr_m_TargetPosition_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "m_TargetPosition_position");
			VFXRaycastBinder.NativeFieldInfoPtr_m_TargetNormal_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "m_TargetNormal_direction");
			VFXRaycastBinder.NativeFieldInfoPtr_RaycastSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "RaycastSource");
			VFXRaycastBinder.NativeFieldInfoPtr_RaycastDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "RaycastDirection");
			VFXRaycastBinder.NativeFieldInfoPtr_RaycastDirectionSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "RaycastDirectionSpace");
			VFXRaycastBinder.NativeFieldInfoPtr_Layers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "Layers");
			VFXRaycastBinder.NativeFieldInfoPtr_MaxDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "MaxDistance");
			VFXRaycastBinder.NativeFieldInfoPtr_m_HitInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, "m_HitInfo");
			VFXRaycastBinder.NativeMethodInfoPtr_get_TargetPosition_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663552);
			VFXRaycastBinder.NativeMethodInfoPtr_set_TargetPosition_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663553);
			VFXRaycastBinder.NativeMethodInfoPtr_get_TargetNormal_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663554);
			VFXRaycastBinder.NativeMethodInfoPtr_set_TargetNormal_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663555);
			VFXRaycastBinder.NativeMethodInfoPtr_get_TargetHit_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663556);
			VFXRaycastBinder.NativeMethodInfoPtr_set_TargetHit_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663557);
			VFXRaycastBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663558);
			VFXRaycastBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663559);
			VFXRaycastBinder.NativeMethodInfoPtr_UpdateSubProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663560);
			VFXRaycastBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663561);
			VFXRaycastBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663562);
			VFXRaycastBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663563);
			VFXRaycastBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRaycastBinder>.NativeClassPtr, 100663564);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXRaycastBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000FDE4 File Offset: 0x0000DFE4
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000FE18 File Offset: 0x0000E018
		public unsafe ExposedProperty m_TargetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000FE40 File Offset: 0x0000E040
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000FE74 File Offset: 0x0000E074
		public unsafe ExposedProperty m_TargetNormal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetNormal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetNormal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000FE9C File Offset: 0x0000E09C
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		public unsafe ExposedProperty m_TargetHit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetHit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetHit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000FEF8 File Offset: 0x0000E0F8
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0000FF2C File Offset: 0x0000E12C
		public unsafe ExposedProperty m_TargetPosition_position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetPosition_position);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetPosition_position), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000FF54 File Offset: 0x0000E154
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000FF88 File Offset: 0x0000E188
		public unsafe ExposedProperty m_TargetNormal_direction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetNormal_direction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_TargetNormal_direction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000FFB0 File Offset: 0x0000E1B0
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
		public unsafe GameObject RaycastSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_RaycastSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_RaycastSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0001000C File Offset: 0x0000E20C
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00010034 File Offset: 0x0000E234
		public unsafe Vector3 RaycastDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_RaycastDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_RaycastDirection)) = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00010058 File Offset: 0x0000E258
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00010080 File Offset: 0x0000E280
		public unsafe VFXRaycastBinder.Space RaycastDirectionSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_RaycastDirectionSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_RaycastDirectionSpace)) = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000100A4 File Offset: 0x0000E2A4
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000100CC File Offset: 0x0000E2CC
		public unsafe LayerMask Layers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_Layers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_Layers)) = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000376 RID: 886 RVA: 0x000100F0 File Offset: 0x0000E2F0
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00010118 File Offset: 0x0000E318
		public unsafe float MaxDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_MaxDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_MaxDistance)) = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0001013C File Offset: 0x0000E33C
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00010164 File Offset: 0x0000E364
		public unsafe RaycastHit m_HitInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_HitInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRaycastBinder.NativeFieldInfoPtr_m_HitInfo)) = value;
			}
		}

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetPosition;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetNormal;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetHit;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetPosition_position;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetNormal_direction;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeFieldInfoPtr_RaycastSource;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeFieldInfoPtr_RaycastDirection;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeFieldInfoPtr_RaycastDirectionSpace;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeFieldInfoPtr_Layers;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_MaxDistance;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_m_HitInfo;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetPosition_Public_get_String_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetPosition_Public_set_Void_String_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetNormal_Public_get_String_0;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetNormal_Public_set_Void_String_0;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetHit_Public_get_String_0;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetHit_Public_set_Void_String_0;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSubProperties_Private_Void_0;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000032 RID: 50
		public enum Space
		{
			// Token: 0x04000241 RID: 577
			Local,
			// Token: 0x04000242 RID: 578
			World
		}
	}
}
