using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000018 RID: 24
	public class VFXRigidBodyCollisionEventBinder : VFXEventBinderBase
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x00008E10 File Offset: 0x00007010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138133, XrefRangeEnd = 1138144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetEventAttribute(Il2CppReferenceArray<Object> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXRigidBodyCollisionEventBinder.NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00008E74 File Offset: 0x00007074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138144, XrefRangeEnd = 1138155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollisionEnter(Collision collision)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collision);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRigidBodyCollisionEventBinder.NativeMethodInfoPtr_OnCollisionEnter_Private_Void_Collision_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00008ED0 File Offset: 0x000070D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138155, XrefRangeEnd = 1138168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXRigidBodyCollisionEventBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRigidBodyCollisionEventBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00008F1C File Offset: 0x0000711C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXRigidBodyCollisionEventBinder()
		{
			Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXRigidBodyCollisionEventBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr);
			VFXRigidBodyCollisionEventBinder.NativeFieldInfoPtr_positionParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr, "positionParameter");
			VFXRigidBodyCollisionEventBinder.NativeFieldInfoPtr_directionParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr, "directionParameter");
			VFXRigidBodyCollisionEventBinder.NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr, 100663408);
			VFXRigidBodyCollisionEventBinder.NativeMethodInfoPtr_OnCollisionEnter_Private_Void_Collision_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr, 100663409);
			VFXRigidBodyCollisionEventBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRigidBodyCollisionEventBinder>.NativeClassPtr, 100663410);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00008D10 File Offset: 0x00006F10
		public VFXRigidBodyCollisionEventBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00008FB0 File Offset: 0x000071B0
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00008FE4 File Offset: 0x000071E4
		public unsafe ExposedProperty positionParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRigidBodyCollisionEventBinder.NativeFieldInfoPtr_positionParameter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRigidBodyCollisionEventBinder.NativeFieldInfoPtr_positionParameter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000900C File Offset: 0x0000720C
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00009040 File Offset: 0x00007240
		public unsafe ExposedProperty directionParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRigidBodyCollisionEventBinder.NativeFieldInfoPtr_directionParameter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRigidBodyCollisionEventBinder.NativeFieldInfoPtr_directionParameter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeFieldInfoPtr_positionParameter;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeFieldInfoPtr_directionParameter;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_OnCollisionEnter_Private_Void_Collision_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
