using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200031C RID: 796
	public static class Shaders : Object
	{
		// Token: 0x06002A10 RID: 10768 RVA: 0x000C52D4 File Offset: 0x000C34D4
		// Note: this type is marked as 'beforefieldinit'.
		static Shaders()
		{
			Il2CppClassPointerStore<Shaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "Shaders");
			Shaders.NativeFieldInfoPtr_k_AtlasBlit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Shaders>.NativeClassPtr, "k_AtlasBlit");
			Shaders.NativeFieldInfoPtr_k_Editor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Shaders>.NativeClassPtr, "k_Editor");
			Shaders.NativeFieldInfoPtr_k_Runtime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Shaders>.NativeClassPtr, "k_Runtime");
			Shaders.NativeFieldInfoPtr_k_RuntimeWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Shaders>.NativeClassPtr, "k_RuntimeWorld");
			Shaders.NativeFieldInfoPtr_k_GraphView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Shaders>.NativeClassPtr, "k_GraphView");
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000022B4 File Offset: 0x000004B4
		public Shaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x000C5360 File Offset: 0x000C3560
		// (set) Token: 0x06002A13 RID: 10771 RVA: 0x000C5380 File Offset: 0x000C3580
		public unsafe static string k_AtlasBlit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Shaders.NativeFieldInfoPtr_k_AtlasBlit, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Shaders.NativeFieldInfoPtr_k_AtlasBlit, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x000C5398 File Offset: 0x000C3598
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x000C53B8 File Offset: 0x000C35B8
		public unsafe static string k_Editor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Shaders.NativeFieldInfoPtr_k_Editor, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Shaders.NativeFieldInfoPtr_k_Editor, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x000C53D0 File Offset: 0x000C35D0
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x000C53F0 File Offset: 0x000C35F0
		public unsafe static string k_Runtime
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Shaders.NativeFieldInfoPtr_k_Runtime, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Shaders.NativeFieldInfoPtr_k_Runtime, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x000C5408 File Offset: 0x000C3608
		// (set) Token: 0x06002A19 RID: 10777 RVA: 0x000C5428 File Offset: 0x000C3628
		public unsafe static string k_RuntimeWorld
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Shaders.NativeFieldInfoPtr_k_RuntimeWorld, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Shaders.NativeFieldInfoPtr_k_RuntimeWorld, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x000C5440 File Offset: 0x000C3640
		// (set) Token: 0x06002A1B RID: 10779 RVA: 0x000C5460 File Offset: 0x000C3660
		public unsafe static string k_GraphView
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Shaders.NativeFieldInfoPtr_k_GraphView, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Shaders.NativeFieldInfoPtr_k_GraphView, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001D5B RID: 7515
		private static readonly IntPtr NativeFieldInfoPtr_k_AtlasBlit;

		// Token: 0x04001D5C RID: 7516
		private static readonly IntPtr NativeFieldInfoPtr_k_Editor;

		// Token: 0x04001D5D RID: 7517
		private static readonly IntPtr NativeFieldInfoPtr_k_Runtime;

		// Token: 0x04001D5E RID: 7518
		private static readonly IntPtr NativeFieldInfoPtr_k_RuntimeWorld;

		// Token: 0x04001D5F RID: 7519
		private static readonly IntPtr NativeFieldInfoPtr_k_GraphView;
	}
}
