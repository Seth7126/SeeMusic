using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000027 RID: 39
	public class VFXInputAxisBinder : VFXBinderBase
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000B9AC File Offset: 0x00009BAC
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		public unsafe string AxisProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputAxisBinder.NativeMethodInfoPtr_get_AxisProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputAxisBinder.NativeMethodInfoPtr_set_AxisProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000BA54 File Offset: 0x00009C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138753, XrefRangeEnd = 1138764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputAxisBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000BAC8 File Offset: 0x00009CC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138764, XrefRangeEnd = 1138768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputAxisBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000BB2C File Offset: 0x00009D2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138768, XrefRangeEnd = 1138772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputAxisBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000BB84 File Offset: 0x00009D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138772, XrefRangeEnd = 1138781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXInputAxisBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputAxisBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000BBD0 File Offset: 0x00009DD0
		// Note: this type is marked as 'beforefieldinit'.
		static VFXInputAxisBinder()
		{
			Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXInputAxisBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr);
			VFXInputAxisBinder.NativeFieldInfoPtr_m_AxisProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, "m_AxisProperty");
			VFXInputAxisBinder.NativeFieldInfoPtr_AxisName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, "AxisName");
			VFXInputAxisBinder.NativeFieldInfoPtr_AccumulateSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, "AccumulateSpeed");
			VFXInputAxisBinder.NativeFieldInfoPtr_Accumulate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, "Accumulate");
			VFXInputAxisBinder.NativeMethodInfoPtr_get_AxisProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, 100663465);
			VFXInputAxisBinder.NativeMethodInfoPtr_set_AxisProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, 100663466);
			VFXInputAxisBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, 100663467);
			VFXInputAxisBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, 100663468);
			VFXInputAxisBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, 100663469);
			VFXInputAxisBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputAxisBinder>.NativeClassPtr, 100663470);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXInputAxisBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000BCC8 File Offset: 0x00009EC8
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000BCFC File Offset: 0x00009EFC
		public unsafe ExposedProperty m_AxisProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_m_AxisProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_m_AxisProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000BD24 File Offset: 0x00009F24
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000BD4D File Offset: 0x00009F4D
		public unsafe string AxisName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_AxisName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_AxisName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000BD74 File Offset: 0x00009F74
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000BD9C File Offset: 0x00009F9C
		public unsafe float AccumulateSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_AccumulateSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_AccumulateSpeed)) = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000BDE8 File Offset: 0x00009FE8
		public unsafe bool Accumulate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_Accumulate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputAxisBinder.NativeFieldInfoPtr_Accumulate)) = value;
			}
		}

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_m_AxisProperty;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_AxisName;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_AccumulateSpeed;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_Accumulate;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_get_AxisProperty_Public_get_String_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_set_AxisProperty_Public_set_Void_String_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
