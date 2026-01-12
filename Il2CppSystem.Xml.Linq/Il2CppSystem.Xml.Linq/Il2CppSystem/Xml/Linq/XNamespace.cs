using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000020 RID: 32
	public sealed class XNamespace : Object
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00009B8C File Offset: 0x00007D8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154997, RefRangeEnd = 1154998, XrefRangeStart = 1154981, XrefRangeEnd = 1154997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XNamespace(string namespaceName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XNamespace>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009BF0 File Offset: 0x00007DF0
		public unsafe string NamespaceName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_get_NamespaceName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00009C3C File Offset: 0x00007E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154998, XrefRangeEnd = 1154999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XName GetName(string localName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_GetName_Public_XName_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XName>(intPtr3) : null;
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009CAC File Offset: 0x00007EAC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00009CF8 File Offset: 0x00007EF8
		public unsafe static XNamespace None
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1155004, RefRangeEnd = 1155005, XrefRangeStart = 1154999, XrefRangeEnd = 1155004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_get_None_Public_Static_get_XNamespace_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009D40 File Offset: 0x00007F40
		public unsafe static XNamespace Xml
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155005, XrefRangeEnd = 1155010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_get_Xml_Public_Static_get_XNamespace_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00009D88 File Offset: 0x00007F88
		public unsafe static XNamespace Xmlns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155010, XrefRangeEnd = 1155015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_get_Xmlns_Public_Static_get_XNamespace_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00009DD0 File Offset: 0x00007FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155015, XrefRangeEnd = 1155023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XNamespace Get(string namespaceName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_Get_Public_Static_XNamespace_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00009E30 File Offset: 0x00008030
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1155024, RefRangeEnd = 1155027, XrefRangeStart = 1155023, XrefRangeEnd = 1155024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator XNamespace(string namespaceName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_op_Implicit_Public_Static_XNamespace_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009E90 File Offset: 0x00008090
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009EF8 File Offset: 0x000080F8
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00009F48 File Offset: 0x00008148
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(XNamespace left, XNamespace right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XNamespace_XNamespace_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00009FB8 File Offset: 0x000081B8
		[CallerCount(630)]
		[CachedScanResults(RefRangeStart = 934399, RefRangeEnd = 935029, XrefRangeStart = 934399, XrefRangeEnd = 935029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(XNamespace left, XNamespace right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XNamespace_XNamespace_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000A028 File Offset: 0x00008228
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1155044, RefRangeEnd = 1155053, XrefRangeStart = 1155027, XrefRangeEnd = 1155044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XName GetName(string localName, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_GetName_Internal_XName_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XName>(intPtr3) : null;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000A0BC File Offset: 0x000082BC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1155099, RefRangeEnd = 1155111, XrefRangeStart = 1155053, XrefRangeEnd = 1155099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XNamespace Get(string namespaceName, int index, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_Get_Internal_Static_XNamespace_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000A140 File Offset: 0x00008340
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 524847, RefRangeEnd = 524889, XrefRangeStart = 524847, XrefRangeEnd = 524889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ExtractLocalName(XName n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_ExtractLocalName_Private_Static_String_XName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000A194 File Offset: 0x00008394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155111, XrefRangeEnd = 1155113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ExtractNamespace(WeakReference r)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_ExtractNamespace_Private_Static_String_WeakReference_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000A1E8 File Offset: 0x000083E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1155116, RefRangeEnd = 1155120, XrefRangeStart = 1155113, XrefRangeEnd = 1155116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XNamespace EnsureNamespace(ref WeakReference refNmsp, string namespaceName)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(refNmsp);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XNamespace.NativeMethodInfoPtr_EnsureNamespace_Private_Static_XNamespace_byref_WeakReference_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			refNmsp = ((intPtr4 == 0) ? null : new WeakReference(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr5) : null;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000A280 File Offset: 0x00008480
		// Note: this type is marked as 'beforefieldinit'.
		static XNamespace()
		{
			Il2CppClassPointerStore<XNamespace>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XNamespace");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XNamespace>.NativeClassPtr);
			XNamespace.NativeFieldInfoPtr_s_namespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "s_namespaces");
			XNamespace.NativeFieldInfoPtr_s_refNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "s_refNone");
			XNamespace.NativeFieldInfoPtr_s_refXml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "s_refXml");
			XNamespace.NativeFieldInfoPtr_s_refXmlns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "s_refXmlns");
			XNamespace.NativeFieldInfoPtr__namespaceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "_namespaceName");
			XNamespace.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "_hashCode");
			XNamespace.NativeFieldInfoPtr__names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, "_names");
			XNamespace.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663484);
			XNamespace.NativeMethodInfoPtr_get_NamespaceName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663485);
			XNamespace.NativeMethodInfoPtr_GetName_Public_XName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663486);
			XNamespace.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663487);
			XNamespace.NativeMethodInfoPtr_get_None_Public_Static_get_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663488);
			XNamespace.NativeMethodInfoPtr_get_Xml_Public_Static_get_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663489);
			XNamespace.NativeMethodInfoPtr_get_Xmlns_Public_Static_get_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663490);
			XNamespace.NativeMethodInfoPtr_Get_Public_Static_XNamespace_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663491);
			XNamespace.NativeMethodInfoPtr_op_Implicit_Public_Static_XNamespace_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663492);
			XNamespace.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663493);
			XNamespace.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663494);
			XNamespace.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XNamespace_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663495);
			XNamespace.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XNamespace_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663496);
			XNamespace.NativeMethodInfoPtr_GetName_Internal_XName_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663497);
			XNamespace.NativeMethodInfoPtr_Get_Internal_Static_XNamespace_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663498);
			XNamespace.NativeMethodInfoPtr_ExtractLocalName_Private_Static_String_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663499);
			XNamespace.NativeMethodInfoPtr_ExtractNamespace_Private_Static_String_WeakReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663500);
			XNamespace.NativeMethodInfoPtr_EnsureNamespace_Private_Static_XNamespace_byref_WeakReference_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XNamespace>.NativeClassPtr, 100663501);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002198 File Offset: 0x00000398
		public XNamespace(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000A4A4 File Offset: 0x000086A4
		// (set) Token: 0x06000194 RID: 404 RVA: 0x0000A4CF File Offset: 0x000086CF
		public unsafe static XHashtable<WeakReference> s_namespaces
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XNamespace.NativeFieldInfoPtr_s_namespaces, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XHashtable<WeakReference>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XNamespace.NativeFieldInfoPtr_s_namespaces, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000A4E4 File Offset: 0x000086E4
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000A50F File Offset: 0x0000870F
		public unsafe static WeakReference s_refNone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XNamespace.NativeFieldInfoPtr_s_refNone, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XNamespace.NativeFieldInfoPtr_s_refNone, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000A524 File Offset: 0x00008724
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000A54F File Offset: 0x0000874F
		public unsafe static WeakReference s_refXml
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XNamespace.NativeFieldInfoPtr_s_refXml, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XNamespace.NativeFieldInfoPtr_s_refXml, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000A564 File Offset: 0x00008764
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000A58F File Offset: 0x0000878F
		public unsafe static WeakReference s_refXmlns
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XNamespace.NativeFieldInfoPtr_s_refXmlns, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XNamespace.NativeFieldInfoPtr_s_refXmlns, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000A5A4 File Offset: 0x000087A4
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000A5CD File Offset: 0x000087CD
		public unsafe string _namespaceName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XNamespace.NativeFieldInfoPtr__namespaceName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XNamespace.NativeFieldInfoPtr__namespaceName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000A5F4 File Offset: 0x000087F4
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000A61C File Offset: 0x0000881C
		public unsafe int _hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XNamespace.NativeFieldInfoPtr__hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XNamespace.NativeFieldInfoPtr__hashCode)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000A640 File Offset: 0x00008840
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000A674 File Offset: 0x00008874
		public unsafe XHashtable<XName> _names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XNamespace.NativeFieldInfoPtr__names);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XHashtable<XName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XNamespace.NativeFieldInfoPtr__names), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeFieldInfoPtr_s_namespaces;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeFieldInfoPtr_s_refNone;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeFieldInfoPtr_s_refXml;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeFieldInfoPtr_s_refXmlns;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeFieldInfoPtr__namespaceName;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeFieldInfoPtr__hashCode;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeFieldInfoPtr__names;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceName_Public_get_String_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_XName_String_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_get_None_Public_Static_get_XNamespace_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_get_Xml_Public_Static_get_XNamespace_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_get_Xmlns_Public_Static_get_XNamespace_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_XNamespace_String_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_XNamespace_String_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XNamespace_XNamespace_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XNamespace_XNamespace_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Internal_XName_String_Int32_Int32_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_XNamespace_String_Int32_Int32_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_ExtractLocalName_Private_Static_String_XName_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_ExtractNamespace_Private_Static_String_WeakReference_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_EnsureNamespace_Private_Static_XNamespace_byref_WeakReference_String_0;
	}
}
