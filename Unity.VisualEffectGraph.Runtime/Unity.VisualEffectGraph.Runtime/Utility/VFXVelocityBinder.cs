using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000039 RID: 57
	public class VFXVelocityBinder : VFXBinderBase
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00011FA4 File Offset: 0x000101A4
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00011FF0 File Offset: 0x000101F0
		public unsafe string Property
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXVelocityBinder.NativeMethodInfoPtr_get_Property_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXVelocityBinder.NativeMethodInfoPtr_set_Property_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0001204C File Offset: 0x0001024C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139732, XrefRangeEnd = 1139736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXVelocityBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000120C0 File Offset: 0x000102C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139736, XrefRangeEnd = 1139740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXVelocityBinder.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00012110 File Offset: 0x00010310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139740, XrefRangeEnd = 1139756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXVelocityBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012174 File Offset: 0x00010374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139756, XrefRangeEnd = 1139768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXVelocityBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000121CC File Offset: 0x000103CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139768, XrefRangeEnd = 1139779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXVelocityBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXVelocityBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00012218 File Offset: 0x00010418
		// Note: this type is marked as 'beforefieldinit'.
		static VFXVelocityBinder()
		{
			Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXVelocityBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr);
			VFXVelocityBinder.NativeFieldInfoPtr_m_Property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, "m_Property");
			VFXVelocityBinder.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, "Target");
			VFXVelocityBinder.NativeFieldInfoPtr_invalidPreviousTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, "invalidPreviousTime");
			VFXVelocityBinder.NativeFieldInfoPtr_m_PreviousTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, "m_PreviousTime");
			VFXVelocityBinder.NativeFieldInfoPtr_m_PreviousPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, "m_PreviousPosition");
			VFXVelocityBinder.NativeMethodInfoPtr_get_Property_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663611);
			VFXVelocityBinder.NativeMethodInfoPtr_set_Property_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663612);
			VFXVelocityBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663613);
			VFXVelocityBinder.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663614);
			VFXVelocityBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663615);
			VFXVelocityBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663616);
			VFXVelocityBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVelocityBinder>.NativeClassPtr, 100663617);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXVelocityBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00012338 File Offset: 0x00010538
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0001236C File Offset: 0x0001056C
		public unsafe ExposedProperty m_Property
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_m_Property);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_m_Property), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00012394 File Offset: 0x00010594
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x000123C8 File Offset: 0x000105C8
		public unsafe Transform Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x000123F0 File Offset: 0x000105F0
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x0001240E File Offset: 0x0001060E
		public unsafe static float invalidPreviousTime
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(VFXVelocityBinder.NativeFieldInfoPtr_invalidPreviousTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VFXVelocityBinder.NativeFieldInfoPtr_invalidPreviousTime, (void*)(&value));
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00012420 File Offset: 0x00010620
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00012448 File Offset: 0x00010648
		public unsafe float m_PreviousTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_m_PreviousTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_m_PreviousTime)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0001246C File Offset: 0x0001066C
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00012494 File Offset: 0x00010694
		public unsafe Vector3 m_PreviousPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_m_PreviousPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVelocityBinder.NativeFieldInfoPtr_m_PreviousPosition)) = value;
			}
		}

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_m_Property;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeFieldInfoPtr_invalidPreviousTime;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousTime;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPosition;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_get_Property_Public_get_String_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_set_Property_Public_set_Void_String_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
