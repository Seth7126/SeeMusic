using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema
{
	// Token: 0x0200001B RID: 27
	public class JsonSchemaAppender : Object
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00008F20 File Offset: 0x00007120
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 859384, RefRangeEnd = 859387, XrefRangeStart = 859384, XrefRangeEnd = 859387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchemaAppender(Object rootObject, ITypeNameGenerator typeNameGenerator)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameGenerator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAppender.NativeMethodInfoPtr__ctor_Public_Void_Object_ITypeNameGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00008F9C File Offset: 0x0000719C
		public unsafe Object RootObject
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAppender.NativeMethodInfoPtr_get_RootObject_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00008FF4 File Offset: 0x000071F4
		public unsafe JsonSchema RootSchema
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1072160, RefRangeEnd = 1072163, XrefRangeStart = 1072158, XrefRangeEnd = 1072160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAppender.NativeMethodInfoPtr_get_RootSchema_Protected_get_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000904C File Offset: 0x0000724C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072163, XrefRangeEnd = 1072187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AppendSchema(JsonSchema schema, string typeNameHint)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaAppender.NativeMethodInfoPtr_AppendSchema_Public_Virtual_New_Void_JsonSchema_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000090C8 File Offset: 0x000072C8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaAppender()
		{
			Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "JsonSchemaAppender");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr);
			JsonSchemaAppender.NativeFieldInfoPtr__typeNameGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr, "_typeNameGenerator");
			JsonSchemaAppender.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr, "<RootObject>k__BackingField");
			JsonSchemaAppender.NativeMethodInfoPtr__ctor_Public_Void_Object_ITypeNameGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr, 100663472);
			JsonSchemaAppender.NativeMethodInfoPtr_get_RootObject_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr, 100663473);
			JsonSchemaAppender.NativeMethodInfoPtr_get_RootSchema_Protected_get_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr, 100663474);
			JsonSchemaAppender.NativeMethodInfoPtr_AppendSchema_Public_Virtual_New_Void_JsonSchema_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAppender>.NativeClassPtr, 100663475);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002344 File Offset: 0x00000544
		public JsonSchemaAppender(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00009170 File Offset: 0x00007370
		// (set) Token: 0x0600016C RID: 364 RVA: 0x000091A4 File Offset: 0x000073A4
		public unsafe ITypeNameGenerator _typeNameGenerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAppender.NativeFieldInfoPtr__typeNameGenerator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITypeNameGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAppender.NativeFieldInfoPtr__typeNameGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600016D RID: 365 RVA: 0x000091CC File Offset: 0x000073CC
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00009200 File Offset: 0x00007400
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAppender.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAppender.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeFieldInfoPtr__typeNameGenerator;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_ITypeNameGenerator_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_get_RootObject_Public_get_Object_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_get_RootSchema_Protected_get_JsonSchema_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_AppendSchema_Public_Virtual_New_Void_JsonSchema_String_0;
	}
}
