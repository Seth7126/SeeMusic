using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppSystem.Net
{
	// Token: 0x0200018A RID: 394
	public class FtpWebResponse : WebResponse
	{
		// Token: 0x06001726 RID: 5926 RVA: 0x000779B8 File Offset: 0x00075BB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591575, RefRangeEnd = 591577, XrefRangeStart = 591558, XrefRangeEnd = 591575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FtpWebResponse(Stream responseStream, long contentLength, Uri responseUri, FtpStatusCode statusCode, string statusLine, DateTime lastModified, string bannerMessage, string welcomeMessage, string exitMessage)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(responseStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contentLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(responseUri);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref statusCode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(statusLine);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastModified;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(bannerMessage);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(welcomeMessage);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(exitMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebResponse.NativeMethodInfoPtr__ctor_Internal_Void_Stream_Int64_Uri_FtpStatusCode_String_DateTime_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00077ACC File Offset: 0x00075CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591577, XrefRangeEnd = 591579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateStatus(FtpStatusCode statusCode, string statusLine, string exitMessage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref statusCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(statusLine);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(exitMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebResponse.NativeMethodInfoPtr_UpdateStatus_Internal_Void_FtpStatusCode_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00077B50 File Offset: 0x00075D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591579, XrefRangeEnd = 591589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Stream GetResponseStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpWebResponse.NativeMethodInfoPtr_GetResponseStream_Public_Virtual_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00077BB4 File Offset: 0x00075DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591589, XrefRangeEnd = 591596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetResponseStream(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebResponse.NativeMethodInfoPtr_SetResponseStream_Internal_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00077C10 File Offset: 0x00075E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591596, XrefRangeEnd = 591612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpWebResponse.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x00077C60 File Offset: 0x00075E60
		public unsafe override WebHeaderCollection Headers
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591612, XrefRangeEnd = 591621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpWebResponse.NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00077CC4 File Offset: 0x00075EC4
		public unsafe override Uri ResponseUri
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpWebResponse.NativeMethodInfoPtr_get_ResponseUri_Public_Virtual_get_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x00077D28 File Offset: 0x00075F28
		public unsafe FtpStatusCode StatusCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebResponse.NativeMethodInfoPtr_get_StatusCode_Public_get_FtpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00077D78 File Offset: 0x00075F78
		// Note: this type is marked as 'beforefieldinit'.
		static FtpWebResponse()
		{
			Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "FtpWebResponse");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr);
			FtpWebResponse.NativeFieldInfoPtr__responseStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_responseStream");
			FtpWebResponse.NativeFieldInfoPtr__contentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_contentLength");
			FtpWebResponse.NativeFieldInfoPtr__responseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_responseUri");
			FtpWebResponse.NativeFieldInfoPtr__statusCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_statusCode");
			FtpWebResponse.NativeFieldInfoPtr__statusLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_statusLine");
			FtpWebResponse.NativeFieldInfoPtr__ftpRequestHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_ftpRequestHeaders");
			FtpWebResponse.NativeFieldInfoPtr__lastModified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_lastModified");
			FtpWebResponse.NativeFieldInfoPtr__bannerMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_bannerMessage");
			FtpWebResponse.NativeFieldInfoPtr__welcomeMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_welcomeMessage");
			FtpWebResponse.NativeFieldInfoPtr__exitMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "_exitMessage");
			FtpWebResponse.NativeMethodInfoPtr__ctor_Internal_Void_Stream_Int64_Uri_FtpStatusCode_String_DateTime_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666295);
			FtpWebResponse.NativeMethodInfoPtr_UpdateStatus_Internal_Void_FtpStatusCode_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666296);
			FtpWebResponse.NativeMethodInfoPtr_GetResponseStream_Public_Virtual_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666297);
			FtpWebResponse.NativeMethodInfoPtr_SetResponseStream_Internal_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666298);
			FtpWebResponse.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666299);
			FtpWebResponse.NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666300);
			FtpWebResponse.NativeMethodInfoPtr_get_ResponseUri_Public_Virtual_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666301);
			FtpWebResponse.NativeMethodInfoPtr_get_StatusCode_Public_get_FtpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, 100666302);
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00077F10 File Offset: 0x00076110
		public FtpWebResponse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x00077F1C File Offset: 0x0007611C
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x00077F50 File Offset: 0x00076150
		public unsafe Stream _responseStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__responseStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__responseStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x00077F78 File Offset: 0x00076178
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x00077FA0 File Offset: 0x000761A0
		public unsafe long _contentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__contentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__contentLength)) = value;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x00077FC4 File Offset: 0x000761C4
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x00077FF8 File Offset: 0x000761F8
		public unsafe Uri _responseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__responseUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__responseUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x00078020 File Offset: 0x00076220
		// (set) Token: 0x06001737 RID: 5943 RVA: 0x00078048 File Offset: 0x00076248
		public unsafe FtpStatusCode _statusCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__statusCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__statusCode)) = value;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x0007806C File Offset: 0x0007626C
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x00078095 File Offset: 0x00076295
		public unsafe string _statusLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__statusLine);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__statusLine), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x000780BC File Offset: 0x000762BC
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x000780F0 File Offset: 0x000762F0
		public unsafe WebHeaderCollection _ftpRequestHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__ftpRequestHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__ftpRequestHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x00078118 File Offset: 0x00076318
		// (set) Token: 0x0600173D RID: 5949 RVA: 0x00078140 File Offset: 0x00076340
		public unsafe DateTime _lastModified
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__lastModified);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__lastModified)) = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x00078164 File Offset: 0x00076364
		// (set) Token: 0x0600173F RID: 5951 RVA: 0x0007818D File Offset: 0x0007638D
		public unsafe string _bannerMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__bannerMessage);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__bannerMessage), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x000781B4 File Offset: 0x000763B4
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x000781DD File Offset: 0x000763DD
		public unsafe string _welcomeMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__welcomeMessage);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__welcomeMessage), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00078204 File Offset: 0x00076404
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x0007822D File Offset: 0x0007642D
		public unsafe string _exitMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__exitMessage);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebResponse.NativeFieldInfoPtr__exitMessage), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001303 RID: 4867
		private static readonly IntPtr NativeFieldInfoPtr__responseStream;

		// Token: 0x04001304 RID: 4868
		private static readonly IntPtr NativeFieldInfoPtr__contentLength;

		// Token: 0x04001305 RID: 4869
		private static readonly IntPtr NativeFieldInfoPtr__responseUri;

		// Token: 0x04001306 RID: 4870
		private static readonly IntPtr NativeFieldInfoPtr__statusCode;

		// Token: 0x04001307 RID: 4871
		private static readonly IntPtr NativeFieldInfoPtr__statusLine;

		// Token: 0x04001308 RID: 4872
		private static readonly IntPtr NativeFieldInfoPtr__ftpRequestHeaders;

		// Token: 0x04001309 RID: 4873
		private static readonly IntPtr NativeFieldInfoPtr__lastModified;

		// Token: 0x0400130A RID: 4874
		private static readonly IntPtr NativeFieldInfoPtr__bannerMessage;

		// Token: 0x0400130B RID: 4875
		private static readonly IntPtr NativeFieldInfoPtr__welcomeMessage;

		// Token: 0x0400130C RID: 4876
		private static readonly IntPtr NativeFieldInfoPtr__exitMessage;

		// Token: 0x0400130D RID: 4877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_Int64_Uri_FtpStatusCode_String_DateTime_String_String_String_0;

		// Token: 0x0400130E RID: 4878
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStatus_Internal_Void_FtpStatusCode_String_String_0;

		// Token: 0x0400130F RID: 4879
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseStream_Public_Virtual_Stream_0;

		// Token: 0x04001310 RID: 4880
		private static readonly IntPtr NativeMethodInfoPtr_SetResponseStream_Internal_Void_Stream_0;

		// Token: 0x04001311 RID: 4881
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x04001312 RID: 4882
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0;

		// Token: 0x04001313 RID: 4883
		private static readonly IntPtr NativeMethodInfoPtr_get_ResponseUri_Public_Virtual_get_Uri_0;

		// Token: 0x04001314 RID: 4884
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusCode_Public_get_FtpStatusCode_0;

		// Token: 0x0200018B RID: 395
		public sealed class EmptyStream : MemoryStream
		{
			// Token: 0x06001744 RID: 5956 RVA: 0x00078254 File Offset: 0x00076454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591552, XrefRangeEnd = 591558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EmptyStream()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpWebResponse.EmptyStream>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebResponse.EmptyStream.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001745 RID: 5957 RVA: 0x0007829F File Offset: 0x0007649F
			// Note: this type is marked as 'beforefieldinit'.
			static EmptyStream()
			{
				Il2CppClassPointerStore<FtpWebResponse.EmptyStream>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FtpWebResponse>.NativeClassPtr, "EmptyStream");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpWebResponse.EmptyStream>.NativeClassPtr);
				FtpWebResponse.EmptyStream.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebResponse.EmptyStream>.NativeClassPtr, 100666303);
			}

			// Token: 0x06001746 RID: 5958 RVA: 0x000782D3 File Offset: 0x000764D3
			public EmptyStream(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001315 RID: 4885
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
		}
	}
}
