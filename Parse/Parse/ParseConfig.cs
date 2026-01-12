using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x0200001D RID: 29
	public class ParseConfig : Object
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000881C File Offset: 0x00006A1C
		public unsafe static ParseConfig CurrentConfig
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009112, XrefRangeEnd = 1009125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_get_CurrentConfig_Public_Static_get_ParseConfig_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseConfig>(intPtr3) : null;
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00008864 File Offset: 0x00006A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009125, XrefRangeEnd = 1009134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCurrentConfig()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_ClearCurrentConfig_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008898 File Offset: 0x00006A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009134, XrefRangeEnd = 1009143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCurrentConfigInMemory()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_ClearCurrentConfigInMemory_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000088CC File Offset: 0x00006ACC
		public unsafe static IParseConfigController ConfigController
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1009151, RefRangeEnd = 1009156, XrefRangeStart = 1009143, XrefRangeEnd = 1009151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_get_ConfigController_Private_Static_get_IParseConfigController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseConfigController>(intPtr3) : null;
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008914 File Offset: 0x00006B14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1009165, RefRangeEnd = 1009166, XrefRangeStart = 1009156, XrefRangeEnd = 1009165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseConfig()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00008960 File Offset: 0x00006B60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1009191, RefRangeEnd = 1009193, XrefRangeStart = 1009166, XrefRangeEnd = 1009191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseConfig(IDictionary<string, Object> fetchedConfig)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fetchedConfig);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000089C4 File Offset: 0x00006BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009193, XrefRangeEnd = 1009207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseConfig> GetAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_GetAsync_Public_Static_Task_1_ParseConfig_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00008A0C File Offset: 0x00006C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009207, XrefRangeEnd = 1009217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseConfig> GetAsync(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_GetAsync_Public_Static_Task_1_ParseConfig_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00008A70 File Offset: 0x00006C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009217, XrefRangeEnd = 1009224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Get<T>(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.MethodInfoStoreGeneric_Get_Public_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00008AD4 File Offset: 0x00006CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009224, XrefRangeEnd = 1009233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue<T>(string key, out T result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref result;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ParseConfig.MethodInfoStoreGeneric_TryGetValue_Public_Boolean_String_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x17000068 RID: 104
		public unsafe virtual Object this[string key]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009233, XrefRangeEnd = 1009237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseConfig.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008C18 File Offset: 0x00006E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009237, XrefRangeEnd = 1009256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, Object> Parse_Common_Internal_IJsonConvertible_ToJSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfig.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00008C70 File Offset: 0x00006E70
		// Note: this type is marked as 'beforefieldinit'.
		static ParseConfig()
		{
			Il2CppClassPointerStore<ParseConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr);
			ParseConfig.NativeFieldInfoPtr_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, "properties");
			ParseConfig.NativeMethodInfoPtr_get_CurrentConfig_Public_Static_get_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663450);
			ParseConfig.NativeMethodInfoPtr_ClearCurrentConfig_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663451);
			ParseConfig.NativeMethodInfoPtr_ClearCurrentConfigInMemory_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663452);
			ParseConfig.NativeMethodInfoPtr_get_ConfigController_Private_Static_get_IParseConfigController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663453);
			ParseConfig.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663454);
			ParseConfig.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663455);
			ParseConfig.NativeMethodInfoPtr_GetAsync_Public_Static_Task_1_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663456);
			ParseConfig.NativeMethodInfoPtr_GetAsync_Public_Static_Task_1_ParseConfig_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663457);
			ParseConfig.NativeMethodInfoPtr_Get_Public_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663458);
			ParseConfig.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663459);
			ParseConfig.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663460);
			ParseConfig.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfig>.NativeClassPtr, 100663461);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002409 File Offset: 0x00000609
		public ParseConfig(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00008DA4 File Offset: 0x00006FA4
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00008DD8 File Offset: 0x00006FD8
		public unsafe IDictionary<string, Object> properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfig.NativeFieldInfoPtr_properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfig.NativeFieldInfoPtr_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_properties;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentConfig_Public_Static_get_ParseConfig_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_ClearCurrentConfig_Internal_Static_Void_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_ClearCurrentConfigInMemory_Internal_Static_Void_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfigController_Private_Static_get_IParseConfigController_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Static_Task_1_ParseConfig_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Static_Task_1_ParseConfig_CancellationToken_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_T_String_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_T_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_String_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0;

		// Token: 0x0200001E RID: 30
		private sealed class MethodInfoStoreGeneric_Get_Public_T_String_0<T>
		{
			// Token: 0x040000DC RID: 220
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseConfig.NativeMethodInfoPtr_Get_Public_T_String_0, Il2CppClassPointerStore<ParseConfig>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001F RID: 31
		private sealed class MethodInfoStoreGeneric_TryGetValue_Public_Boolean_String_byref_T_0<T>
		{
			// Token: 0x040000DD RID: 221
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseConfig.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_T_0, Il2CppClassPointerStore<ParseConfig>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
