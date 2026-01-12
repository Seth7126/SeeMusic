using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ImaginationOverflow.UniversalFileAssociation.Storage
{
	// Token: 0x0200000A RID: 10
	public class ConfigurationStorage : Object
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002FFC File Offset: 0x000011FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184198, RefRangeEnd = 1184200, XrefRangeStart = 1184148, XrefRangeEnd = 1184198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppFileAssociationConfiguration Load()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationStorage.NativeMethodInfoPtr_Load_Public_Static_AppFileAssociationConfiguration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppFileAssociationConfiguration>(intPtr3) : null;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003044 File Offset: 0x00001244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184200, XrefRangeEnd = 1184224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetConfigurationLocation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationStorage.NativeMethodInfoPtr_GetConfigurationLocation_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003080 File Offset: 0x00001280
		// Note: this type is marked as 'beforefieldinit'.
		static ConfigurationStorage()
		{
			Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation.Storage", "ConfigurationStorage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr);
			ConfigurationStorage.NativeFieldInfoPtr_SaveFolders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr, "SaveFolders");
			ConfigurationStorage.NativeFieldInfoPtr_SaveFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr, "SaveFile");
			ConfigurationStorage.NativeFieldInfoPtr__fileLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr, "_fileLocation");
			ConfigurationStorage.NativeMethodInfoPtr_Load_Public_Static_AppFileAssociationConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr, 100663323);
			ConfigurationStorage.NativeMethodInfoPtr_GetConfigurationLocation_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationStorage>.NativeClassPtr, 100663324);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000022D4 File Offset: 0x000004D4
		public ConfigurationStorage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00003114 File Offset: 0x00001314
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0000313F File Offset: 0x0000133F
		public unsafe static Il2CppStringArray SaveFolders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConfigurationStorage.NativeFieldInfoPtr_SaveFolders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConfigurationStorage.NativeFieldInfoPtr_SaveFolders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003154 File Offset: 0x00001354
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00003174 File Offset: 0x00001374
		public unsafe static string SaveFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConfigurationStorage.NativeFieldInfoPtr_SaveFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConfigurationStorage.NativeFieldInfoPtr_SaveFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000318C File Offset: 0x0000138C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000031AC File Offset: 0x000013AC
		public unsafe static string _fileLocation
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConfigurationStorage.NativeFieldInfoPtr__fileLocation, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConfigurationStorage.NativeFieldInfoPtr__fileLocation, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_SaveFolders;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_SaveFile;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr__fileLocation;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_AppFileAssociationConfiguration_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_GetConfigurationLocation_Private_Static_String_0;
	}
}
