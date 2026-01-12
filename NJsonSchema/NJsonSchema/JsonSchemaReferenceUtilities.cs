using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Newtonsoft.Json.Serialization;
using NJsonSchema.References;
using NJsonSchema.Visitors;

namespace NJsonSchema
{
	// Token: 0x0200001D RID: 29
	public static class JsonSchemaReferenceUtilities : Object
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000989C File Offset: 0x00007A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1072348, RefRangeEnd = 1072349, XrefRangeStart = 1072288, XrefRangeEnd = 1072348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateSchemaReferencePaths(Object rootObject, bool removeExternalReferences, IContractResolver contractResolver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeExternalReferences;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaReferenceUtilities.NativeMethodInfoPtr_UpdateSchemaReferencePaths_Public_Static_Void_Object_Boolean_IContractResolver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00009911 File Offset: 0x00007B11
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaReferenceUtilities()
		{
			Il2CppClassPointerStore<JsonSchemaReferenceUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "JsonSchemaReferenceUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaReferenceUtilities>.NativeClassPtr);
			JsonSchemaReferenceUtilities.NativeMethodInfoPtr_UpdateSchemaReferencePaths_Public_Static_Void_Object_Boolean_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaReferenceUtilities>.NativeClassPtr, 100663487);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002344 File Offset: 0x00000544
		public JsonSchemaReferenceUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSchemaReferencePaths_Public_Static_Void_Object_Boolean_IContractResolver_0;

		// Token: 0x0200001E RID: 30
		public sealed class JsonReferencePathUpdater : JsonReferenceVisitorBase
		{
			// Token: 0x06000187 RID: 391 RVA: 0x0000994C File Offset: 0x00007B4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072217, XrefRangeEnd = 1072222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JsonReferencePathUpdater(Object rootObject, Dictionary<IJsonReference, IJsonReference> schemaReferences, bool removeExternalReferences, IContractResolver contractResolver)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootObject);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaReferences);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeExternalReferences;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeMethodInfoPtr__ctor_Public_Void_Object_Dictionary_2_IJsonReference_IJsonReference_Boolean_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000188 RID: 392 RVA: 0x000099F4 File Offset: 0x00007BF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072222, XrefRangeEnd = 1072287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IJsonReference VisitJsonReference(IJsonReference reference, string path, string typeNameHint)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(reference);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeMethodInfoPtr_VisitJsonReference_Protected_Virtual_IJsonReference_IJsonReference_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
			}

			// Token: 0x06000189 RID: 393 RVA: 0x00009A94 File Offset: 0x00007C94
			// Note: this type is marked as 'beforefieldinit'.
			static JsonReferencePathUpdater()
			{
				Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaReferenceUtilities>.NativeClassPtr, "JsonReferencePathUpdater");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr);
				JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__rootObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr, "_rootObject");
				JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__schemaReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr, "_schemaReferences");
				JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__removeExternalReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr, "_removeExternalReferences");
				JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__contractResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr, "_contractResolver");
				JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeMethodInfoPtr__ctor_Public_Void_Object_Dictionary_2_IJsonReference_IJsonReference_Boolean_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr, 100663488);
				JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeMethodInfoPtr_VisitJsonReference_Protected_Virtual_IJsonReference_IJsonReference_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.JsonReferencePathUpdater>.NativeClassPtr, 100663489);
			}

			// Token: 0x0600018A RID: 394 RVA: 0x00009B37 File Offset: 0x00007D37
			public JsonReferencePathUpdater(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x0600018B RID: 395 RVA: 0x00009B40 File Offset: 0x00007D40
			// (set) Token: 0x0600018C RID: 396 RVA: 0x00009B74 File Offset: 0x00007D74
			public unsafe Object _rootObject
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__rootObject);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__rootObject), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600018D RID: 397 RVA: 0x00009B9C File Offset: 0x00007D9C
			// (set) Token: 0x0600018E RID: 398 RVA: 0x00009BD0 File Offset: 0x00007DD0
			public unsafe Dictionary<IJsonReference, IJsonReference> _schemaReferences
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__schemaReferences);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IJsonReference, IJsonReference>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__schemaReferences), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600018F RID: 399 RVA: 0x00009BF8 File Offset: 0x00007DF8
			// (set) Token: 0x06000190 RID: 400 RVA: 0x00009C20 File Offset: 0x00007E20
			public unsafe bool _removeExternalReferences
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__removeExternalReferences);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__removeExternalReferences)) = value;
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x06000191 RID: 401 RVA: 0x00009C44 File Offset: 0x00007E44
			// (set) Token: 0x06000192 RID: 402 RVA: 0x00009C78 File Offset: 0x00007E78
			public new unsafe IContractResolver _contractResolver
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__contractResolver);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaReferenceUtilities.JsonReferencePathUpdater.NativeFieldInfoPtr__contractResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeFieldInfoPtr__rootObject;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeFieldInfoPtr__schemaReferences;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeFieldInfoPtr__removeExternalReferences;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeFieldInfoPtr__contractResolver;

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Dictionary_2_IJsonReference_IJsonReference_Boolean_IContractResolver_0;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeMethodInfoPtr_VisitJsonReference_Protected_Virtual_IJsonReference_IJsonReference_String_String_0;
		}

		// Token: 0x0200001F RID: 31
		[ObfuscatedName("NJsonSchema.JsonSchemaReferenceUtilities/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique : Object
		{
			// Token: 0x06000193 RID: 403 RVA: 0x00009CA0 File Offset: 0x00007EA0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000194 RID: 404 RVA: 0x00009CEC File Offset: 0x00007EEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072287, XrefRangeEnd = 1072288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IJsonReference _UpdateSchemaReferencePaths_b__3_0(KeyValuePair<IJsonReference, IJsonReference> p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeMethodInfoPtr__UpdateSchemaReferencePaths_b__3_0_Internal_IJsonReference_KeyValuePair_2_IJsonReference_IJsonReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
				}
			}

			// Token: 0x06000195 RID: 405 RVA: 0x00009D5C File Offset: 0x00007F5C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique()
			{
				Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaReferenceUtilities>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr);
				JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr, "<>9");
				JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr, "<>9__3_0");
				JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr, 100663491);
				JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeMethodInfoPtr__UpdateSchemaReferencePaths_b__3_0_Internal_IJsonReference_KeyValuePair_2_IJsonReference_IJsonReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>.NativeClassPtr, 100663492);
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000197 RID: 407 RVA: 0x00009DD8 File Offset: 0x00007FD8
			// (set) Token: 0x06000198 RID: 408 RVA: 0x00009E03 File Offset: 0x00008003
			public unsafe static JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000199 RID: 409 RVA: 0x00009E18 File Offset: 0x00008018
			// (set) Token: 0x0600019A RID: 410 RVA: 0x00009E43 File Offset: 0x00008043
			public unsafe static Func<KeyValuePair<IJsonReference, IJsonReference>, IJsonReference> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IJsonReference, IJsonReference>, IJsonReference>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaReferenceUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2KeIJ2IJIJUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeMethodInfoPtr__UpdateSchemaReferencePaths_b__3_0_Internal_IJsonReference_KeyValuePair_2_IJsonReference_IJsonReference_0;
		}
	}
}
