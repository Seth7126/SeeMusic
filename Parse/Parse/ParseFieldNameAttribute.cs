using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse
{
	// Token: 0x02000033 RID: 51
	public sealed class ParseFieldNameAttribute : Attribute
	{
		// Token: 0x06000190 RID: 400 RVA: 0x0000A4A8 File Offset: 0x000086A8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseFieldNameAttribute(string fieldName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFieldNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000A50C File Offset: 0x0000870C
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000A558 File Offset: 0x00008758
		public unsafe string FieldName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFieldNameAttribute.NativeMethodInfoPtr_get_FieldName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFieldNameAttribute.NativeMethodInfoPtr_set_FieldName_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000A5B4 File Offset: 0x000087B4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseFieldNameAttribute()
		{
			Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseFieldNameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr);
			ParseFieldNameAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr, "<FieldName>k__BackingField");
			ParseFieldNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr, 100663491);
			ParseFieldNameAttribute.NativeMethodInfoPtr_get_FieldName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr, 100663492);
			ParseFieldNameAttribute.NativeMethodInfoPtr_set_FieldName_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFieldNameAttribute>.NativeClassPtr, 100663493);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000047B0 File Offset: 0x000029B0
		public ParseFieldNameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000A634 File Offset: 0x00008834
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000A65D File Offset: 0x0000885D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFieldNameAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFieldNameAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_get_FieldName_Public_get_String_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_set_FieldName_Private_set_Void_String_0;
	}
}
