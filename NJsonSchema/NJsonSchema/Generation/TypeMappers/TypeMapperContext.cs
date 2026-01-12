using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NJsonSchema.Generation.TypeMappers
{
	// Token: 0x0200007E RID: 126
	public class TypeMapperContext : Object
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x0001C314 File Offset: 0x0001A514
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 949040, RefRangeEnd = 949042, XrefRangeStart = 949040, XrefRangeEnd = 949042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeMapperContext(Type type, JsonSchemaGenerator jsonSchemaGenerator, JsonSchemaResolver jsonSchemaResolver, IEnumerable<Attribute> parentAttributes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(jsonSchemaGenerator);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(jsonSchemaResolver);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeMapperContext.NativeMethodInfoPtr__ctor_Public_Void_Type_JsonSchemaGenerator_JsonSchemaResolver_IEnumerable_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001C3C0 File Offset: 0x0001A5C0
		// Note: this type is marked as 'beforefieldinit'.
		static TypeMapperContext()
		{
			Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation.TypeMappers", "TypeMapperContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr);
			TypeMapperContext.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr, "<Type>k__BackingField");
			TypeMapperContext.NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr, "<JsonSchemaGenerator>k__BackingField");
			TypeMapperContext.NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr, "<JsonSchemaResolver>k__BackingField");
			TypeMapperContext.NativeFieldInfoPtr_field_Private_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr, "<ParentAttributes>k__BackingField");
			TypeMapperContext.NativeMethodInfoPtr__ctor_Public_Void_Type_JsonSchemaGenerator_JsonSchemaResolver_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeMapperContext>.NativeClassPtr, 100663787);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00002344 File Offset: 0x00000544
		public TypeMapperContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0001C454 File Offset: 0x0001A654
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0001C488 File Offset: 0x0001A688
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0001C4B0 File Offset: 0x0001A6B0
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x0001C4E4 File Offset: 0x0001A6E4
		public unsafe JsonSchemaGenerator field_Private_JsonSchemaGenerator_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0001C50C File Offset: 0x0001A70C
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x0001C540 File Offset: 0x0001A740
		public unsafe JsonSchemaResolver field_Private_JsonSchemaResolver_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0001C568 File Offset: 0x0001A768
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x0001C59C File Offset: 0x0001A79C
		public unsafe IEnumerable<Attribute> field_Private_IEnumerable_1_Attribute_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_IEnumerable_1_Attribute_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeMapperContext.NativeFieldInfoPtr_field_Private_IEnumerable_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEnumerable_1_Attribute_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_JsonSchemaGenerator_JsonSchemaResolver_IEnumerable_1_Attribute_0;
	}
}
