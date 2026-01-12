using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200011E RID: 286
	public class XmlReflectionMember : Object
	{
		// Token: 0x060016D4 RID: 5844 RVA: 0x0007F6F8 File Offset: 0x0007D8F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 517502, RefRangeEnd = 517504, XrefRangeStart = 517498, XrefRangeEnd = 517502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReflectionMember(string name, Type type, XmlAttributes attributes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr__ctor_Internal_Void_String_Type_XmlAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x0007F78C File Offset: 0x0007D98C
		public unsafe bool IsReturnValue
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr_get_IsReturnValue_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x0007F7DC File Offset: 0x0007D9DC
		public unsafe string MemberName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr_get_MemberName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x0007F828 File Offset: 0x0007DA28
		public unsafe Type MemberType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr_get_MemberType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x0007F880 File Offset: 0x0007DA80
		public unsafe XmlAttributes XmlAttributes
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 517509, RefRangeEnd = 517514, XrefRangeStart = 517504, XrefRangeEnd = 517509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr_get_XmlAttributes_Public_get_XmlAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlAttributes>(intPtr3) : null;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x0007F8D8 File Offset: 0x0007DAD8
		// (set) Token: 0x060016DA RID: 5850 RVA: 0x0007F930 File Offset: 0x0007DB30
		public unsafe Type DeclaringType
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr_get_DeclaringType_Internal_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionMember.NativeMethodInfoPtr_set_DeclaringType_Internal_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0007F98C File Offset: 0x0007DB8C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlReflectionMember()
		{
			Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlReflectionMember");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr);
			XmlReflectionMember.NativeFieldInfoPtr_isReturnValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, "isReturnValue");
			XmlReflectionMember.NativeFieldInfoPtr_memberName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, "memberName");
			XmlReflectionMember.NativeFieldInfoPtr_memberType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, "memberType");
			XmlReflectionMember.NativeFieldInfoPtr_xmlAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, "xmlAttributes");
			XmlReflectionMember.NativeFieldInfoPtr_declaringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, "declaringType");
			XmlReflectionMember.NativeMethodInfoPtr__ctor_Internal_Void_String_Type_XmlAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666553);
			XmlReflectionMember.NativeMethodInfoPtr_get_IsReturnValue_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666554);
			XmlReflectionMember.NativeMethodInfoPtr_get_MemberName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666555);
			XmlReflectionMember.NativeMethodInfoPtr_get_MemberType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666556);
			XmlReflectionMember.NativeMethodInfoPtr_get_XmlAttributes_Public_get_XmlAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666557);
			XmlReflectionMember.NativeMethodInfoPtr_get_DeclaringType_Internal_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666558);
			XmlReflectionMember.NativeMethodInfoPtr_set_DeclaringType_Internal_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionMember>.NativeClassPtr, 100666559);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlReflectionMember(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x0007FAAC File Offset: 0x0007DCAC
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x0007FAD4 File Offset: 0x0007DCD4
		public unsafe bool isReturnValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_isReturnValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_isReturnValue)) = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x0007FAF8 File Offset: 0x0007DCF8
		// (set) Token: 0x060016E0 RID: 5856 RVA: 0x0007FB21 File Offset: 0x0007DD21
		public unsafe string memberName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_memberName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_memberName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x0007FB48 File Offset: 0x0007DD48
		// (set) Token: 0x060016E2 RID: 5858 RVA: 0x0007FB7C File Offset: 0x0007DD7C
		public unsafe Type memberType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_memberType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_memberType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x0007FBA4 File Offset: 0x0007DDA4
		// (set) Token: 0x060016E4 RID: 5860 RVA: 0x0007FBD8 File Offset: 0x0007DDD8
		public unsafe XmlAttributes xmlAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_xmlAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAttributes>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_xmlAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x0007FC00 File Offset: 0x0007DE00
		// (set) Token: 0x060016E6 RID: 5862 RVA: 0x0007FC34 File Offset: 0x0007DE34
		public unsafe Type declaringType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_declaringType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionMember.NativeFieldInfoPtr_declaringType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012FF RID: 4863
		private static readonly IntPtr NativeFieldInfoPtr_isReturnValue;

		// Token: 0x04001300 RID: 4864
		private static readonly IntPtr NativeFieldInfoPtr_memberName;

		// Token: 0x04001301 RID: 4865
		private static readonly IntPtr NativeFieldInfoPtr_memberType;

		// Token: 0x04001302 RID: 4866
		private static readonly IntPtr NativeFieldInfoPtr_xmlAttributes;

		// Token: 0x04001303 RID: 4867
		private static readonly IntPtr NativeFieldInfoPtr_declaringType;

		// Token: 0x04001304 RID: 4868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Type_XmlAttributes_0;

		// Token: 0x04001305 RID: 4869
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReturnValue_Public_get_Boolean_0;

		// Token: 0x04001306 RID: 4870
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberName_Public_get_String_0;

		// Token: 0x04001307 RID: 4871
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberType_Public_get_Type_0;

		// Token: 0x04001308 RID: 4872
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlAttributes_Public_get_XmlAttributes_0;

		// Token: 0x04001309 RID: 4873
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaringType_Internal_get_Type_0;

		// Token: 0x0400130A RID: 4874
		private static readonly IntPtr NativeMethodInfoPtr_set_DeclaringType_Internal_set_Void_Type_0;
	}
}
