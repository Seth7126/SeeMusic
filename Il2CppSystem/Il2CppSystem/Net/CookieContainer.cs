using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Net
{
	// Token: 0x020001D0 RID: 464
	[Serializable]
	public class CookieContainer : Object
	{
		// Token: 0x06001A8F RID: 6799 RVA: 0x00087BA4 File Offset: 0x00085DA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 594619, RefRangeEnd = 594621, XrefRangeStart = 594605, XrefRangeEnd = 594619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x00087BF0 File Offset: 0x00085DF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 594627, RefRangeEnd = 594629, XrefRangeStart = 594621, XrefRangeEnd = 594627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRemoveDomain(string key, PathList value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_AddRemoveDomain_Private_Void_String_PathList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00087C64 File Offset: 0x00085E64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594686, RefRangeEnd = 594687, XrefRangeStart = 594629, XrefRangeEnd = 594686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Cookie cookie, bool throwOnError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookie);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_Add_Internal_Void_Cookie_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00087CD0 File Offset: 0x00085ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 594795, RefRangeEnd = 594797, XrefRangeStart = 594687, XrefRangeEnd = 594795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AgeCookies(string domain)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(domain);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_AgeCookies_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00087D38 File Offset: 0x00085F38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594804, RefRangeEnd = 594805, XrefRangeStart = 594797, XrefRangeEnd = 594804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ExpireCollection(CookieCollection cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_ExpireCollection_Private_Int32_CookieCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00087DA0 File Offset: 0x00085FA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594826, RefRangeEnd = 594827, XrefRangeStart = 594805, XrefRangeEnd = 594826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLocalDomain(string host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_IsLocalDomain_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x00087E08 File Offset: 0x00086008
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 594891, RefRangeEnd = 594893, XrefRangeStart = 594827, XrefRangeEnd = 594891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieCollection CookieCutter(Uri uri, string headerName, string setCookieHeader, bool isThrow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(headerName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(setCookieHeader);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isThrow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_CookieCutter_Internal_CookieCollection_Uri_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CookieCollection>(intPtr3) : null;
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x00087EB8 File Offset: 0x000860B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594941, RefRangeEnd = 594942, XrefRangeStart = 594893, XrefRangeEnd = 594941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieCollection InternalGetCookies(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_InternalGetCookies_Internal_CookieCollection_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CookieCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x00087F28 File Offset: 0x00086128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595008, RefRangeEnd = 595010, XrefRangeStart = 594942, XrefRangeEnd = 595008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildCookieCollectionFromDomainMatches(Uri uri, bool isSecure, int port, CookieCollection cookies, List<string> domainAttribute, bool matchOnlyPlainCookie)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSecure;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cookies);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(domainAttribute);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchOnlyPlainCookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_BuildCookieCollectionFromDomainMatches_Private_Void_Uri_Boolean_Int32_CookieCollection_List_1_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x00087FEC File Offset: 0x000861EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595020, RefRangeEnd = 595022, XrefRangeStart = 595010, XrefRangeEnd = 595020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeUpdateCollections(CookieCollection destination, CookieCollection source, int port, bool isSecure, bool isPlainOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSecure;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPlainOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_MergeUpdateCollections_Private_Void_CookieCollection_CookieCollection_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x00088098 File Offset: 0x00086298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595022, XrefRangeEnd = 595027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetCookieHeader(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_GetCookieHeader_Public_String_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x000880FC File Offset: 0x000862FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595066, RefRangeEnd = 595068, XrefRangeStart = 595027, XrefRangeEnd = 595066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetCookieHeader(Uri uri, out string optCookie2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CookieContainer.NativeMethodInfoPtr_GetCookieHeader_Internal_String_Uri_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			optCookie2 = IL2CPP.Il2CppStringToManaged(intPtr);
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00088188 File Offset: 0x00086388
		// Note: this type is marked as 'beforefieldinit'.
		static CookieContainer()
		{
			Il2CppClassPointerStore<CookieContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "CookieContainer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr);
			CookieContainer.NativeFieldInfoPtr_HeaderInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "HeaderInfo");
			CookieContainer.NativeFieldInfoPtr_m_domainTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "m_domainTable");
			CookieContainer.NativeFieldInfoPtr_m_maxCookieSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "m_maxCookieSize");
			CookieContainer.NativeFieldInfoPtr_m_maxCookies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "m_maxCookies");
			CookieContainer.NativeFieldInfoPtr_m_maxCookiesPerDomain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "m_maxCookiesPerDomain");
			CookieContainer.NativeFieldInfoPtr_m_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "m_count");
			CookieContainer.NativeFieldInfoPtr_m_fqdnMyDomain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, "m_fqdnMyDomain");
			CookieContainer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666691);
			CookieContainer.NativeMethodInfoPtr_AddRemoveDomain_Private_Void_String_PathList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666692);
			CookieContainer.NativeMethodInfoPtr_Add_Internal_Void_Cookie_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666693);
			CookieContainer.NativeMethodInfoPtr_AgeCookies_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666694);
			CookieContainer.NativeMethodInfoPtr_ExpireCollection_Private_Int32_CookieCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666695);
			CookieContainer.NativeMethodInfoPtr_IsLocalDomain_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666696);
			CookieContainer.NativeMethodInfoPtr_CookieCutter_Internal_CookieCollection_Uri_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666697);
			CookieContainer.NativeMethodInfoPtr_InternalGetCookies_Internal_CookieCollection_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666698);
			CookieContainer.NativeMethodInfoPtr_BuildCookieCollectionFromDomainMatches_Private_Void_Uri_Boolean_Int32_CookieCollection_List_1_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666699);
			CookieContainer.NativeMethodInfoPtr_MergeUpdateCollections_Private_Void_CookieCollection_CookieCollection_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666700);
			CookieContainer.NativeMethodInfoPtr_GetCookieHeader_Public_String_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666701);
			CookieContainer.NativeMethodInfoPtr_GetCookieHeader_Internal_String_Uri_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieContainer>.NativeClassPtr, 100666702);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x0000257C File Offset: 0x0000077C
		public CookieContainer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x00088334 File Offset: 0x00086534
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x0008835F File Offset: 0x0008655F
		public unsafe static Il2CppReferenceArray<HeaderVariantInfo> HeaderInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CookieContainer.NativeFieldInfoPtr_HeaderInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HeaderVariantInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CookieContainer.NativeFieldInfoPtr_HeaderInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x00088374 File Offset: 0x00086574
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x000883A8 File Offset: 0x000865A8
		public unsafe Hashtable m_domainTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_domainTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_domainTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x000883D0 File Offset: 0x000865D0
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x000883F8 File Offset: 0x000865F8
		public unsafe int m_maxCookieSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_maxCookieSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_maxCookieSize)) = value;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x0008841C File Offset: 0x0008661C
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x00088444 File Offset: 0x00086644
		public unsafe int m_maxCookies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_maxCookies);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_maxCookies)) = value;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x00088468 File Offset: 0x00086668
		// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x00088490 File Offset: 0x00086690
		public unsafe int m_maxCookiesPerDomain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_maxCookiesPerDomain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_maxCookiesPerDomain)) = value;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x000884B4 File Offset: 0x000866B4
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x000884DC File Offset: 0x000866DC
		public unsafe int m_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_count)) = value;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x00088500 File Offset: 0x00086700
		// (set) Token: 0x06001AAA RID: 6826 RVA: 0x00088529 File Offset: 0x00086729
		public unsafe string m_fqdnMyDomain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_fqdnMyDomain);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieContainer.NativeFieldInfoPtr_m_fqdnMyDomain), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040015ED RID: 5613
		private static readonly IntPtr NativeFieldInfoPtr_HeaderInfo;

		// Token: 0x040015EE RID: 5614
		private static readonly IntPtr NativeFieldInfoPtr_m_domainTable;

		// Token: 0x040015EF RID: 5615
		private static readonly IntPtr NativeFieldInfoPtr_m_maxCookieSize;

		// Token: 0x040015F0 RID: 5616
		private static readonly IntPtr NativeFieldInfoPtr_m_maxCookies;

		// Token: 0x040015F1 RID: 5617
		private static readonly IntPtr NativeFieldInfoPtr_m_maxCookiesPerDomain;

		// Token: 0x040015F2 RID: 5618
		private static readonly IntPtr NativeFieldInfoPtr_m_count;

		// Token: 0x040015F3 RID: 5619
		private static readonly IntPtr NativeFieldInfoPtr_m_fqdnMyDomain;

		// Token: 0x040015F4 RID: 5620
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040015F5 RID: 5621
		private static readonly IntPtr NativeMethodInfoPtr_AddRemoveDomain_Private_Void_String_PathList_0;

		// Token: 0x040015F6 RID: 5622
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_Cookie_Boolean_0;

		// Token: 0x040015F7 RID: 5623
		private static readonly IntPtr NativeMethodInfoPtr_AgeCookies_Private_Boolean_String_0;

		// Token: 0x040015F8 RID: 5624
		private static readonly IntPtr NativeMethodInfoPtr_ExpireCollection_Private_Int32_CookieCollection_0;

		// Token: 0x040015F9 RID: 5625
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalDomain_Internal_Boolean_String_0;

		// Token: 0x040015FA RID: 5626
		private static readonly IntPtr NativeMethodInfoPtr_CookieCutter_Internal_CookieCollection_Uri_String_String_Boolean_0;

		// Token: 0x040015FB RID: 5627
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetCookies_Internal_CookieCollection_Uri_0;

		// Token: 0x040015FC RID: 5628
		private static readonly IntPtr NativeMethodInfoPtr_BuildCookieCollectionFromDomainMatches_Private_Void_Uri_Boolean_Int32_CookieCollection_List_1_String_Boolean_0;

		// Token: 0x040015FD RID: 5629
		private static readonly IntPtr NativeMethodInfoPtr_MergeUpdateCollections_Private_Void_CookieCollection_CookieCollection_Int32_Boolean_Boolean_0;

		// Token: 0x040015FE RID: 5630
		private static readonly IntPtr NativeMethodInfoPtr_GetCookieHeader_Public_String_Uri_0;

		// Token: 0x040015FF RID: 5631
		private static readonly IntPtr NativeMethodInfoPtr_GetCookieHeader_Internal_String_Uri_byref_String_0;
	}
}
