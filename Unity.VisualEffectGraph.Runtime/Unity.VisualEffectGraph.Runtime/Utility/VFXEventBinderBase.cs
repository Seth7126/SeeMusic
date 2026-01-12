using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200001D RID: 29
	public class VFXEventBinderBase : MonoBehaviour
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x00009618 File Offset: 0x00007818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138232, XrefRangeEnd = 1138233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXEventBinderBase.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009668 File Offset: 0x00007868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventBinderBase.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000096AC File Offset: 0x000078AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1138241, RefRangeEnd = 1138243, XrefRangeStart = 1138233, XrefRangeEnd = 1138241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCacheEventAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventBinderBase.NativeMethodInfoPtr_UpdateCacheEventAttribute_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000096F0 File Offset: 0x000078F0
		[CallerCount(0)]
		public unsafe virtual void SetEventAttribute(Il2CppReferenceArray<Object> parameters = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXEventBinderBase.NativeMethodInfoPtr_SetEventAttribute_Protected_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00009754 File Offset: 0x00007954
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1138248, RefRangeEnd = 1138266, XrefRangeStart = 1138243, XrefRangeEnd = 1138248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEventToVisualEffect(Il2CppReferenceArray<Object> parameters = null)
		{
			if (parameters == null)
			{
				parameters = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventBinderBase.NativeMethodInfoPtr_SendEventToVisualEffect_Protected_Void_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000097C4 File Offset: 0x000079C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXEventBinderBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventBinderBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000980F File Offset: 0x00007A0F
		public void SendEventToVisualEffect(params Object[] parameters)
		{
			this.SendEventToVisualEffect(new Il2CppReferenceArray<Object>(parameters));
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00009820 File Offset: 0x00007A20
		// Note: this type is marked as 'beforefieldinit'.
		static VFXEventBinderBase()
		{
			Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXEventBinderBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr);
			VFXEventBinderBase.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, "target");
			VFXEventBinderBase.NativeFieldInfoPtr_EventName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, "EventName");
			VFXEventBinderBase.NativeFieldInfoPtr_eventAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, "eventAttribute");
			VFXEventBinderBase.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, 100663420);
			VFXEventBinderBase.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, 100663421);
			VFXEventBinderBase.NativeMethodInfoPtr_UpdateCacheEventAttribute_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, 100663422);
			VFXEventBinderBase.NativeMethodInfoPtr_SetEventAttribute_Protected_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, 100663423);
			VFXEventBinderBase.NativeMethodInfoPtr_SendEventToVisualEffect_Protected_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, 100663424);
			VFXEventBinderBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventBinderBase>.NativeClassPtr, 100663425);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00009904 File Offset: 0x00007B04
		public VFXEventBinderBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00009910 File Offset: 0x00007B10
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00009944 File Offset: 0x00007B44
		public unsafe VisualEffect target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventBinderBase.NativeFieldInfoPtr_target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventBinderBase.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000996C File Offset: 0x00007B6C
		// (set) Token: 0x060001FF RID: 511 RVA: 0x00009995 File Offset: 0x00007B95
		public unsafe string EventName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventBinderBase.NativeFieldInfoPtr_EventName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventBinderBase.NativeFieldInfoPtr_EventName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000200 RID: 512 RVA: 0x000099BC File Offset: 0x00007BBC
		// (set) Token: 0x06000201 RID: 513 RVA: 0x000099F0 File Offset: 0x00007BF0
		public unsafe VFXEventAttribute eventAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventBinderBase.NativeFieldInfoPtr_eventAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventBinderBase.NativeFieldInfoPtr_eventAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_target;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_EventName;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_eventAttribute;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCacheEventAttribute_Private_Void_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_SetEventAttribute_Protected_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_SendEventToVisualEffect_Protected_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
