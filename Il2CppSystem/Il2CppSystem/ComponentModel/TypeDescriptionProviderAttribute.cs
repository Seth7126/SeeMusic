using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002D3 RID: 723
	public sealed class TypeDescriptionProviderAttribute : Attribute
	{
		// Token: 0x060029E6 RID: 10726 RVA: 0x000D1B58 File Offset: 0x000CFD58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610345, XrefRangeEnd = 610354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeDescriptionProviderAttribute(string typeName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptionProviderAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProviderAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060029E7 RID: 10727 RVA: 0x000D1BBC File Offset: 0x000CFDBC
		public unsafe string TypeName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProviderAttribute.NativeMethodInfoPtr_get_TypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000D1C08 File Offset: 0x000CFE08
		// Note: this type is marked as 'beforefieldinit'.
		static TypeDescriptionProviderAttribute()
		{
			Il2CppClassPointerStore<TypeDescriptionProviderAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "TypeDescriptionProviderAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptionProviderAttribute>.NativeClassPtr);
			TypeDescriptionProviderAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptionProviderAttribute>.NativeClassPtr, "<TypeName>k__BackingField");
			TypeDescriptionProviderAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProviderAttribute>.NativeClassPtr, 100668324);
			TypeDescriptionProviderAttribute.NativeMethodInfoPtr_get_TypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProviderAttribute>.NativeClassPtr, 100668325);
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x00003353 File Offset: 0x00001553
		public TypeDescriptionProviderAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060029EA RID: 10730 RVA: 0x000D1C74 File Offset: 0x000CFE74
		// (set) Token: 0x060029EB RID: 10731 RVA: 0x000D1C9D File Offset: 0x000CFE9D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptionProviderAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptionProviderAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002103 RID: 8451
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04002104 RID: 8452
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002105 RID: 8453
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Public_get_String_0;
	}
}
