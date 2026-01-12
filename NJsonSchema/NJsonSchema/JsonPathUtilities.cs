using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Newtonsoft.Json.Serialization;

namespace NJsonSchema
{
	// Token: 0x02000012 RID: 18
	public static class JsonPathUtilities : Object
	{
		// Token: 0x0600004D RID: 77 RVA: 0x000037B8 File Offset: 0x000019B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071031, XrefRangeEnd = 1071045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetJsonPath(Object rootObject, Object searchedObject, IContractResolver contractResolver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(searchedObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.NativeMethodInfoPtr_GetJsonPath_Public_Static_String_Object_Object_IContractResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000383C File Offset: 0x00001A3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1071103, RefRangeEnd = 1071106, XrefRangeStart = 1071045, XrefRangeEnd = 1071103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IReadOnlyDictionary<Object, string> GetJsonPaths(Object rootObject, IEnumerable<Object> searchedObjects, IContractResolver contractResolver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(searchedObjects);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.NativeMethodInfoPtr_GetJsonPaths_Public_Static_IReadOnlyDictionary_2_Object_String_Object_IEnumerable_1_Object_IContractResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<Object, string>>(intPtr3) : null;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000038CC File Offset: 0x00001ACC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1071261, RefRangeEnd = 1071267, XrefRangeStart = 1071106, XrefRangeEnd = 1071261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FindJsonPaths(Object obj, Dictionary<Object, string> searchedObjects, string basePath, HashSet<Object> checkedObjects, IContractResolver contractResolver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(searchedObjects);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(basePath);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(checkedObjects);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.NativeMethodInfoPtr_FindJsonPaths_Private_Static_Boolean_Object_Dictionary_2_Object_String_String_HashSet_1_Object_IContractResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003984 File Offset: 0x00001B84
		// Note: this type is marked as 'beforefieldinit'.
		static JsonPathUtilities()
		{
			Il2CppClassPointerStore<JsonPathUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "JsonPathUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonPathUtilities>.NativeClassPtr);
			JsonPathUtilities.NativeMethodInfoPtr_GetJsonPath_Public_Static_String_Object_Object_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities>.NativeClassPtr, 100663333);
			JsonPathUtilities.NativeMethodInfoPtr_GetJsonPaths_Public_Static_IReadOnlyDictionary_2_Object_String_Object_IEnumerable_1_Object_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities>.NativeClassPtr, 100663334);
			JsonPathUtilities.NativeMethodInfoPtr_FindJsonPaths_Private_Static_Boolean_Object_Dictionary_2_Object_String_String_HashSet_1_Object_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities>.NativeClassPtr, 100663335);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002344 File Offset: 0x00000544
		public JsonPathUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_GetJsonPath_Public_Static_String_Object_Object_IContractResolver_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_GetJsonPaths_Public_Static_IReadOnlyDictionary_2_Object_String_Object_IEnumerable_1_Object_IContractResolver_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_FindJsonPaths_Private_Static_Boolean_Object_Dictionary_2_Object_String_String_HashSet_1_Object_IContractResolver_0;

		// Token: 0x02000013 RID: 19
		[ObfuscatedName("NJsonSchema.JsonPathUtilities/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique : Object
		{
			// Token: 0x06000052 RID: 82 RVA: 0x000039F0 File Offset: 0x00001BF0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000053 RID: 83 RVA: 0x00003A3C File Offset: 0x00001C3C
			[CallerCount(0)]
			public unsafe Object _GetJsonPaths_b__2_0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__GetJsonPaths_b__2_0_Internal_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000054 RID: 84 RVA: 0x00003AAC File Offset: 0x00001CAC
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetJsonPaths_b__2_1(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__GetJsonPaths_b__2_1_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000055 RID: 85 RVA: 0x00003B10 File Offset: 0x00001D10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071029, XrefRangeEnd = 1071030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetJsonPaths_b__2_2(KeyValuePair<Object, string> p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__GetJsonPaths_b__2_2_Internal_Boolean_KeyValuePair_2_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00003B78 File Offset: 0x00001D78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071030, XrefRangeEnd = 1071031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FindJsonPaths_b__3_0(KeyValuePair<Object, string> p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__FindJsonPaths_b__3_0_Internal_Boolean_KeyValuePair_2_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00003BE0 File Offset: 0x00001DE0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique()
			{
				Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonPathUtilities>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr);
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, "<>9");
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, "<>9__2_0");
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, "<>9__2_1");
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, "<>9__2_2");
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, "<>9__3_0");
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, 100663337);
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__GetJsonPaths_b__2_0_Internal_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, 100663338);
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__GetJsonPaths_b__2_1_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, 100663339);
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__GetJsonPaths_b__2_2_Internal_Boolean_KeyValuePair_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, 100663340);
				JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeMethodInfoPtr__FindJsonPaths_b__3_0_Internal_Boolean_KeyValuePair_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>.NativeClassPtr, 100663341);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000059 RID: 89 RVA: 0x00003CD4 File Offset: 0x00001ED4
			// (set) Token: 0x0600005A RID: 90 RVA: 0x00003CFF File Offset: 0x00001EFF
			public unsafe static JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600005B RID: 91 RVA: 0x00003D14 File Offset: 0x00001F14
			// (set) Token: 0x0600005C RID: 92 RVA: 0x00003D3F File Offset: 0x00001F3F
			public unsafe static Func<Object, Object> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600005D RID: 93 RVA: 0x00003D54 File Offset: 0x00001F54
			// (set) Token: 0x0600005E RID: 94 RVA: 0x00003D7F File Offset: 0x00001F7F
			public unsafe static Func<Object, string> __9__2_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600005F RID: 95 RVA: 0x00003D94 File Offset: 0x00001F94
			// (set) Token: 0x06000060 RID: 96 RVA: 0x00003DBF File Offset: 0x00001FBF
			public unsafe static Func<KeyValuePair<Object, string>, bool> __9__2_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<Object, string>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__2_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000061 RID: 97 RVA: 0x00003DD4 File Offset: 0x00001FD4
			// (set) Token: 0x06000062 RID: 98 RVA: 0x00003DFF File Offset: 0x00001FFF
			public unsafe static Func<KeyValuePair<Object, string>, bool> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<Object, string>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonPathUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2KeBoObUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeFieldInfoPtr___9__2_2;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeMethodInfoPtr__GetJsonPaths_b__2_0_Internal_Object_Object_0;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeMethodInfoPtr__GetJsonPaths_b__2_1_Internal_String_Object_0;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeMethodInfoPtr__GetJsonPaths_b__2_2_Internal_Boolean_KeyValuePair_2_Object_String_0;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeMethodInfoPtr__FindJsonPaths_b__3_0_Internal_Boolean_KeyValuePair_2_Object_String_0;
		}
	}
}
