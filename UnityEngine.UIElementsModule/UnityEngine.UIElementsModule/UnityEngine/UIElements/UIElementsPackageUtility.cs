using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C1 RID: 193
	public static class UIElementsPackageUtility : Object
	{
		// Token: 0x060009A9 RID: 2473 RVA: 0x000327E4 File Offset: 0x000309E4
		// Note: this type is marked as 'beforefieldinit'.
		static UIElementsPackageUtility()
		{
			Il2CppClassPointerStore<UIElementsPackageUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIElementsPackageUtility");
			UIElementsPackageUtility.NativeFieldInfoPtr_EditorResourcesBasePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsPackageUtility>.NativeClassPtr, "EditorResourcesBasePath");
			UIElementsPackageUtility.NativeFieldInfoPtr_IsUIEPackageLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsPackageUtility>.NativeClassPtr, "IsUIEPackageLoaded");
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIElementsPackageUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00032834 File Offset: 0x00030A34
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00032854 File Offset: 0x00030A54
		public unsafe static string EditorResourcesBasePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsPackageUtility.NativeFieldInfoPtr_EditorResourcesBasePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsPackageUtility.NativeFieldInfoPtr_EditorResourcesBasePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0003286C File Offset: 0x00030A6C
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x0003288A File Offset: 0x00030A8A
		public unsafe static bool IsUIEPackageLoaded
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(UIElementsPackageUtility.NativeFieldInfoPtr_IsUIEPackageLoaded, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsPackageUtility.NativeFieldInfoPtr_IsUIEPackageLoaded, (void*)(&value));
			}
		}

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeFieldInfoPtr_EditorResourcesBasePath;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeFieldInfoPtr_IsUIEPackageLoaded;
	}
}
