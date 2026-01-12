using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F5 RID: 245
	public class IVisualElementPanelActivatable : Il2CppObjectBase
	{
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0003A268 File Offset: 0x00038468
		public unsafe virtual VisualElement element
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementPanelActivatable.NativeMethodInfoPtr_get_element_Public_Abstract_Virtual_New_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0003A2CC File Offset: 0x000384CC
		[CallerCount(0)]
		public unsafe virtual bool CanBeActivated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementPanelActivatable.NativeMethodInfoPtr_CanBeActivated_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0003A328 File Offset: 0x00038528
		[CallerCount(0)]
		public unsafe virtual void OnPanelActivate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementPanelActivatable.NativeMethodInfoPtr_OnPanelActivate_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0003A378 File Offset: 0x00038578
		[CallerCount(0)]
		public unsafe virtual void OnPanelDeactivate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementPanelActivatable.NativeMethodInfoPtr_OnPanelDeactivate_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0003A3C8 File Offset: 0x000385C8
		// Note: this type is marked as 'beforefieldinit'.
		static IVisualElementPanelActivatable()
		{
			Il2CppClassPointerStore<IVisualElementPanelActivatable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IVisualElementPanelActivatable");
			IVisualElementPanelActivatable.NativeMethodInfoPtr_get_element_Public_Abstract_Virtual_New_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementPanelActivatable>.NativeClassPtr, 100664719);
			IVisualElementPanelActivatable.NativeMethodInfoPtr_CanBeActivated_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementPanelActivatable>.NativeClassPtr, 100664720);
			IVisualElementPanelActivatable.NativeMethodInfoPtr_OnPanelActivate_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementPanelActivatable>.NativeClassPtr, 100664721);
			IVisualElementPanelActivatable.NativeMethodInfoPtr_OnPanelDeactivate_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementPanelActivatable>.NativeClassPtr, 100664722);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IVisualElementPanelActivatable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr_get_element_Public_Abstract_Virtual_New_get_VisualElement_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeMethodInfoPtr_CanBeActivated_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelActivate_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelDeactivate_Public_Abstract_Virtual_New_Void_0;
	}
}
