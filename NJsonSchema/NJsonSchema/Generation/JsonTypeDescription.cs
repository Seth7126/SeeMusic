using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Namotion.Reflection;
using NJsonSchema.Generation.TypeMappers;

namespace NJsonSchema.Generation
{
	// Token: 0x02000074 RID: 116
	public class JsonTypeDescription : Object
	{
		// Token: 0x0600060C RID: 1548 RVA: 0x0001ADF8 File Offset: 0x00018FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080128, XrefRangeEnd = 1080130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonTypeDescription(ContextualType type, JsonObjectType jsonType, bool isNullable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jsonType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr__ctor_Private_Void_ContextualType_JsonObjectType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001AE80 File Offset: 0x00019080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080136, RefRangeEnd = 1080137, XrefRangeStart = 1080130, XrefRangeEnd = 1080136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonTypeDescription Create(ContextualType type, JsonObjectType jsonType, bool isNullable, string format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jsonType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_Create_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001AF1C File Offset: 0x0001911C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080142, RefRangeEnd = 1080143, XrefRangeStart = 1080137, XrefRangeEnd = 1080142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonTypeDescription CreateForDictionary(ContextualType type, JsonObjectType jsonType, bool isNullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jsonType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_CreateForDictionary_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0001AFA0 File Offset: 0x000191A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080143, XrefRangeEnd = 1080148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonTypeDescription CreateForEnumeration(ContextualType type, JsonObjectType jsonType, bool isNullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jsonType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_CreateForEnumeration_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001B024 File Offset: 0x00019224
		public unsafe ContextualType ContextualType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_get_ContextualType_Public_get_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001B07C File Offset: 0x0001927C
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001B0CC File Offset: 0x000192CC
		public unsafe JsonObjectType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_set_Type_Private_set_Void_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001B120 File Offset: 0x00019320
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001B170 File Offset: 0x00019370
		public unsafe bool IsDictionary
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_get_IsDictionary_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_set_IsDictionary_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001B1C4 File Offset: 0x000193C4
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001B214 File Offset: 0x00019414
		public unsafe bool IsEnum
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_get_IsEnum_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_set_IsEnum_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001B268 File Offset: 0x00019468
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001B2B4 File Offset: 0x000194B4
		public unsafe string Format
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_get_Format_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_set_Format_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001B310 File Offset: 0x00019510
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001B360 File Offset: 0x00019560
		public unsafe bool IsNullable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001B3B4 File Offset: 0x000195B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1080158, RefRangeEnd = 1080160, XrefRangeStart = 1080148, XrefRangeEnd = 1080158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequiresSchemaReference(IEnumerable<ITypeMapper> typeMappers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMappers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_RequiresSchemaReference_Public_Boolean_IEnumerable_1_ITypeMapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001B41C File Offset: 0x0001961C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1080163, RefRangeEnd = 1080167, XrefRangeStart = 1080160, XrefRangeEnd = 1080163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyType(JsonSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr_ApplyType_Public_Void_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001B478 File Offset: 0x00019678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080167, XrefRangeEnd = 1080175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _RequiresSchemaReference_b__31_0(ITypeMapper m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeDescription.NativeMethodInfoPtr__RequiresSchemaReference_b__31_0_Private_Boolean_ITypeMapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001B4E0 File Offset: 0x000196E0
		// Note: this type is marked as 'beforefieldinit'.
		static JsonTypeDescription()
		{
			Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "JsonTypeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr);
			JsonTypeDescription.NativeFieldInfoPtr_field_Private_ContextualType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, "<ContextualType>k__BackingField");
			JsonTypeDescription.NativeFieldInfoPtr_field_Private_JsonObjectType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, "<Type>k__BackingField");
			JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, "<IsDictionary>k__BackingField");
			JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, "<IsEnum>k__BackingField");
			JsonTypeDescription.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, "<Format>k__BackingField");
			JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, "<IsNullable>k__BackingField");
			JsonTypeDescription.NativeMethodInfoPtr__ctor_Private_Void_ContextualType_JsonObjectType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663758);
			JsonTypeDescription.NativeMethodInfoPtr_Create_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663759);
			JsonTypeDescription.NativeMethodInfoPtr_CreateForDictionary_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663760);
			JsonTypeDescription.NativeMethodInfoPtr_CreateForEnumeration_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663761);
			JsonTypeDescription.NativeMethodInfoPtr_get_ContextualType_Public_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663762);
			JsonTypeDescription.NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663763);
			JsonTypeDescription.NativeMethodInfoPtr_set_Type_Private_set_Void_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663764);
			JsonTypeDescription.NativeMethodInfoPtr_get_IsDictionary_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663765);
			JsonTypeDescription.NativeMethodInfoPtr_set_IsDictionary_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663766);
			JsonTypeDescription.NativeMethodInfoPtr_get_IsEnum_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663767);
			JsonTypeDescription.NativeMethodInfoPtr_set_IsEnum_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663768);
			JsonTypeDescription.NativeMethodInfoPtr_get_Format_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663769);
			JsonTypeDescription.NativeMethodInfoPtr_set_Format_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663770);
			JsonTypeDescription.NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663771);
			JsonTypeDescription.NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663772);
			JsonTypeDescription.NativeMethodInfoPtr_RequiresSchemaReference_Public_Boolean_IEnumerable_1_ITypeMapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663773);
			JsonTypeDescription.NativeMethodInfoPtr_ApplyType_Public_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663774);
			JsonTypeDescription.NativeMethodInfoPtr__RequiresSchemaReference_b__31_0_Private_Boolean_ITypeMapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeDescription>.NativeClassPtr, 100663775);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00002344 File Offset: 0x00000544
		public JsonTypeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001B6F0 File Offset: 0x000198F0
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0001B724 File Offset: 0x00019924
		public unsafe ContextualType field_Private_ContextualType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_ContextualType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001B74C File Offset: 0x0001994C
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0001B774 File Offset: 0x00019974
		public unsafe JsonObjectType field_Private_JsonObjectType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_JsonObjectType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_JsonObjectType_0)) = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001B798 File Offset: 0x00019998
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0001B7C0 File Offset: 0x000199C0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001B7E4 File Offset: 0x000199E4
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0001B80C File Offset: 0x00019A0C
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0001B830 File Offset: 0x00019A30
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0001B859 File Offset: 0x00019A59
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001B880 File Offset: 0x00019A80
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0001B8A8 File Offset: 0x00019AA8
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeDescription.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextualType_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonObjectType_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ContextualType_JsonObjectType_Boolean_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_String_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_CreateForDictionary_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_CreateForEnumeration_Public_Static_JsonTypeDescription_ContextualType_JsonObjectType_Boolean_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextualType_Public_get_ContextualType_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Private_set_Void_JsonObjectType_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDictionary_Public_get_Boolean_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDictionary_Private_set_Void_Boolean_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEnum_Public_get_Boolean_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_set_IsEnum_Private_set_Void_Boolean_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_get_Format_Public_get_String_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_set_Format_Private_set_Void_String_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_RequiresSchemaReference_Public_Boolean_IEnumerable_1_ITypeMapper_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_ApplyType_Public_Void_JsonSchema_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr__RequiresSchemaReference_b__31_0_Private_Boolean_ITypeMapper_0;
	}
}
