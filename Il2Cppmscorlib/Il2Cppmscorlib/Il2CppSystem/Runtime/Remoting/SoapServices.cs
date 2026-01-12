using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000438 RID: 1080
	public class SoapServices : Object
	{
		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x060034DC RID: 13532 RVA: 0x00128364 File Offset: 0x00126564
		public unsafe static string XmlNsForClrTypeWithAssembly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321054, XrefRangeEnd = 1321056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_get_XmlNsForClrTypeWithAssembly_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x060034DD RID: 13533 RVA: 0x001283A0 File Offset: 0x001265A0
		public unsafe static string XmlNsForClrTypeWithNs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321056, XrefRangeEnd = 1321058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_get_XmlNsForClrTypeWithNs_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x001283DC File Offset: 0x001265DC
		public unsafe static string XmlNsForClrTypeWithNsAndAssembly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321058, XrefRangeEnd = 1321060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_get_XmlNsForClrTypeWithNsAndAssembly_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x00128418 File Offset: 0x00126618
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1321084, RefRangeEnd = 1321090, XrefRangeStart = 1321060, XrefRangeEnd = 1321084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CodeXmlNamespaceForClrTypeNamespace(string typeNamespace, string assemblyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeNamespace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_CodeXmlNamespaceForClrTypeNamespace_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x00128484 File Offset: 0x00126684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321090, XrefRangeEnd = 1321093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNameKey(string name, string namspace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namspace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_GetNameKey_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x001284F0 File Offset: 0x001266F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1321101, RefRangeEnd = 1321103, XrefRangeStart = 1321093, XrefRangeEnd = 1321101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAssemblyName(MethodBase mb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_GetAssemblyName_Private_Static_String_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x00128544 File Offset: 0x00126744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321103, XrefRangeEnd = 1321111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetXmlElementForInteropType(Type type, out string xmlElement, out string xmlNamespace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_GetXmlElementForInteropType_Public_Static_Boolean_Type_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			xmlElement = IL2CPP.Il2CppStringToManaged(intPtr);
			xmlNamespace = IL2CPP.Il2CppStringToManaged(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x001285EC File Offset: 0x001267EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321111, XrefRangeEnd = 1321117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlNamespaceForMethodCall(MethodBase mb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_GetXmlNamespaceForMethodCall_Public_Static_String_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x00128640 File Offset: 0x00126840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321117, XrefRangeEnd = 1321123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlNamespaceForMethodResponse(MethodBase mb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_GetXmlNamespaceForMethodResponse_Public_Static_String_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x00128694 File Offset: 0x00126894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321123, XrefRangeEnd = 1321131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetXmlTypeForInteropType(Type type, out string xmlType, out string xmlTypeNamespace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_GetXmlTypeForInteropType_Public_Static_Boolean_Type_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			xmlType = IL2CPP.Il2CppStringToManaged(intPtr);
			xmlTypeNamespace = IL2CPP.Il2CppStringToManaged(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x0012873C File Offset: 0x0012693C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321131, XrefRangeEnd = 1321136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PreLoad(Assembly assembly)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_PreLoad_Public_Static_Void_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x00128788 File Offset: 0x00126988
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1321209, RefRangeEnd = 1321212, XrefRangeStart = 1321136, XrefRangeEnd = 1321209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PreLoad(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_PreLoad_Public_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x001287D4 File Offset: 0x001269D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1321226, RefRangeEnd = 1321227, XrefRangeStart = 1321212, XrefRangeEnd = 1321226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterInteropXmlElement(string xmlElement, string xmlNamespace, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlElement);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlNamespace);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_RegisterInteropXmlElement_Public_Static_Void_String_String_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x00128850 File Offset: 0x00126A50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1321241, RefRangeEnd = 1321243, XrefRangeStart = 1321227, XrefRangeEnd = 1321241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterInteropXmlType(string xmlType, string xmlTypeNamespace, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlTypeNamespace);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_RegisterInteropXmlType_Public_Static_Void_String_String_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x001288CC File Offset: 0x00126ACC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1321259, RefRangeEnd = 1321261, XrefRangeStart = 1321243, XrefRangeEnd = 1321259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncodeNs(string ns)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.NativeMethodInfoPtr_EncodeNs_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x00128920 File Offset: 0x00126B20
		// Note: this type is marked as 'beforefieldinit'.
		static SoapServices()
		{
			Il2CppClassPointerStore<SoapServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "SoapServices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapServices>.NativeClassPtr);
			SoapServices.NativeFieldInfoPtr__xmlTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, "_xmlTypes");
			SoapServices.NativeFieldInfoPtr__xmlElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, "_xmlElements");
			SoapServices.NativeFieldInfoPtr__soapActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, "_soapActions");
			SoapServices.NativeFieldInfoPtr__soapActionsMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, "_soapActionsMethods");
			SoapServices.NativeFieldInfoPtr__typeInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, "_typeInfos");
			SoapServices.NativeMethodInfoPtr_get_XmlNsForClrTypeWithAssembly_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670737);
			SoapServices.NativeMethodInfoPtr_get_XmlNsForClrTypeWithNs_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670738);
			SoapServices.NativeMethodInfoPtr_get_XmlNsForClrTypeWithNsAndAssembly_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670739);
			SoapServices.NativeMethodInfoPtr_CodeXmlNamespaceForClrTypeNamespace_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670740);
			SoapServices.NativeMethodInfoPtr_GetNameKey_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670741);
			SoapServices.NativeMethodInfoPtr_GetAssemblyName_Private_Static_String_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670742);
			SoapServices.NativeMethodInfoPtr_GetXmlElementForInteropType_Public_Static_Boolean_Type_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670743);
			SoapServices.NativeMethodInfoPtr_GetXmlNamespaceForMethodCall_Public_Static_String_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670744);
			SoapServices.NativeMethodInfoPtr_GetXmlNamespaceForMethodResponse_Public_Static_String_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670745);
			SoapServices.NativeMethodInfoPtr_GetXmlTypeForInteropType_Public_Static_Boolean_Type_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670746);
			SoapServices.NativeMethodInfoPtr_PreLoad_Public_Static_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670747);
			SoapServices.NativeMethodInfoPtr_PreLoad_Public_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670748);
			SoapServices.NativeMethodInfoPtr_RegisterInteropXmlElement_Public_Static_Void_String_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670749);
			SoapServices.NativeMethodInfoPtr_RegisterInteropXmlType_Public_Static_Void_String_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670750);
			SoapServices.NativeMethodInfoPtr_EncodeNs_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, 100670751);
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x0000215C File Offset: 0x0000035C
		public SoapServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060034ED RID: 13549 RVA: 0x00128AE0 File Offset: 0x00126CE0
		// (set) Token: 0x060034EE RID: 13550 RVA: 0x00128B0B File Offset: 0x00126D0B
		public unsafe static Hashtable _xmlTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SoapServices.NativeFieldInfoPtr__xmlTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SoapServices.NativeFieldInfoPtr__xmlTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060034EF RID: 13551 RVA: 0x00128B20 File Offset: 0x00126D20
		// (set) Token: 0x060034F0 RID: 13552 RVA: 0x00128B4B File Offset: 0x00126D4B
		public unsafe static Hashtable _xmlElements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SoapServices.NativeFieldInfoPtr__xmlElements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SoapServices.NativeFieldInfoPtr__xmlElements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060034F1 RID: 13553 RVA: 0x00128B60 File Offset: 0x00126D60
		// (set) Token: 0x060034F2 RID: 13554 RVA: 0x00128B8B File Offset: 0x00126D8B
		public unsafe static Hashtable _soapActions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SoapServices.NativeFieldInfoPtr__soapActions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SoapServices.NativeFieldInfoPtr__soapActions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060034F3 RID: 13555 RVA: 0x00128BA0 File Offset: 0x00126DA0
		// (set) Token: 0x060034F4 RID: 13556 RVA: 0x00128BCB File Offset: 0x00126DCB
		public unsafe static Hashtable _soapActionsMethods
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SoapServices.NativeFieldInfoPtr__soapActionsMethods, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SoapServices.NativeFieldInfoPtr__soapActionsMethods, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x060034F5 RID: 13557 RVA: 0x00128BE0 File Offset: 0x00126DE0
		// (set) Token: 0x060034F6 RID: 13558 RVA: 0x00128C0B File Offset: 0x00126E0B
		public unsafe static Hashtable _typeInfos
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SoapServices.NativeFieldInfoPtr__typeInfos, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SoapServices.NativeFieldInfoPtr__typeInfos, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E29 RID: 11817
		private static readonly IntPtr NativeFieldInfoPtr__xmlTypes;

		// Token: 0x04002E2A RID: 11818
		private static readonly IntPtr NativeFieldInfoPtr__xmlElements;

		// Token: 0x04002E2B RID: 11819
		private static readonly IntPtr NativeFieldInfoPtr__soapActions;

		// Token: 0x04002E2C RID: 11820
		private static readonly IntPtr NativeFieldInfoPtr__soapActionsMethods;

		// Token: 0x04002E2D RID: 11821
		private static readonly IntPtr NativeFieldInfoPtr__typeInfos;

		// Token: 0x04002E2E RID: 11822
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNsForClrTypeWithAssembly_Public_Static_get_String_0;

		// Token: 0x04002E2F RID: 11823
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNsForClrTypeWithNs_Public_Static_get_String_0;

		// Token: 0x04002E30 RID: 11824
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNsForClrTypeWithNsAndAssembly_Public_Static_get_String_0;

		// Token: 0x04002E31 RID: 11825
		private static readonly IntPtr NativeMethodInfoPtr_CodeXmlNamespaceForClrTypeNamespace_Public_Static_String_String_String_0;

		// Token: 0x04002E32 RID: 11826
		private static readonly IntPtr NativeMethodInfoPtr_GetNameKey_Private_Static_String_String_String_0;

		// Token: 0x04002E33 RID: 11827
		private static readonly IntPtr NativeMethodInfoPtr_GetAssemblyName_Private_Static_String_MethodBase_0;

		// Token: 0x04002E34 RID: 11828
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlElementForInteropType_Public_Static_Boolean_Type_byref_String_byref_String_0;

		// Token: 0x04002E35 RID: 11829
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlNamespaceForMethodCall_Public_Static_String_MethodBase_0;

		// Token: 0x04002E36 RID: 11830
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlNamespaceForMethodResponse_Public_Static_String_MethodBase_0;

		// Token: 0x04002E37 RID: 11831
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlTypeForInteropType_Public_Static_Boolean_Type_byref_String_byref_String_0;

		// Token: 0x04002E38 RID: 11832
		private static readonly IntPtr NativeMethodInfoPtr_PreLoad_Public_Static_Void_Assembly_0;

		// Token: 0x04002E39 RID: 11833
		private static readonly IntPtr NativeMethodInfoPtr_PreLoad_Public_Static_Void_Type_0;

		// Token: 0x04002E3A RID: 11834
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInteropXmlElement_Public_Static_Void_String_String_Type_0;

		// Token: 0x04002E3B RID: 11835
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInteropXmlType_Public_Static_Void_String_String_Type_0;

		// Token: 0x04002E3C RID: 11836
		private static readonly IntPtr NativeMethodInfoPtr_EncodeNs_Private_Static_String_String_0;

		// Token: 0x02000439 RID: 1081
		public class TypeInfo : Object
		{
			// Token: 0x060034F7 RID: 13559 RVA: 0x00128C20 File Offset: 0x00126E20
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoapServices.TypeInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapServices.TypeInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034F8 RID: 13560 RVA: 0x00128C6C File Offset: 0x00126E6C
			// Note: this type is marked as 'beforefieldinit'.
			static TypeInfo()
			{
				Il2CppClassPointerStore<SoapServices.TypeInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SoapServices>.NativeClassPtr, "TypeInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapServices.TypeInfo>.NativeClassPtr);
				SoapServices.TypeInfo.NativeFieldInfoPtr_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices.TypeInfo>.NativeClassPtr, "Attributes");
				SoapServices.TypeInfo.NativeFieldInfoPtr_Elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapServices.TypeInfo>.NativeClassPtr, "Elements");
				SoapServices.TypeInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapServices.TypeInfo>.NativeClassPtr, 100670753);
			}

			// Token: 0x060034F9 RID: 13561 RVA: 0x0000215C File Offset: 0x0000035C
			public TypeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BA2 RID: 2978
			// (get) Token: 0x060034FA RID: 13562 RVA: 0x00128CD4 File Offset: 0x00126ED4
			// (set) Token: 0x060034FB RID: 13563 RVA: 0x00128D08 File Offset: 0x00126F08
			public unsafe Hashtable Attributes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapServices.TypeInfo.NativeFieldInfoPtr_Attributes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapServices.TypeInfo.NativeFieldInfoPtr_Attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BA3 RID: 2979
			// (get) Token: 0x060034FC RID: 13564 RVA: 0x00128D30 File Offset: 0x00126F30
			// (set) Token: 0x060034FD RID: 13565 RVA: 0x00128D64 File Offset: 0x00126F64
			public unsafe Hashtable Elements
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapServices.TypeInfo.NativeFieldInfoPtr_Elements);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapServices.TypeInfo.NativeFieldInfoPtr_Elements), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002E3D RID: 11837
			private static readonly IntPtr NativeFieldInfoPtr_Attributes;

			// Token: 0x04002E3E RID: 11838
			private static readonly IntPtr NativeFieldInfoPtr_Elements;

			// Token: 0x04002E3F RID: 11839
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
