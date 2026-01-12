using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000120 RID: 288
	public sealed class XmlSchemaProviderAttribute : Attribute
	{
		// Token: 0x060016FC RID: 5884 RVA: 0x0008029C File Offset: 0x0007E49C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaProviderAttribute(string methodName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaProviderAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x00080300 File Offset: 0x0007E500
		public unsafe string MethodName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaProviderAttribute.NativeMethodInfoPtr_get_MethodName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x0008034C File Offset: 0x0007E54C
		// (set) Token: 0x060016FF RID: 5887 RVA: 0x0008039C File Offset: 0x0007E59C
		public unsafe bool IsAny
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaProviderAttribute.NativeMethodInfoPtr_get_IsAny_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaProviderAttribute.NativeMethodInfoPtr_set_IsAny_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000803F0 File Offset: 0x0007E5F0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaProviderAttribute()
		{
			Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSchemaProviderAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr);
			XmlSchemaProviderAttribute.NativeFieldInfoPtr__methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr, "_methodName");
			XmlSchemaProviderAttribute.NativeFieldInfoPtr__isAny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr, "_isAny");
			XmlSchemaProviderAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr, 100666571);
			XmlSchemaProviderAttribute.NativeMethodInfoPtr_get_MethodName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr, 100666572);
			XmlSchemaProviderAttribute.NativeMethodInfoPtr_get_IsAny_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr, 100666573);
			XmlSchemaProviderAttribute.NativeMethodInfoPtr_set_IsAny_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaProviderAttribute>.NativeClassPtr, 100666574);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x00002428 File Offset: 0x00000628
		public XmlSchemaProviderAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001702 RID: 5890 RVA: 0x00080498 File Offset: 0x0007E698
		// (set) Token: 0x06001703 RID: 5891 RVA: 0x000804C1 File Offset: 0x0007E6C1
		public unsafe string _methodName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaProviderAttribute.NativeFieldInfoPtr__methodName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaProviderAttribute.NativeFieldInfoPtr__methodName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x000804E8 File Offset: 0x0007E6E8
		// (set) Token: 0x06001705 RID: 5893 RVA: 0x00080510 File Offset: 0x0007E710
		public unsafe bool _isAny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaProviderAttribute.NativeFieldInfoPtr__isAny);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaProviderAttribute.NativeFieldInfoPtr__isAny)) = value;
			}
		}

		// Token: 0x0400131A RID: 4890
		private static readonly IntPtr NativeFieldInfoPtr__methodName;

		// Token: 0x0400131B RID: 4891
		private static readonly IntPtr NativeFieldInfoPtr__isAny;

		// Token: 0x0400131C RID: 4892
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400131D RID: 4893
		private static readonly IntPtr NativeMethodInfoPtr_get_MethodName_Public_get_String_0;

		// Token: 0x0400131E RID: 4894
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAny_Public_get_Boolean_0;

		// Token: 0x0400131F RID: 4895
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAny_Public_set_Void_Boolean_0;
	}
}
