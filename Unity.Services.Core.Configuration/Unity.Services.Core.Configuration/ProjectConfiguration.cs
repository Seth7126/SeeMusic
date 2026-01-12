using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Services.Core.Internal.Serialization;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x02000008 RID: 8
	public class ProjectConfiguration : Object
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000028FC File Offset: 0x00000AFC
		public unsafe IJsonSerializer Serializer
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.NativeMethodInfoPtr_get_Serializer_Internal_get_IJsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr3) : null;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002954 File Offset: 0x00000B54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 55844, RefRangeEnd = 55846, XrefRangeStart = 55844, XrefRangeEnd = 55846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProjectConfiguration(IReadOnlyDictionary<string, ConfigurationEntry> configValues, IJsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(configValues);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.NativeMethodInfoPtr__ctor_Public_Void_IReadOnlyDictionary_2_String_ConfigurationEntry_IJsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000029D0 File Offset: 0x00000BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184319, XrefRangeEnd = 1184324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetBool(string key, bool defaultValue = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.NativeMethodInfoPtr_GetBool_Public_Virtual_Final_New_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002A4C File Offset: 0x00000C4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184324, XrefRangeEnd = 1184326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetInt(string key, int defaultValue = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.NativeMethodInfoPtr_GetInt_Public_Virtual_Final_New_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002AC8 File Offset: 0x00000CC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184329, RefRangeEnd = 1184331, XrefRangeStart = 1184326, XrefRangeEnd = 1184329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetString(string key, string defaultValue = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.NativeMethodInfoPtr_GetString_Public_Virtual_Final_New_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002B44 File Offset: 0x00000D44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184367, RefRangeEnd = 1184369, XrefRangeStart = 1184331, XrefRangeEnd = 1184367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToJson()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.NativeMethodInfoPtr_ToJson_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002B90 File Offset: 0x00000D90
		// Note: this type is marked as 'beforefieldinit'.
		static ProjectConfiguration()
		{
			Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "ProjectConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr);
			ProjectConfiguration.NativeFieldInfoPtr_m_JsonCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, "m_JsonCache");
			ProjectConfiguration.NativeFieldInfoPtr_m_ConfigValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, "m_ConfigValues");
			ProjectConfiguration.NativeFieldInfoPtr_field_Private_IJsonSerializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, "<Serializer>k__BackingField");
			ProjectConfiguration.NativeMethodInfoPtr_get_Serializer_Internal_get_IJsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, 100663313);
			ProjectConfiguration.NativeMethodInfoPtr__ctor_Public_Void_IReadOnlyDictionary_2_String_ConfigurationEntry_IJsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, 100663314);
			ProjectConfiguration.NativeMethodInfoPtr_GetBool_Public_Virtual_Final_New_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, 100663315);
			ProjectConfiguration.NativeMethodInfoPtr_GetInt_Public_Virtual_Final_New_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, 100663316);
			ProjectConfiguration.NativeMethodInfoPtr_GetString_Public_Virtual_Final_New_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, 100663317);
			ProjectConfiguration.NativeMethodInfoPtr_ToJson_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, 100663318);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002140 File Offset: 0x00000340
		public ProjectConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002C74 File Offset: 0x00000E74
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002C9D File Offset: 0x00000E9D
		public unsafe string m_JsonCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectConfiguration.NativeFieldInfoPtr_m_JsonCache);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectConfiguration.NativeFieldInfoPtr_m_JsonCache), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002CC4 File Offset: 0x00000EC4
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public unsafe IReadOnlyDictionary<string, ConfigurationEntry> m_ConfigValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectConfiguration.NativeFieldInfoPtr_m_ConfigValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, ConfigurationEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectConfiguration.NativeFieldInfoPtr_m_ConfigValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002D20 File Offset: 0x00000F20
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002D54 File Offset: 0x00000F54
		public unsafe IJsonSerializer field_Private_IJsonSerializer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectConfiguration.NativeFieldInfoPtr_field_Private_IJsonSerializer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectConfiguration.NativeFieldInfoPtr_field_Private_IJsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_m_JsonCache;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_m_ConfigValues;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IJsonSerializer_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_Serializer_Internal_get_IJsonSerializer_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IReadOnlyDictionary_2_String_ConfigurationEntry_IJsonSerializer_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_GetBool_Public_Virtual_Final_New_Boolean_String_Boolean_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_GetInt_Public_Virtual_Final_New_Int32_String_Int32_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Virtual_Final_New_String_String_String_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_ToJson_Public_String_0;

		// Token: 0x02000009 RID: 9
		[ObfuscatedName("Unity.Services.Core.Configuration.ProjectConfiguration/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique : Object
		{
			// Token: 0x06000030 RID: 48 RVA: 0x00002D7C File Offset: 0x00000F7C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000031 RID: 49 RVA: 0x00002DC8 File Offset: 0x00000FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184317, XrefRangeEnd = 1184318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ToJson_b__10_0(KeyValuePair<string, ConfigurationEntry> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeMethodInfoPtr__ToJson_b__10_0_Internal_String_KeyValuePair_2_String_ConfigurationEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00002E2C File Offset: 0x0000102C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184318, XrefRangeEnd = 1184319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ToJson_b__10_1(KeyValuePair<string, ConfigurationEntry> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeMethodInfoPtr__ToJson_b__10_1_Internal_String_KeyValuePair_2_String_ConfigurationEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00002E90 File Offset: 0x00001090
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique()
			{
				Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProjectConfiguration>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr);
				ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr, "<>9");
				ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr, "<>9__10_0");
				ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr, "<>9__10_1");
				ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr, 100663320);
				ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeMethodInfoPtr__ToJson_b__10_0_Internal_String_KeyValuePair_2_String_ConfigurationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr, 100663321);
				ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeMethodInfoPtr__ToJson_b__10_1_Internal_String_KeyValuePair_2_String_ConfigurationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>.NativeClassPtr, 100663322);
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00002140 File Offset: 0x00000340
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000035 RID: 53 RVA: 0x00002F34 File Offset: 0x00001134
			// (set) Token: 0x06000036 RID: 54 RVA: 0x00002F5F File Offset: 0x0000115F
			public unsafe static ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000037 RID: 55 RVA: 0x00002F74 File Offset: 0x00001174
			// (set) Token: 0x06000038 RID: 56 RVA: 0x00002F9F File Offset: 0x0000119F
			public unsafe static Func<KeyValuePair<string, ConfigurationEntry>, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, ConfigurationEntry>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000039 RID: 57 RVA: 0x00002FB4 File Offset: 0x000011B4
			// (set) Token: 0x0600003A RID: 58 RVA: 0x00002FDF File Offset: 0x000011DF
			public unsafe static Func<KeyValuePair<string, ConfigurationEntry>, string> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, ConfigurationEntry>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProjectConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2CoStFuKeUnique.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400001C RID: 28
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400001D RID: 29
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400001E RID: 30
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000020 RID: 32
			private static readonly IntPtr NativeMethodInfoPtr__ToJson_b__10_0_Internal_String_KeyValuePair_2_String_ConfigurationEntry_0;

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeMethodInfoPtr__ToJson_b__10_1_Internal_String_KeyValuePair_2_String_ConfigurationEntry_0;
		}
	}
}
