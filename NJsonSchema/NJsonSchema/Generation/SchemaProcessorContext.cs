using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Namotion.Reflection;

namespace NJsonSchema.Generation
{
	// Token: 0x02000077 RID: 119
	public class SchemaProcessorContext : Object
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x0001B8CC File Offset: 0x00019ACC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080181, RefRangeEnd = 1080182, XrefRangeStart = 1080175, XrefRangeEnd = 1080181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaProcessorContext(ContextualType contextualType, JsonSchema schema, JsonSchemaResolver resolver, JsonSchemaGenerator generator, JsonSchemaGeneratorSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resolver);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generator);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaProcessorContext.NativeMethodInfoPtr__ctor_Public_Void_ContextualType_JsonSchema_JsonSchemaResolver_JsonSchemaGenerator_JsonSchemaGeneratorSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001B990 File Offset: 0x00019B90
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaProcessorContext()
		{
			Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "SchemaProcessorContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr);
			SchemaProcessorContext.NativeFieldInfoPtr_field_Private_ContextualType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr, "<ContextualType>k__BackingField");
			SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchema_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr, "<Schema>k__BackingField");
			SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr, "<Resolver>k__BackingField");
			SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr, "<Generator>k__BackingField");
			SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr, "<Settings>k__BackingField");
			SchemaProcessorContext.NativeMethodInfoPtr__ctor_Public_Void_ContextualType_JsonSchema_JsonSchemaResolver_JsonSchemaGenerator_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaProcessorContext>.NativeClassPtr, 100663776);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00002344 File Offset: 0x00000544
		public SchemaProcessorContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001BA38 File Offset: 0x00019C38
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0001BA6C File Offset: 0x00019C6C
		public unsafe ContextualType field_Private_ContextualType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_ContextualType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001BA94 File Offset: 0x00019C94
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0001BAC8 File Offset: 0x00019CC8
		public unsafe JsonSchema field_Private_JsonSchema_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchema_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001BAF0 File Offset: 0x00019CF0
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0001BB24 File Offset: 0x00019D24
		public unsafe JsonSchemaResolver field_Private_JsonSchemaResolver_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001BB4C File Offset: 0x00019D4C
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001BB80 File Offset: 0x00019D80
		public unsafe JsonSchemaGenerator field_Private_JsonSchemaGenerator_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001BBA8 File Offset: 0x00019DA8
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001BBDC File Offset: 0x00019DDC
		public unsafe JsonSchemaGeneratorSettings field_Private_JsonSchemaGeneratorSettings_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGeneratorSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaProcessorContext.NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextualType_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchema_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchemaResolver_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchemaGenerator_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ContextualType_JsonSchema_JsonSchemaResolver_JsonSchemaGenerator_JsonSchemaGeneratorSettings_0;
	}
}
