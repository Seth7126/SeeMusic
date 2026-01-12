using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021E RID: 542
	public class IPointerEventInternal : Il2CppObjectBase
	{
		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x00083310 File Offset: 0x00081510
		// (set) Token: 0x06001B95 RID: 7061 RVA: 0x0008336C File Offset: 0x0008156C
		public unsafe virtual bool triggeredByOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerEventInternal.NativeMethodInfoPtr_get_triggeredByOS_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerEventInternal.NativeMethodInfoPtr_set_triggeredByOS_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000833CC File Offset: 0x000815CC
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x00083428 File Offset: 0x00081628
		public unsafe virtual bool recomputeTopElementUnderPointer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerEventInternal.NativeMethodInfoPtr_get_recomputeTopElementUnderPointer_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerEventInternal.NativeMethodInfoPtr_set_recomputeTopElementUnderPointer_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x00083488 File Offset: 0x00081688
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerEventInternal()
		{
			Il2CppClassPointerStore<IPointerEventInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IPointerEventInternal");
			IPointerEventInternal.NativeMethodInfoPtr_get_triggeredByOS_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerEventInternal>.NativeClassPtr, 100666514);
			IPointerEventInternal.NativeMethodInfoPtr_set_triggeredByOS_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerEventInternal>.NativeClassPtr, 100666515);
			IPointerEventInternal.NativeMethodInfoPtr_get_recomputeTopElementUnderPointer_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerEventInternal>.NativeClassPtr, 100666516);
			IPointerEventInternal.NativeMethodInfoPtr_set_recomputeTopElementUnderPointer_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerEventInternal>.NativeClassPtr, 100666517);
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IPointerEventInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001303 RID: 4867
		private static readonly IntPtr NativeMethodInfoPtr_get_triggeredByOS_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04001304 RID: 4868
		private static readonly IntPtr NativeMethodInfoPtr_set_triggeredByOS_Public_Abstract_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04001305 RID: 4869
		private static readonly IntPtr NativeMethodInfoPtr_get_recomputeTopElementUnderPointer_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04001306 RID: 4870
		private static readonly IntPtr NativeMethodInfoPtr_set_recomputeTopElementUnderPointer_Public_Abstract_Virtual_New_set_Void_Boolean_0;
	}
}
