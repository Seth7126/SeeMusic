using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net
{
	// Token: 0x0200018E RID: 398
	public class WebClient : Component
	{
		// Token: 0x0600176E RID: 5998 RVA: 0x000794A8 File Offset: 0x000776A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591699, RefRangeEnd = 591701, XrefRangeStart = 591681, XrefRangeEnd = 591699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebClient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebClient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebClient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600176F RID: 5999 RVA: 0x000794F4 File Offset: 0x000776F4
		public unsafe ICredentials Credentials
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebClient.NativeMethodInfoPtr_get_Credentials_Public_get_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x0007954C File Offset: 0x0007774C
		public unsafe RequestCachePolicy CachePolicy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebClient.NativeMethodInfoPtr_get_CachePolicy_Public_get_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr3) : null;
			}
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x000795A4 File Offset: 0x000777A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591706, RefRangeEnd = 591708, XrefRangeStart = 591701, XrefRangeEnd = 591706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual WebRequest GetWebRequest(Uri address)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebClient.NativeMethodInfoPtr_GetWebRequest_Protected_Virtual_New_WebRequest_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0007961C File Offset: 0x0007781C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591751, RefRangeEnd = 591752, XrefRangeStart = 591708, XrefRangeEnd = 591751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyHeadersTo(WebRequest request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebClient.NativeMethodInfoPtr_CopyHeadersTo_Private_Void_WebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00079678 File Offset: 0x00077878
		// Note: this type is marked as 'beforefieldinit'.
		static WebClient()
		{
			Il2CppClassPointerStore<WebClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebClient>.NativeClassPtr);
			WebClient.NativeFieldInfoPtr__credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_credentials");
			WebClient.NativeFieldInfoPtr__headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_headers");
			WebClient.NativeFieldInfoPtr__encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_encoding");
			WebClient.NativeFieldInfoPtr__method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_method");
			WebClient.NativeFieldInfoPtr__contentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_contentLength");
			WebClient.NativeFieldInfoPtr__proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_proxy");
			WebClient.NativeFieldInfoPtr__proxySet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "_proxySet");
			WebClient.NativeFieldInfoPtr_field_Private_RequestCachePolicy_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "<CachePolicy>k__BackingField");
			WebClient.NativeFieldInfoPtr_s_parseContentTypeSeparators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "s_parseContentTypeSeparators");
			WebClient.NativeFieldInfoPtr_s_knownEncodings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebClient>.NativeClassPtr, "s_knownEncodings");
			WebClient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebClient>.NativeClassPtr, 100666337);
			WebClient.NativeMethodInfoPtr_get_Credentials_Public_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebClient>.NativeClassPtr, 100666338);
			WebClient.NativeMethodInfoPtr_get_CachePolicy_Public_get_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebClient>.NativeClassPtr, 100666339);
			WebClient.NativeMethodInfoPtr_GetWebRequest_Protected_Virtual_New_WebRequest_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebClient>.NativeClassPtr, 100666340);
			WebClient.NativeMethodInfoPtr_CopyHeadersTo_Private_Void_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebClient>.NativeClassPtr, 100666341);
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00030B70 File Offset: 0x0002ED70
		public WebClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001775 RID: 6005 RVA: 0x000797D4 File Offset: 0x000779D4
		// (set) Token: 0x06001776 RID: 6006 RVA: 0x00079808 File Offset: 0x00077A08
		public unsafe ICredentials _credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x00079830 File Offset: 0x00077A30
		// (set) Token: 0x06001778 RID: 6008 RVA: 0x00079864 File Offset: 0x00077A64
		public unsafe WebHeaderCollection _headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x0007988C File Offset: 0x00077A8C
		// (set) Token: 0x0600177A RID: 6010 RVA: 0x000798C0 File Offset: 0x00077AC0
		public unsafe Encoding _encoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__encoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x000798E8 File Offset: 0x00077AE8
		// (set) Token: 0x0600177C RID: 6012 RVA: 0x00079911 File Offset: 0x00077B11
		public unsafe string _method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__method);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__method), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x00079938 File Offset: 0x00077B38
		// (set) Token: 0x0600177E RID: 6014 RVA: 0x00079960 File Offset: 0x00077B60
		public unsafe long _contentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__contentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__contentLength)) = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x00079984 File Offset: 0x00077B84
		// (set) Token: 0x06001780 RID: 6016 RVA: 0x000799B8 File Offset: 0x00077BB8
		public unsafe IWebProxy _proxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__proxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x000799E0 File Offset: 0x00077BE0
		// (set) Token: 0x06001782 RID: 6018 RVA: 0x00079A08 File Offset: 0x00077C08
		public unsafe bool _proxySet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__proxySet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr__proxySet)) = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x00079A2C File Offset: 0x00077C2C
		// (set) Token: 0x06001784 RID: 6020 RVA: 0x00079A60 File Offset: 0x00077C60
		public unsafe RequestCachePolicy field_Private_RequestCachePolicy_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr_field_Private_RequestCachePolicy_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebClient.NativeFieldInfoPtr_field_Private_RequestCachePolicy_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x00079A88 File Offset: 0x00077C88
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x00079AB3 File Offset: 0x00077CB3
		public unsafe static Il2CppStructArray<char> s_parseContentTypeSeparators
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebClient.NativeFieldInfoPtr_s_parseContentTypeSeparators, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebClient.NativeFieldInfoPtr_s_parseContentTypeSeparators, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x00079AC8 File Offset: 0x00077CC8
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x00079AF3 File Offset: 0x00077CF3
		public unsafe static Il2CppReferenceArray<Encoding> s_knownEncodings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebClient.NativeFieldInfoPtr_s_knownEncodings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Encoding>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebClient.NativeFieldInfoPtr_s_knownEncodings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001340 RID: 4928
		private static readonly IntPtr NativeFieldInfoPtr__credentials;

		// Token: 0x04001341 RID: 4929
		private static readonly IntPtr NativeFieldInfoPtr__headers;

		// Token: 0x04001342 RID: 4930
		private static readonly IntPtr NativeFieldInfoPtr__encoding;

		// Token: 0x04001343 RID: 4931
		private static readonly IntPtr NativeFieldInfoPtr__method;

		// Token: 0x04001344 RID: 4932
		private static readonly IntPtr NativeFieldInfoPtr__contentLength;

		// Token: 0x04001345 RID: 4933
		private static readonly IntPtr NativeFieldInfoPtr__proxy;

		// Token: 0x04001346 RID: 4934
		private static readonly IntPtr NativeFieldInfoPtr__proxySet;

		// Token: 0x04001347 RID: 4935
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RequestCachePolicy_0;

		// Token: 0x04001348 RID: 4936
		private static readonly IntPtr NativeFieldInfoPtr_s_parseContentTypeSeparators;

		// Token: 0x04001349 RID: 4937
		private static readonly IntPtr NativeFieldInfoPtr_s_knownEncodings;

		// Token: 0x0400134A RID: 4938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400134B RID: 4939
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Public_get_ICredentials_0;

		// Token: 0x0400134C RID: 4940
		private static readonly IntPtr NativeMethodInfoPtr_get_CachePolicy_Public_get_RequestCachePolicy_0;

		// Token: 0x0400134D RID: 4941
		private static readonly IntPtr NativeMethodInfoPtr_GetWebRequest_Protected_Virtual_New_WebRequest_Uri_0;

		// Token: 0x0400134E RID: 4942
		private static readonly IntPtr NativeMethodInfoPtr_CopyHeadersTo_Private_Void_WebRequest_0;
	}
}
