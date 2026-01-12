using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000100 RID: 256
	public class XmlTypeSerializationSource : SerializationSource
	{
		// Token: 0x06001531 RID: 5425 RVA: 0x00077AC4 File Offset: 0x00075CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514473, RefRangeEnd = 514474, XrefRangeStart = 514457, XrefRangeEnd = 514473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeSerializationSource(Type type, XmlRootAttribute root, XmlAttributeOverrides attributeOverrides, string namspace, Il2CppReferenceArray<Type> includedTypes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeOverrides);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namspace);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(includedTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeSerializationSource.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlRootAttribute_XmlAttributeOverrides_String_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00077B88 File Offset: 0x00075D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514474, XrefRangeEnd = 514480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTypeSerializationSource.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x00077BFC File Offset: 0x00075DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514480, XrefRangeEnd = 514481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTypeSerializationSource.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00077C58 File Offset: 0x00075E58
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeSerializationSource()
		{
			Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeSerializationSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr);
			XmlTypeSerializationSource.NativeFieldInfoPtr_attributeOverridesHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr, "attributeOverridesHash");
			XmlTypeSerializationSource.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr, "type");
			XmlTypeSerializationSource.NativeFieldInfoPtr_rootHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr, "rootHash");
			XmlTypeSerializationSource.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlRootAttribute_XmlAttributeOverrides_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr, 100666376);
			XmlTypeSerializationSource.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr, 100666377);
			XmlTypeSerializationSource.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeSerializationSource>.NativeClassPtr, 100666378);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x00077D00 File Offset: 0x00075F00
		public XmlTypeSerializationSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x00077D0C File Offset: 0x00075F0C
		// (set) Token: 0x06001537 RID: 5431 RVA: 0x00077D35 File Offset: 0x00075F35
		public unsafe string attributeOverridesHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeSerializationSource.NativeFieldInfoPtr_attributeOverridesHash);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeSerializationSource.NativeFieldInfoPtr_attributeOverridesHash), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x00077D5C File Offset: 0x00075F5C
		// (set) Token: 0x06001539 RID: 5433 RVA: 0x00077D90 File Offset: 0x00075F90
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeSerializationSource.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeSerializationSource.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x00077DB8 File Offset: 0x00075FB8
		// (set) Token: 0x0600153B RID: 5435 RVA: 0x00077DE1 File Offset: 0x00075FE1
		public unsafe string rootHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeSerializationSource.NativeFieldInfoPtr_rootHash);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeSerializationSource.NativeFieldInfoPtr_rootHash), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040011F2 RID: 4594
		private static readonly IntPtr NativeFieldInfoPtr_attributeOverridesHash;

		// Token: 0x040011F3 RID: 4595
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040011F4 RID: 4596
		private static readonly IntPtr NativeFieldInfoPtr_rootHash;

		// Token: 0x040011F5 RID: 4597
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_XmlRootAttribute_XmlAttributeOverrides_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040011F6 RID: 4598
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040011F7 RID: 4599
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
