using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000127 RID: 295
	public class DiscriminatedUnionConverter : JsonConverter
	{
		// Token: 0x06000F2A RID: 3882 RVA: 0x00056498 File Offset: 0x00054698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898696, XrefRangeEnd = 898720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type CreateUnionTypeLookup(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.NativeMethodInfoPtr_CreateUnionTypeLookup_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x000564F8 File Offset: 0x000546F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898720, XrefRangeEnd = 898816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DiscriminatedUnionConverter.Union CreateUnion(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.NativeMethodInfoPtr_CreateUnion_Private_Static_Union_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DiscriminatedUnionConverter.Union>(intPtr3) : null;
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00056558 File Offset: 0x00054758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898816, XrefRangeEnd = 898875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteJson(JsonWriter writer, Object value, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiscriminatedUnionConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000565EC File Offset: 0x000547EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898875, XrefRangeEnd = 898931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ReadJson(JsonReader reader, Type objectType, Object existingValue, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiscriminatedUnionConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x000566AC File Offset: 0x000548AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898931, XrefRangeEnd = 898958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanConvert(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiscriminatedUnionConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00056720 File Offset: 0x00054920
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscriminatedUnionConverter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0005676C File Offset: 0x0005496C
		// Note: this type is marked as 'beforefieldinit'.
		static DiscriminatedUnionConverter()
		{
			Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "DiscriminatedUnionConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr);
			DiscriminatedUnionConverter.NativeFieldInfoPtr_CasePropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "CasePropertyName");
			DiscriminatedUnionConverter.NativeFieldInfoPtr_FieldsPropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "FieldsPropertyName");
			DiscriminatedUnionConverter.NativeFieldInfoPtr_UnionCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "UnionCache");
			DiscriminatedUnionConverter.NativeFieldInfoPtr_UnionTypeLookupCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "UnionTypeLookupCache");
			DiscriminatedUnionConverter.NativeMethodInfoPtr_CreateUnionTypeLookup_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, 100665391);
			DiscriminatedUnionConverter.NativeMethodInfoPtr_CreateUnion_Private_Static_Union_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, 100665392);
			DiscriminatedUnionConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, 100665393);
			DiscriminatedUnionConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, 100665394);
			DiscriminatedUnionConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, 100665395);
			DiscriminatedUnionConverter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, 100665396);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00055640 File Offset: 0x00053840
		public DiscriminatedUnionConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x00056864 File Offset: 0x00054A64
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x00056884 File Offset: 0x00054A84
		public unsafe static string CasePropertyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_CasePropertyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_CasePropertyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0005689C File Offset: 0x00054A9C
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x000568BC File Offset: 0x00054ABC
		public unsafe static string FieldsPropertyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_FieldsPropertyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_FieldsPropertyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x000568D4 File Offset: 0x00054AD4
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x000568FF File Offset: 0x00054AFF
		public unsafe static ThreadSafeStore<Type, DiscriminatedUnionConverter.Union> UnionCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_UnionCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<Type, DiscriminatedUnionConverter.Union>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_UnionCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00056914 File Offset: 0x00054B14
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x0005693F File Offset: 0x00054B3F
		public unsafe static ThreadSafeStore<Type, Type> UnionTypeLookupCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_UnionTypeLookupCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<Type, Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscriminatedUnionConverter.NativeFieldInfoPtr_UnionTypeLookupCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BBA RID: 3002
		private static readonly IntPtr NativeFieldInfoPtr_CasePropertyName;

		// Token: 0x04000BBB RID: 3003
		private static readonly IntPtr NativeFieldInfoPtr_FieldsPropertyName;

		// Token: 0x04000BBC RID: 3004
		private static readonly IntPtr NativeFieldInfoPtr_UnionCache;

		// Token: 0x04000BBD RID: 3005
		private static readonly IntPtr NativeFieldInfoPtr_UnionTypeLookupCache;

		// Token: 0x04000BBE RID: 3006
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnionTypeLookup_Private_Static_Type_Type_0;

		// Token: 0x04000BBF RID: 3007
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnion_Private_Static_Union_Type_0;

		// Token: 0x04000BC0 RID: 3008
		private static readonly IntPtr NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0;

		// Token: 0x04000BC1 RID: 3009
		private static readonly IntPtr NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0;

		// Token: 0x04000BC2 RID: 3010
		private static readonly IntPtr NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0;

		// Token: 0x04000BC3 RID: 3011
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000128 RID: 296
		public class Union : Object
		{
			// Token: 0x06000F3A RID: 3898 RVA: 0x00056954 File Offset: 0x00054B54
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Union(FSharpFunction tagReader, List<DiscriminatedUnionConverter.UnionCase> cases)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscriminatedUnionConverter.Union>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tagReader);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.Union.NativeMethodInfoPtr__ctor_Public_Void_FSharpFunction_List_1_UnionCase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F3B RID: 3899 RVA: 0x000569D0 File Offset: 0x00054BD0
			// Note: this type is marked as 'beforefieldinit'.
			static Union()
			{
				Il2CppClassPointerStore<DiscriminatedUnionConverter.Union>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "Union");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscriminatedUnionConverter.Union>.NativeClassPtr);
				DiscriminatedUnionConverter.Union.NativeFieldInfoPtr_TagReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.Union>.NativeClassPtr, "TagReader");
				DiscriminatedUnionConverter.Union.NativeFieldInfoPtr_Cases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.Union>.NativeClassPtr, "Cases");
				DiscriminatedUnionConverter.Union.NativeMethodInfoPtr__ctor_Public_Void_FSharpFunction_List_1_UnionCase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter.Union>.NativeClassPtr, 100665398);
			}

			// Token: 0x06000F3C RID: 3900 RVA: 0x00002B3B File Offset: 0x00000D3B
			public Union(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00056A38 File Offset: 0x00054C38
			// (set) Token: 0x06000F3E RID: 3902 RVA: 0x00056A6C File Offset: 0x00054C6C
			public unsafe FSharpFunction TagReader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.Union.NativeFieldInfoPtr_TagReader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FSharpFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.Union.NativeFieldInfoPtr_TagReader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06000F3F RID: 3903 RVA: 0x00056A94 File Offset: 0x00054C94
			// (set) Token: 0x06000F40 RID: 3904 RVA: 0x00056AC8 File Offset: 0x00054CC8
			public unsafe List<DiscriminatedUnionConverter.UnionCase> Cases
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.Union.NativeFieldInfoPtr_Cases);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DiscriminatedUnionConverter.UnionCase>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.Union.NativeFieldInfoPtr_Cases), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BC4 RID: 3012
			private static readonly IntPtr NativeFieldInfoPtr_TagReader;

			// Token: 0x04000BC5 RID: 3013
			private static readonly IntPtr NativeFieldInfoPtr_Cases;

			// Token: 0x04000BC6 RID: 3014
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FSharpFunction_List_1_UnionCase_0;
		}

		// Token: 0x02000129 RID: 297
		public class UnionCase : Object
		{
			// Token: 0x06000F41 RID: 3905 RVA: 0x00056AF0 File Offset: 0x00054CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898689, XrefRangeEnd = 898694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnionCase(int tag, string name, Il2CppReferenceArray<PropertyInfo> fields, FSharpFunction fieldReader, FSharpFunction constructor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref tag;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fields);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fieldReader);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(constructor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.UnionCase.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Il2CppReferenceArray_1_PropertyInfo_FSharpFunction_FSharpFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F42 RID: 3906 RVA: 0x00056BB0 File Offset: 0x00054DB0
			// Note: this type is marked as 'beforefieldinit'.
			static UnionCase()
			{
				Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "UnionCase");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr);
				DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr, "Tag");
				DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr, "Name");
				DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr, "Fields");
				DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_FieldReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr, "FieldReader");
				DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Constructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr, "Constructor");
				DiscriminatedUnionConverter.UnionCase.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Il2CppReferenceArray_1_PropertyInfo_FSharpFunction_FSharpFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter.UnionCase>.NativeClassPtr, 100665399);
			}

			// Token: 0x06000F43 RID: 3907 RVA: 0x00002B3B File Offset: 0x00000D3B
			public UnionCase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06000F44 RID: 3908 RVA: 0x00056C54 File Offset: 0x00054E54
			// (set) Token: 0x06000F45 RID: 3909 RVA: 0x00056C7C File Offset: 0x00054E7C
			public unsafe int Tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Tag);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Tag)) = value;
				}
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06000F46 RID: 3910 RVA: 0x00056CA0 File Offset: 0x00054EA0
			// (set) Token: 0x06000F47 RID: 3911 RVA: 0x00056CC9 File Offset: 0x00054EC9
			public unsafe string Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170003F0 RID: 1008
			// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00056CF0 File Offset: 0x00054EF0
			// (set) Token: 0x06000F49 RID: 3913 RVA: 0x00056D24 File Offset: 0x00054F24
			public unsafe Il2CppReferenceArray<PropertyInfo> Fields
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Fields);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PropertyInfo>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Fields), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F1 RID: 1009
			// (get) Token: 0x06000F4A RID: 3914 RVA: 0x00056D4C File Offset: 0x00054F4C
			// (set) Token: 0x06000F4B RID: 3915 RVA: 0x00056D80 File Offset: 0x00054F80
			public unsafe FSharpFunction FieldReader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_FieldReader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FSharpFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_FieldReader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x06000F4C RID: 3916 RVA: 0x00056DA8 File Offset: 0x00054FA8
			// (set) Token: 0x06000F4D RID: 3917 RVA: 0x00056DDC File Offset: 0x00054FDC
			public unsafe FSharpFunction Constructor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Constructor);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FSharpFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.UnionCase.NativeFieldInfoPtr_Constructor), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BC7 RID: 3015
			private static readonly IntPtr NativeFieldInfoPtr_Tag;

			// Token: 0x04000BC8 RID: 3016
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x04000BC9 RID: 3017
			private static readonly IntPtr NativeFieldInfoPtr_Fields;

			// Token: 0x04000BCA RID: 3018
			private static readonly IntPtr NativeFieldInfoPtr_FieldReader;

			// Token: 0x04000BCB RID: 3019
			private static readonly IntPtr NativeFieldInfoPtr_Constructor;

			// Token: 0x04000BCC RID: 3020
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Il2CppReferenceArray_1_PropertyInfo_FSharpFunction_FSharpFunction_0;
		}

		// Token: 0x0200012A RID: 298
		[ObfuscatedName("Newtonsoft.Json.Converters.DiscriminatedUnionConverter/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIntaUnique : Object
		{
			// Token: 0x06000F4E RID: 3918 RVA: 0x00056E04 File Offset: 0x00055004
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIntaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F4F RID: 3919 RVA: 0x00056E50 File Offset: 0x00055050
			[CallerCount(0)]
			public unsafe bool _WriteJson_b__0(DiscriminatedUnionConverter.UnionCase c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeMethodInfoPtr__WriteJson_b__0_Internal_Boolean_UnionCase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F50 RID: 3920 RVA: 0x00056EB8 File Offset: 0x000550B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIntaUnique()
			{
				Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique>.NativeClassPtr);
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique>.NativeClassPtr, "tag");
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique>.NativeClassPtr, 100665400);
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeMethodInfoPtr__WriteJson_b__0_Internal_Boolean_UnionCase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique>.NativeClassPtr, 100665401);
			}

			// Token: 0x06000F51 RID: 3921 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedIntaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003F3 RID: 1011
			// (get) Token: 0x06000F52 RID: 3922 RVA: 0x00056F20 File Offset: 0x00055120
			// (set) Token: 0x06000F53 RID: 3923 RVA: 0x00056F48 File Offset: 0x00055148
			public unsafe int tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeFieldInfoPtr_tag);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedIntaUnique.NativeFieldInfoPtr_tag)) = value;
				}
			}

			// Token: 0x04000BCD RID: 3021
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x04000BCE RID: 3022
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000BCF RID: 3023
			private static readonly IntPtr NativeMethodInfoPtr__WriteJson_b__0_Internal_Boolean_UnionCase_0;
		}

		// Token: 0x0200012B RID: 299
		[ObfuscatedName("Newtonsoft.Json.Converters.DiscriminatedUnionConverter/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique : Object
		{
			// Token: 0x06000F54 RID: 3924 RVA: 0x00056F6C File Offset: 0x0005516C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F55 RID: 3925 RVA: 0x00056FB8 File Offset: 0x000551B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898694, XrefRangeEnd = 898696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ReadJson_b__0(DiscriminatedUnionConverter.UnionCase c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeMethodInfoPtr__ReadJson_b__0_Internal_Boolean_UnionCase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F56 RID: 3926 RVA: 0x00057020 File Offset: 0x00055220
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique()
			{
				Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DiscriminatedUnionConverter>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr);
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeFieldInfoPtr_caseName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr, "caseName");
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr, "<>9__0");
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr, 100665402);
				DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeMethodInfoPtr__ReadJson_b__0_Internal_Boolean_UnionCase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique>.NativeClassPtr, 100665403);
			}

			// Token: 0x06000F57 RID: 3927 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003F4 RID: 1012
			// (get) Token: 0x06000F58 RID: 3928 RVA: 0x0005709C File Offset: 0x0005529C
			// (set) Token: 0x06000F59 RID: 3929 RVA: 0x000570C5 File Offset: 0x000552C5
			public unsafe string caseName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeFieldInfoPtr_caseName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeFieldInfoPtr_caseName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170003F5 RID: 1013
			// (get) Token: 0x06000F5A RID: 3930 RVA: 0x000570EC File Offset: 0x000552EC
			// (set) Token: 0x06000F5B RID: 3931 RVA: 0x00057120 File Offset: 0x00055320
			public unsafe Func<DiscriminatedUnionConverter.UnionCase, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DiscriminatedUnionConverter.UnionCase, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscriminatedUnionConverter.ObjectCompilerGeneratedNPrivateSealedStcaFu2UnBoUnique.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BD0 RID: 3024
			private static readonly IntPtr NativeFieldInfoPtr_caseName;

			// Token: 0x04000BD1 RID: 3025
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x04000BD2 RID: 3026
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000BD3 RID: 3027
			private static readonly IntPtr NativeMethodInfoPtr__ReadJson_b__0_Internal_Boolean_UnionCase_0;
		}
	}
}
