using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200001B RID: 27
	public class VFXVisibilityEventBinder : VFXEventBinderBase
	{
		// Token: 0x060001EB RID: 491 RVA: 0x00009400 File Offset: 0x00007600
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetEventAttribute(Il2CppReferenceArray<Object> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXVisibilityEventBinder.NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00009464 File Offset: 0x00007664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138219, XrefRangeEnd = 1138223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnBecameVisible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXVisibilityEventBinder.NativeMethodInfoPtr_OnBecameVisible_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000094A8 File Offset: 0x000076A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138223, XrefRangeEnd = 1138227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnBecameInvisible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXVisibilityEventBinder.NativeMethodInfoPtr_OnBecameInvisible_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000094EC File Offset: 0x000076EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138227, XrefRangeEnd = 1138232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXVisibilityEventBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXVisibilityEventBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009538 File Offset: 0x00007738
		// Note: this type is marked as 'beforefieldinit'.
		static VFXVisibilityEventBinder()
		{
			Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXVisibilityEventBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr);
			VFXVisibilityEventBinder.NativeFieldInfoPtr_activation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr, "activation");
			VFXVisibilityEventBinder.NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr, 100663416);
			VFXVisibilityEventBinder.NativeMethodInfoPtr_OnBecameVisible_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr, 100663417);
			VFXVisibilityEventBinder.NativeMethodInfoPtr_OnBecameInvisible_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr, 100663418);
			VFXVisibilityEventBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXVisibilityEventBinder>.NativeClassPtr, 100663419);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00008D10 File Offset: 0x00006F10
		public VFXVisibilityEventBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000095CC File Offset: 0x000077CC
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x000095F4 File Offset: 0x000077F4
		public unsafe VFXVisibilityEventBinder.Activation activation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVisibilityEventBinder.NativeFieldInfoPtr_activation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXVisibilityEventBinder.NativeFieldInfoPtr_activation)) = value;
			}
		}

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_activation;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_SetEventAttribute_Protected_Virtual_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_OnBecameVisible_Private_Void_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_OnBecameInvisible_Private_Void_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200001C RID: 28
		public enum Activation
		{
			// Token: 0x0400013C RID: 316
			OnBecameVisible,
			// Token: 0x0400013D RID: 317
			OnBecameInvisible
		}
	}
}
