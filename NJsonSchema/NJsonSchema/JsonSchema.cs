using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Collections.Specialized;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;
using Namotion.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NJsonSchema.Collections;
using NJsonSchema.Generation;
using NJsonSchema.Infrastructure;
using NJsonSchema.References;

namespace NJsonSchema
{
	// Token: 0x02000014 RID: 20
	public class JsonSchema : JsonReferenceBase<JsonSchema>
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00003E14 File Offset: 0x00002014
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1071302, RefRangeEnd = 1071311, XrefRangeStart = 1071288, XrefRangeEnd = 1071302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003E60 File Offset: 0x00002060
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1071315, RefRangeEnd = 1071316, XrefRangeStart = 1071311, XrefRangeEnd = 1071315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSchema CreateAnySchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_CreateAnySchema_Public_Static_JsonSchema_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003EA8 File Offset: 0x000020A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071316, XrefRangeEnd = 1071326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSchema FromType<TType>(JsonSchemaGeneratorSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.MethodInfoStoreGeneric_FromType_Public_Static_JsonSchema_JsonSchemaGeneratorSettings_0<TType>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003F08 File Offset: 0x00002108
		public unsafe JsonSchema InheritedSchema
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1071376, RefRangeEnd = 1071378, XrefRangeStart = 1071326, XrefRangeEnd = 1071376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_InheritedSchema_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003F60 File Offset: 0x00002160
		public unsafe OpenApiDiscriminator ResponsibleDiscriminatorObject
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1071380, RefRangeEnd = 1071383, XrefRangeStart = 1071378, XrefRangeEnd = 1071380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_ResponsibleDiscriminatorObject_Public_get_OpenApiDiscriminator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OpenApiDiscriminator>(intPtr3) : null;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003FB8 File Offset: 0x000021B8
		public unsafe bool HasActualProperties
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1071395, RefRangeEnd = 1071397, XrefRangeStart = 1071383, XrefRangeEnd = 1071395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_HasActualProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00004008 File Offset: 0x00002208
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00004054 File Offset: 0x00002254
		public unsafe string SchemaVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_SchemaVersion_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_SchemaVersion_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000040B0 File Offset: 0x000022B0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000040FC File Offset: 0x000022FC
		public unsafe string Title
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Title_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Title_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00004158 File Offset: 0x00002358
		public unsafe bool HasTypeNameTitle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071397, XrefRangeEnd = 1071400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_HasTypeNameTitle_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000041A8 File Offset: 0x000023A8
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00004200 File Offset: 0x00002400
		public unsafe virtual string Description
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_get_Description_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_set_Description_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00004264 File Offset: 0x00002464
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000042B4 File Offset: 0x000024B4
		public unsafe JsonObjectType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1071414, RefRangeEnd = 1071418, XrefRangeStart = 1071400, XrefRangeEnd = 1071414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Type_Public_set_Void_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00004308 File Offset: 0x00002508
		public unsafe JsonSchema ParentSchema
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1071419, RefRangeEnd = 1071426, XrefRangeStart = 1071418, XrefRangeEnd = 1071419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_ParentSchema_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004360 File Offset: 0x00002560
		// (set) Token: 0x06000074 RID: 116 RVA: 0x000043C4 File Offset: 0x000025C4
		public unsafe virtual Object Parent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_get_Parent_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_set_Parent_Public_Virtual_New_set_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00004428 File Offset: 0x00002628
		public unsafe string Format
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Format_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00004484 File Offset: 0x00002684
		public unsafe Object Default
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Default_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000044E0 File Offset: 0x000026E0
		// (set) Token: 0x06000078 RID: 120 RVA: 0x0000452C File Offset: 0x0000272C
		public unsafe Nullable<Decimal> MultipleOf
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_MultipleOf_Public_get_Nullable_1_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<Decimal>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MultipleOf_Public_set_Void_Nullable_1_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (set) Token: 0x06000079 RID: 121 RVA: 0x0000458C File Offset: 0x0000278C
		public unsafe Nullable<Decimal> Maximum
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Maximum_Public_set_Void_Nullable_1_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000045EC File Offset: 0x000027EC
		public unsafe Nullable<Decimal> Minimum
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Minimum_Public_set_Void_Nullable_1_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000464C File Offset: 0x0000284C
		public unsafe Nullable<int> MaxLength
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MaxLength_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000046AC File Offset: 0x000028AC
		public unsafe Nullable<int> MinLength
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MinLength_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (set) Token: 0x0600007D RID: 125 RVA: 0x0000470C File Offset: 0x0000290C
		public unsafe string Pattern
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Pattern_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00004768 File Offset: 0x00002968
		public unsafe int MaxItems
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MaxItems_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000047BC File Offset: 0x000029BC
		public unsafe int MinItems
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624158, RefRangeEnd = 624159, XrefRangeStart = 624158, XrefRangeEnd = 624159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MinItems_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00004810 File Offset: 0x00002A10
		public unsafe int MaxProperties
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MaxProperties_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00004864 File Offset: 0x00002A64
		public unsafe int MinProperties
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_MinProperties_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000048B8 File Offset: 0x00002AB8
		public unsafe bool IsDeprecated
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_IsDeprecated_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000490C File Offset: 0x00002B0C
		public unsafe string DeprecatedMessage
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_DeprecatedMessage_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00004968 File Offset: 0x00002B68
		public unsafe bool IsAbstract
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_IsAbstract_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000049BC File Offset: 0x00002BBC
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00004A08 File Offset: 0x00002C08
		public unsafe Nullable<bool> IsNullableRaw
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_IsNullableRaw_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_IsNullableRaw_Public_set_Void_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004A68 File Offset: 0x00002C68
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00004AC0 File Offset: 0x00002CC0
		public unsafe Object Example
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Example_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Example_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004B1C File Offset: 0x00002D1C
		public unsafe bool IsFlagEnumerable
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_IsFlagEnumerable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004B70 File Offset: 0x00002D70
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004BC8 File Offset: 0x00002DC8
		public unsafe ICollection<Object> Enumeration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Enumeration_Public_get_ICollection_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071426, XrefRangeEnd = 1071427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Enumeration_Internal_set_Void_ICollection_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004C24 File Offset: 0x00002E24
		public unsafe bool IsEnumeration
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1071430, RefRangeEnd = 1071433, XrefRangeStart = 1071427, XrefRangeEnd = 1071430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_IsEnumeration_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004C74 File Offset: 0x00002E74
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00004CCC File Offset: 0x00002ECC
		public unsafe ICollection<string> RequiredProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_RequiredProperties_Public_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_RequiredProperties_Internal_set_Void_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00004D28 File Offset: 0x00002F28
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004D80 File Offset: 0x00002F80
		public unsafe JsonSchema DictionaryKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_DictionaryKey_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1071434, RefRangeEnd = 1071435, XrefRangeStart = 1071433, XrefRangeEnd = 1071434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_DictionaryKey_Public_set_Void_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004DDC File Offset: 0x00002FDC
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004E34 File Offset: 0x00003034
		public unsafe IDictionary<string, JsonSchemaProperty> Properties
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_2_String_JsonSchemaProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, JsonSchemaProperty>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071435, XrefRangeEnd = 1071449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Properties_Internal_set_Void_IDictionary_2_String_JsonSchemaProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004E90 File Offset: 0x00003090
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004EE8 File Offset: 0x000030E8
		public unsafe JsonXmlObject Xml
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Xml_Public_get_JsonXmlObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonXmlObject>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071449, XrefRangeEnd = 1071451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Xml_Public_set_Void_JsonXmlObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004F44 File Offset: 0x00003144
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004F9C File Offset: 0x0000319C
		public unsafe IDictionary<string, JsonSchemaProperty> PatternProperties
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_PatternProperties_Public_get_IDictionary_2_String_JsonSchemaProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, JsonSchemaProperty>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071451, XrefRangeEnd = 1071461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_PatternProperties_Internal_set_Void_IDictionary_2_String_JsonSchemaProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004FF8 File Offset: 0x000031F8
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00005050 File Offset: 0x00003250
		public unsafe JsonSchema Item
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Item_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1071465, RefRangeEnd = 1071470, XrefRangeStart = 1071461, XrefRangeEnd = 1071465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Item_Public_set_Void_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000050AC File Offset: 0x000032AC
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00005104 File Offset: 0x00003304
		public unsafe ICollection<JsonSchema> Items
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Items_Public_get_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<JsonSchema>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071470, XrefRangeEnd = 1071479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Items_Internal_set_Void_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00005160 File Offset: 0x00003360
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000051B8 File Offset: 0x000033B8
		public unsafe JsonSchema Not
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Not_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071479, XrefRangeEnd = 1071480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Not_Public_set_Void_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00005214 File Offset: 0x00003414
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000526C File Offset: 0x0000346C
		public unsafe IDictionary<string, JsonSchema> Definitions
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Definitions_Public_get_IDictionary_2_String_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, JsonSchema>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071480, XrefRangeEnd = 1071490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Definitions_Internal_set_Void_IDictionary_2_String_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000052C8 File Offset: 0x000034C8
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00005320 File Offset: 0x00003520
		public unsafe ICollection<JsonSchema> AllOf
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_AllOf_Public_get_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<JsonSchema>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071490, XrefRangeEnd = 1071498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_AllOf_Internal_set_Void_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000537C File Offset: 0x0000357C
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000053D4 File Offset: 0x000035D4
		public unsafe ICollection<JsonSchema> AnyOf
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_AnyOf_Public_get_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<JsonSchema>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071498, XrefRangeEnd = 1071506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_AnyOf_Internal_set_Void_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005430 File Offset: 0x00003630
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00005488 File Offset: 0x00003688
		public unsafe ICollection<JsonSchema> OneOf
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_OneOf_Public_get_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<JsonSchema>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071506, XrefRangeEnd = 1071514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_OneOf_Internal_set_Void_ICollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000054E4 File Offset: 0x000036E4
		public unsafe bool AllowAdditionalItems
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071514, XrefRangeEnd = 1071515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_AllowAdditionalItems_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00005538 File Offset: 0x00003738
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00005590 File Offset: 0x00003790
		public unsafe JsonSchema AdditionalItemsSchema
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_AdditionalItemsSchema_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1071516, RefRangeEnd = 1071517, XrefRangeStart = 1071515, XrefRangeEnd = 1071516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_AdditionalItemsSchema_Public_set_Void_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000055EC File Offset: 0x000037EC
		public unsafe bool AllowAdditionalProperties
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1071518, RefRangeEnd = 1071522, XrefRangeStart = 1071517, XrefRangeEnd = 1071518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_AllowAdditionalProperties_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005640 File Offset: 0x00003840
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005698 File Offset: 0x00003898
		public unsafe JsonSchema AdditionalPropertiesSchema
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_AdditionalPropertiesSchema_Public_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1071523, RefRangeEnd = 1071525, XrefRangeStart = 1071522, XrefRangeEnd = 1071523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_AdditionalPropertiesSchema_Public_set_Void_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000056F4 File Offset: 0x000038F4
		public unsafe bool IsArray
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071525, XrefRangeEnd = 1071526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_IsArray_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00005744 File Offset: 0x00003944
		public unsafe bool IsDictionary
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1071528, RefRangeEnd = 1071530, XrefRangeStart = 1071526, XrefRangeEnd = 1071528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_IsDictionary_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005794 File Offset: 0x00003994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071530, XrefRangeEnd = 1071551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsNullable(SchemaType schemaType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref schemaType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_IsNullable_Public_Virtual_New_Boolean_SchemaType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005804 File Offset: 0x00003A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071551, XrefRangeEnd = 1071563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToJson()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_ToJson_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005850 File Offset: 0x00003A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071563, XrefRangeEnd = 1071575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToJson(Formatting formatting)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref formatting;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_ToJson_Public_String_Formatting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000058B0 File Offset: 0x00003AB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1071697, RefRangeEnd = 1071699, XrefRangeStart = 1071575, XrefRangeEnd = 1071697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000058F4 File Offset: 0x00003AF4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1071702, RefRangeEnd = 1071710, XrefRangeStart = 1071699, XrefRangeEnd = 1071702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObservableCollection<T> ToObservableCollection<T>(ICollection<T> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.MethodInfoStoreGeneric_ToObservableCollection_Private_Static_ObservableCollection_1_T_ICollection_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableCollection<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005954 File Offset: 0x00003B54
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1071713, RefRangeEnd = 1071719, XrefRangeStart = 1071710, XrefRangeEnd = 1071713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObservableDictionary<string, T> ToObservableDictionary<T>(IDictionary<string, T> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.MethodInfoStoreGeneric_ToObservableDictionary_Private_Static_ObservableDictionary_2_String_T_IDictionary_2_String_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableDictionary<string, T>>(intPtr3) : null;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000059B4 File Offset: 0x00003BB4
		public unsafe virtual JsonSchema ActualSchema
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071719, XrefRangeEnd = 1071720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_get_ActualSchema_Public_Virtual_New_get_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00005A18 File Offset: 0x00003C18
		public unsafe virtual JsonSchema ActualTypeSchema
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071720, XrefRangeEnd = 1071760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_get_ActualTypeSchema_Public_Virtual_New_get_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005A7C File Offset: 0x00003C7C
		public unsafe bool HasReference
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1071763, RefRangeEnd = 1071764, XrefRangeStart = 1071760, XrefRangeEnd = 1071763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_HasReference_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005ACC File Offset: 0x00003CCC
		public unsafe bool HasAllOfSchemaReference
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1071796, RefRangeEnd = 1071807, XrefRangeStart = 1071764, XrefRangeEnd = 1071796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_HasAllOfSchemaReference_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005B1C File Offset: 0x00003D1C
		public unsafe bool HasOneOfSchemaReference
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1071839, RefRangeEnd = 1071850, XrefRangeStart = 1071807, XrefRangeEnd = 1071839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_HasOneOfSchemaReference_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00005B6C File Offset: 0x00003D6C
		public unsafe bool HasAnyOfSchemaReference
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1071882, RefRangeEnd = 1071893, XrefRangeStart = 1071850, XrefRangeEnd = 1071882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_HasAnyOfSchemaReference_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005BBC File Offset: 0x00003DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071893, XrefRangeEnd = 1071906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema GetActualSchema(List<JsonSchema> checkedSchemas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(checkedSchemas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_GetActualSchema_Private_JsonSchema_List_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005C2C File Offset: 0x00003E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071906, XrefRangeEnd = 1071926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema GetActualSchemaReferences(List<JsonSchema> checkedSchemas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(checkedSchemas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_GetActualSchemaReferences_Private_JsonSchema_List_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005C9C File Offset: 0x00003E9C
		public unsafe virtual IJsonReference NJsonSchema.References.IJsonReference.ActualObject
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585527, RefRangeEnd = 585528, XrefRangeStart = 585527, XrefRangeEnd = 585528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_NJsonSchema_References_IJsonReference_get_ActualObject_Private_Virtual_Final_New_get_IJsonReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00005CF4 File Offset: 0x00003EF4
		public unsafe virtual Object NJsonSchema.References.IJsonReference.PossibleRoot
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 859412, RefRangeEnd = 859413, XrefRangeStart = 859412, XrefRangeEnd = 859413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_NJsonSchema_References_IJsonReference_get_PossibleRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005D4C File Offset: 0x00003F4C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005DB0 File Offset: 0x00003FB0
		public unsafe override JsonSchema Reference
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071926, XrefRangeEnd = 1071927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_get_Reference_Public_Virtual_get_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071927, XrefRangeEnd = 1071931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchema.NativeMethodInfoPtr_set_Reference_Public_Virtual_set_Void_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005E14 File Offset: 0x00004014
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1072008, RefRangeEnd = 1072009, XrefRangeStart = 1071931, XrefRangeEnd = 1072008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyRenameAndIgnoreSerializerContractResolver CreateJsonSerializerContractResolver(SchemaType schemaType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref schemaType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_CreateJsonSerializerContractResolver_Public_Static_PropertyRenameAndIgnoreSerializerContractResolver_SchemaType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyRenameAndIgnoreSerializerContractResolver>(intPtr3) : null;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00005E70 File Offset: 0x00004070
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00005EC8 File Offset: 0x000040C8
		public unsafe virtual IDictionary<string, Object> ExtensionData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_ExtensionData_Public_Virtual_Final_New_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072009, XrefRangeEnd = 1072010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_ExtensionData_Public_Virtual_Final_New_set_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005F24 File Offset: 0x00004124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072010, XrefRangeEnd = 1072011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_OnDeserialized_Internal_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005F84 File Offset: 0x00004184
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005FD0 File Offset: 0x000041D0
		public unsafe string Discriminator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_Discriminator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072011, XrefRangeEnd = 1072020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_Discriminator_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000602C File Offset: 0x0000422C
		public unsafe OpenApiDiscriminator ActualDiscriminatorObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_ActualDiscriminatorObject_Public_get_OpenApiDiscriminator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OpenApiDiscriminator>(intPtr3) : null;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00006084 File Offset: 0x00004284
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x000060DC File Offset: 0x000042DC
		public unsafe OpenApiDiscriminator DiscriminatorObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_DiscriminatorObject_Public_get_OpenApiDiscriminator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OpenApiDiscriminator>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072020, XrefRangeEnd = 1072021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_DiscriminatorObject_Public_set_Void_OpenApiDiscriminator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00006138 File Offset: 0x00004338
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00006190 File Offset: 0x00004390
		public unsafe Object DiscriminatorRaw
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072021, XrefRangeEnd = 1072024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_DiscriminatorRaw_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072024, XrefRangeEnd = 1072039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_DiscriminatorRaw_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000061EC File Offset: 0x000043EC
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00006244 File Offset: 0x00004444
		public unsafe Collection<string> EnumerationNames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_get_EnumerationNames_Public_get_Collection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Collection<string>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_set_EnumerationNames_Public_set_Void_Collection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000062A0 File Offset: 0x000044A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072039, XrefRangeEnd = 1072053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetTypeRaw()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_ResetTypeRaw_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000062E4 File Offset: 0x000044E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072053, XrefRangeEnd = 1072060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterProperties(ObservableDictionary<string, JsonSchemaProperty> oldCollection, ObservableDictionary<string, JsonSchemaProperty> newCollection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldCollection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newCollection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_RegisterProperties_Private_Void_ObservableDictionary_2_String_JsonSchemaProperty_ObservableDictionary_2_String_JsonSchemaProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006358 File Offset: 0x00004558
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1072061, RefRangeEnd = 1072065, XrefRangeStart = 1072060, XrefRangeEnd = 1072061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSchemaDictionary<T>(ObservableDictionary<string, T> oldCollection, ObservableDictionary<string, T> newCollection) where T : JsonSchema
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldCollection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newCollection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.MethodInfoStoreGeneric_RegisterSchemaDictionary_Private_Void_ObservableDictionary_2_String_T_ObservableDictionary_2_String_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000063CC File Offset: 0x000045CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072065, XrefRangeEnd = 1072066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSchemaCollection(ObservableCollection<JsonSchema> oldCollection, ObservableCollection<JsonSchema> newCollection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldCollection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newCollection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_RegisterSchemaCollection_Private_Void_ObservableCollection_1_JsonSchema_ObservableCollection_1_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006440 File Offset: 0x00004640
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1072116, RefRangeEnd = 1072129, XrefRangeStart = 1072066, XrefRangeEnd = 1072116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeSchemaCollection(Object sender, NotifyCollectionChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr_InitializeSchemaCollection_Private_Void_Object_NotifyCollectionChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000064B4 File Offset: 0x000046B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072129, XrefRangeEnd = 1072135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _GetActualSchema_g__ThrowInvalidOperationException_265_0(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr__GetActualSchema_g__ThrowInvalidOperationException_265_0_Internal_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006500 File Offset: 0x00004700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072135, XrefRangeEnd = 1072158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object _ResetTypeRaw_b__319_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr__ResetTypeRaw_b__319_0_Private_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006558 File Offset: 0x00004758
		[CallerCount(0)]
		public unsafe bool _ResetTypeRaw_b__319_1(JsonObjectType v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.NativeMethodInfoPtr__ResetTypeRaw_b__319_1_Private_Boolean_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000065BC File Offset: 0x000047BC
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchema()
		{
			Il2CppClassPointerStore<JsonSchema>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "JsonSchema");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr);
			JsonSchema.NativeFieldInfoPtr_JsonSchemaPropertiesCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "JsonSchemaPropertiesCache");
			JsonSchema.NativeFieldInfoPtr_ContractResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "ContractResolver");
			JsonSchema.NativeFieldInfoPtr__properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_properties");
			JsonSchema.NativeFieldInfoPtr__patternProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_patternProperties");
			JsonSchema.NativeFieldInfoPtr__definitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_definitions");
			JsonSchema.NativeFieldInfoPtr__allOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_allOf");
			JsonSchema.NativeFieldInfoPtr__anyOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_anyOf");
			JsonSchema.NativeFieldInfoPtr__oneOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_oneOf");
			JsonSchema.NativeFieldInfoPtr__not = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_not");
			JsonSchema.NativeFieldInfoPtr__dictionaryKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_dictionaryKey");
			JsonSchema.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_type");
			JsonSchema.NativeFieldInfoPtr__item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_item");
			JsonSchema.NativeFieldInfoPtr__items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_items");
			JsonSchema.NativeFieldInfoPtr__allowAdditionalItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_allowAdditionalItems");
			JsonSchema.NativeFieldInfoPtr__additionalItemsSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_additionalItemsSchema");
			JsonSchema.NativeFieldInfoPtr__allowAdditionalProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_allowAdditionalProperties");
			JsonSchema.NativeFieldInfoPtr__additionalPropertiesSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_additionalPropertiesSchema");
			JsonSchema.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "version");
			JsonSchema.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<SchemaVersion>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Title>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Description>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Parent>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Format>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Object_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Default>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MultipleOf>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Maximum>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Minimum>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MaxLength>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MinLength>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_String_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Pattern>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MaxItems>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MinItems>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MaxProperties>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<MinProperties>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<IsDeprecated>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_String_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<DeprecatedMessage>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<IsAbstract>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<IsNullableRaw>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Object_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Example>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<IsFlagEnumerable>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_ICollection_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<Enumeration>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_ICollection_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<RequiredProperties>k__BackingField");
			JsonSchema.NativeFieldInfoPtr__xmlObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_xmlObject");
			JsonSchema.NativeFieldInfoPtr__jsonObjectTypeValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_jsonObjectTypeValues");
			JsonSchema.NativeFieldInfoPtr__initializeSchemaCollectionEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_initializeSchemaCollectionEventHandler");
			JsonSchema.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<ExtensionData>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_OpenApiDiscriminator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<DiscriminatorObject>k__BackingField");
			JsonSchema.NativeFieldInfoPtr_field_Private_Collection_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<EnumerationNames>k__BackingField");
			JsonSchema.NativeFieldInfoPtr__typeRaw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "_typeRaw");
			JsonSchema.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663342);
			JsonSchema.NativeMethodInfoPtr_CreateAnySchema_Public_Static_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663343);
			JsonSchema.NativeMethodInfoPtr_FromType_Public_Static_JsonSchema_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663344);
			JsonSchema.NativeMethodInfoPtr_get_InheritedSchema_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663345);
			JsonSchema.NativeMethodInfoPtr_get_ResponsibleDiscriminatorObject_Public_get_OpenApiDiscriminator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663346);
			JsonSchema.NativeMethodInfoPtr_get_HasActualProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663347);
			JsonSchema.NativeMethodInfoPtr_get_SchemaVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663348);
			JsonSchema.NativeMethodInfoPtr_set_SchemaVersion_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663349);
			JsonSchema.NativeMethodInfoPtr_get_Title_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663350);
			JsonSchema.NativeMethodInfoPtr_set_Title_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663351);
			JsonSchema.NativeMethodInfoPtr_get_HasTypeNameTitle_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663352);
			JsonSchema.NativeMethodInfoPtr_get_Description_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663353);
			JsonSchema.NativeMethodInfoPtr_set_Description_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663354);
			JsonSchema.NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663355);
			JsonSchema.NativeMethodInfoPtr_set_Type_Public_set_Void_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663356);
			JsonSchema.NativeMethodInfoPtr_get_ParentSchema_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663357);
			JsonSchema.NativeMethodInfoPtr_get_Parent_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663358);
			JsonSchema.NativeMethodInfoPtr_set_Parent_Public_Virtual_New_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663359);
			JsonSchema.NativeMethodInfoPtr_set_Format_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663360);
			JsonSchema.NativeMethodInfoPtr_set_Default_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663361);
			JsonSchema.NativeMethodInfoPtr_get_MultipleOf_Public_get_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663362);
			JsonSchema.NativeMethodInfoPtr_set_MultipleOf_Public_set_Void_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663363);
			JsonSchema.NativeMethodInfoPtr_set_Maximum_Public_set_Void_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663364);
			JsonSchema.NativeMethodInfoPtr_set_Minimum_Public_set_Void_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663365);
			JsonSchema.NativeMethodInfoPtr_set_MaxLength_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663366);
			JsonSchema.NativeMethodInfoPtr_set_MinLength_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663367);
			JsonSchema.NativeMethodInfoPtr_set_Pattern_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663368);
			JsonSchema.NativeMethodInfoPtr_set_MaxItems_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663369);
			JsonSchema.NativeMethodInfoPtr_set_MinItems_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663370);
			JsonSchema.NativeMethodInfoPtr_set_MaxProperties_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663371);
			JsonSchema.NativeMethodInfoPtr_set_MinProperties_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663372);
			JsonSchema.NativeMethodInfoPtr_set_IsDeprecated_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663373);
			JsonSchema.NativeMethodInfoPtr_set_DeprecatedMessage_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663374);
			JsonSchema.NativeMethodInfoPtr_set_IsAbstract_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663375);
			JsonSchema.NativeMethodInfoPtr_get_IsNullableRaw_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663376);
			JsonSchema.NativeMethodInfoPtr_set_IsNullableRaw_Public_set_Void_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663377);
			JsonSchema.NativeMethodInfoPtr_get_Example_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663378);
			JsonSchema.NativeMethodInfoPtr_set_Example_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663379);
			JsonSchema.NativeMethodInfoPtr_set_IsFlagEnumerable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663380);
			JsonSchema.NativeMethodInfoPtr_get_Enumeration_Public_get_ICollection_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663381);
			JsonSchema.NativeMethodInfoPtr_set_Enumeration_Internal_set_Void_ICollection_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663382);
			JsonSchema.NativeMethodInfoPtr_get_IsEnumeration_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663383);
			JsonSchema.NativeMethodInfoPtr_get_RequiredProperties_Public_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663384);
			JsonSchema.NativeMethodInfoPtr_set_RequiredProperties_Internal_set_Void_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663385);
			JsonSchema.NativeMethodInfoPtr_get_DictionaryKey_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663386);
			JsonSchema.NativeMethodInfoPtr_set_DictionaryKey_Public_set_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663387);
			JsonSchema.NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_2_String_JsonSchemaProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663388);
			JsonSchema.NativeMethodInfoPtr_set_Properties_Internal_set_Void_IDictionary_2_String_JsonSchemaProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663389);
			JsonSchema.NativeMethodInfoPtr_get_Xml_Public_get_JsonXmlObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663390);
			JsonSchema.NativeMethodInfoPtr_set_Xml_Public_set_Void_JsonXmlObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663391);
			JsonSchema.NativeMethodInfoPtr_get_PatternProperties_Public_get_IDictionary_2_String_JsonSchemaProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663392);
			JsonSchema.NativeMethodInfoPtr_set_PatternProperties_Internal_set_Void_IDictionary_2_String_JsonSchemaProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663393);
			JsonSchema.NativeMethodInfoPtr_get_Item_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663394);
			JsonSchema.NativeMethodInfoPtr_set_Item_Public_set_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663395);
			JsonSchema.NativeMethodInfoPtr_get_Items_Public_get_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663396);
			JsonSchema.NativeMethodInfoPtr_set_Items_Internal_set_Void_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663397);
			JsonSchema.NativeMethodInfoPtr_get_Not_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663398);
			JsonSchema.NativeMethodInfoPtr_set_Not_Public_set_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663399);
			JsonSchema.NativeMethodInfoPtr_get_Definitions_Public_get_IDictionary_2_String_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663400);
			JsonSchema.NativeMethodInfoPtr_set_Definitions_Internal_set_Void_IDictionary_2_String_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663401);
			JsonSchema.NativeMethodInfoPtr_get_AllOf_Public_get_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663402);
			JsonSchema.NativeMethodInfoPtr_set_AllOf_Internal_set_Void_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663403);
			JsonSchema.NativeMethodInfoPtr_get_AnyOf_Public_get_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663404);
			JsonSchema.NativeMethodInfoPtr_set_AnyOf_Internal_set_Void_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663405);
			JsonSchema.NativeMethodInfoPtr_get_OneOf_Public_get_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663406);
			JsonSchema.NativeMethodInfoPtr_set_OneOf_Internal_set_Void_ICollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663407);
			JsonSchema.NativeMethodInfoPtr_set_AllowAdditionalItems_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663408);
			JsonSchema.NativeMethodInfoPtr_get_AdditionalItemsSchema_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663409);
			JsonSchema.NativeMethodInfoPtr_set_AdditionalItemsSchema_Public_set_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663410);
			JsonSchema.NativeMethodInfoPtr_set_AllowAdditionalProperties_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663411);
			JsonSchema.NativeMethodInfoPtr_get_AdditionalPropertiesSchema_Public_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663412);
			JsonSchema.NativeMethodInfoPtr_set_AdditionalPropertiesSchema_Public_set_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663413);
			JsonSchema.NativeMethodInfoPtr_get_IsArray_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663414);
			JsonSchema.NativeMethodInfoPtr_get_IsDictionary_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663415);
			JsonSchema.NativeMethodInfoPtr_IsNullable_Public_Virtual_New_Boolean_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663416);
			JsonSchema.NativeMethodInfoPtr_ToJson_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663417);
			JsonSchema.NativeMethodInfoPtr_ToJson_Public_String_Formatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663418);
			JsonSchema.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663419);
			JsonSchema.NativeMethodInfoPtr_ToObservableCollection_Private_Static_ObservableCollection_1_T_ICollection_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663420);
			JsonSchema.NativeMethodInfoPtr_ToObservableDictionary_Private_Static_ObservableDictionary_2_String_T_IDictionary_2_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663421);
			JsonSchema.NativeMethodInfoPtr_get_ActualSchema_Public_Virtual_New_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663422);
			JsonSchema.NativeMethodInfoPtr_get_ActualTypeSchema_Public_Virtual_New_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663423);
			JsonSchema.NativeMethodInfoPtr_get_HasReference_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663424);
			JsonSchema.NativeMethodInfoPtr_get_HasAllOfSchemaReference_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663425);
			JsonSchema.NativeMethodInfoPtr_get_HasOneOfSchemaReference_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663426);
			JsonSchema.NativeMethodInfoPtr_get_HasAnyOfSchemaReference_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663427);
			JsonSchema.NativeMethodInfoPtr_GetActualSchema_Private_JsonSchema_List_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663428);
			JsonSchema.NativeMethodInfoPtr_GetActualSchemaReferences_Private_JsonSchema_List_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663429);
			JsonSchema.NativeMethodInfoPtr_NJsonSchema_References_IJsonReference_get_ActualObject_Private_Virtual_Final_New_get_IJsonReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663430);
			JsonSchema.NativeMethodInfoPtr_NJsonSchema_References_IJsonReference_get_PossibleRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663431);
			JsonSchema.NativeMethodInfoPtr_get_Reference_Public_Virtual_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663432);
			JsonSchema.NativeMethodInfoPtr_set_Reference_Public_Virtual_set_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663433);
			JsonSchema.NativeMethodInfoPtr_CreateJsonSerializerContractResolver_Public_Static_PropertyRenameAndIgnoreSerializerContractResolver_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663434);
			JsonSchema.NativeMethodInfoPtr_get_ExtensionData_Public_Virtual_Final_New_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663435);
			JsonSchema.NativeMethodInfoPtr_set_ExtensionData_Public_Virtual_Final_New_set_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663436);
			JsonSchema.NativeMethodInfoPtr_OnDeserialized_Internal_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663437);
			JsonSchema.NativeMethodInfoPtr_get_Discriminator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663438);
			JsonSchema.NativeMethodInfoPtr_set_Discriminator_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663439);
			JsonSchema.NativeMethodInfoPtr_get_ActualDiscriminatorObject_Public_get_OpenApiDiscriminator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663440);
			JsonSchema.NativeMethodInfoPtr_get_DiscriminatorObject_Public_get_OpenApiDiscriminator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663441);
			JsonSchema.NativeMethodInfoPtr_set_DiscriminatorObject_Public_set_Void_OpenApiDiscriminator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663442);
			JsonSchema.NativeMethodInfoPtr_get_DiscriminatorRaw_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663443);
			JsonSchema.NativeMethodInfoPtr_set_DiscriminatorRaw_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663444);
			JsonSchema.NativeMethodInfoPtr_get_EnumerationNames_Public_get_Collection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663445);
			JsonSchema.NativeMethodInfoPtr_set_EnumerationNames_Public_set_Void_Collection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663446);
			JsonSchema.NativeMethodInfoPtr_ResetTypeRaw_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663447);
			JsonSchema.NativeMethodInfoPtr_RegisterProperties_Private_Void_ObservableDictionary_2_String_JsonSchemaProperty_ObservableDictionary_2_String_JsonSchemaProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663448);
			JsonSchema.NativeMethodInfoPtr_RegisterSchemaDictionary_Private_Void_ObservableDictionary_2_String_T_ObservableDictionary_2_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663449);
			JsonSchema.NativeMethodInfoPtr_RegisterSchemaCollection_Private_Void_ObservableCollection_1_JsonSchema_ObservableCollection_1_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663450);
			JsonSchema.NativeMethodInfoPtr_InitializeSchemaCollection_Private_Void_Object_NotifyCollectionChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663451);
			JsonSchema.NativeMethodInfoPtr__GetActualSchema_g__ThrowInvalidOperationException_265_0_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663453);
			JsonSchema.NativeMethodInfoPtr__ResetTypeRaw_b__319_0_Private_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663454);
			JsonSchema.NativeMethodInfoPtr__ResetTypeRaw_b__319_1_Private_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, 100663455);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007294 File Offset: 0x00005494
		public JsonSchema(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000072A0 File Offset: 0x000054A0
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000072CB File Offset: 0x000054CB
		public unsafe static HashSet<string> JsonSchemaPropertiesCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSchema.NativeFieldInfoPtr_JsonSchemaPropertiesCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchema.NativeFieldInfoPtr_JsonSchemaPropertiesCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000072E0 File Offset: 0x000054E0
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000730B File Offset: 0x0000550B
		public unsafe static Lazy<PropertyRenameAndIgnoreSerializerContractResolver> ContractResolver
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSchema.NativeFieldInfoPtr_ContractResolver, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<PropertyRenameAndIgnoreSerializerContractResolver>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchema.NativeFieldInfoPtr_ContractResolver, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00007320 File Offset: 0x00005520
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00007354 File Offset: 0x00005554
		public unsafe ObservableDictionary<string, JsonSchemaProperty> _properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableDictionary<string, JsonSchemaProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000737C File Offset: 0x0000557C
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000073B0 File Offset: 0x000055B0
		public unsafe ObservableDictionary<string, JsonSchemaProperty> _patternProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__patternProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableDictionary<string, JsonSchemaProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__patternProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000073D8 File Offset: 0x000055D8
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000740C File Offset: 0x0000560C
		public unsafe ObservableDictionary<string, JsonSchema> _definitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__definitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableDictionary<string, JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__definitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00007434 File Offset: 0x00005634
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00007468 File Offset: 0x00005668
		public unsafe ObservableCollection<JsonSchema> _allOf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__allOf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__allOf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00007490 File Offset: 0x00005690
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000074C4 File Offset: 0x000056C4
		public unsafe ObservableCollection<JsonSchema> _anyOf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__anyOf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__anyOf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000074EC File Offset: 0x000056EC
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00007520 File Offset: 0x00005720
		public unsafe ObservableCollection<JsonSchema> _oneOf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__oneOf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__oneOf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00007548 File Offset: 0x00005748
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x0000757C File Offset: 0x0000577C
		public unsafe JsonSchema _not
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__not);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__not), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000075A4 File Offset: 0x000057A4
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x000075D8 File Offset: 0x000057D8
		public unsafe JsonSchema _dictionaryKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__dictionaryKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__dictionaryKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00007600 File Offset: 0x00005800
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00007628 File Offset: 0x00005828
		public unsafe JsonObjectType _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000764C File Offset: 0x0000584C
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00007680 File Offset: 0x00005880
		public unsafe JsonSchema _item
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__item);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__item), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000076A8 File Offset: 0x000058A8
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000076DC File Offset: 0x000058DC
		public unsafe ObservableCollection<JsonSchema> _items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00007704 File Offset: 0x00005904
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x0000772C File Offset: 0x0000592C
		public unsafe bool _allowAdditionalItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__allowAdditionalItems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__allowAdditionalItems)) = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00007750 File Offset: 0x00005950
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00007784 File Offset: 0x00005984
		public unsafe JsonSchema _additionalItemsSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__additionalItemsSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__additionalItemsSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000077AC File Offset: 0x000059AC
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x000077D4 File Offset: 0x000059D4
		public unsafe bool _allowAdditionalProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__allowAdditionalProperties);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__allowAdditionalProperties)) = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000077F8 File Offset: 0x000059F8
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x0000782C File Offset: 0x00005A2C
		public unsafe JsonSchema _additionalPropertiesSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__additionalPropertiesSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__additionalPropertiesSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00007854 File Offset: 0x00005A54
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00007874 File Offset: 0x00005A74
		public unsafe static string version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSchema.NativeFieldInfoPtr_version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchema.NativeFieldInfoPtr_version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000788C File Offset: 0x00005A8C
		// (set) Token: 0x060000FB RID: 251 RVA: 0x000078B5 File Offset: 0x00005AB5
		public new unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000078DC File Offset: 0x00005ADC
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00007905 File Offset: 0x00005B05
		public new unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000792C File Offset: 0x00005B2C
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00007955 File Offset: 0x00005B55
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000797C File Offset: 0x00005B7C
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000079B0 File Offset: 0x00005BB0
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000079D8 File Offset: 0x00005BD8
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00007A01 File Offset: 0x00005C01
		public unsafe string field_Private_String_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00007A28 File Offset: 0x00005C28
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00007A5C File Offset: 0x00005C5C
		public unsafe Object field_Private_Object_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Object_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Object_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00007A84 File Offset: 0x00005C84
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00007AB8 File Offset: 0x00005CB8
		public unsafe Nullable<Decimal> field_Private_Nullable_1_Decimal_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Decimal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00007AE0 File Offset: 0x00005CE0
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00007B14 File Offset: 0x00005D14
		public unsafe Nullable<Decimal> field_Private_Nullable_1_Decimal_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Decimal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00007B3C File Offset: 0x00005D3C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00007B70 File Offset: 0x00005D70
		public unsafe Nullable<Decimal> field_Private_Nullable_1_Decimal_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Decimal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00007B98 File Offset: 0x00005D98
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00007BCC File Offset: 0x00005DCC
		public unsafe Nullable<int> field_Private_Nullable_1_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00007BF4 File Offset: 0x00005DF4
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00007C28 File Offset: 0x00005E28
		public unsafe Nullable<int> field_Private_Nullable_1_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00007C50 File Offset: 0x00005E50
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00007C79 File Offset: 0x00005E79
		public unsafe string field_Private_String_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_4);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_4), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00007CA0 File Offset: 0x00005EA0
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00007CC8 File Offset: 0x00005EC8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00007CEC File Offset: 0x00005EEC
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00007D14 File Offset: 0x00005F14
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00007D38 File Offset: 0x00005F38
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00007D60 File Offset: 0x00005F60
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00007D84 File Offset: 0x00005F84
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00007DAC File Offset: 0x00005FAC
		public unsafe int field_Private_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007DD0 File Offset: 0x00005FD0
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00007E1C File Offset: 0x0000601C
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00007E45 File Offset: 0x00006045
		public unsafe string field_Private_String_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_5);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_String_5), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00007E6C File Offset: 0x0000606C
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00007E94 File Offset: 0x00006094
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00007EB8 File Offset: 0x000060B8
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00007EEC File Offset: 0x000060EC
		public unsafe Nullable<bool> field_Private_Nullable_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007F14 File Offset: 0x00006114
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00007F48 File Offset: 0x00006148
		public unsafe Object field_Private_Object_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Object_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Object_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00007F70 File Offset: 0x00006170
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00007F98 File Offset: 0x00006198
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00007FBC File Offset: 0x000061BC
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007FF0 File Offset: 0x000061F0
		public unsafe ICollection<Object> field_Private_ICollection_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_ICollection_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_ICollection_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00008018 File Offset: 0x00006218
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000804C File Offset: 0x0000624C
		public unsafe ICollection<string> field_Private_ICollection_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_ICollection_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_ICollection_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00008074 File Offset: 0x00006274
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000080A8 File Offset: 0x000062A8
		public unsafe JsonXmlObject _xmlObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__xmlObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonXmlObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__xmlObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000080D0 File Offset: 0x000062D0
		// (set) Token: 0x0600012D RID: 301 RVA: 0x000080FB File Offset: 0x000062FB
		public unsafe static Il2CppStructArray<JsonObjectType> _jsonObjectTypeValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSchema.NativeFieldInfoPtr__jsonObjectTypeValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JsonObjectType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchema.NativeFieldInfoPtr__jsonObjectTypeValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00008110 File Offset: 0x00006310
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00008144 File Offset: 0x00006344
		public unsafe NotifyCollectionChangedEventHandler _initializeSchemaCollectionEventHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__initializeSchemaCollectionEventHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotifyCollectionChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__initializeSchemaCollectionEventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000816C File Offset: 0x0000636C
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000081A0 File Offset: 0x000063A0
		public unsafe IDictionary<string, Object> field_Private_IDictionary_2_String_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000081C8 File Offset: 0x000063C8
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000081FC File Offset: 0x000063FC
		public unsafe OpenApiDiscriminator field_Private_OpenApiDiscriminator_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_OpenApiDiscriminator_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OpenApiDiscriminator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_OpenApiDiscriminator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00008224 File Offset: 0x00006424
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00008258 File Offset: 0x00006458
		public unsafe Collection<string> field_Private_Collection_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Collection_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr_field_Private_Collection_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00008280 File Offset: 0x00006480
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000082B4 File Offset: 0x000064B4
		public unsafe Lazy<Object> _typeRaw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__typeRaw);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.NativeFieldInfoPtr__typeRaw), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeFieldInfoPtr_JsonSchemaPropertiesCache;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeFieldInfoPtr_ContractResolver;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeFieldInfoPtr__properties;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr__patternProperties;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr__definitions;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeFieldInfoPtr__allOf;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeFieldInfoPtr__anyOf;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeFieldInfoPtr__oneOf;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr__not;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr__dictionaryKey;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr__item;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr__items;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr__allowAdditionalItems;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeFieldInfoPtr__additionalItemsSchema;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr__allowAdditionalProperties;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr__additionalPropertiesSchema;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_1;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_1;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Decimal_2;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_4;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_5;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_2;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICollection_1_Object_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICollection_1_String_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr__xmlObject;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr__jsonObjectTypeValues;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr__initializeSchemaCollectionEventHandler;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_OpenApiDiscriminator_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Collection_1_String_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr__typeRaw;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_CreateAnySchema_Public_Static_JsonSchema_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_FromType_Public_Static_JsonSchema_JsonSchemaGeneratorSettings_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_InheritedSchema_Public_get_JsonSchema_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_ResponsibleDiscriminatorObject_Public_get_OpenApiDiscriminator_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_get_HasActualProperties_Public_get_Boolean_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaVersion_Public_get_String_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaVersion_Public_set_Void_String_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_Title_Public_get_String_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_set_Title_Public_set_Void_String_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_HasTypeNameTitle_Public_get_Boolean_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_Virtual_New_get_String_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_set_Description_Public_Virtual_New_set_Void_String_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Public_set_Void_JsonObjectType_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentSchema_Public_get_JsonSchema_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_Virtual_New_get_Object_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_set_Parent_Public_Virtual_New_set_Void_Object_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_set_Format_Public_set_Void_String_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_set_Default_Public_set_Void_Object_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_get_MultipleOf_Public_get_Nullable_1_Decimal_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_set_MultipleOf_Public_set_Void_Nullable_1_Decimal_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_set_Maximum_Public_set_Void_Nullable_1_Decimal_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_set_Minimum_Public_set_Void_Nullable_1_Decimal_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxLength_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_set_MinLength_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_set_Pattern_Public_set_Void_String_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxItems_Public_set_Void_Int32_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_set_MinItems_Public_set_Void_Int32_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxProperties_Public_set_Void_Int32_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_set_MinProperties_Public_set_Void_Int32_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDeprecated_Public_set_Void_Boolean_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_set_DeprecatedMessage_Public_set_Void_String_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAbstract_Public_set_Void_Boolean_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullableRaw_Public_get_Nullable_1_Boolean_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNullableRaw_Public_set_Void_Nullable_1_Boolean_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_get_Example_Public_get_Object_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_set_Example_Public_set_Void_Object_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_set_IsFlagEnumerable_Public_set_Void_Boolean_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_get_Enumeration_Public_get_ICollection_1_Object_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_set_Enumeration_Internal_set_Void_ICollection_1_Object_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEnumeration_Public_get_Boolean_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiredProperties_Public_get_ICollection_1_String_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_set_RequiredProperties_Internal_set_Void_ICollection_1_String_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_get_DictionaryKey_Public_get_JsonSchema_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_set_DictionaryKey_Public_set_Void_JsonSchema_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_2_String_JsonSchemaProperty_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_set_Properties_Internal_set_Void_IDictionary_2_String_JsonSchemaProperty_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_get_Xml_Public_get_JsonXmlObject_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_set_Xml_Public_set_Void_JsonXmlObject_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_get_PatternProperties_Public_get_IDictionary_2_String_JsonSchemaProperty_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_set_PatternProperties_Internal_set_Void_IDictionary_2_String_JsonSchemaProperty_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_JsonSchema_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_JsonSchema_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_get_ICollection_1_JsonSchema_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_set_Items_Internal_set_Void_ICollection_1_JsonSchema_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_get_Not_Public_get_JsonSchema_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_set_Not_Public_set_Void_JsonSchema_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_get_Definitions_Public_get_IDictionary_2_String_JsonSchema_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_set_Definitions_Internal_set_Void_IDictionary_2_String_JsonSchema_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_get_AllOf_Public_get_ICollection_1_JsonSchema_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_set_AllOf_Internal_set_Void_ICollection_1_JsonSchema_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_get_AnyOf_Public_get_ICollection_1_JsonSchema_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_set_AnyOf_Internal_set_Void_ICollection_1_JsonSchema_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_get_OneOf_Public_get_ICollection_1_JsonSchema_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_set_OneOf_Internal_set_Void_ICollection_1_JsonSchema_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowAdditionalItems_Public_set_Void_Boolean_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_get_AdditionalItemsSchema_Public_get_JsonSchema_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_set_AdditionalItemsSchema_Public_set_Void_JsonSchema_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowAdditionalProperties_Public_set_Void_Boolean_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_get_AdditionalPropertiesSchema_Public_get_JsonSchema_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_set_AdditionalPropertiesSchema_Public_set_Void_JsonSchema_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_get_IsArray_Public_get_Boolean_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDictionary_Public_get_Boolean_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_IsNullable_Public_Virtual_New_Boolean_SchemaType_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_ToJson_Public_String_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_ToJson_Public_String_Formatting_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_ToObservableCollection_Private_Static_ObservableCollection_1_T_ICollection_1_T_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_ToObservableDictionary_Private_Static_ObservableDictionary_2_String_T_IDictionary_2_String_T_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_get_ActualSchema_Public_Virtual_New_get_JsonSchema_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_get_ActualTypeSchema_Public_Virtual_New_get_JsonSchema_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_get_HasReference_Public_get_Boolean_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_get_HasAllOfSchemaReference_Public_get_Boolean_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_get_HasOneOfSchemaReference_Public_get_Boolean_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_get_HasAnyOfSchemaReference_Public_get_Boolean_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_GetActualSchema_Private_JsonSchema_List_1_JsonSchema_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_GetActualSchemaReferences_Private_JsonSchema_List_1_JsonSchema_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_NJsonSchema_References_IJsonReference_get_ActualObject_Private_Virtual_Final_New_get_IJsonReference_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_NJsonSchema_References_IJsonReference_get_PossibleRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_get_Reference_Public_Virtual_get_JsonSchema_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_set_Reference_Public_Virtual_set_Void_JsonSchema_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_CreateJsonSerializerContractResolver_Public_Static_PropertyRenameAndIgnoreSerializerContractResolver_SchemaType_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtensionData_Public_Virtual_Final_New_get_IDictionary_2_String_Object_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtensionData_Public_Virtual_Final_New_set_Void_IDictionary_2_String_Object_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Internal_Void_StreamingContext_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_get_Discriminator_Public_get_String_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_set_Discriminator_Public_set_Void_String_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_get_ActualDiscriminatorObject_Public_get_OpenApiDiscriminator_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_get_DiscriminatorObject_Public_get_OpenApiDiscriminator_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_set_DiscriminatorObject_Public_set_Void_OpenApiDiscriminator_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_get_DiscriminatorRaw_Internal_get_Object_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_set_DiscriminatorRaw_Internal_set_Void_Object_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_get_EnumerationNames_Public_get_Collection_1_String_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_set_EnumerationNames_Public_set_Void_Collection_1_String_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_ResetTypeRaw_Private_Void_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_RegisterProperties_Private_Void_ObservableDictionary_2_String_JsonSchemaProperty_ObservableDictionary_2_String_JsonSchemaProperty_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSchemaDictionary_Private_Void_ObservableDictionary_2_String_T_ObservableDictionary_2_String_T_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSchemaCollection_Private_Void_ObservableCollection_1_JsonSchema_ObservableCollection_1_JsonSchema_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSchemaCollection_Private_Void_Object_NotifyCollectionChangedEventArgs_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr__GetActualSchema_g__ThrowInvalidOperationException_265_0_Internal_Static_Void_String_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr__ResetTypeRaw_b__319_0_Private_Object_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr__ResetTypeRaw_b__319_1_Private_Boolean_JsonObjectType_0;

		// Token: 0x02000015 RID: 21
		[ObfuscatedName("NJsonSchema.JsonSchema/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique : Object
		{
			// Token: 0x06000138 RID: 312 RVA: 0x000082DC File Offset: 0x000064DC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000139 RID: 313 RVA: 0x00008328 File Offset: 0x00006528
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071267, XrefRangeEnd = 1071270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_InheritedSchema_b__43_0(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_InheritedSchema_b__43_0_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013A RID: 314 RVA: 0x00008390 File Offset: 0x00006590
			[CallerCount(0)]
			public unsafe bool _get_InheritedSchema_b__43_1(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_InheritedSchema_b__43_1_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013B RID: 315 RVA: 0x000083F8 File Offset: 0x000065F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071270, XrefRangeEnd = 1071274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_ActualTypeSchema_b__256_0(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_ActualTypeSchema_b__256_0_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013C RID: 316 RVA: 0x00008460 File Offset: 0x00006660
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_ActualTypeSchema_b__256_1(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_ActualTypeSchema_b__256_1_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013D RID: 317 RVA: 0x000084C8 File Offset: 0x000066C8
			[CallerCount(0)]
			public unsafe bool _get_ActualTypeSchema_b__256_2(JsonSchema o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_ActualTypeSchema_b__256_2_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013E RID: 318 RVA: 0x00008530 File Offset: 0x00006730
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_HasAllOfSchemaReference_b__260_0(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_HasAllOfSchemaReference_b__260_0_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00008598 File Offset: 0x00006798
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_HasOneOfSchemaReference_b__262_0(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_HasOneOfSchemaReference_b__262_0_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000140 RID: 320 RVA: 0x00008600 File Offset: 0x00006800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_HasAnyOfSchemaReference_b__264_0(JsonSchema s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_HasAnyOfSchemaReference_b__264_0_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00008668 File Offset: 0x00006868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071274, XrefRangeEnd = 1071282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JValue _ResetTypeRaw_b__319_2(JsonObjectType f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref f;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__ResetTypeRaw_b__319_2_Internal_JValue_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<JValue>(intPtr3) : null;
				}
			}

			// Token: 0x06000142 RID: 322 RVA: 0x000086D0 File Offset: 0x000068D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071282, XrefRangeEnd = 1071283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __cctor_b__351_0(ContextualPropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr___cctor_b__351_0_Internal_String_ContextualPropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000143 RID: 323 RVA: 0x00008734 File Offset: 0x00006934
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071283, XrefRangeEnd = 1071287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PropertyRenameAndIgnoreSerializerContractResolver __cctor_b__351_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr___cctor_b__351_1_Internal_PropertyRenameAndIgnoreSerializerContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyRenameAndIgnoreSerializerContractResolver>(intPtr3) : null;
			}

			// Token: 0x06000144 RID: 324 RVA: 0x0000878C File Offset: 0x0000698C
			[CallerCount(0)]
			public unsafe bool __cctor_b__351_2(JsonObjectType v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref v;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr___cctor_b__351_2_Internal_Boolean_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000145 RID: 325 RVA: 0x000087F0 File Offset: 0x000069F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique()
			{
				Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__43_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__43_0");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__43_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__43_1");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__256_0");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__256_1");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__256_2");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__260_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__260_0");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__262_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__262_0");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__264_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__264_0");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__319_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, "<>9__319_2");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663457);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_InheritedSchema_b__43_0_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663458);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_InheritedSchema_b__43_1_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663459);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_ActualTypeSchema_b__256_0_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663460);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_ActualTypeSchema_b__256_1_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663461);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_ActualTypeSchema_b__256_2_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663462);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_HasAllOfSchemaReference_b__260_0_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663463);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_HasOneOfSchemaReference_b__262_0_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663464);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__get_HasAnyOfSchemaReference_b__264_0_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663465);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr__ResetTypeRaw_b__319_2_Internal_JValue_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663466);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr___cctor_b__351_0_Internal_String_ContextualPropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663467);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr___cctor_b__351_1_Internal_PropertyRenameAndIgnoreSerializerContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663468);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeMethodInfoPtr___cctor_b__351_2_Internal_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>.NativeClassPtr, 100663469);
			}

			// Token: 0x06000146 RID: 326 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000147 RID: 327 RVA: 0x000089E8 File Offset: 0x00006BE8
			// (set) Token: 0x06000148 RID: 328 RVA: 0x00008A13 File Offset: 0x00006C13
			public unsafe static JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00008A28 File Offset: 0x00006C28
			// (set) Token: 0x0600014A RID: 330 RVA: 0x00008A53 File Offset: 0x00006C53
			public unsafe static Func<JsonSchema, bool> __9__43_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__43_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__43_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x0600014B RID: 331 RVA: 0x00008A68 File Offset: 0x00006C68
			// (set) Token: 0x0600014C RID: 332 RVA: 0x00008A93 File Offset: 0x00006C93
			public unsafe static Func<JsonSchema, bool> __9__43_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__43_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__43_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600014D RID: 333 RVA: 0x00008AA8 File Offset: 0x00006CA8
			// (set) Token: 0x0600014E RID: 334 RVA: 0x00008AD3 File Offset: 0x00006CD3
			public unsafe static Func<JsonSchema, bool> __9__256_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x0600014F RID: 335 RVA: 0x00008AE8 File Offset: 0x00006CE8
			// (set) Token: 0x06000150 RID: 336 RVA: 0x00008B13 File Offset: 0x00006D13
			public unsafe static Func<JsonSchema, bool> __9__256_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000151 RID: 337 RVA: 0x00008B28 File Offset: 0x00006D28
			// (set) Token: 0x06000152 RID: 338 RVA: 0x00008B53 File Offset: 0x00006D53
			public unsafe static Func<JsonSchema, bool> __9__256_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__256_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000153 RID: 339 RVA: 0x00008B68 File Offset: 0x00006D68
			// (set) Token: 0x06000154 RID: 340 RVA: 0x00008B93 File Offset: 0x00006D93
			public unsafe static Func<JsonSchema, bool> __9__260_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__260_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__260_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x06000155 RID: 341 RVA: 0x00008BA8 File Offset: 0x00006DA8
			// (set) Token: 0x06000156 RID: 342 RVA: 0x00008BD3 File Offset: 0x00006DD3
			public unsafe static Func<JsonSchema, bool> __9__262_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__262_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__262_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x06000157 RID: 343 RVA: 0x00008BE8 File Offset: 0x00006DE8
			// (set) Token: 0x06000158 RID: 344 RVA: 0x00008C13 File Offset: 0x00006E13
			public unsafe static Func<JsonSchema, bool> __9__264_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__264_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSchema, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__264_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x06000159 RID: 345 RVA: 0x00008C28 File Offset: 0x00006E28
			// (set) Token: 0x0600015A RID: 346 RVA: 0x00008C53 File Offset: 0x00006E53
			public unsafe static Func<JsonObjectType, JValue> __9__319_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__319_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonObjectType, JValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchema.ObjectCompilerGeneratedNPrivateSealedObFu2JsBoJVFu2JsBoUnique.NativeFieldInfoPtr___9__319_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr___9__43_0;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr___9__43_1;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeFieldInfoPtr___9__256_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeFieldInfoPtr___9__256_1;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeFieldInfoPtr___9__256_2;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeFieldInfoPtr___9__260_0;

			// Token: 0x040000F1 RID: 241
			private static readonly IntPtr NativeFieldInfoPtr___9__262_0;

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeFieldInfoPtr___9__264_0;

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeFieldInfoPtr___9__319_2;

			// Token: 0x040000F4 RID: 244
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000F5 RID: 245
			private static readonly IntPtr NativeMethodInfoPtr__get_InheritedSchema_b__43_0_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000F6 RID: 246
			private static readonly IntPtr NativeMethodInfoPtr__get_InheritedSchema_b__43_1_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000F7 RID: 247
			private static readonly IntPtr NativeMethodInfoPtr__get_ActualTypeSchema_b__256_0_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000F8 RID: 248
			private static readonly IntPtr NativeMethodInfoPtr__get_ActualTypeSchema_b__256_1_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000F9 RID: 249
			private static readonly IntPtr NativeMethodInfoPtr__get_ActualTypeSchema_b__256_2_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeMethodInfoPtr__get_HasAllOfSchemaReference_b__260_0_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeMethodInfoPtr__get_HasOneOfSchemaReference_b__262_0_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000FC RID: 252
			private static readonly IntPtr NativeMethodInfoPtr__get_HasAnyOfSchemaReference_b__264_0_Internal_Boolean_JsonSchema_0;

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeMethodInfoPtr__ResetTypeRaw_b__319_2_Internal_JValue_JsonObjectType_0;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__351_0_Internal_String_ContextualPropertyInfo_0;

			// Token: 0x040000FF RID: 255
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__351_1_Internal_PropertyRenameAndIgnoreSerializerContractResolver_0;

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__351_2_Internal_Boolean_JsonObjectType_0;
		}

		// Token: 0x02000016 RID: 22
		[ObfuscatedName("NJsonSchema.JsonSchema/<>c__DisplayClass240_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedScscUnique : Object
		{
			// Token: 0x0600015B RID: 347 RVA: 0x00008C68 File Offset: 0x00006E68
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedScscUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600015C RID: 348 RVA: 0x00008CB4 File Offset: 0x00006EB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1071287, XrefRangeEnd = 1071288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsNullable_b__0(JsonSchema o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeMethodInfoPtr__IsNullable_b__0_Internal_Boolean_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600015D RID: 349 RVA: 0x00008D1C File Offset: 0x00006F1C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedScscUnique()
			{
				Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchema>.NativeClassPtr, "<>c__DisplayClass240_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique>.NativeClassPtr);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeFieldInfoPtr_schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique>.NativeClassPtr, "schemaType");
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique>.NativeClassPtr, 100663470);
				JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeMethodInfoPtr__IsNullable_b__0_Internal_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique>.NativeClassPtr, 100663471);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedScscUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x0600015F RID: 351 RVA: 0x00008D84 File Offset: 0x00006F84
			// (set) Token: 0x06000160 RID: 352 RVA: 0x00008DAC File Offset: 0x00006FAC
			public unsafe SchemaType schemaType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeFieldInfoPtr_schemaType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchema.ObjectCompilerGeneratedNPrivateSealedScscUnique.NativeFieldInfoPtr_schemaType)) = value;
				}
			}

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeFieldInfoPtr_schemaType;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeMethodInfoPtr__IsNullable_b__0_Internal_Boolean_JsonSchema_0;
		}

		// Token: 0x02000017 RID: 23
		private sealed class MethodInfoStoreGeneric_FromType_Public_Static_JsonSchema_JsonSchemaGeneratorSettings_0<TType>
		{
			// Token: 0x04000104 RID: 260
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchema.NativeMethodInfoPtr_FromType_Public_Static_JsonSchema_JsonSchemaGeneratorSettings_0, Il2CppClassPointerStore<JsonSchema>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_ToObservableCollection_Private_Static_ObservableCollection_1_T_ICollection_1_T_0<T>
		{
			// Token: 0x04000105 RID: 261
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchema.NativeMethodInfoPtr_ToObservableCollection_Private_Static_ObservableCollection_1_T_ICollection_1_T_0, Il2CppClassPointerStore<JsonSchema>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000019 RID: 25
		private sealed class MethodInfoStoreGeneric_ToObservableDictionary_Private_Static_ObservableDictionary_2_String_T_IDictionary_2_String_T_0<T>
		{
			// Token: 0x04000106 RID: 262
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchema.NativeMethodInfoPtr_ToObservableDictionary_Private_Static_ObservableDictionary_2_String_T_IDictionary_2_String_T_0, Il2CppClassPointerStore<JsonSchema>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001A RID: 26
		private sealed class MethodInfoStoreGeneric_RegisterSchemaDictionary_Private_Void_ObservableDictionary_2_String_T_ObservableDictionary_2_String_T_0<T>
		{
			// Token: 0x04000107 RID: 263
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchema.NativeMethodInfoPtr_RegisterSchemaDictionary_Private_Void_ObservableDictionary_2_String_T_ObservableDictionary_2_String_T_0, Il2CppClassPointerStore<JsonSchema>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
