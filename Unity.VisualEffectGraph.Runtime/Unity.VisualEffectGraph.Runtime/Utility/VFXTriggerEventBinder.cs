using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000019 RID: 25
	public class VFXTriggerEventBinder : VFXEventBinderBase
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00009068 File Offset: 0x00007268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138168, XrefRangeEnd = 1138175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetEventAttribute(Il2CppReferenceArray<Object> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXTriggerEventBinder.NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000090CC File Offset: 0x000072CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138175, XrefRangeEnd = 1138184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTriggerEventBinder.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00009128 File Offset: 0x00007328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138184, XrefRangeEnd = 1138193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTriggerEventBinder.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00009184 File Offset: 0x00007384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138193, XrefRangeEnd = 1138202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerStay(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTriggerEventBinder.NativeMethodInfoPtr_OnTriggerStay_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000091E0 File Offset: 0x000073E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138202, XrefRangeEnd = 1138219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXTriggerEventBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTriggerEventBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000922C File Offset: 0x0000742C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXTriggerEventBinder()
		{
			Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXTriggerEventBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr);
			VFXTriggerEventBinder.NativeFieldInfoPtr_colliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, "colliders");
			VFXTriggerEventBinder.NativeFieldInfoPtr_activation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, "activation");
			VFXTriggerEventBinder.NativeFieldInfoPtr_positionParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, "positionParameter");
			VFXTriggerEventBinder.NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, 100663411);
			VFXTriggerEventBinder.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, 100663412);
			VFXTriggerEventBinder.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, 100663413);
			VFXTriggerEventBinder.NativeMethodInfoPtr_OnTriggerStay_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, 100663414);
			VFXTriggerEventBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTriggerEventBinder>.NativeClassPtr, 100663415);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008D10 File Offset: 0x00006F10
		public VFXTriggerEventBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000092FC File Offset: 0x000074FC
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x00009330 File Offset: 0x00007530
		public unsafe List<Collider> colliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTriggerEventBinder.NativeFieldInfoPtr_colliders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Collider>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTriggerEventBinder.NativeFieldInfoPtr_colliders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00009358 File Offset: 0x00007558
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00009380 File Offset: 0x00007580
		public unsafe VFXTriggerEventBinder.Activation activation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTriggerEventBinder.NativeFieldInfoPtr_activation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTriggerEventBinder.NativeFieldInfoPtr_activation)) = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000093A4 File Offset: 0x000075A4
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000093D8 File Offset: 0x000075D8
		public unsafe ExposedProperty positionParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTriggerEventBinder.NativeFieldInfoPtr_positionParameter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTriggerEventBinder.NativeFieldInfoPtr_positionParameter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeFieldInfoPtr_colliders;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeFieldInfoPtr_activation;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeFieldInfoPtr_positionParameter;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerStay_Private_Void_Collider_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200001A RID: 26
		public enum Activation
		{
			// Token: 0x04000133 RID: 307
			OnEnter,
			// Token: 0x04000134 RID: 308
			OnExit,
			// Token: 0x04000135 RID: 309
			OnStay
		}
	}
}
