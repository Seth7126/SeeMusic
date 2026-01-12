using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x02000003 RID: 3
	public static class ConfigurationCollectionHelper : Object
	{
		// Token: 0x06000005 RID: 5 RVA: 0x0000214C File Offset: 0x0000034C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184263, RefRangeEnd = 1184264, XrefRangeStart = 1184261, XrefRangeEnd = 1184263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillWith(this IDictionary<string, ConfigurationEntry> self, SerializableProjectConfiguration config)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(config));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationCollectionHelper.NativeMethodInfoPtr_FillWith_Public_Static_Void_IDictionary_2_String_ConfigurationEntry_SerializableProjectConfiguration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021B4 File Offset: 0x000003B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184297, RefRangeEnd = 1184298, XrefRangeStart = 1184264, XrefRangeEnd = 1184297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillWith(this IDictionary<string, ConfigurationEntry> self, InitializationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationCollectionHelper.NativeMethodInfoPtr_FillWith_Public_Static_Void_IDictionary_2_String_ConfigurationEntry_InitializationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002218 File Offset: 0x00000418
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184305, RefRangeEnd = 1184307, XrefRangeStart = 1184298, XrefRangeEnd = 1184305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetOrCreateEntry(this IDictionary<string, ConfigurationEntry> self, string key, ConfigurationEntry entry)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationCollectionHelper.NativeMethodInfoPtr_SetOrCreateEntry_Private_Static_Void_IDictionary_2_String_ConfigurationEntry_String_ConfigurationEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002294 File Offset: 0x00000494
		// Note: this type is marked as 'beforefieldinit'.
		static ConfigurationCollectionHelper()
		{
			Il2CppClassPointerStore<ConfigurationCollectionHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "ConfigurationCollectionHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfigurationCollectionHelper>.NativeClassPtr);
			ConfigurationCollectionHelper.NativeMethodInfoPtr_FillWith_Public_Static_Void_IDictionary_2_String_ConfigurationEntry_SerializableProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationCollectionHelper>.NativeClassPtr, 100663299);
			ConfigurationCollectionHelper.NativeMethodInfoPtr_FillWith_Public_Static_Void_IDictionary_2_String_ConfigurationEntry_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationCollectionHelper>.NativeClassPtr, 100663300);
			ConfigurationCollectionHelper.NativeMethodInfoPtr_SetOrCreateEntry_Private_Static_Void_IDictionary_2_String_ConfigurationEntry_String_ConfigurationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationCollectionHelper>.NativeClassPtr, 100663301);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002140 File Offset: 0x00000340
		public ConfigurationCollectionHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_FillWith_Public_Static_Void_IDictionary_2_String_ConfigurationEntry_SerializableProjectConfiguration_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_FillWith_Public_Static_Void_IDictionary_2_String_ConfigurationEntry_InitializationOptions_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_SetOrCreateEntry_Private_Static_Void_IDictionary_2_String_ConfigurationEntry_String_ConfigurationEntry_0;
	}
}
