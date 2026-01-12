using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000EF RID: 239
	public class VisualElementFocusChangeTarget : FocusChangeDirection
	{
		// Token: 0x06000B2C RID: 2860 RVA: 0x00039020 File Offset: 0x00037220
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633764, RefRangeEnd = 633765, XrefRangeStart = 633756, XrefRangeEnd = 633764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElementFocusChangeTarget GetPooled(Focusable target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeTarget.NativeMethodInfoPtr_GetPooled_Public_Static_VisualElementFocusChangeTarget_Focusable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElementFocusChangeTarget>(intPtr3) : null;
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00039080 File Offset: 0x00037280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633765, XrefRangeEnd = 633774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElementFocusChangeTarget.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x000390D0 File Offset: 0x000372D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633774, XrefRangeEnd = 633775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyTo(FocusController focusController, Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusController);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElementFocusChangeTarget.NativeMethodInfoPtr_ApplyTo_Internal_Virtual_Void_FocusController_Focusable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0003914C File Offset: 0x0003734C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633775, XrefRangeEnd = 633784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementFocusChangeTarget()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeTarget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00039198 File Offset: 0x00037398
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x000391F0 File Offset: 0x000373F0
		public unsafe Focusable target
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeTarget.NativeMethodInfoPtr_get_target_Public_get_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeTarget.NativeMethodInfoPtr_set_target_Private_set_Void_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0003924C File Offset: 0x0003744C
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementFocusChangeTarget()
		{
			Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementFocusChangeTarget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr);
			VisualElementFocusChangeTarget.NativeFieldInfoPtr_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, "Pool");
			VisualElementFocusChangeTarget.NativeFieldInfoPtr_field_Private_Focusable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, "<target>k__BackingField");
			VisualElementFocusChangeTarget.NativeMethodInfoPtr_GetPooled_Public_Static_VisualElementFocusChangeTarget_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, 100664689);
			VisualElementFocusChangeTarget.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, 100664690);
			VisualElementFocusChangeTarget.NativeMethodInfoPtr_ApplyTo_Internal_Virtual_Void_FocusController_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, 100664691);
			VisualElementFocusChangeTarget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, 100664692);
			VisualElementFocusChangeTarget.NativeMethodInfoPtr_get_target_Public_get_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, 100664693);
			VisualElementFocusChangeTarget.NativeMethodInfoPtr_set_target_Private_set_Void_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeTarget>.NativeClassPtr, 100664694);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00038F7C File Offset: 0x0003717C
		public VisualElementFocusChangeTarget(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0003931C File Offset: 0x0003751C
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00039347 File Offset: 0x00037547
		public unsafe static ObjectPool<VisualElementFocusChangeTarget> Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementFocusChangeTarget.NativeFieldInfoPtr_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<VisualElementFocusChangeTarget>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementFocusChangeTarget.NativeFieldInfoPtr_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x0003935C File Offset: 0x0003755C
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00039390 File Offset: 0x00037590
		public unsafe Focusable field_Private_Focusable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusChangeTarget.NativeFieldInfoPtr_field_Private_Focusable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusChangeTarget.NativeFieldInfoPtr_field_Private_Focusable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeFieldInfoPtr_Pool;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Focusable_0;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_VisualElementFocusChangeTarget_Focusable_0;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_0;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTo_Internal_Virtual_Void_FocusController_Focusable_0;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeMethodInfoPtr_get_target_Public_get_Focusable_0;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeMethodInfoPtr_set_target_Private_set_Void_Focusable_0;
	}
}
