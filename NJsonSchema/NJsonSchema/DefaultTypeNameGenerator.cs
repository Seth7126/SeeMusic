using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NJsonSchema
{
	// Token: 0x02000009 RID: 9
	public class DefaultTypeNameGenerator : Object
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002718 File Offset: 0x00000918
		public unsafe IEnumerable<string> ReservedTypeNames
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr_get_ReservedTypeNames_Public_get_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002770 File Offset: 0x00000970
		public unsafe IDictionary<string, string> TypeNameMappings
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr_get_TypeNameMappings_Public_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000027C8 File Offset: 0x000009C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070743, XrefRangeEnd = 1070823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string Generate(JsonSchema schema, string typeNameHint, IEnumerable<string> reservedTypeNames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reservedTypeNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultTypeNameGenerator.NativeMethodInfoPtr_Generate_Public_Virtual_New_String_JsonSchema_String_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002868 File Offset: 0x00000A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070823, XrefRangeEnd = 1070840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string Generate(JsonSchema schema, string typeNameHint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultTypeNameGenerator.NativeMethodInfoPtr_Generate_Protected_Virtual_New_String_JsonSchema_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000028F0 File Offset: 0x00000AF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1070848, RefRangeEnd = 1070850, XrefRangeStart = 1070840, XrefRangeEnd = 1070848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GenerateAnonymousTypeName(string typeNameHint, IEnumerable<string> reservedTypeNames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reservedTypeNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr_GenerateAnonymousTypeName_Private_String_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000296C File Offset: 0x00000B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070850, XrefRangeEnd = 1070860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveIllegalCharacters(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr_RemoveIllegalCharacters_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029C0 File Offset: 0x00000BC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1070895, RefRangeEnd = 1070897, XrefRangeStart = 1070860, XrefRangeEnd = 1070895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DoRemoveIllegalCharacters(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr_DoRemoveIllegalCharacters_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002A14 File Offset: 0x00000C14
		[CallerCount(0)]
		public unsafe static bool IsEnglishLetterOrUnderScore(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr_IsEnglishLetterOrUnderScore_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002A68 File Offset: 0x00000C68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070918, RefRangeEnd = 1070919, XrefRangeStart = 1070897, XrefRangeEnd = 1070918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultTypeNameGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002AB4 File Offset: 0x00000CB4
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultTypeNameGenerator()
		{
			Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "DefaultTypeNameGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr);
			DefaultTypeNameGenerator.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, "<ReservedTypeNames>k__BackingField");
			DefaultTypeNameGenerator.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, "<TypeNameMappings>k__BackingField");
			DefaultTypeNameGenerator.NativeMethodInfoPtr_get_ReservedTypeNames_Public_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663307);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_get_TypeNameMappings_Public_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663308);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_Generate_Public_Virtual_New_String_JsonSchema_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663309);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_Generate_Protected_Virtual_New_String_JsonSchema_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663310);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_GenerateAnonymousTypeName_Private_String_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663311);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_RemoveIllegalCharacters_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663312);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_DoRemoveIllegalCharacters_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663313);
			DefaultTypeNameGenerator.NativeMethodInfoPtr_IsEnglishLetterOrUnderScore_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663314);
			DefaultTypeNameGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, 100663315);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002344 File Offset: 0x00000544
		public DefaultTypeNameGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002BC0 File Offset: 0x00000DC0
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002BF4 File Offset: 0x00000DF4
		public unsafe IEnumerable<string> field_Private_IEnumerable_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002C1C File Offset: 0x00000E1C
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002C50 File Offset: 0x00000E50
		public unsafe IDictionary<string, string> field_Private_IDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_ReservedTypeNames_Public_get_IEnumerable_1_String_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeNameMappings_Public_get_IDictionary_2_String_String_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Virtual_New_String_JsonSchema_String_IEnumerable_1_String_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Protected_Virtual_New_String_JsonSchema_String_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_GenerateAnonymousTypeName_Private_String_String_IEnumerable_1_String_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_RemoveIllegalCharacters_Private_Static_String_String_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_DoRemoveIllegalCharacters_Private_Static_String_String_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_IsEnglishLetterOrUnderScore_Private_Static_Boolean_Char_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000A RID: 10
		[ObfuscatedName("NJsonSchema.DefaultTypeNameGenerator/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDeJsscUnique : Object
		{
			// Token: 0x06000026 RID: 38 RVA: 0x00002C78 File Offset: 0x00000E78
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDeJsscUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002CC4 File Offset: 0x00000EC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070742, XrefRangeEnd = 1070743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Generate_b__0(string p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeMethodInfoPtr__Generate_b__0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002D28 File Offset: 0x00000F28
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDeJsscUnique()
			{
				Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultTypeNameGenerator>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr);
				DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeFieldInfoPtr_field_Public_DefaultTypeNameGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr, "<>4__this");
				DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeFieldInfoPtr_schema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr, "schema");
				DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr, 100663316);
				DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeMethodInfoPtr__Generate_b__0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique>.NativeClassPtr, 100663317);
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedDeJsscUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600002A RID: 42 RVA: 0x00002DA4 File Offset: 0x00000FA4
			// (set) Token: 0x0600002B RID: 43 RVA: 0x00002DD8 File Offset: 0x00000FD8
			public unsafe DefaultTypeNameGenerator field_Public_DefaultTypeNameGenerator_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeFieldInfoPtr_field_Public_DefaultTypeNameGenerator_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultTypeNameGenerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeFieldInfoPtr_field_Public_DefaultTypeNameGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600002C RID: 44 RVA: 0x00002E00 File Offset: 0x00001000
			// (set) Token: 0x0600002D RID: 45 RVA: 0x00002E34 File Offset: 0x00001034
			public unsafe JsonSchema schema
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeFieldInfoPtr_schema);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTypeNameGenerator.ObjectCompilerGeneratedNPrivateSealedDeJsscUnique.NativeFieldInfoPtr_schema), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400001C RID: 28
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DefaultTypeNameGenerator_0;

			// Token: 0x0400001D RID: 29
			private static readonly IntPtr NativeFieldInfoPtr_schema;

			// Token: 0x0400001E RID: 30
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeMethodInfoPtr__Generate_b__0_Internal_String_String_0;
		}
	}
}
