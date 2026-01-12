using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F8 RID: 504
	public class IMouseEventInternal : Il2CppObjectBase
	{
		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x0007D114 File Offset: 0x0007B314
		// (set) Token: 0x06001A49 RID: 6729 RVA: 0x0007D170 File Offset: 0x0007B370
		public unsafe virtual bool triggeredByOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMouseEventInternal.NativeMethodInfoPtr_get_triggeredByOS_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMouseEventInternal.NativeMethodInfoPtr_set_triggeredByOS_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x0007D1D0 File Offset: 0x0007B3D0
		// (set) Token: 0x06001A4B RID: 6731 RVA: 0x0007D22C File Offset: 0x0007B42C
		public unsafe virtual bool recomputeTopElementUnderMouse
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMouseEventInternal.NativeMethodInfoPtr_get_recomputeTopElementUnderMouse_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMouseEventInternal.NativeMethodInfoPtr_set_recomputeTopElementUnderMouse_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x0007D28C File Offset: 0x0007B48C
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x0007D2F0 File Offset: 0x0007B4F0
		public unsafe virtual IPointerEvent sourcePointerEvent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMouseEventInternal.NativeMethodInfoPtr_get_sourcePointerEvent_Public_Abstract_Virtual_New_get_IPointerEvent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPointerEvent>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMouseEventInternal.NativeMethodInfoPtr_set_sourcePointerEvent_Public_Abstract_Virtual_New_set_Void_IPointerEvent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0007D354 File Offset: 0x0007B554
		// Note: this type is marked as 'beforefieldinit'.
		static IMouseEventInternal()
		{
			Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IMouseEventInternal");
			IMouseEventInternal.NativeMethodInfoPtr_get_triggeredByOS_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr, 100666332);
			IMouseEventInternal.NativeMethodInfoPtr_set_triggeredByOS_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr, 100666333);
			IMouseEventInternal.NativeMethodInfoPtr_get_recomputeTopElementUnderMouse_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr, 100666334);
			IMouseEventInternal.NativeMethodInfoPtr_set_recomputeTopElementUnderMouse_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr, 100666335);
			IMouseEventInternal.NativeMethodInfoPtr_get_sourcePointerEvent_Public_Abstract_Virtual_New_get_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr, 100666336);
			IMouseEventInternal.NativeMethodInfoPtr_set_sourcePointerEvent_Public_Abstract_Virtual_New_set_Void_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMouseEventInternal>.NativeClassPtr, 100666337);
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IMouseEventInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400121C RID: 4636
		private static readonly IntPtr NativeMethodInfoPtr_get_triggeredByOS_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400121D RID: 4637
		private static readonly IntPtr NativeMethodInfoPtr_set_triggeredByOS_Public_Abstract_Virtual_New_set_Void_Boolean_0;

		// Token: 0x0400121E RID: 4638
		private static readonly IntPtr NativeMethodInfoPtr_get_recomputeTopElementUnderMouse_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400121F RID: 4639
		private static readonly IntPtr NativeMethodInfoPtr_set_recomputeTopElementUnderMouse_Public_Abstract_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04001220 RID: 4640
		private static readonly IntPtr NativeMethodInfoPtr_get_sourcePointerEvent_Public_Abstract_Virtual_New_get_IPointerEvent_0;

		// Token: 0x04001221 RID: 4641
		private static readonly IntPtr NativeMethodInfoPtr_set_sourcePointerEvent_Public_Abstract_Virtual_New_set_Void_IPointerEvent_0;
	}
}
