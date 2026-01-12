using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Parse
{
	// Token: 0x02000012 RID: 18
	public static class ParseClient : Object
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00006258 File Offset: 0x00004458
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00006294 File Offset: 0x00004494
		public unsafe static ParseClient.Configuration CurrentConfiguration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008813, XrefRangeEnd = 1008817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_get_CurrentConfiguration_Public_Static_get_Configuration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParseClient.Configuration(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008817, XrefRangeEnd = 1008823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_set_CurrentConfiguration_Internal_Static_set_Void_Configuration_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000062E4 File Offset: 0x000044E4
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00006320 File Offset: 0x00004520
		public unsafe static string MasterKey
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008823, XrefRangeEnd = 1008827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_get_MasterKey_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008827, XrefRangeEnd = 1008833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_set_MasterKey_Internal_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000636C File Offset: 0x0000456C
		public unsafe static Version Version
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008833, XrefRangeEnd = 1008834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_get_Version_Internal_Static_get_Version_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000063B4 File Offset: 0x000045B4
		public unsafe static string VersionString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008834, XrefRangeEnd = 1008838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_get_VersionString_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000063F0 File Offset: 0x000045F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1008844, RefRangeEnd = 1008845, XrefRangeStart = 1008838, XrefRangeEnd = 1008844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(string identifier, string serverURI)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(serverURI);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_Initialize_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006454 File Offset: 0x00004654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1008941, RefRangeEnd = 1008942, XrefRangeStart = 1008845, XrefRangeEnd = 1008941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(ParseClient.Configuration configuration)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(configuration));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_Initialize_Public_Static_Void_Configuration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000064A4 File Offset: 0x000046A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008942, XrefRangeEnd = 1008952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task ReflectStorageChangeAsync(string originalRelativePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originalRelativePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_ReflectStorageChangeAsync_Public_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00006504 File Offset: 0x00004704
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1008994, RefRangeEnd = 1008996, XrefRangeStart = 1008952, XrefRangeEnd = 1008994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildQueryString(IDictionary<string, Object> parameters)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_BuildQueryString_Internal_Static_String_IDictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006558 File Offset: 0x00004758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008996, XrefRangeEnd = 1009023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDictionary<string, string> DecodeQueryString(string queryString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(queryString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_DecodeQueryString_Internal_Static_IDictionary_2_String_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000065B8 File Offset: 0x000047B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1009030, RefRangeEnd = 1009031, XrefRangeStart = 1009023, XrefRangeEnd = 1009030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDictionary<string, Object> DeserializeJsonString(string jsonData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(jsonData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_DeserializeJsonString_Internal_Static_IDictionary_2_String_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006618 File Offset: 0x00004818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1009079, RefRangeEnd = 1009080, XrefRangeStart = 1009031, XrefRangeEnd = 1009079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeJsonString(IDictionary<string, Object> jsonData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.NativeMethodInfoPtr_SerializeJsonString_Internal_Static_String_IDictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000666C File Offset: 0x0000486C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseClient()
		{
			Il2CppClassPointerStore<ParseClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseClient");
			ParseClient.NativeFieldInfoPtr_DateFormatStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "DateFormatStrings");
			ParseClient.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "mutex");
			ParseClient.NativeFieldInfoPtr_field_Private_Static_Configuration_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "<CurrentConfiguration>k__BackingField");
			ParseClient.NativeFieldInfoPtr_field_Private_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "<MasterKey>k__BackingField");
			ParseClient.NativeFieldInfoPtr_field_Private_Static_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "<VersionString>k__BackingField");
			ParseClient.NativeMethodInfoPtr_get_CurrentConfiguration_Public_Static_get_Configuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663388);
			ParseClient.NativeMethodInfoPtr_set_CurrentConfiguration_Internal_Static_set_Void_Configuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663389);
			ParseClient.NativeMethodInfoPtr_get_MasterKey_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663390);
			ParseClient.NativeMethodInfoPtr_set_MasterKey_Internal_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663391);
			ParseClient.NativeMethodInfoPtr_get_Version_Internal_Static_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663392);
			ParseClient.NativeMethodInfoPtr_get_VersionString_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663393);
			ParseClient.NativeMethodInfoPtr_Initialize_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663394);
			ParseClient.NativeMethodInfoPtr_Initialize_Public_Static_Void_Configuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663395);
			ParseClient.NativeMethodInfoPtr_ReflectStorageChangeAsync_Public_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663396);
			ParseClient.NativeMethodInfoPtr_BuildQueryString_Internal_Static_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663397);
			ParseClient.NativeMethodInfoPtr_DecodeQueryString_Internal_Static_IDictionary_2_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663398);
			ParseClient.NativeMethodInfoPtr_DeserializeJsonString_Internal_Static_IDictionary_2_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663399);
			ParseClient.NativeMethodInfoPtr_SerializeJsonString_Internal_Static_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, 100663400);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002409 File Offset: 0x00000609
		public ParseClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000067FC File Offset: 0x000049FC
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00006827 File Offset: 0x00004A27
		public unsafe static Il2CppStringArray DateFormatStrings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseClient.NativeFieldInfoPtr_DateFormatStrings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseClient.NativeFieldInfoPtr_DateFormatStrings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000683C File Offset: 0x00004A3C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00006867 File Offset: 0x00004A67
		public unsafe static Object mutex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseClient.NativeFieldInfoPtr_mutex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseClient.NativeFieldInfoPtr_mutex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000687C File Offset: 0x00004A7C
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000068BF File Offset: 0x00004ABF
		public unsafe static ParseClient.Configuration field_Private_Static_Configuration_0
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(ParseClient.NativeFieldInfoPtr_field_Private_Static_Configuration_0, intPtr);
				return new ParseClient.Configuration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseClient.NativeFieldInfoPtr_field_Private_Static_Configuration_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000068DC File Offset: 0x00004ADC
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000068FC File Offset: 0x00004AFC
		public unsafe static string field_Private_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseClient.NativeFieldInfoPtr_field_Private_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseClient.NativeFieldInfoPtr_field_Private_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00006914 File Offset: 0x00004B14
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00006934 File Offset: 0x00004B34
		public unsafe static string field_Private_Static_String_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseClient.NativeFieldInfoPtr_field_Private_Static_String_1, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseClient.NativeFieldInfoPtr_field_Private_Static_String_1, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_DateFormatStrings;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Configuration_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_String_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_String_1;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentConfiguration_Public_Static_get_Configuration_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentConfiguration_Internal_Static_set_Void_Configuration_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_get_MasterKey_Internal_Static_get_String_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_set_MasterKey_Internal_Static_set_Void_String_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Internal_Static_get_Version_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_VersionString_Internal_Static_get_String_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_String_String_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_Configuration_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_ReflectStorageChangeAsync_Public_Static_Task_String_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_BuildQueryString_Internal_Static_String_IDictionary_2_String_Object_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_DecodeQueryString_Internal_Static_IDictionary_2_String_String_String_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeJsonString_Internal_Static_IDictionary_2_String_Object_String_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_SerializeJsonString_Internal_Static_String_IDictionary_2_String_Object_0;

		// Token: 0x02000013 RID: 19
		public sealed class Configuration : ValueType
		{
			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000694C File Offset: 0x00004B4C
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000699C File Offset: 0x00004B9C
			public unsafe string ApplicationID
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_ApplicationID_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_ApplicationID_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000C7 RID: 199 RVA: 0x000069FC File Offset: 0x00004BFC
			// (set) Token: 0x060000C8 RID: 200 RVA: 0x00006A4C File Offset: 0x00004C4C
			public unsafe string ServerURI
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_ServerURI_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_ServerURI_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x00006AAC File Offset: 0x00004CAC
			// (set) Token: 0x060000CA RID: 202 RVA: 0x00006AFC File Offset: 0x00004CFC
			public unsafe string Key
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_Key_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_Key_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000CB RID: 203 RVA: 0x00006B5C File Offset: 0x00004D5C
			// (set) Token: 0x060000CC RID: 204 RVA: 0x00006BAC File Offset: 0x00004DAC
			public unsafe string MasterKey
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008733, XrefRangeEnd = 1008739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_MasterKey_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008739, XrefRangeEnd = 1008753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_MasterKey_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000CD RID: 205 RVA: 0x00006C0C File Offset: 0x00004E0C
			// (set) Token: 0x060000CE RID: 206 RVA: 0x00006C68 File Offset: 0x00004E68
			public unsafe IDictionary<string, string> AuxiliaryHeaders
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_AuxiliaryHeaders_Public_get_IDictionary_2_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_AuxiliaryHeaders_Public_set_Void_IDictionary_2_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000CF RID: 207 RVA: 0x00006CC8 File Offset: 0x00004EC8
			// (set) Token: 0x060000D0 RID: 208 RVA: 0x00006D18 File Offset: 0x00004F18
			public unsafe ParseClient.Configuration.VersionInformation VersionInfo
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_VersionInfo_Public_get_VersionInformation_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParseClient.Configuration.VersionInformation(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008753, XrefRangeEnd = 1008754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_VersionInfo_Public_set_Void_VersionInformation_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000D1 RID: 209 RVA: 0x00006D7C File Offset: 0x00004F7C
			// (set) Token: 0x060000D2 RID: 210 RVA: 0x00006DD8 File Offset: 0x00004FD8
			public unsafe ParseClient.Configuration.IStorageConfiguration StorageConfiguration
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_get_StorageConfiguration_Public_get_IStorageConfiguration_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseClient.Configuration.IStorageConfiguration>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.NativeMethodInfoPtr_set_StorageConfiguration_Public_set_Void_IStorageConfiguration_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000D3 RID: 211 RVA: 0x00006E38 File Offset: 0x00005038
			// Note: this type is marked as 'beforefieldinit'.
			static Configuration()
			{
				Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "Configuration");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr);
				ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "<ApplicationID>k__BackingField");
				ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "<ServerURI>k__BackingField");
				ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "<Key>k__BackingField");
				ParseClient.Configuration.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "<AuxiliaryHeaders>k__BackingField");
				ParseClient.Configuration.NativeFieldInfoPtr_field_Private_VersionInformation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "<VersionInfo>k__BackingField");
				ParseClient.Configuration.NativeFieldInfoPtr_field_Private_IStorageConfiguration_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "<StorageConfiguration>k__BackingField");
				ParseClient.Configuration.NativeMethodInfoPtr_get_ApplicationID_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663401);
				ParseClient.Configuration.NativeMethodInfoPtr_set_ApplicationID_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663402);
				ParseClient.Configuration.NativeMethodInfoPtr_get_ServerURI_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663403);
				ParseClient.Configuration.NativeMethodInfoPtr_set_ServerURI_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663404);
				ParseClient.Configuration.NativeMethodInfoPtr_get_Key_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663405);
				ParseClient.Configuration.NativeMethodInfoPtr_set_Key_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663406);
				ParseClient.Configuration.NativeMethodInfoPtr_get_MasterKey_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663407);
				ParseClient.Configuration.NativeMethodInfoPtr_set_MasterKey_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663408);
				ParseClient.Configuration.NativeMethodInfoPtr_get_AuxiliaryHeaders_Public_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663409);
				ParseClient.Configuration.NativeMethodInfoPtr_set_AuxiliaryHeaders_Public_set_Void_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663410);
				ParseClient.Configuration.NativeMethodInfoPtr_get_VersionInfo_Public_get_VersionInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663411);
				ParseClient.Configuration.NativeMethodInfoPtr_set_VersionInfo_Public_set_Void_VersionInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663412);
				ParseClient.Configuration.NativeMethodInfoPtr_get_StorageConfiguration_Public_get_IStorageConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663413);
				ParseClient.Configuration.NativeMethodInfoPtr_set_StorageConfiguration_Public_set_Void_IStorageConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, 100663414);
			}

			// Token: 0x060000D4 RID: 212 RVA: 0x00006FF3 File Offset: 0x000051F3
			public Configuration(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x00006FFC File Offset: 0x000051FC
			public Configuration()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr))
			{
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00007010 File Offset: 0x00005210
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x00007039 File Offset: 0x00005239
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060000D8 RID: 216 RVA: 0x00007060 File Offset: 0x00005260
			// (set) Token: 0x060000D9 RID: 217 RVA: 0x00007089 File Offset: 0x00005289
			public unsafe string field_Private_String_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_1);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060000DA RID: 218 RVA: 0x000070B0 File Offset: 0x000052B0
			// (set) Token: 0x060000DB RID: 219 RVA: 0x000070D9 File Offset: 0x000052D9
			public unsafe string field_Private_String_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060000DC RID: 220 RVA: 0x00007100 File Offset: 0x00005300
			// (set) Token: 0x060000DD RID: 221 RVA: 0x00007134 File Offset: 0x00005334
			public unsafe IDictionary<string, string> field_Private_IDictionary_2_String_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060000DE RID: 222 RVA: 0x0000715C File Offset: 0x0000535C
			// (set) Token: 0x060000DF RID: 223 RVA: 0x0000718E File Offset: 0x0000538E
			public ParseClient.Configuration.VersionInformation field_Private_VersionInformation_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_VersionInformation_0);
					return new ParseClient.Configuration.VersionInformation(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_VersionInformation_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000E0 RID: 224 RVA: 0x000071C4 File Offset: 0x000053C4
			// (set) Token: 0x060000E1 RID: 225 RVA: 0x000071F8 File Offset: 0x000053F8
			public unsafe ParseClient.Configuration.IStorageConfiguration field_Private_IStorageConfiguration_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_IStorageConfiguration_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseClient.Configuration.IStorageConfiguration>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.NativeFieldInfoPtr_field_Private_IStorageConfiguration_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0;

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_VersionInformation_0;

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_IStorageConfiguration_0;

			// Token: 0x0400008F RID: 143
			private static readonly IntPtr NativeMethodInfoPtr_get_ApplicationID_Public_get_String_0;

			// Token: 0x04000090 RID: 144
			private static readonly IntPtr NativeMethodInfoPtr_set_ApplicationID_Public_set_Void_String_0;

			// Token: 0x04000091 RID: 145
			private static readonly IntPtr NativeMethodInfoPtr_get_ServerURI_Public_get_String_0;

			// Token: 0x04000092 RID: 146
			private static readonly IntPtr NativeMethodInfoPtr_set_ServerURI_Public_set_Void_String_0;

			// Token: 0x04000093 RID: 147
			private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_get_String_0;

			// Token: 0x04000094 RID: 148
			private static readonly IntPtr NativeMethodInfoPtr_set_Key_Public_set_Void_String_0;

			// Token: 0x04000095 RID: 149
			private static readonly IntPtr NativeMethodInfoPtr_get_MasterKey_Public_get_String_0;

			// Token: 0x04000096 RID: 150
			private static readonly IntPtr NativeMethodInfoPtr_set_MasterKey_Public_set_Void_String_0;

			// Token: 0x04000097 RID: 151
			private static readonly IntPtr NativeMethodInfoPtr_get_AuxiliaryHeaders_Public_get_IDictionary_2_String_String_0;

			// Token: 0x04000098 RID: 152
			private static readonly IntPtr NativeMethodInfoPtr_set_AuxiliaryHeaders_Public_set_Void_IDictionary_2_String_String_0;

			// Token: 0x04000099 RID: 153
			private static readonly IntPtr NativeMethodInfoPtr_get_VersionInfo_Public_get_VersionInformation_0;

			// Token: 0x0400009A RID: 154
			private static readonly IntPtr NativeMethodInfoPtr_set_VersionInfo_Public_set_Void_VersionInformation_0;

			// Token: 0x0400009B RID: 155
			private static readonly IntPtr NativeMethodInfoPtr_get_StorageConfiguration_Public_get_IStorageConfiguration_0;

			// Token: 0x0400009C RID: 156
			private static readonly IntPtr NativeMethodInfoPtr_set_StorageConfiguration_Public_set_Void_IStorageConfiguration_0;

			// Token: 0x02000014 RID: 20
			public class IStorageConfiguration : Il2CppObjectBase
			{
				// Token: 0x17000044 RID: 68
				// (get) Token: 0x060000E2 RID: 226 RVA: 0x00007220 File Offset: 0x00005420
				public unsafe virtual string RelativeStorageFilePath
				{
					[CallerCount(0)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseClient.Configuration.IStorageConfiguration.NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x060000E3 RID: 227 RVA: 0x00007276 File Offset: 0x00005476
				// Note: this type is marked as 'beforefieldinit'.
				static IStorageConfiguration()
				{
					Il2CppClassPointerStore<ParseClient.Configuration.IStorageConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "IStorageConfiguration");
					ParseClient.Configuration.IStorageConfiguration.NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IStorageConfiguration>.NativeClassPtr, 100663415);
				}

				// Token: 0x060000E4 RID: 228 RVA: 0x000072A0 File Offset: 0x000054A0
				public IStorageConfiguration(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400009D RID: 157
				private static readonly IntPtr NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Abstract_Virtual_New_get_String_0;
			}

			// Token: 0x02000015 RID: 21
			public sealed class MetadataBasedStorageConfiguration : ValueType
			{
				// Token: 0x17000048 RID: 72
				// (get) Token: 0x060000E5 RID: 229 RVA: 0x000072AC File Offset: 0x000054AC
				public unsafe static ParseClient.Configuration.MetadataBasedStorageConfiguration CompanyInferred
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008637, XrefRangeEnd = 1008641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_CompanyInferred_Public_Static_get_MetadataBasedStorageConfiguration_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return new ParseClient.Configuration.MetadataBasedStorageConfiguration(intPtr);
					}
				}

				// Token: 0x17000049 RID: 73
				// (get) Token: 0x060000E6 RID: 230 RVA: 0x000072E8 File Offset: 0x000054E8
				// (set) Token: 0x060000E7 RID: 231 RVA: 0x00007338 File Offset: 0x00005538
				public unsafe string CompanyName
				{
					[CallerCount(88)]
					[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_CompanyName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					[CallerCount(3)]
					[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_set_CompanyName_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700004A RID: 74
				// (get) Token: 0x060000E8 RID: 232 RVA: 0x00007398 File Offset: 0x00005598
				// (set) Token: 0x060000E9 RID: 233 RVA: 0x000073E8 File Offset: 0x000055E8
				public unsafe string ProductName
				{
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_ProductName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					[CallerCount(1)]
					[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_set_ProductName_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700004B RID: 75
				// (get) Token: 0x060000EA RID: 234 RVA: 0x00007448 File Offset: 0x00005648
				public unsafe string RelativeStorageFilePath
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008641, XrefRangeEnd = 1008669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Virtual_Final_New_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x060000EB RID: 235 RVA: 0x00007498 File Offset: 0x00005698
				// Note: this type is marked as 'beforefieldinit'.
				static MetadataBasedStorageConfiguration()
				{
					Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "MetadataBasedStorageConfiguration");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr);
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Static_MetadataBasedStorageConfiguration_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, "<CompanyInferred>k__BackingField");
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, "<CompanyName>k__BackingField");
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, "<ProductName>k__BackingField");
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_CompanyInferred_Public_Static_get_MetadataBasedStorageConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, 100663416);
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_CompanyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, 100663417);
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_set_CompanyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, 100663418);
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_ProductName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, 100663419);
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_set_ProductName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, 100663420);
					ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, 100663421);
				}

				// Token: 0x060000EC RID: 236 RVA: 0x00006FF3 File Offset: 0x000051F3
				public MetadataBasedStorageConfiguration(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x060000ED RID: 237 RVA: 0x00007577 File Offset: 0x00005777
				public MetadataBasedStorageConfiguration()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr))
				{
				}

				// Token: 0x17000045 RID: 69
				// (get) Token: 0x060000EE RID: 238 RVA: 0x0000758C File Offset: 0x0000578C
				// (set) Token: 0x060000EF RID: 239 RVA: 0x000075CF File Offset: 0x000057CF
				public unsafe static ParseClient.Configuration.MetadataBasedStorageConfiguration field_Private_Static_MetadataBasedStorageConfiguration_0
				{
					get
					{
						IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, (UIntPtr)0)];
						IL2CPP.il2cpp_field_static_get_value(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Static_MetadataBasedStorageConfiguration_0, intPtr);
						return new ParseClient.Configuration.MetadataBasedStorageConfiguration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseClient.Configuration.MetadataBasedStorageConfiguration>.NativeClassPtr, intPtr));
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Static_MetadataBasedStorageConfiguration_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
					}
				}

				// Token: 0x17000046 RID: 70
				// (get) Token: 0x060000F0 RID: 240 RVA: 0x000075EC File Offset: 0x000057EC
				// (set) Token: 0x060000F1 RID: 241 RVA: 0x00007615 File Offset: 0x00005815
				public unsafe string field_Private_String_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_0);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000047 RID: 71
				// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000763C File Offset: 0x0000583C
				// (set) Token: 0x060000F3 RID: 243 RVA: 0x00007665 File Offset: 0x00005865
				public unsafe string field_Private_String_1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_1);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.MetadataBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x0400009E RID: 158
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_MetadataBasedStorageConfiguration_0;

				// Token: 0x0400009F RID: 159
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

				// Token: 0x040000A0 RID: 160
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

				// Token: 0x040000A1 RID: 161
				private static readonly IntPtr NativeMethodInfoPtr_get_CompanyInferred_Public_Static_get_MetadataBasedStorageConfiguration_0;

				// Token: 0x040000A2 RID: 162
				private static readonly IntPtr NativeMethodInfoPtr_get_CompanyName_Public_get_String_0;

				// Token: 0x040000A3 RID: 163
				private static readonly IntPtr NativeMethodInfoPtr_set_CompanyName_Public_set_Void_String_0;

				// Token: 0x040000A4 RID: 164
				private static readonly IntPtr NativeMethodInfoPtr_get_ProductName_Public_get_String_0;

				// Token: 0x040000A5 RID: 165
				private static readonly IntPtr NativeMethodInfoPtr_set_ProductName_Public_set_Void_String_0;

				// Token: 0x040000A6 RID: 166
				private static readonly IntPtr NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Virtual_Final_New_get_String_0;
			}

			// Token: 0x02000016 RID: 22
			public sealed class IdentifierBasedStorageConfiguration : ValueType
			{
				// Token: 0x1700004F RID: 79
				// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000768C File Offset: 0x0000588C
				public unsafe static ParseClient.Configuration.IdentifierBasedStorageConfiguration Fallback
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008669, XrefRangeEnd = 1008673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_Fallback_Internal_Static_get_IdentifierBasedStorageConfiguration_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return new ParseClient.Configuration.IdentifierBasedStorageConfiguration(intPtr);
					}
				}

				// Token: 0x17000050 RID: 80
				// (get) Token: 0x060000F5 RID: 245 RVA: 0x000076C8 File Offset: 0x000058C8
				// (set) Token: 0x060000F6 RID: 246 RVA: 0x00007720 File Offset: 0x00005920
				public unsafe bool IsFallback
				{
					[CallerCount(32)]
					[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_IsFallback_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
					[CallerCount(0)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_set_IsFallback_Internal_set_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x17000051 RID: 81
				// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000777C File Offset: 0x0000597C
				// (set) Token: 0x060000F8 RID: 248 RVA: 0x000077CC File Offset: 0x000059CC
				public unsafe string Identifier
				{
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_Identifier_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					[CallerCount(1)]
					[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_set_Identifier_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x17000052 RID: 82
				// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000782C File Offset: 0x00005A2C
				public unsafe string RelativeStorageFilePath
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008673, XrefRangeEnd = 1008694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Virtual_Final_New_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x060000FA RID: 250 RVA: 0x0000787C File Offset: 0x00005A7C
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1008716, RefRangeEnd = 1008717, XrefRangeStart = 1008694, XrefRangeEnd = 1008716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe string GeneratePath()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_GeneratePath_Private_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}

				// Token: 0x060000FB RID: 251 RVA: 0x000078CC File Offset: 0x00005ACC
				// Note: this type is marked as 'beforefieldinit'.
				static IdentifierBasedStorageConfiguration()
				{
					Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "IdentifierBasedStorageConfiguration");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Static_IdentifierBasedStorageConfiguration_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, "<Fallback>k__BackingField");
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, "<IsFallback>k__BackingField");
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, "<Identifier>k__BackingField");
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_Fallback_Internal_Static_get_IdentifierBasedStorageConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663423);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_IsFallback_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663424);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_set_IsFallback_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663425);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_Identifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663426);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_set_Identifier_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663427);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663428);
					ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeMethodInfoPtr_GeneratePath_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, 100663429);
				}

				// Token: 0x060000FC RID: 252 RVA: 0x00006FF3 File Offset: 0x000051F3
				public IdentifierBasedStorageConfiguration(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x060000FD RID: 253 RVA: 0x000079BF File Offset: 0x00005BBF
				public IdentifierBasedStorageConfiguration()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr))
				{
				}

				// Token: 0x1700004C RID: 76
				// (get) Token: 0x060000FE RID: 254 RVA: 0x000079D4 File Offset: 0x00005BD4
				// (set) Token: 0x060000FF RID: 255 RVA: 0x00007A17 File Offset: 0x00005C17
				public unsafe static ParseClient.Configuration.IdentifierBasedStorageConfiguration field_Private_Static_IdentifierBasedStorageConfiguration_0
				{
					get
					{
						IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, (UIntPtr)0)];
						IL2CPP.il2cpp_field_static_get_value(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Static_IdentifierBasedStorageConfiguration_0, intPtr);
						return new ParseClient.Configuration.IdentifierBasedStorageConfiguration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseClient.Configuration.IdentifierBasedStorageConfiguration>.NativeClassPtr, intPtr));
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Static_IdentifierBasedStorageConfiguration_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
					}
				}

				// Token: 0x1700004D RID: 77
				// (get) Token: 0x06000100 RID: 256 RVA: 0x00007A34 File Offset: 0x00005C34
				// (set) Token: 0x06000101 RID: 257 RVA: 0x00007A5C File Offset: 0x00005C5C
				public unsafe bool field_Private_Boolean_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Boolean_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
					}
				}

				// Token: 0x1700004E RID: 78
				// (get) Token: 0x06000102 RID: 258 RVA: 0x00007A80 File Offset: 0x00005C80
				// (set) Token: 0x06000103 RID: 259 RVA: 0x00007AA9 File Offset: 0x00005CA9
				public unsafe string field_Private_String_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_0);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.IdentifierBasedStorageConfiguration.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x040000A7 RID: 167
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_IdentifierBasedStorageConfiguration_0;

				// Token: 0x040000A8 RID: 168
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

				// Token: 0x040000A9 RID: 169
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

				// Token: 0x040000AA RID: 170
				private static readonly IntPtr NativeMethodInfoPtr_get_Fallback_Internal_Static_get_IdentifierBasedStorageConfiguration_0;

				// Token: 0x040000AB RID: 171
				private static readonly IntPtr NativeMethodInfoPtr_get_IsFallback_Internal_get_Boolean_0;

				// Token: 0x040000AC RID: 172
				private static readonly IntPtr NativeMethodInfoPtr_set_IsFallback_Internal_set_Void_Boolean_0;

				// Token: 0x040000AD RID: 173
				private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_get_String_0;

				// Token: 0x040000AE RID: 174
				private static readonly IntPtr NativeMethodInfoPtr_set_Identifier_Public_set_Void_String_0;

				// Token: 0x040000AF RID: 175
				private static readonly IntPtr NativeMethodInfoPtr_get_RelativeStorageFilePath_Public_Virtual_Final_New_get_String_0;

				// Token: 0x040000B0 RID: 176
				private static readonly IntPtr NativeMethodInfoPtr_GeneratePath_Private_String_0;
			}

			// Token: 0x02000017 RID: 23
			public sealed class VersionInformation : ValueType
			{
				// Token: 0x17000057 RID: 87
				// (get) Token: 0x06000104 RID: 260 RVA: 0x00007AD0 File Offset: 0x00005CD0
				public unsafe static ParseClient.Configuration.VersionInformation Inferred
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008717, XrefRangeEnd = 1008721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_Inferred_Public_Static_get_VersionInformation_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return new ParseClient.Configuration.VersionInformation(intPtr);
					}
				}

				// Token: 0x17000058 RID: 88
				// (get) Token: 0x06000105 RID: 261 RVA: 0x00007B0C File Offset: 0x00005D0C
				// (set) Token: 0x06000106 RID: 262 RVA: 0x00007B5C File Offset: 0x00005D5C
				public unsafe string BuildVersion
				{
					[CallerCount(88)]
					[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_BuildVersion_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					[CallerCount(3)]
					[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_set_BuildVersion_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x17000059 RID: 89
				// (get) Token: 0x06000107 RID: 263 RVA: 0x00007BBC File Offset: 0x00005DBC
				// (set) Token: 0x06000108 RID: 264 RVA: 0x00007C0C File Offset: 0x00005E0C
				public unsafe string DisplayVersion
				{
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_DisplayVersion_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					[CallerCount(1)]
					[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_set_DisplayVersion_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700005A RID: 90
				// (get) Token: 0x06000109 RID: 265 RVA: 0x00007C6C File Offset: 0x00005E6C
				// (set) Token: 0x0600010A RID: 266 RVA: 0x00007CBC File Offset: 0x00005EBC
				public unsafe string OSVersion
				{
					[CallerCount(55)]
					[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_OSVersion_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					[CallerCount(20)]
					[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_set_OSVersion_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700005B RID: 91
				// (get) Token: 0x0600010B RID: 267 RVA: 0x00007D1C File Offset: 0x00005F1C
				public unsafe bool IsDefault
				{
					[CallerCount(1)]
					[CachedScanResults(RefRangeStart = 1008728, RefRangeEnd = 1008729, XrefRangeStart = 1008721, XrefRangeEnd = 1008728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_IsDefault_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x1700005C RID: 92
				// (get) Token: 0x0600010C RID: 268 RVA: 0x00007D74 File Offset: 0x00005F74
				public unsafe bool CanBeUsedForInference
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008729, XrefRangeEnd = 1008733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_CanBeUsedForInference_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0600010D RID: 269 RVA: 0x00007DCC File Offset: 0x00005FCC
				// Note: this type is marked as 'beforefieldinit'.
				static VersionInformation()
				{
					Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient.Configuration>.NativeClassPtr, "VersionInformation");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr);
					ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr__buildVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, "_buildVersion");
					ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr__displayVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, "_displayVersion");
					ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr_field_Private_Static_VersionInformation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, "<Inferred>k__BackingField");
					ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, "<OSVersion>k__BackingField");
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_Inferred_Public_Static_get_VersionInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663431);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_BuildVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663432);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_set_BuildVersion_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663433);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_DisplayVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663434);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_set_DisplayVersion_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663435);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_OSVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663436);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_set_OSVersion_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663437);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_IsDefault_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663438);
					ParseClient.Configuration.VersionInformation.NativeMethodInfoPtr_get_CanBeUsedForInference_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, 100663439);
				}

				// Token: 0x0600010E RID: 270 RVA: 0x00006FF3 File Offset: 0x000051F3
				public VersionInformation(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600010F RID: 271 RVA: 0x00007EFB File Offset: 0x000060FB
				public VersionInformation()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr))
				{
				}

				// Token: 0x17000053 RID: 83
				// (get) Token: 0x06000110 RID: 272 RVA: 0x00007F10 File Offset: 0x00006110
				// (set) Token: 0x06000111 RID: 273 RVA: 0x00007F39 File Offset: 0x00006139
				public unsafe string _buildVersion
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr__buildVersion);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr__buildVersion), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000054 RID: 84
				// (get) Token: 0x06000112 RID: 274 RVA: 0x00007F60 File Offset: 0x00006160
				// (set) Token: 0x06000113 RID: 275 RVA: 0x00007F89 File Offset: 0x00006189
				public unsafe string _displayVersion
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr__displayVersion);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr__displayVersion), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000055 RID: 85
				// (get) Token: 0x06000114 RID: 276 RVA: 0x00007FB0 File Offset: 0x000061B0
				// (set) Token: 0x06000115 RID: 277 RVA: 0x00007FF3 File Offset: 0x000061F3
				public unsafe static ParseClient.Configuration.VersionInformation field_Private_Static_VersionInformation_0
				{
					get
					{
						IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, (UIntPtr)0)];
						IL2CPP.il2cpp_field_static_get_value(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr_field_Private_Static_VersionInformation_0, intPtr);
						return new ParseClient.Configuration.VersionInformation(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseClient.Configuration.VersionInformation>.NativeClassPtr, intPtr));
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr_field_Private_Static_VersionInformation_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
					}
				}

				// Token: 0x17000056 RID: 86
				// (get) Token: 0x06000116 RID: 278 RVA: 0x00008010 File Offset: 0x00006210
				// (set) Token: 0x06000117 RID: 279 RVA: 0x00008039 File Offset: 0x00006239
				public unsafe string field_Private_String_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr_field_Private_String_0);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient.Configuration.VersionInformation.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x040000B1 RID: 177
				private static readonly IntPtr NativeFieldInfoPtr__buildVersion;

				// Token: 0x040000B2 RID: 178
				private static readonly IntPtr NativeFieldInfoPtr__displayVersion;

				// Token: 0x040000B3 RID: 179
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_VersionInformation_0;

				// Token: 0x040000B4 RID: 180
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

				// Token: 0x040000B5 RID: 181
				private static readonly IntPtr NativeMethodInfoPtr_get_Inferred_Public_Static_get_VersionInformation_0;

				// Token: 0x040000B6 RID: 182
				private static readonly IntPtr NativeMethodInfoPtr_get_BuildVersion_Public_get_String_0;

				// Token: 0x040000B7 RID: 183
				private static readonly IntPtr NativeMethodInfoPtr_set_BuildVersion_Public_set_Void_String_0;

				// Token: 0x040000B8 RID: 184
				private static readonly IntPtr NativeMethodInfoPtr_get_DisplayVersion_Public_get_String_0;

				// Token: 0x040000B9 RID: 185
				private static readonly IntPtr NativeMethodInfoPtr_set_DisplayVersion_Public_set_Void_String_0;

				// Token: 0x040000BA RID: 186
				private static readonly IntPtr NativeMethodInfoPtr_get_OSVersion_Public_get_String_0;

				// Token: 0x040000BB RID: 187
				private static readonly IntPtr NativeMethodInfoPtr_set_OSVersion_Public_set_Void_String_0;

				// Token: 0x040000BC RID: 188
				private static readonly IntPtr NativeMethodInfoPtr_get_IsDefault_Internal_get_Boolean_0;

				// Token: 0x040000BD RID: 189
				private static readonly IntPtr NativeMethodInfoPtr_get_CanBeUsedForInference_Internal_get_Boolean_0;
			}
		}

		// Token: 0x02000018 RID: 24
		[ObfuscatedName("Parse.ParseClient/<ReflectStorageChangeAsync>d__19")]
		public sealed class _ReflectStorageChangeAsync_d__19 : ValueType
		{
			// Token: 0x06000118 RID: 280 RVA: 0x00008060 File Offset: 0x00006260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008754, XrefRangeEnd = 1008779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient._ReflectStorageChangeAsync_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000119 RID: 281 RVA: 0x000080A8 File Offset: 0x000062A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008779, XrefRangeEnd = 1008783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient._ReflectStorageChangeAsync_d__19.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600011A RID: 282 RVA: 0x00008108 File Offset: 0x00006308
			// Note: this type is marked as 'beforefieldinit'.
			static _ReflectStorageChangeAsync_d__19()
			{
				Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "<ReflectStorageChangeAsync>d__19");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr);
				ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr, "<>1__state");
				ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr, "<>t__builder");
				ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr_originalRelativePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr, "originalRelativePath");
				ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr, "<>u__1");
				ParseClient._ReflectStorageChangeAsync_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr, 100663441);
				ParseClient._ReflectStorageChangeAsync_d__19.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr, 100663442);
			}

			// Token: 0x0600011B RID: 283 RVA: 0x00006FF3 File Offset: 0x000051F3
			public _ReflectStorageChangeAsync_d__19(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600011C RID: 284 RVA: 0x000081AB File Offset: 0x000063AB
			public _ReflectStorageChangeAsync_d__19()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseClient._ReflectStorageChangeAsync_d__19>.NativeClassPtr))
			{
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x0600011D RID: 285 RVA: 0x000081C0 File Offset: 0x000063C0
			// (set) Token: 0x0600011E RID: 286 RVA: 0x000081E8 File Offset: 0x000063E8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x0600011F RID: 287 RVA: 0x0000820C File Offset: 0x0000640C
			// (set) Token: 0x06000120 RID: 288 RVA: 0x0000823E File Offset: 0x0000643E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000121 RID: 289 RVA: 0x00008274 File Offset: 0x00006474
			// (set) Token: 0x06000122 RID: 290 RVA: 0x0000829D File Offset: 0x0000649D
			public unsafe string originalRelativePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr_originalRelativePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr_originalRelativePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000123 RID: 291 RVA: 0x000082C4 File Offset: 0x000064C4
			// (set) Token: 0x06000124 RID: 292 RVA: 0x000082F6 File Offset: 0x000064F6
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseClient._ReflectStorageChangeAsync_d__19.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000BE RID: 190
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr_originalRelativePath;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000019 RID: 25
		[ObfuscatedName("Parse.ParseClient/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique : Object
		{
			// Token: 0x06000125 RID: 293 RVA: 0x0000832C File Offset: 0x0000652C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000126 RID: 294 RVA: 0x00008378 File Offset: 0x00006578
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008783, XrefRangeEnd = 1008792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType2<KeyValuePair<string, Object>, string> _BuildQueryString_b__20_0(KeyValuePair<string, Object> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeMethodInfoPtr__BuildQueryString_b__20_0_Internal___f__AnonymousType2_2_KeyValuePair_2_String_Object_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType2<KeyValuePair<string, Object>, string>>(intPtr3) : null;
				}
			}

			// Token: 0x06000127 RID: 295 RVA: 0x000083EC File Offset: 0x000065EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008792, XrefRangeEnd = 1008813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _BuildQueryString_b__20_1(__f__AnonymousType2<KeyValuePair<string, Object>, string> <>h__TransparentIdentifier0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<>h__TransparentIdentifier0);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeMethodInfoPtr__BuildQueryString_b__20_1_Internal_String___f__AnonymousType2_2_KeyValuePair_2_String_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000128 RID: 296 RVA: 0x00008450 File Offset: 0x00006650
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique()
			{
				Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseClient>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr);
				ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr, "<>9");
				ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr, "<>9__20_0");
				ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9__20_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr, "<>9__20_1");
				ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr, 100663444);
				ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeMethodInfoPtr__BuildQueryString_b__20_0_Internal___f__AnonymousType2_2_KeyValuePair_2_String_Object_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr, 100663445);
				ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeMethodInfoPtr__BuildQueryString_b__20_1_Internal_String___f__AnonymousType2_2_KeyValuePair_2_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>.NativeClassPtr, 100663446);
			}

			// Token: 0x06000129 RID: 297 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x0600012A RID: 298 RVA: 0x000084F4 File Offset: 0x000066F4
			// (set) Token: 0x0600012B RID: 299 RVA: 0x0000851F File Offset: 0x0000671F
			public unsafe static ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x0600012C RID: 300 RVA: 0x00008534 File Offset: 0x00006734
			// (set) Token: 0x0600012D RID: 301 RVA: 0x0000855F File Offset: 0x0000675F
			public unsafe static Func<KeyValuePair<string, Object>, __f__AnonymousType2<KeyValuePair<string, Object>, string>> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, __f__AnonymousType2<KeyValuePair<string, Object>, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x0600012E RID: 302 RVA: 0x00008574 File Offset: 0x00006774
			// (set) Token: 0x0600012F RID: 303 RVA: 0x0000859F File Offset: 0x0000679F
			public unsafe static Func<__f__AnonymousType2<KeyValuePair<string, Object>, string>, string> __9__20_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9__20_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType2<KeyValuePair<string, Object>, string>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseClient.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObKeStFuUnique.NativeFieldInfoPtr___9__20_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeFieldInfoPtr___9__20_1;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeMethodInfoPtr__BuildQueryString_b__20_0_Internal___f__AnonymousType2_2_KeyValuePair_2_String_Object_String_KeyValuePair_2_String_Object_0;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeMethodInfoPtr__BuildQueryString_b__20_1_Internal_String___f__AnonymousType2_2_KeyValuePair_2_String_Object_String_0;
		}
	}
}
