using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Crosstales.FB.Util
{
	// Token: 0x02000073 RID: 115
	public static class Config : Object
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x00023C90 File Offset: 0x00021E90
		// Note: this type is marked as 'beforefieldinit'.
		static Config()
		{
			Il2CppClassPointerStore<Config>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Util", "Config");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Config>.NativeClassPtr);
			Config.NativeFieldInfoPtr_ASSET_PATH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Config>.NativeClassPtr, "ASSET_PATH");
			Config.NativeFieldInfoPtr_field_Public_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Config>.NativeClassPtr, "DEBUG");
			Config.NativeFieldInfoPtr_NATIVE_WINDOWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Config>.NativeClassPtr, "NATIVE_WINDOWS");
			Config.NativeFieldInfoPtr_isLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Config>.NativeClassPtr, "isLoaded");
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000027A0 File Offset: 0x000009A0
		public Config(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00023D10 File Offset: 0x00021F10
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00023D30 File Offset: 0x00021F30
		public unsafe static string ASSET_PATH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Config.NativeFieldInfoPtr_ASSET_PATH, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Config.NativeFieldInfoPtr_ASSET_PATH, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00023D48 File Offset: 0x00021F48
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00023D66 File Offset: 0x00021F66
		public unsafe static bool field_Public_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Config.NativeFieldInfoPtr_field_Public_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Config.NativeFieldInfoPtr_field_Public_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00023D78 File Offset: 0x00021F78
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00023D96 File Offset: 0x00021F96
		public unsafe static bool NATIVE_WINDOWS
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Config.NativeFieldInfoPtr_NATIVE_WINDOWS, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Config.NativeFieldInfoPtr_NATIVE_WINDOWS, (void*)(&value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00023DA8 File Offset: 0x00021FA8
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00023DC6 File Offset: 0x00021FC6
		public unsafe static bool isLoaded
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Config.NativeFieldInfoPtr_isLoaded, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Config.NativeFieldInfoPtr_isLoaded, (void*)(&value));
			}
		}

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_PATH;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Boolean_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeFieldInfoPtr_NATIVE_WINDOWS;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeFieldInfoPtr_isLoaded;
	}
}
