using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000108 RID: 264
	public class IVisualTreeUpdater : Il2CppObjectBase
	{
		// Token: 0x1700038C RID: 908
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0003E25C File Offset: 0x0003C45C
		public unsafe virtual BaseVisualElementPanel panel
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualTreeUpdater.NativeMethodInfoPtr_set_panel_Public_Abstract_Virtual_New_set_Void_BaseVisualElementPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0003E2C0 File Offset: 0x0003C4C0
		public unsafe virtual ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualTreeUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Abstract_Virtual_New_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0003E31C File Offset: 0x0003C51C
		[CallerCount(0)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualTreeUpdater.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0003E36C File Offset: 0x0003C56C
		[CallerCount(0)]
		public unsafe virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref versionChangeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualTreeUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Abstract_Virtual_New_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0003E3E4 File Offset: 0x0003C5E4
		// Note: this type is marked as 'beforefieldinit'.
		static IVisualTreeUpdater()
		{
			Il2CppClassPointerStore<IVisualTreeUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IVisualTreeUpdater");
			IVisualTreeUpdater.NativeMethodInfoPtr_set_panel_Public_Abstract_Virtual_New_set_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualTreeUpdater>.NativeClassPtr, 100664815);
			IVisualTreeUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Abstract_Virtual_New_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualTreeUpdater>.NativeClassPtr, 100664816);
			IVisualTreeUpdater.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualTreeUpdater>.NativeClassPtr, 100664817);
			IVisualTreeUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Abstract_Virtual_New_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualTreeUpdater>.NativeClassPtr, 100664818);
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IVisualTreeUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr_set_panel_Public_Abstract_Virtual_New_set_Void_BaseVisualElementPanel_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Abstract_Virtual_New_get_ProfilerMarker_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Abstract_Virtual_New_Void_VisualElement_VersionChangeType_0;
	}
}
