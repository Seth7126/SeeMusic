using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C6 RID: 198
	public class IUIElementsUtility : Il2CppObjectBase
	{
		// Token: 0x060009F5 RID: 2549 RVA: 0x00033B18 File Offset: 0x00031D18
		[CallerCount(0)]
		public unsafe virtual bool TakeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUIElementsUtility.NativeMethodInfoPtr_TakeCapture_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00033B74 File Offset: 0x00031D74
		[CallerCount(0)]
		public unsafe virtual bool ReleaseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUIElementsUtility.NativeMethodInfoPtr_ReleaseCapture_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00033BD0 File Offset: 0x00031DD0
		[CallerCount(0)]
		public unsafe virtual bool ProcessEvent(int instanceID, IntPtr nativeEventPtr, ref bool eventHandled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeEventPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &eventHandled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUIElementsUtility.NativeMethodInfoPtr_ProcessEvent_Public_Abstract_Virtual_New_Boolean_Int32_IntPtr_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00033C64 File Offset: 0x00031E64
		[CallerCount(0)]
		public unsafe virtual bool CleanupRoots()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUIElementsUtility.NativeMethodInfoPtr_CleanupRoots_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00033CC0 File Offset: 0x00031EC0
		[CallerCount(0)]
		public unsafe virtual bool EndContainerGUIFromException(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUIElementsUtility.NativeMethodInfoPtr_EndContainerGUIFromException_Public_Abstract_Virtual_New_Boolean_Exception_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00033D34 File Offset: 0x00031F34
		[CallerCount(0)]
		public unsafe virtual bool MakeCurrentIMGUIContainerDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUIElementsUtility.NativeMethodInfoPtr_MakeCurrentIMGUIContainerDirty_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00033D90 File Offset: 0x00031F90
		// Note: this type is marked as 'beforefieldinit'.
		static IUIElementsUtility()
		{
			Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IUIElementsUtility");
			IUIElementsUtility.NativeMethodInfoPtr_TakeCapture_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr, 100664556);
			IUIElementsUtility.NativeMethodInfoPtr_ReleaseCapture_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr, 100664557);
			IUIElementsUtility.NativeMethodInfoPtr_ProcessEvent_Public_Abstract_Virtual_New_Boolean_Int32_IntPtr_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr, 100664558);
			IUIElementsUtility.NativeMethodInfoPtr_CleanupRoots_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr, 100664559);
			IUIElementsUtility.NativeMethodInfoPtr_EndContainerGUIFromException_Public_Abstract_Virtual_New_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr, 100664560);
			IUIElementsUtility.NativeMethodInfoPtr_MakeCurrentIMGUIContainerDirty_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUIElementsUtility>.NativeClassPtr, 100664561);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IUIElementsUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr_TakeCapture_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseCapture_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Public_Abstract_Virtual_New_Boolean_Int32_IntPtr_byref_Boolean_0;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr_CleanupRoots_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr_EndContainerGUIFromException_Public_Abstract_Virtual_New_Boolean_Exception_0;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_MakeCurrentIMGUIContainerDirty_Public_Abstract_Virtual_New_Boolean_0;
	}
}
