using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001CE RID: 462
	public class NamespaceList : Object
	{
		// Token: 0x0600217F RID: 8575 RVA: 0x000B7260 File Offset: 0x000B5460
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000B72AC File Offset: 0x000B54AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 529325, RefRangeEnd = 529331, XrefRangeStart = 529293, XrefRangeEnd = 529325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceList(string namespaces, string targetNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaces);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000B7328 File Offset: 0x000B5528
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 529340, RefRangeEnd = 529343, XrefRangeStart = 529331, XrefRangeEnd = 529340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceList Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_Clone_Public_NamespaceList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceList>(intPtr3) : null;
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x000B7380 File Offset: 0x000B5580
		public unsafe NamespaceList.ListType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_get_Type_Public_get_ListType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x000B73D0 File Offset: 0x000B55D0
		public unsafe string Excluded
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_get_Excluded_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x000B741C File Offset: 0x000B561C
		public unsafe ICollection Enumerate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 529350, RefRangeEnd = 529351, XrefRangeStart = 529343, XrefRangeEnd = 529350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_get_Enumerate_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000B7474 File Offset: 0x000B5674
		[CallerCount(0)]
		public unsafe virtual bool Allows(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NamespaceList.NativeMethodInfoPtr_Allows_Public_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x000B74E8 File Offset: 0x000B56E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 529352, RefRangeEnd = 529354, XrefRangeStart = 529351, XrefRangeEnd = 529352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Allows(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_Allows_Public_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x000B7550 File Offset: 0x000B5750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 529354, XrefRangeEnd = 529365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NamespaceList.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000B75A8 File Offset: 0x000B57A8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 529370, RefRangeEnd = 529374, XrefRangeStart = 529365, XrefRangeEnd = 529370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSubset(NamespaceList sub, NamespaceList super)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sub);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(super);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_IsSubset_Public_Static_Boolean_NamespaceList_NamespaceList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x000B7618 File Offset: 0x000B5818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 529404, RefRangeEnd = 529405, XrefRangeStart = 529374, XrefRangeEnd = 529404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamespaceList Union(NamespaceList o1, NamespaceList o2, bool v1Compat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v1Compat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_Union_Public_Static_NamespaceList_NamespaceList_NamespaceList_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceList>(intPtr3) : null;
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x000B76A4 File Offset: 0x000B58A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 529405, XrefRangeEnd = 529410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceList CompareSetToOther(NamespaceList other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_CompareSetToOther_Private_NamespaceList_NamespaceList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceList>(intPtr3) : null;
			}
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000B7714 File Offset: 0x000B5914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 529420, RefRangeEnd = 529421, XrefRangeStart = 529410, XrefRangeEnd = 529420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamespaceList Intersection(NamespaceList o1, NamespaceList o2, bool v1Compat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v1Compat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_Intersection_Public_Static_NamespaceList_NamespaceList_NamespaceList_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceList>(intPtr3) : null;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000B77A0 File Offset: 0x000B59A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 529421, RefRangeEnd = 529423, XrefRangeStart = 529421, XrefRangeEnd = 529421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveNamespace(string tns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceList.NativeMethodInfoPtr_RemoveNamespace_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000B77FC File Offset: 0x000B59FC
		// Note: this type is marked as 'beforefieldinit'.
		static NamespaceList()
		{
			Il2CppClassPointerStore<NamespaceList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "NamespaceList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr);
			NamespaceList.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, "type");
			NamespaceList.NativeFieldInfoPtr_set = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, "set");
			NamespaceList.NativeFieldInfoPtr_targetNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, "targetNamespace");
			NamespaceList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667864);
			NamespaceList.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667865);
			NamespaceList.NativeMethodInfoPtr_Clone_Public_NamespaceList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667866);
			NamespaceList.NativeMethodInfoPtr_get_Type_Public_get_ListType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667867);
			NamespaceList.NativeMethodInfoPtr_get_Excluded_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667868);
			NamespaceList.NativeMethodInfoPtr_get_Enumerate_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667869);
			NamespaceList.NativeMethodInfoPtr_Allows_Public_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667870);
			NamespaceList.NativeMethodInfoPtr_Allows_Public_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667871);
			NamespaceList.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667872);
			NamespaceList.NativeMethodInfoPtr_IsSubset_Public_Static_Boolean_NamespaceList_NamespaceList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667873);
			NamespaceList.NativeMethodInfoPtr_Union_Public_Static_NamespaceList_NamespaceList_NamespaceList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667874);
			NamespaceList.NativeMethodInfoPtr_CompareSetToOther_Private_NamespaceList_NamespaceList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667875);
			NamespaceList.NativeMethodInfoPtr_Intersection_Public_Static_NamespaceList_NamespaceList_NamespaceList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667876);
			NamespaceList.NativeMethodInfoPtr_RemoveNamespace_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceList>.NativeClassPtr, 100667877);
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x000021EC File Offset: 0x000003EC
		public NamespaceList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x000B7980 File Offset: 0x000B5B80
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x000B79A8 File Offset: 0x000B5BA8
		public unsafe NamespaceList.ListType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceList.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceList.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x000B79CC File Offset: 0x000B5BCC
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x000B7A00 File Offset: 0x000B5C00
		public unsafe Hashtable set
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceList.NativeFieldInfoPtr_set);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceList.NativeFieldInfoPtr_set), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000B7A28 File Offset: 0x000B5C28
		// (set) Token: 0x06002194 RID: 8596 RVA: 0x000B7A51 File Offset: 0x000B5C51
		public unsafe string targetNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceList.NativeFieldInfoPtr_targetNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceList.NativeFieldInfoPtr_targetNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001A39 RID: 6713
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04001A3A RID: 6714
		private static readonly IntPtr NativeFieldInfoPtr_set;

		// Token: 0x04001A3B RID: 6715
		private static readonly IntPtr NativeFieldInfoPtr_targetNamespace;

		// Token: 0x04001A3C RID: 6716
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001A3D RID: 6717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04001A3E RID: 6718
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_NamespaceList_0;

		// Token: 0x04001A3F RID: 6719
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_ListType_0;

		// Token: 0x04001A40 RID: 6720
		private static readonly IntPtr NativeMethodInfoPtr_get_Excluded_Public_get_String_0;

		// Token: 0x04001A41 RID: 6721
		private static readonly IntPtr NativeMethodInfoPtr_get_Enumerate_Public_get_ICollection_0;

		// Token: 0x04001A42 RID: 6722
		private static readonly IntPtr NativeMethodInfoPtr_Allows_Public_Virtual_New_Boolean_String_0;

		// Token: 0x04001A43 RID: 6723
		private static readonly IntPtr NativeMethodInfoPtr_Allows_Public_Boolean_XmlQualifiedName_0;

		// Token: 0x04001A44 RID: 6724
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001A45 RID: 6725
		private static readonly IntPtr NativeMethodInfoPtr_IsSubset_Public_Static_Boolean_NamespaceList_NamespaceList_0;

		// Token: 0x04001A46 RID: 6726
		private static readonly IntPtr NativeMethodInfoPtr_Union_Public_Static_NamespaceList_NamespaceList_NamespaceList_Boolean_0;

		// Token: 0x04001A47 RID: 6727
		private static readonly IntPtr NativeMethodInfoPtr_CompareSetToOther_Private_NamespaceList_NamespaceList_0;

		// Token: 0x04001A48 RID: 6728
		private static readonly IntPtr NativeMethodInfoPtr_Intersection_Public_Static_NamespaceList_NamespaceList_NamespaceList_Boolean_0;

		// Token: 0x04001A49 RID: 6729
		private static readonly IntPtr NativeMethodInfoPtr_RemoveNamespace_Private_Void_String_0;

		// Token: 0x020001CF RID: 463
		public enum ListType
		{
			// Token: 0x04001A4B RID: 6731
			Any,
			// Token: 0x04001A4C RID: 6732
			Other,
			// Token: 0x04001A4D RID: 6733
			Set
		}
	}
}
