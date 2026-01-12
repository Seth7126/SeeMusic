using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MH.WaterCausticsModules
{
	// Token: 0x02000002 RID: 2
	public class Constant : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Constant()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Constant>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Constant.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
		// Note: this type is marked as 'beforefieldinit'.
		static Constant()
		{
			Il2CppClassPointerStore<Constant>.NativeClassPtr = IL2CPP.GetIl2CppClass("WaterCausticsModules.TexGen.dll", "MH.WaterCausticsModules", "Constant");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Constant>.NativeClassPtr);
			Constant.NativeFieldInfoPtr_URL_MANUAL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "URL_MANUAL");
			Constant.NativeFieldInfoPtr_ASSET_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "ASSET_NAME");
			Constant.NativeFieldInfoPtr_ASSET_FOLDER_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "ASSET_FOLDER_NAME");
			Constant.NativeFieldInfoPtr_EFFECT_FOLDER_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "EFFECT_FOLDER_NAME");
			Constant.NativeFieldInfoPtr_ASE_PACKAGE_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "ASE_PACKAGE_NAME");
			Constant.NativeFieldInfoPtr_REQUIRE_UNITY_VER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "REQUIRE_UNITY_VER");
			Constant.NativeFieldInfoPtr_REQUIRE_URP_VER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "REQUIRE_URP_VER");
			Constant.NativeFieldInfoPtr_SHADER_NAME_HEADER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "SHADER_NAME_HEADER");
			Constant.NativeFieldInfoPtr_URL_HOW_TO_ADD_FEATURE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "URL_HOW_TO_ADD_FEATURE");
			Constant.NativeFieldInfoPtr_README_MENU_ITEM_PATH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "README_MENU_ITEM_PATH");
			Constant.NativeFieldInfoPtr_WCE_VERSION_STR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "WCE_VERSION_STR");
			Constant.NativeFieldInfoPtr_WCE_VERSION_INT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constant>.NativeClassPtr, "WCE_VERSION_INT");
			Constant.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Constant>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000021D0 File Offset: 0x000003D0
		public Constant(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000021FC File Offset: 0x000003FC
		public unsafe static string URL_MANUAL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_URL_MANUAL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_URL_MANUAL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002214 File Offset: 0x00000414
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002234 File Offset: 0x00000434
		public unsafe static string ASSET_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_ASSET_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_ASSET_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000224C File Offset: 0x0000044C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000226C File Offset: 0x0000046C
		public unsafe static string ASSET_FOLDER_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_ASSET_FOLDER_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_ASSET_FOLDER_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002284 File Offset: 0x00000484
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022A4 File Offset: 0x000004A4
		public unsafe static string EFFECT_FOLDER_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_EFFECT_FOLDER_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_EFFECT_FOLDER_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000022BC File Offset: 0x000004BC
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000022DC File Offset: 0x000004DC
		public unsafe static string ASE_PACKAGE_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_ASE_PACKAGE_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_ASE_PACKAGE_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000022F4 File Offset: 0x000004F4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002314 File Offset: 0x00000514
		public unsafe static string REQUIRE_UNITY_VER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_REQUIRE_UNITY_VER, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_REQUIRE_UNITY_VER, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000234C File Offset: 0x0000054C
		public unsafe static string REQUIRE_URP_VER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_REQUIRE_URP_VER, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_REQUIRE_URP_VER, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002384 File Offset: 0x00000584
		public unsafe static string SHADER_NAME_HEADER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_SHADER_NAME_HEADER, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_SHADER_NAME_HEADER, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000023BC File Offset: 0x000005BC
		public unsafe static string URL_HOW_TO_ADD_FEATURE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_URL_HOW_TO_ADD_FEATURE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_URL_HOW_TO_ADD_FEATURE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000023D4 File Offset: 0x000005D4
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000023F4 File Offset: 0x000005F4
		public unsafe static string README_MENU_ITEM_PATH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_README_MENU_ITEM_PATH, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_README_MENU_ITEM_PATH, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000240C File Offset: 0x0000060C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000242C File Offset: 0x0000062C
		public unsafe static string WCE_VERSION_STR
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_WCE_VERSION_STR, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_WCE_VERSION_STR, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002444 File Offset: 0x00000644
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002462 File Offset: 0x00000662
		public unsafe static int WCE_VERSION_INT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Constant.NativeFieldInfoPtr_WCE_VERSION_INT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constant.NativeFieldInfoPtr_WCE_VERSION_INT, (void*)(&value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_URL_MANUAL;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_NAME;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_FOLDER_NAME;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_EFFECT_FOLDER_NAME;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_ASE_PACKAGE_NAME;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_REQUIRE_UNITY_VER;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_REQUIRE_URP_VER;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_SHADER_NAME_HEADER;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_URL_HOW_TO_ADD_FEATURE;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_README_MENU_ITEM_PATH;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_WCE_VERSION_STR;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_WCE_VERSION_INT;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
