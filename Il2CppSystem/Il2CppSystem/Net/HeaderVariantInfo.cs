using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001CF RID: 463
	public sealed class HeaderVariantInfo : ValueType
	{
		// Token: 0x06001A85 RID: 6789 RVA: 0x0008793C File Offset: 0x00085B3C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560081, XrefRangeEnd = 560105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderVariantInfo(string name, CookieVariant variant)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref variant;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderVariantInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_CookieVariant_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x000879B8 File Offset: 0x00085BB8
		public unsafe string Name
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderVariantInfo.NativeMethodInfoPtr_get_Name_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x00087A08 File Offset: 0x00085C08
		public unsafe CookieVariant Variant
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderVariantInfo.NativeMethodInfoPtr_get_Variant_Internal_get_CookieVariant_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00087A60 File Offset: 0x00085C60
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderVariantInfo()
		{
			Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HeaderVariantInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr);
			HeaderVariantInfo.NativeFieldInfoPtr_m_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr, "m_name");
			HeaderVariantInfo.NativeFieldInfoPtr_m_variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr, "m_variant");
			HeaderVariantInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_CookieVariant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr, 100666688);
			HeaderVariantInfo.NativeMethodInfoPtr_get_Name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr, 100666689);
			HeaderVariantInfo.NativeMethodInfoPtr_get_Variant_Internal_get_CookieVariant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr, 100666690);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000042F3 File Offset: 0x000024F3
		public HeaderVariantInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00087AF4 File Offset: 0x00085CF4
		public HeaderVariantInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderVariantInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x00087B08 File Offset: 0x00085D08
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x00087B31 File Offset: 0x00085D31
		public unsafe string m_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderVariantInfo.NativeFieldInfoPtr_m_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderVariantInfo.NativeFieldInfoPtr_m_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x00087B58 File Offset: 0x00085D58
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x00087B80 File Offset: 0x00085D80
		public unsafe CookieVariant m_variant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderVariantInfo.NativeFieldInfoPtr_m_variant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderVariantInfo.NativeFieldInfoPtr_m_variant)) = value;
			}
		}

		// Token: 0x040015E8 RID: 5608
		private static readonly IntPtr NativeFieldInfoPtr_m_name;

		// Token: 0x040015E9 RID: 5609
		private static readonly IntPtr NativeFieldInfoPtr_m_variant;

		// Token: 0x040015EA RID: 5610
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_CookieVariant_0;

		// Token: 0x040015EB RID: 5611
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_String_0;

		// Token: 0x040015EC RID: 5612
		private static readonly IntPtr NativeMethodInfoPtr_get_Variant_Internal_get_CookieVariant_0;
	}
}
