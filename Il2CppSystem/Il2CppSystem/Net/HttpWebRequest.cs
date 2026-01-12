using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Net.Security;
using Il2CppMono.Security.Interface;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Security.Cryptography.X509Certificates;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x020001F3 RID: 499
	[Serializable]
	public class HttpWebRequest : WebRequest
	{
		// Token: 0x06001C53 RID: 7251 RVA: 0x000909A4 File Offset: 0x0008EBA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 597203, RefRangeEnd = 597205, XrefRangeStart = 597166, XrefRangeEnd = 597203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpWebRequest(Uri uri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr__ctor_Public_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00090A08 File Offset: 0x0008EC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597205, XrefRangeEnd = 597233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00090A88 File Offset: 0x0008EC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597233, XrefRangeEnd = 597237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAuthorization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_ResetAuthorization_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00090ACC File Offset: 0x0008ECCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 597243, RefRangeEnd = 597245, XrefRangeStart = 597237, XrefRangeEnd = 597243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpecialHeaders(string HeaderName, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(HeaderName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_SetSpecialHeaders_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008C8 RID: 2248
		// (set) Token: 0x06001C57 RID: 7255 RVA: 0x00090B40 File Offset: 0x0008ED40
		public unsafe string Accept
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597255, RefRangeEnd = 597256, XrefRangeStart = 597245, XrefRangeEnd = 597255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_Accept_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x00090B9C File Offset: 0x0008ED9C
		public unsafe Uri Address
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_Address_Public_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (set) Token: 0x06001C59 RID: 7257 RVA: 0x00090BF4 File Offset: 0x0008EDF4
		public unsafe virtual bool AllowAutoRedirect
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_AllowAutoRedirect_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x00090C54 File Offset: 0x0008EE54
		// (set) Token: 0x06001C5B RID: 7259 RVA: 0x00090CB0 File Offset: 0x0008EEB0
		public unsafe virtual bool AllowWriteStreamBuffering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_AllowWriteStreamBuffering_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_AllowWriteStreamBuffering_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x00090D10 File Offset: 0x0008EF10
		// (set) Token: 0x06001C5D RID: 7261 RVA: 0x00090D60 File Offset: 0x0008EF60
		public unsafe DecompressionMethods AutomaticDecompression
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_AutomaticDecompression_Public_get_DecompressionMethods_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597256, RefRangeEnd = 597257, XrefRangeStart = 597256, XrefRangeEnd = 597256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_AutomaticDecompression_Public_set_Void_DecompressionMethods_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x00090DB4 File Offset: 0x0008EFB4
		public unsafe bool InternalAllowBuffering
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 597257, RefRangeEnd = 597259, XrefRangeStart = 597257, XrefRangeEnd = 597257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_InternalAllowBuffering_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001C5F RID: 7263 RVA: 0x00090E04 File Offset: 0x0008F004
		public unsafe bool MethodWithBuffer
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 597274, RefRangeEnd = 597276, XrefRangeStart = 597259, XrefRangeEnd = 597274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_MethodWithBuffer_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x00090E54 File Offset: 0x0008F054
		public unsafe MobileTlsProvider TlsProvider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_TlsProvider_Internal_get_MobileTlsProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr3) : null;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x00090EAC File Offset: 0x0008F0AC
		public unsafe MonoTlsSettings TlsSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_TlsSettings_Internal_get_MonoTlsSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00090F04 File Offset: 0x0008F104
		public unsafe X509CertificateCollection ClientCertificates
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597281, RefRangeEnd = 597282, XrefRangeStart = 597276, XrefRangeEnd = 597281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (set) Token: 0x06001C63 RID: 7267 RVA: 0x00090F5C File Offset: 0x0008F15C
		public unsafe string Connection
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597315, RefRangeEnd = 597316, XrefRangeStart = 597282, XrefRangeEnd = 597315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_Connection_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (set) Token: 0x06001C64 RID: 7268 RVA: 0x00090FB8 File Offset: 0x0008F1B8
		public unsafe override string ConnectionGroupName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0009101C File Offset: 0x0008F21C
		// (set) Token: 0x06001C66 RID: 7270 RVA: 0x00091078 File Offset: 0x0008F278
		public unsafe override long ContentLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_ContentLength_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_ContentLength_Public_Virtual_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (set) Token: 0x06001C67 RID: 7271 RVA: 0x000910D8 File Offset: 0x0008F2D8
		public unsafe long InternalContentLength
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_InternalContentLength_Internal_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x0009112C File Offset: 0x0008F32C
		// (set) Token: 0x06001C69 RID: 7273 RVA: 0x0009117C File Offset: 0x0008F37C
		public unsafe bool ThrowOnError
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ThrowOnError_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_ThrowOnError_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (set) Token: 0x06001C6A RID: 7274 RVA: 0x000911D0 File Offset: 0x0008F3D0
		public unsafe override string ContentType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597316, XrefRangeEnd = 597319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_ContentType_Public_Virtual_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (set) Token: 0x06001C6B RID: 7275 RVA: 0x00091234 File Offset: 0x0008F434
		public unsafe virtual CookieContainer CookieContainer
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_CookieContainer_Public_Virtual_New_set_Void_CookieContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x00091298 File Offset: 0x0008F498
		// (set) Token: 0x06001C6D RID: 7277 RVA: 0x000912FC File Offset: 0x0008F4FC
		public unsafe override ICredentials Credentials
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_Credentials_Public_Virtual_get_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_Credentials_Public_Virtual_set_Void_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x00091360 File Offset: 0x0008F560
		public unsafe static int DefaultMaximumErrorResponseLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597319, XrefRangeEnd = 597323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_DefaultMaximumErrorResponseLength_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008DB RID: 2267
		// (set) Token: 0x06001C6F RID: 7279 RVA: 0x000913A4 File Offset: 0x0008F5A4
		public unsafe string Expect
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597349, RefRangeEnd = 597350, XrefRangeStart = 597323, XrefRangeEnd = 597349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_Expect_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x00091400 File Offset: 0x0008F600
		// (set) Token: 0x06001C71 RID: 7281 RVA: 0x00091464 File Offset: 0x0008F664
		public unsafe override WebHeaderCollection Headers
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597350, XrefRangeEnd = 597366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_Headers_Public_Virtual_set_Void_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x000914C8 File Offset: 0x0008F6C8
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x00091514 File Offset: 0x0008F714
		public unsafe string Host
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 597373, RefRangeEnd = 597376, XrefRangeStart = 597366, XrefRangeEnd = 597373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_Host_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 597391, RefRangeEnd = 597393, XrefRangeStart = 597376, XrefRangeEnd = 597391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_Host_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00091570 File Offset: 0x0008F770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597393, XrefRangeEnd = 597403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetHostUri(string hostName, out Uri hostUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_TryGetHostUri_Private_Boolean_String_byref_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			hostUri = ((intPtr4 == 0) ? null : new Uri(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x00091608 File Offset: 0x0008F808
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x00091658 File Offset: 0x0008F858
		public unsafe bool KeepAlive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_KeepAlive_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DF RID: 2271
		// (set) Token: 0x06001C77 RID: 7287 RVA: 0x000916AC File Offset: 0x0008F8AC
		public unsafe int MaximumAutomaticRedirections
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597403, RefRangeEnd = 597404, XrefRangeStart = 597403, XrefRangeEnd = 597403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_MaximumAutomaticRedirections_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x00091700 File Offset: 0x0008F900
		public unsafe static int DefaultMaximumResponseHeadersLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597404, XrefRangeEnd = 597408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_DefaultMaximumResponseHeadersLength_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x00091744 File Offset: 0x0008F944
		public unsafe int ReadWriteTimeout
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ReadWriteTimeout_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x00091794 File Offset: 0x0008F994
		// (set) Token: 0x06001C7B RID: 7291 RVA: 0x000917EC File Offset: 0x0008F9EC
		public unsafe override string Method
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_Method_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597408, XrefRangeEnd = 597440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_Method_Public_Virtual_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (set) Token: 0x06001C7C RID: 7292 RVA: 0x00091850 File Offset: 0x0008FA50
		public unsafe override bool PreAuthenticate
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000918B0 File Offset: 0x0008FAB0
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x00091908 File Offset: 0x0008FB08
		public unsafe Version ProtocolVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ProtocolVersion_Public_get_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597458, RefRangeEnd = 597459, XrefRangeStart = 597440, XrefRangeEnd = 597458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_ProtocolVersion_Public_set_Void_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x00091964 File Offset: 0x0008FB64
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x000919C8 File Offset: 0x0008FBC8
		public unsafe override IWebProxy Proxy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_Proxy_Public_Virtual_get_IWebProxy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597459, XrefRangeEnd = 597469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_Proxy_Public_Virtual_set_Void_IWebProxy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (set) Token: 0x06001C81 RID: 7297 RVA: 0x00091A2C File Offset: 0x0008FC2C
		public unsafe string Referer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597483, RefRangeEnd = 597484, XrefRangeStart = 597469, XrefRangeEnd = 597483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_Referer_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x00091A88 File Offset: 0x0008FC88
		public unsafe override Uri RequestUri
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_RequestUri_Public_Virtual_get_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x00091AEC File Offset: 0x0008FCEC
		// (set) Token: 0x06001C84 RID: 7300 RVA: 0x00091B3C File Offset: 0x0008FD3C
		public unsafe bool SendChunked
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_SendChunked_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597484, RefRangeEnd = 597485, XrefRangeStart = 597484, XrefRangeEnd = 597484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_SendChunked_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x00091B90 File Offset: 0x0008FD90
		public unsafe ServicePoint ServicePoint
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 597486, RefRangeEnd = 597492, XrefRangeStart = 597485, XrefRangeEnd = 597486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x00091BE8 File Offset: 0x0008FDE8
		public unsafe ServicePoint ServicePointNoLock
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ServicePointNoLock_Internal_get_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x00091C40 File Offset: 0x0008FE40
		// (set) Token: 0x06001C88 RID: 7304 RVA: 0x00091C9C File Offset: 0x0008FE9C
		public unsafe override int Timeout
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_Timeout_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_set_Timeout_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x00091CFC File Offset: 0x0008FEFC
		public unsafe string TransferEncoding
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597496, RefRangeEnd = 597497, XrefRangeStart = 597492, XrefRangeEnd = 597496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_TransferEncoding_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x00091D48 File Offset: 0x0008FF48
		public unsafe override bool UseDefaultCredentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597497, XrefRangeEnd = 597501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008EE RID: 2286
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x00091DA4 File Offset: 0x0008FFA4
		public unsafe string UserAgent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 597505, RefRangeEnd = 597506, XrefRangeStart = 597501, XrefRangeEnd = 597505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_UserAgent_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x00091E00 File Offset: 0x00090000
		public unsafe bool UnsafeAuthenticatedConnectionSharing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_UnsafeAuthenticatedConnectionSharing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001C8D RID: 7309 RVA: 0x00091E50 File Offset: 0x00090050
		// (set) Token: 0x06001C8E RID: 7310 RVA: 0x00091EA0 File Offset: 0x000900A0
		public unsafe bool ExpectContinue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ExpectContinue_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_ExpectContinue_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x00091EF4 File Offset: 0x000900F4
		public unsafe Uri AuthUri
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_AuthUri_Internal_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x00091F4C File Offset: 0x0009014C
		public unsafe bool ProxyQuery
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ProxyQuery_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x00091F9C File Offset: 0x0009019C
		public unsafe ServerCertValidationCallback ServerCertValidationCallback
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_ServerCertValidationCallback_Internal_get_ServerCertValidationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServerCertValidationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00091FF4 File Offset: 0x000901F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 597515, RefRangeEnd = 597518, XrefRangeStart = 597506, XrefRangeEnd = 597515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicePoint GetServicePoint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetServicePoint_Internal_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x0009204C File Offset: 0x0009024C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 597532, RefRangeEnd = 597534, XrefRangeStart = 597518, XrefRangeEnd = 597532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebOperation SendRequest(bool redirecting, BufferOffsetSize writeBuffer, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref redirecting;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writeBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_SendRequest_Private_WebOperation_Boolean_BufferOffsetSize_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr3) : null;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000920EC File Offset: 0x000902EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597534, XrefRangeEnd = 597560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> MyGetRequestStreamAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_MyGetRequestStreamAsync_Private_Task_1_Stream_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x00092160 File Offset: 0x00090360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597560, XrefRangeEnd = 597571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IAsyncResult BeginGetRequestStream(AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_IAsyncResult_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x000921F0 File Offset: 0x000903F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597571, XrefRangeEnd = 597574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Stream EndGetRequestStream(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_Stream_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00092268 File Offset: 0x00090468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597574, XrefRangeEnd = 597584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Stream> GetRequestStreamAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_GetRequestStreamAsync_Public_Virtual_Task_1_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x000922CC File Offset: 0x000904CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597602, RefRangeEnd = 597603, XrefRangeStart = 597584, XrefRangeEnd = 597602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> RunWithTimeout<T>(Func<CancellationToken, Task<T>> func, int timeout, Action abort, Func<bool> aborted, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(abort);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aborted);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.MethodInfoStoreGeneric_RunWithTimeout_Internal_Static_Task_1_T_Func_2_CancellationToken_Task_1_T_Int32_Action_Func_1_Boolean_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x0009238C File Offset: 0x0009058C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597603, XrefRangeEnd = 597612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> RunWithTimeoutWorker<T>(Task<T> workerTask, int timeout, Action abort, Func<bool> aborted, CancellationTokenSource cts)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(workerTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(abort);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aborted);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.MethodInfoStoreGeneric_RunWithTimeoutWorker_Private_Static_Task_1_T_Task_1_T_Int32_Action_Func_1_Boolean_CancellationTokenSource_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00092448 File Offset: 0x00090648
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 597628, RefRangeEnd = 597631, XrefRangeStart = 597612, XrefRangeEnd = 597628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> RunWithTimeout<T>(Func<CancellationToken, Task<T>> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.MethodInfoStoreGeneric_RunWithTimeout_Private_Task_1_T_Func_2_CancellationToken_Task_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000924B8 File Offset: 0x000906B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597631, XrefRangeEnd = 597647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpWebResponse> MyGetResponseAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_MyGetResponseAsync_Private_Task_1_HttpWebResponse_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpWebResponse>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x0009252C File Offset: 0x0009072C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597647, XrefRangeEnd = 597663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ValueTuple<HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation>> GetResponseFromData(WebResponseStream stream, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetResponseFromData_Private_Task_1_ValueTuple_5_HttpWebResponse_Boolean_Boolean_BufferOffsetSize_WebOperation_WebResponseStream_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ValueTuple<HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation>>>(intPtr3) : null;
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000925B8 File Offset: 0x000907B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 597669, RefRangeEnd = 597671, XrefRangeStart = 597663, XrefRangeEnd = 597669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception FlattenException(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_FlattenException_Internal_Static_Exception_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00092618 File Offset: 0x00090818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597676, RefRangeEnd = 597677, XrefRangeStart = 597671, XrefRangeEnd = 597676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebException GetWebException(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetWebException_Private_WebException_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x00092688 File Offset: 0x00090888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597690, RefRangeEnd = 597691, XrefRangeStart = 597677, XrefRangeEnd = 597690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebException GetWebException(Exception e, bool aborted)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aborted;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetWebException_Private_Static_WebException_Exception_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x000926FC File Offset: 0x000908FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597701, RefRangeEnd = 597702, XrefRangeStart = 597691, XrefRangeEnd = 597701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebException CreateRequestAbortedException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_CreateRequestAbortedException_Internal_Static_WebException_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00092744 File Offset: 0x00090944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597702, XrefRangeEnd = 597733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IAsyncResult BeginGetResponse(AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_IAsyncResult_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000927D4 File Offset: 0x000909D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597733, XrefRangeEnd = 597736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_EndGetResponse_Public_Virtual_WebResponse_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebResponse>(intPtr3) : null;
			}
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x0009284C File Offset: 0x00090A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597736, XrefRangeEnd = 597739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override WebResponse GetResponse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_GetResponse_Public_Virtual_WebResponse_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebResponse>(intPtr3) : null;
		}

		// Token: 0x170008F4 RID: 2292
		// (set) Token: 0x06001CA4 RID: 7332 RVA: 0x000928B0 File Offset: 0x00090AB0
		public unsafe bool FinishedReading
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_set_FinishedReading_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x00092904 File Offset: 0x00090B04
		public unsafe bool Aborted
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 597740, RefRangeEnd = 597753, XrefRangeStart = 597739, XrefRangeEnd = 597740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_get_Aborted_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x00092954 File Offset: 0x00090B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597753, XrefRangeEnd = 597760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Abort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_Abort_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000929A4 File Offset: 0x00090BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597760, XrefRangeEnd = 597766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00092A1C File Offset: 0x00090C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597766, XrefRangeEnd = 597772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpWebRequest.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00092AA0 File Offset: 0x00090CA0
		[CallerCount(0)]
		public unsafe void CheckRequestStarted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_CheckRequestStarted_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00092AE4 File Offset: 0x00090CE4
		[CallerCount(0)]
		public unsafe void DoContinueDelegate(int statusCode, WebHeaderCollection headers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref statusCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_DoContinueDelegate_Internal_Void_Int32_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00092B50 File Offset: 0x00090D50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597779, RefRangeEnd = 597780, XrefRangeStart = 597772, XrefRangeEnd = 597779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RewriteRedirectToGet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_RewriteRedirectToGet_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00092B94 File Offset: 0x00090D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597780, XrefRangeEnd = 597800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Redirect(HttpStatusCode code, WebResponse response)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(response);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_Redirect_Private_Boolean_HttpStatusCode_WebResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x00092C10 File Offset: 0x00090E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597926, RefRangeEnd = 597927, XrefRangeStart = 597800, XrefRangeEnd = 597926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetHeaders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetHeaders_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00092C5C File Offset: 0x00090E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597927, XrefRangeEnd = 597947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoPreAuthenticate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_DoPreAuthenticate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00092CA0 File Offset: 0x00090EA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 597985, RefRangeEnd = 597986, XrefRangeStart = 597947, XrefRangeEnd = 597985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetRequestHeaders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetRequestHeaders_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00092CF8 File Offset: 0x00090EF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598006, RefRangeEnd = 598007, XrefRangeStart = 597986, XrefRangeEnd = 598006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<WebOperation, bool> HandleNtlmAuth(WebResponseStream stream, HttpWebResponse response, BufferOffsetSize writeBuffer, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(response);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writeBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_HandleNtlmAuth_Private_ValueTuple_2_WebOperation_Boolean_WebResponseStream_HttpWebResponse_BufferOffsetSize_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<WebOperation, bool>(intPtr);
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00092DA8 File Offset: 0x00090FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598007, XrefRangeEnd = 598009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckAuthorization(WebResponse response, HttpStatusCode code)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref code;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_CheckAuthorization_Private_Boolean_WebResponse_HttpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00092E24 File Offset: 0x00091024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598020, RefRangeEnd = 598021, XrefRangeStart = 598009, XrefRangeEnd = 598020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<Task<BufferOffsetSize>, WebException> GetRewriteHandler(HttpWebResponse response, bool redirect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref redirect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_GetRewriteHandler_Private_ValueTuple_2_Task_1_BufferOffsetSize_WebException_HttpWebResponse_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<Task<BufferOffsetSize>, WebException>(intPtr);
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00092E9C File Offset: 0x0009109C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598037, RefRangeEnd = 598038, XrefRangeStart = 598021, XrefRangeEnd = 598037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<bool, bool, Task<BufferOffsetSize>, WebException> CheckFinalStatus(HttpWebResponse response)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr_CheckFinalStatus_Private_ValueTuple_4_Boolean_Boolean_Task_1_BufferOffsetSize_WebException_HttpWebResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<bool, bool, Task<BufferOffsetSize>, WebException>(intPtr);
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00092F00 File Offset: 0x00091100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598038, XrefRangeEnd = 598039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _RunWithTimeout_b__242_0<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.MethodInfoStoreGeneric__RunWithTimeout_b__242_0_Private_Boolean_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00092F50 File Offset: 0x00091150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598039, XrefRangeEnd = 598053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<BufferOffsetSize> _GetRewriteHandler_b__271_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr__GetRewriteHandler_b__271_0_Private_Task_1_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<BufferOffsetSize>>(intPtr3) : null;
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00092FA8 File Offset: 0x000911A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598053, XrefRangeEnd = 598056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpWebRequest()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00092FF4 File Offset: 0x000911F4
		// Note: this type is marked as 'beforefieldinit'.
		static HttpWebRequest()
		{
			Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HttpWebRequest");
			HttpWebRequest.NativeFieldInfoPtr_requestUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "requestUri");
			HttpWebRequest.NativeFieldInfoPtr_actualUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "actualUri");
			HttpWebRequest.NativeFieldInfoPtr_hostChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "hostChanged");
			HttpWebRequest.NativeFieldInfoPtr_allowAutoRedirect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "allowAutoRedirect");
			HttpWebRequest.NativeFieldInfoPtr_allowBuffering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "allowBuffering");
			HttpWebRequest.NativeFieldInfoPtr_certificates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "certificates");
			HttpWebRequest.NativeFieldInfoPtr_connectionGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "connectionGroup");
			HttpWebRequest.NativeFieldInfoPtr_haveContentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "haveContentLength");
			HttpWebRequest.NativeFieldInfoPtr_contentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "contentLength");
			HttpWebRequest.NativeFieldInfoPtr_continueDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "continueDelegate");
			HttpWebRequest.NativeFieldInfoPtr_cookieContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "cookieContainer");
			HttpWebRequest.NativeFieldInfoPtr_credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "credentials");
			HttpWebRequest.NativeFieldInfoPtr_haveResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "haveResponse");
			HttpWebRequest.NativeFieldInfoPtr_requestSent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "requestSent");
			HttpWebRequest.NativeFieldInfoPtr_webHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "webHeaders");
			HttpWebRequest.NativeFieldInfoPtr_keepAlive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "keepAlive");
			HttpWebRequest.NativeFieldInfoPtr_maxAutoRedirect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "maxAutoRedirect");
			HttpWebRequest.NativeFieldInfoPtr_mediaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "mediaType");
			HttpWebRequest.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "method");
			HttpWebRequest.NativeFieldInfoPtr_initialMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "initialMethod");
			HttpWebRequest.NativeFieldInfoPtr_pipelined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "pipelined");
			HttpWebRequest.NativeFieldInfoPtr_preAuthenticate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "preAuthenticate");
			HttpWebRequest.NativeFieldInfoPtr_usedPreAuth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "usedPreAuth");
			HttpWebRequest.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "version");
			HttpWebRequest.NativeFieldInfoPtr_force_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "force_version");
			HttpWebRequest.NativeFieldInfoPtr_actualVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "actualVersion");
			HttpWebRequest.NativeFieldInfoPtr_proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "proxy");
			HttpWebRequest.NativeFieldInfoPtr_sendChunked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "sendChunked");
			HttpWebRequest.NativeFieldInfoPtr_servicePoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "servicePoint");
			HttpWebRequest.NativeFieldInfoPtr_timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "timeout");
			HttpWebRequest.NativeFieldInfoPtr_continueTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "continueTimeout");
			HttpWebRequest.NativeFieldInfoPtr_writeStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "writeStream");
			HttpWebRequest.NativeFieldInfoPtr_webResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "webResponse");
			HttpWebRequest.NativeFieldInfoPtr_responseTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "responseTask");
			HttpWebRequest.NativeFieldInfoPtr_currentOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "currentOperation");
			HttpWebRequest.NativeFieldInfoPtr_aborted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "aborted");
			HttpWebRequest.NativeFieldInfoPtr_gotRequestStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "gotRequestStream");
			HttpWebRequest.NativeFieldInfoPtr_redirects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "redirects");
			HttpWebRequest.NativeFieldInfoPtr_expectContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "expectContinue");
			HttpWebRequest.NativeFieldInfoPtr_getResponseCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "getResponseCalled");
			HttpWebRequest.NativeFieldInfoPtr_locker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "locker");
			HttpWebRequest.NativeFieldInfoPtr_finished_reading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "finished_reading");
			HttpWebRequest.NativeFieldInfoPtr_auto_decomp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "auto_decomp");
			HttpWebRequest.NativeFieldInfoPtr_defaultMaxResponseHeadersLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "defaultMaxResponseHeadersLength");
			HttpWebRequest.NativeFieldInfoPtr_defaultMaximumErrorResponseLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "defaultMaximumErrorResponseLength");
			HttpWebRequest.NativeFieldInfoPtr_defaultCachePolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "defaultCachePolicy");
			HttpWebRequest.NativeFieldInfoPtr_readWriteTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "readWriteTimeout");
			HttpWebRequest.NativeFieldInfoPtr_tlsProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "tlsProvider");
			HttpWebRequest.NativeFieldInfoPtr_tlsSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "tlsSettings");
			HttpWebRequest.NativeFieldInfoPtr_certValidationCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "certValidationCallback");
			HttpWebRequest.NativeFieldInfoPtr_hostHasPort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "hostHasPort");
			HttpWebRequest.NativeFieldInfoPtr_hostUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "hostUri");
			HttpWebRequest.NativeFieldInfoPtr_auth_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "auth_state");
			HttpWebRequest.NativeFieldInfoPtr_proxy_auth_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "proxy_auth_state");
			HttpWebRequest.NativeFieldInfoPtr_ResendContentFactory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "ResendContentFactory");
			HttpWebRequest.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "<ThrowOnError>k__BackingField");
			HttpWebRequest.NativeFieldInfoPtr_unsafe_auth_blah = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "unsafe_auth_blah");
			HttpWebRequest.NativeMethodInfoPtr__ctor_Public_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666897);
			HttpWebRequest.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666898);
			HttpWebRequest.NativeMethodInfoPtr_ResetAuthorization_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666899);
			HttpWebRequest.NativeMethodInfoPtr_SetSpecialHeaders_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666900);
			HttpWebRequest.NativeMethodInfoPtr_set_Accept_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666901);
			HttpWebRequest.NativeMethodInfoPtr_get_Address_Public_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666902);
			HttpWebRequest.NativeMethodInfoPtr_set_AllowAutoRedirect_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666903);
			HttpWebRequest.NativeMethodInfoPtr_get_AllowWriteStreamBuffering_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666904);
			HttpWebRequest.NativeMethodInfoPtr_set_AllowWriteStreamBuffering_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666905);
			HttpWebRequest.NativeMethodInfoPtr_get_AutomaticDecompression_Public_get_DecompressionMethods_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666906);
			HttpWebRequest.NativeMethodInfoPtr_set_AutomaticDecompression_Public_set_Void_DecompressionMethods_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666907);
			HttpWebRequest.NativeMethodInfoPtr_get_InternalAllowBuffering_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666908);
			HttpWebRequest.NativeMethodInfoPtr_get_MethodWithBuffer_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666909);
			HttpWebRequest.NativeMethodInfoPtr_get_TlsProvider_Internal_get_MobileTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666910);
			HttpWebRequest.NativeMethodInfoPtr_get_TlsSettings_Internal_get_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666911);
			HttpWebRequest.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666912);
			HttpWebRequest.NativeMethodInfoPtr_set_Connection_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666913);
			HttpWebRequest.NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666914);
			HttpWebRequest.NativeMethodInfoPtr_get_ContentLength_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666915);
			HttpWebRequest.NativeMethodInfoPtr_set_ContentLength_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666916);
			HttpWebRequest.NativeMethodInfoPtr_set_InternalContentLength_Internal_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666917);
			HttpWebRequest.NativeMethodInfoPtr_get_ThrowOnError_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666918);
			HttpWebRequest.NativeMethodInfoPtr_set_ThrowOnError_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666919);
			HttpWebRequest.NativeMethodInfoPtr_set_ContentType_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666920);
			HttpWebRequest.NativeMethodInfoPtr_set_CookieContainer_Public_Virtual_New_set_Void_CookieContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666921);
			HttpWebRequest.NativeMethodInfoPtr_get_Credentials_Public_Virtual_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666922);
			HttpWebRequest.NativeMethodInfoPtr_set_Credentials_Public_Virtual_set_Void_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666923);
			HttpWebRequest.NativeMethodInfoPtr_get_DefaultMaximumErrorResponseLength_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666924);
			HttpWebRequest.NativeMethodInfoPtr_set_Expect_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666925);
			HttpWebRequest.NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666926);
			HttpWebRequest.NativeMethodInfoPtr_set_Headers_Public_Virtual_set_Void_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666927);
			HttpWebRequest.NativeMethodInfoPtr_get_Host_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666928);
			HttpWebRequest.NativeMethodInfoPtr_set_Host_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666929);
			HttpWebRequest.NativeMethodInfoPtr_TryGetHostUri_Private_Boolean_String_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666930);
			HttpWebRequest.NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666931);
			HttpWebRequest.NativeMethodInfoPtr_set_KeepAlive_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666932);
			HttpWebRequest.NativeMethodInfoPtr_set_MaximumAutomaticRedirections_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666933);
			HttpWebRequest.NativeMethodInfoPtr_get_DefaultMaximumResponseHeadersLength_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666934);
			HttpWebRequest.NativeMethodInfoPtr_get_ReadWriteTimeout_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666935);
			HttpWebRequest.NativeMethodInfoPtr_get_Method_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666936);
			HttpWebRequest.NativeMethodInfoPtr_set_Method_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666937);
			HttpWebRequest.NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666938);
			HttpWebRequest.NativeMethodInfoPtr_get_ProtocolVersion_Public_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666939);
			HttpWebRequest.NativeMethodInfoPtr_set_ProtocolVersion_Public_set_Void_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666940);
			HttpWebRequest.NativeMethodInfoPtr_get_Proxy_Public_Virtual_get_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666941);
			HttpWebRequest.NativeMethodInfoPtr_set_Proxy_Public_Virtual_set_Void_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666942);
			HttpWebRequest.NativeMethodInfoPtr_set_Referer_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666943);
			HttpWebRequest.NativeMethodInfoPtr_get_RequestUri_Public_Virtual_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666944);
			HttpWebRequest.NativeMethodInfoPtr_get_SendChunked_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666945);
			HttpWebRequest.NativeMethodInfoPtr_set_SendChunked_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666946);
			HttpWebRequest.NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666947);
			HttpWebRequest.NativeMethodInfoPtr_get_ServicePointNoLock_Internal_get_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666948);
			HttpWebRequest.NativeMethodInfoPtr_get_Timeout_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666949);
			HttpWebRequest.NativeMethodInfoPtr_set_Timeout_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666950);
			HttpWebRequest.NativeMethodInfoPtr_get_TransferEncoding_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666951);
			HttpWebRequest.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666952);
			HttpWebRequest.NativeMethodInfoPtr_set_UserAgent_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666953);
			HttpWebRequest.NativeMethodInfoPtr_get_UnsafeAuthenticatedConnectionSharing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666954);
			HttpWebRequest.NativeMethodInfoPtr_get_ExpectContinue_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666955);
			HttpWebRequest.NativeMethodInfoPtr_set_ExpectContinue_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666956);
			HttpWebRequest.NativeMethodInfoPtr_get_AuthUri_Internal_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666957);
			HttpWebRequest.NativeMethodInfoPtr_get_ProxyQuery_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666958);
			HttpWebRequest.NativeMethodInfoPtr_get_ServerCertValidationCallback_Internal_get_ServerCertValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666959);
			HttpWebRequest.NativeMethodInfoPtr_GetServicePoint_Internal_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666960);
			HttpWebRequest.NativeMethodInfoPtr_SendRequest_Private_WebOperation_Boolean_BufferOffsetSize_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666961);
			HttpWebRequest.NativeMethodInfoPtr_MyGetRequestStreamAsync_Private_Task_1_Stream_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666962);
			HttpWebRequest.NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666963);
			HttpWebRequest.NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_Stream_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666964);
			HttpWebRequest.NativeMethodInfoPtr_GetRequestStreamAsync_Public_Virtual_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666965);
			HttpWebRequest.NativeMethodInfoPtr_RunWithTimeout_Internal_Static_Task_1_T_Func_2_CancellationToken_Task_1_T_Int32_Action_Func_1_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666966);
			HttpWebRequest.NativeMethodInfoPtr_RunWithTimeoutWorker_Private_Static_Task_1_T_Task_1_T_Int32_Action_Func_1_Boolean_CancellationTokenSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666967);
			HttpWebRequest.NativeMethodInfoPtr_RunWithTimeout_Private_Task_1_T_Func_2_CancellationToken_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666968);
			HttpWebRequest.NativeMethodInfoPtr_MyGetResponseAsync_Private_Task_1_HttpWebResponse_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666969);
			HttpWebRequest.NativeMethodInfoPtr_GetResponseFromData_Private_Task_1_ValueTuple_5_HttpWebResponse_Boolean_Boolean_BufferOffsetSize_WebOperation_WebResponseStream_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666970);
			HttpWebRequest.NativeMethodInfoPtr_FlattenException_Internal_Static_Exception_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666971);
			HttpWebRequest.NativeMethodInfoPtr_GetWebException_Private_WebException_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666972);
			HttpWebRequest.NativeMethodInfoPtr_GetWebException_Private_Static_WebException_Exception_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666973);
			HttpWebRequest.NativeMethodInfoPtr_CreateRequestAbortedException_Internal_Static_WebException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666974);
			HttpWebRequest.NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666975);
			HttpWebRequest.NativeMethodInfoPtr_EndGetResponse_Public_Virtual_WebResponse_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666976);
			HttpWebRequest.NativeMethodInfoPtr_GetResponse_Public_Virtual_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666977);
			HttpWebRequest.NativeMethodInfoPtr_set_FinishedReading_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666978);
			HttpWebRequest.NativeMethodInfoPtr_get_Aborted_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666979);
			HttpWebRequest.NativeMethodInfoPtr_Abort_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666980);
			HttpWebRequest.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666981);
			HttpWebRequest.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666982);
			HttpWebRequest.NativeMethodInfoPtr_CheckRequestStarted_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666983);
			HttpWebRequest.NativeMethodInfoPtr_DoContinueDelegate_Internal_Void_Int32_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666984);
			HttpWebRequest.NativeMethodInfoPtr_RewriteRedirectToGet_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666985);
			HttpWebRequest.NativeMethodInfoPtr_Redirect_Private_Boolean_HttpStatusCode_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666986);
			HttpWebRequest.NativeMethodInfoPtr_GetHeaders_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666987);
			HttpWebRequest.NativeMethodInfoPtr_DoPreAuthenticate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666988);
			HttpWebRequest.NativeMethodInfoPtr_GetRequestHeaders_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666989);
			HttpWebRequest.NativeMethodInfoPtr_HandleNtlmAuth_Private_ValueTuple_2_WebOperation_Boolean_WebResponseStream_HttpWebResponse_BufferOffsetSize_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666990);
			HttpWebRequest.NativeMethodInfoPtr_CheckAuthorization_Private_Boolean_WebResponse_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666991);
			HttpWebRequest.NativeMethodInfoPtr_GetRewriteHandler_Private_ValueTuple_2_Task_1_BufferOffsetSize_WebException_HttpWebResponse_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666992);
			HttpWebRequest.NativeMethodInfoPtr_CheckFinalStatus_Private_ValueTuple_4_Boolean_Boolean_Task_1_BufferOffsetSize_WebException_HttpWebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666993);
			HttpWebRequest.NativeMethodInfoPtr__RunWithTimeout_b__242_0_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666994);
			HttpWebRequest.NativeMethodInfoPtr__GetRewriteHandler_b__271_0_Private_Task_1_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666995);
			HttpWebRequest.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, 100666996);
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x0007686C File Offset: 0x00074A6C
		public HttpWebRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x00093C60 File Offset: 0x00091E60
		// (set) Token: 0x06001CBA RID: 7354 RVA: 0x00093C94 File Offset: 0x00091E94
		public unsafe Uri requestUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_requestUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_requestUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x00093CBC File Offset: 0x00091EBC
		// (set) Token: 0x06001CBC RID: 7356 RVA: 0x00093CF0 File Offset: 0x00091EF0
		public unsafe Uri actualUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_actualUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_actualUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x00093D18 File Offset: 0x00091F18
		// (set) Token: 0x06001CBE RID: 7358 RVA: 0x00093D40 File Offset: 0x00091F40
		public unsafe bool hostChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_hostChanged);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_hostChanged)) = value;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x00093D64 File Offset: 0x00091F64
		// (set) Token: 0x06001CC0 RID: 7360 RVA: 0x00093D8C File Offset: 0x00091F8C
		public unsafe bool allowAutoRedirect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_allowAutoRedirect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_allowAutoRedirect)) = value;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x00093DB0 File Offset: 0x00091FB0
		// (set) Token: 0x06001CC2 RID: 7362 RVA: 0x00093DD8 File Offset: 0x00091FD8
		public unsafe bool allowBuffering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_allowBuffering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_allowBuffering)) = value;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x00093DFC File Offset: 0x00091FFC
		// (set) Token: 0x06001CC4 RID: 7364 RVA: 0x00093E30 File Offset: 0x00092030
		public unsafe X509CertificateCollection certificates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_certificates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_certificates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x00093E58 File Offset: 0x00092058
		// (set) Token: 0x06001CC6 RID: 7366 RVA: 0x00093E81 File Offset: 0x00092081
		public unsafe string connectionGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_connectionGroup);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_connectionGroup), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x00093EA8 File Offset: 0x000920A8
		// (set) Token: 0x06001CC8 RID: 7368 RVA: 0x00093ED0 File Offset: 0x000920D0
		public unsafe bool haveContentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_haveContentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_haveContentLength)) = value;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x00093EF4 File Offset: 0x000920F4
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x00093F1C File Offset: 0x0009211C
		public unsafe long contentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_contentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_contentLength)) = value;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x00093F40 File Offset: 0x00092140
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x00093F74 File Offset: 0x00092174
		public unsafe HttpContinueDelegate continueDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_continueDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContinueDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_continueDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x00093F9C File Offset: 0x0009219C
		// (set) Token: 0x06001CCE RID: 7374 RVA: 0x00093FD0 File Offset: 0x000921D0
		public unsafe CookieContainer cookieContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_cookieContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CookieContainer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_cookieContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x00093FF8 File Offset: 0x000921F8
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x0009402C File Offset: 0x0009222C
		public unsafe ICredentials credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x00094054 File Offset: 0x00092254
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x0009407C File Offset: 0x0009227C
		public unsafe bool haveResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_haveResponse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_haveResponse)) = value;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x000940A0 File Offset: 0x000922A0
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x000940C8 File Offset: 0x000922C8
		public unsafe bool requestSent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_requestSent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_requestSent)) = value;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000940EC File Offset: 0x000922EC
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x00094120 File Offset: 0x00092320
		public unsafe WebHeaderCollection webHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_webHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_webHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x00094148 File Offset: 0x00092348
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x00094170 File Offset: 0x00092370
		public unsafe bool keepAlive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_keepAlive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_keepAlive)) = value;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00094194 File Offset: 0x00092394
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x000941BC File Offset: 0x000923BC
		public unsafe int maxAutoRedirect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_maxAutoRedirect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_maxAutoRedirect)) = value;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x000941E0 File Offset: 0x000923E0
		// (set) Token: 0x06001CDC RID: 7388 RVA: 0x00094209 File Offset: 0x00092409
		public unsafe string mediaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_mediaType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_mediaType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x00094230 File Offset: 0x00092430
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x00094259 File Offset: 0x00092459
		public unsafe string method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_method);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_method), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x00094280 File Offset: 0x00092480
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x000942A9 File Offset: 0x000924A9
		public unsafe string initialMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_initialMethod);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_initialMethod), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x000942D0 File Offset: 0x000924D0
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x000942F8 File Offset: 0x000924F8
		public unsafe bool pipelined
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_pipelined);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_pipelined)) = value;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x0009431C File Offset: 0x0009251C
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x00094344 File Offset: 0x00092544
		public unsafe bool preAuthenticate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_preAuthenticate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_preAuthenticate)) = value;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x00094368 File Offset: 0x00092568
		// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x00094390 File Offset: 0x00092590
		public unsafe bool usedPreAuth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_usedPreAuth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_usedPreAuth)) = value;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000943B4 File Offset: 0x000925B4
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x000943E8 File Offset: 0x000925E8
		public unsafe Version version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_version);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_version), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x00094410 File Offset: 0x00092610
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x00094438 File Offset: 0x00092638
		public unsafe bool force_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_force_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_force_version)) = value;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x0009445C File Offset: 0x0009265C
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x00094490 File Offset: 0x00092690
		public unsafe Version actualVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_actualVersion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_actualVersion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000944B8 File Offset: 0x000926B8
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x000944EC File Offset: 0x000926EC
		public unsafe IWebProxy proxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_proxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x00094514 File Offset: 0x00092714
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x0009453C File Offset: 0x0009273C
		public unsafe bool sendChunked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_sendChunked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_sendChunked)) = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x00094560 File Offset: 0x00092760
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x00094594 File Offset: 0x00092794
		public unsafe ServicePoint servicePoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_servicePoint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_servicePoint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x000945BC File Offset: 0x000927BC
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x000945E4 File Offset: 0x000927E4
		public unsafe int timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_timeout)) = value;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00094608 File Offset: 0x00092808
		// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x00094630 File Offset: 0x00092830
		public unsafe int continueTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_continueTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_continueTimeout)) = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x00094654 File Offset: 0x00092854
		// (set) Token: 0x06001CF8 RID: 7416 RVA: 0x00094688 File Offset: 0x00092888
		public unsafe WebRequestStream writeStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_writeStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_writeStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x000946B0 File Offset: 0x000928B0
		// (set) Token: 0x06001CFA RID: 7418 RVA: 0x000946E4 File Offset: 0x000928E4
		public unsafe HttpWebResponse webResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_webResponse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebResponse>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_webResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x0009470C File Offset: 0x0009290C
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x00094740 File Offset: 0x00092940
		public unsafe WebCompletionSource responseTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_responseTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_responseTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x00094768 File Offset: 0x00092968
		// (set) Token: 0x06001CFE RID: 7422 RVA: 0x0009479C File Offset: 0x0009299C
		public unsafe WebOperation currentOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_currentOperation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_currentOperation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x000947C4 File Offset: 0x000929C4
		// (set) Token: 0x06001D00 RID: 7424 RVA: 0x000947EC File Offset: 0x000929EC
		public unsafe int aborted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_aborted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_aborted)) = value;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x00094810 File Offset: 0x00092A10
		// (set) Token: 0x06001D02 RID: 7426 RVA: 0x00094838 File Offset: 0x00092A38
		public unsafe bool gotRequestStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_gotRequestStream);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_gotRequestStream)) = value;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x0009485C File Offset: 0x00092A5C
		// (set) Token: 0x06001D04 RID: 7428 RVA: 0x00094884 File Offset: 0x00092A84
		public unsafe int redirects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_redirects);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_redirects)) = value;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x000948A8 File Offset: 0x00092AA8
		// (set) Token: 0x06001D06 RID: 7430 RVA: 0x000948D0 File Offset: 0x00092AD0
		public unsafe bool expectContinue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_expectContinue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_expectContinue)) = value;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x000948F4 File Offset: 0x00092AF4
		// (set) Token: 0x06001D08 RID: 7432 RVA: 0x0009491C File Offset: 0x00092B1C
		public unsafe bool getResponseCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_getResponseCalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_getResponseCalled)) = value;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x00094940 File Offset: 0x00092B40
		// (set) Token: 0x06001D0A RID: 7434 RVA: 0x00094974 File Offset: 0x00092B74
		public unsafe Object locker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_locker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_locker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x0009499C File Offset: 0x00092B9C
		// (set) Token: 0x06001D0C RID: 7436 RVA: 0x000949C4 File Offset: 0x00092BC4
		public unsafe bool finished_reading
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_finished_reading);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_finished_reading)) = value;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x000949E8 File Offset: 0x00092BE8
		// (set) Token: 0x06001D0E RID: 7438 RVA: 0x00094A10 File Offset: 0x00092C10
		public unsafe DecompressionMethods auto_decomp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_auto_decomp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_auto_decomp)) = value;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x00094A34 File Offset: 0x00092C34
		// (set) Token: 0x06001D10 RID: 7440 RVA: 0x00094A52 File Offset: 0x00092C52
		public unsafe static int defaultMaxResponseHeadersLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(HttpWebRequest.NativeFieldInfoPtr_defaultMaxResponseHeadersLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpWebRequest.NativeFieldInfoPtr_defaultMaxResponseHeadersLength, (void*)(&value));
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x00094A64 File Offset: 0x00092C64
		// (set) Token: 0x06001D12 RID: 7442 RVA: 0x00094A82 File Offset: 0x00092C82
		public unsafe static int defaultMaximumErrorResponseLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(HttpWebRequest.NativeFieldInfoPtr_defaultMaximumErrorResponseLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpWebRequest.NativeFieldInfoPtr_defaultMaximumErrorResponseLength, (void*)(&value));
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x00094A94 File Offset: 0x00092C94
		// (set) Token: 0x06001D14 RID: 7444 RVA: 0x00094ABF File Offset: 0x00092CBF
		public unsafe static RequestCachePolicy defaultCachePolicy
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpWebRequest.NativeFieldInfoPtr_defaultCachePolicy, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpWebRequest.NativeFieldInfoPtr_defaultCachePolicy, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x00094AD4 File Offset: 0x00092CD4
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x00094AFC File Offset: 0x00092CFC
		public unsafe int readWriteTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_readWriteTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_readWriteTimeout)) = value;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x00094B20 File Offset: 0x00092D20
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x00094B54 File Offset: 0x00092D54
		public unsafe MobileTlsProvider tlsProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_tlsProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_tlsProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x00094B7C File Offset: 0x00092D7C
		// (set) Token: 0x06001D1A RID: 7450 RVA: 0x00094BB0 File Offset: 0x00092DB0
		public unsafe MonoTlsSettings tlsSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_tlsSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_tlsSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x00094BD8 File Offset: 0x00092DD8
		// (set) Token: 0x06001D1C RID: 7452 RVA: 0x00094C0C File Offset: 0x00092E0C
		public unsafe ServerCertValidationCallback certValidationCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_certValidationCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServerCertValidationCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_certValidationCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x00094C34 File Offset: 0x00092E34
		// (set) Token: 0x06001D1E RID: 7454 RVA: 0x00094C5C File Offset: 0x00092E5C
		public unsafe bool hostHasPort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_hostHasPort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_hostHasPort)) = value;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x00094C80 File Offset: 0x00092E80
		// (set) Token: 0x06001D20 RID: 7456 RVA: 0x00094CB4 File Offset: 0x00092EB4
		public unsafe Uri hostUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_hostUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_hostUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x00094CDC File Offset: 0x00092EDC
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x00094D0E File Offset: 0x00092F0E
		public HttpWebRequest.AuthorizationState auth_state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_auth_state);
				return new HttpWebRequest.AuthorizationState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_auth_state), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x00094D44 File Offset: 0x00092F44
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x00094D76 File Offset: 0x00092F76
		public HttpWebRequest.AuthorizationState proxy_auth_state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_proxy_auth_state);
				return new HttpWebRequest.AuthorizationState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_proxy_auth_state), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x00094DAC File Offset: 0x00092FAC
		// (set) Token: 0x06001D26 RID: 7462 RVA: 0x00094DE0 File Offset: 0x00092FE0
		public unsafe Func<Stream, Task> ResendContentFactory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_ResendContentFactory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Stream, Task>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_ResendContentFactory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x00094E08 File Offset: 0x00093008
		// (set) Token: 0x06001D28 RID: 7464 RVA: 0x00094E30 File Offset: 0x00093030
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x00094E54 File Offset: 0x00093054
		// (set) Token: 0x06001D2A RID: 7466 RVA: 0x00094E7C File Offset: 0x0009307C
		public unsafe bool unsafe_auth_blah
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_unsafe_auth_blah);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.NativeFieldInfoPtr_unsafe_auth_blah)) = value;
			}
		}

		// Token: 0x04001713 RID: 5907
		private static readonly IntPtr NativeFieldInfoPtr_requestUri;

		// Token: 0x04001714 RID: 5908
		private static readonly IntPtr NativeFieldInfoPtr_actualUri;

		// Token: 0x04001715 RID: 5909
		private static readonly IntPtr NativeFieldInfoPtr_hostChanged;

		// Token: 0x04001716 RID: 5910
		private static readonly IntPtr NativeFieldInfoPtr_allowAutoRedirect;

		// Token: 0x04001717 RID: 5911
		private static readonly IntPtr NativeFieldInfoPtr_allowBuffering;

		// Token: 0x04001718 RID: 5912
		private static readonly IntPtr NativeFieldInfoPtr_certificates;

		// Token: 0x04001719 RID: 5913
		private static readonly IntPtr NativeFieldInfoPtr_connectionGroup;

		// Token: 0x0400171A RID: 5914
		private static readonly IntPtr NativeFieldInfoPtr_haveContentLength;

		// Token: 0x0400171B RID: 5915
		private static readonly IntPtr NativeFieldInfoPtr_contentLength;

		// Token: 0x0400171C RID: 5916
		private static readonly IntPtr NativeFieldInfoPtr_continueDelegate;

		// Token: 0x0400171D RID: 5917
		private static readonly IntPtr NativeFieldInfoPtr_cookieContainer;

		// Token: 0x0400171E RID: 5918
		private static readonly IntPtr NativeFieldInfoPtr_credentials;

		// Token: 0x0400171F RID: 5919
		private static readonly IntPtr NativeFieldInfoPtr_haveResponse;

		// Token: 0x04001720 RID: 5920
		private static readonly IntPtr NativeFieldInfoPtr_requestSent;

		// Token: 0x04001721 RID: 5921
		private static readonly IntPtr NativeFieldInfoPtr_webHeaders;

		// Token: 0x04001722 RID: 5922
		private static readonly IntPtr NativeFieldInfoPtr_keepAlive;

		// Token: 0x04001723 RID: 5923
		private static readonly IntPtr NativeFieldInfoPtr_maxAutoRedirect;

		// Token: 0x04001724 RID: 5924
		private static readonly IntPtr NativeFieldInfoPtr_mediaType;

		// Token: 0x04001725 RID: 5925
		private static readonly IntPtr NativeFieldInfoPtr_method;

		// Token: 0x04001726 RID: 5926
		private static readonly IntPtr NativeFieldInfoPtr_initialMethod;

		// Token: 0x04001727 RID: 5927
		private static readonly IntPtr NativeFieldInfoPtr_pipelined;

		// Token: 0x04001728 RID: 5928
		private static readonly IntPtr NativeFieldInfoPtr_preAuthenticate;

		// Token: 0x04001729 RID: 5929
		private static readonly IntPtr NativeFieldInfoPtr_usedPreAuth;

		// Token: 0x0400172A RID: 5930
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x0400172B RID: 5931
		private static readonly IntPtr NativeFieldInfoPtr_force_version;

		// Token: 0x0400172C RID: 5932
		private static readonly IntPtr NativeFieldInfoPtr_actualVersion;

		// Token: 0x0400172D RID: 5933
		private static readonly IntPtr NativeFieldInfoPtr_proxy;

		// Token: 0x0400172E RID: 5934
		private static readonly IntPtr NativeFieldInfoPtr_sendChunked;

		// Token: 0x0400172F RID: 5935
		private static readonly IntPtr NativeFieldInfoPtr_servicePoint;

		// Token: 0x04001730 RID: 5936
		private static readonly IntPtr NativeFieldInfoPtr_timeout;

		// Token: 0x04001731 RID: 5937
		private static readonly IntPtr NativeFieldInfoPtr_continueTimeout;

		// Token: 0x04001732 RID: 5938
		private static readonly IntPtr NativeFieldInfoPtr_writeStream;

		// Token: 0x04001733 RID: 5939
		private static readonly IntPtr NativeFieldInfoPtr_webResponse;

		// Token: 0x04001734 RID: 5940
		private static readonly IntPtr NativeFieldInfoPtr_responseTask;

		// Token: 0x04001735 RID: 5941
		private static readonly IntPtr NativeFieldInfoPtr_currentOperation;

		// Token: 0x04001736 RID: 5942
		private static readonly IntPtr NativeFieldInfoPtr_aborted;

		// Token: 0x04001737 RID: 5943
		private static readonly IntPtr NativeFieldInfoPtr_gotRequestStream;

		// Token: 0x04001738 RID: 5944
		private static readonly IntPtr NativeFieldInfoPtr_redirects;

		// Token: 0x04001739 RID: 5945
		private static readonly IntPtr NativeFieldInfoPtr_expectContinue;

		// Token: 0x0400173A RID: 5946
		private static readonly IntPtr NativeFieldInfoPtr_getResponseCalled;

		// Token: 0x0400173B RID: 5947
		private static readonly IntPtr NativeFieldInfoPtr_locker;

		// Token: 0x0400173C RID: 5948
		private static readonly IntPtr NativeFieldInfoPtr_finished_reading;

		// Token: 0x0400173D RID: 5949
		private static readonly IntPtr NativeFieldInfoPtr_auto_decomp;

		// Token: 0x0400173E RID: 5950
		private static readonly IntPtr NativeFieldInfoPtr_defaultMaxResponseHeadersLength;

		// Token: 0x0400173F RID: 5951
		private static readonly IntPtr NativeFieldInfoPtr_defaultMaximumErrorResponseLength;

		// Token: 0x04001740 RID: 5952
		private static readonly IntPtr NativeFieldInfoPtr_defaultCachePolicy;

		// Token: 0x04001741 RID: 5953
		private static readonly IntPtr NativeFieldInfoPtr_readWriteTimeout;

		// Token: 0x04001742 RID: 5954
		private static readonly IntPtr NativeFieldInfoPtr_tlsProvider;

		// Token: 0x04001743 RID: 5955
		private static readonly IntPtr NativeFieldInfoPtr_tlsSettings;

		// Token: 0x04001744 RID: 5956
		private static readonly IntPtr NativeFieldInfoPtr_certValidationCallback;

		// Token: 0x04001745 RID: 5957
		private static readonly IntPtr NativeFieldInfoPtr_hostHasPort;

		// Token: 0x04001746 RID: 5958
		private static readonly IntPtr NativeFieldInfoPtr_hostUri;

		// Token: 0x04001747 RID: 5959
		private static readonly IntPtr NativeFieldInfoPtr_auth_state;

		// Token: 0x04001748 RID: 5960
		private static readonly IntPtr NativeFieldInfoPtr_proxy_auth_state;

		// Token: 0x04001749 RID: 5961
		private static readonly IntPtr NativeFieldInfoPtr_ResendContentFactory;

		// Token: 0x0400174A RID: 5962
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400174B RID: 5963
		private static readonly IntPtr NativeFieldInfoPtr_unsafe_auth_blah;

		// Token: 0x0400174C RID: 5964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_0;

		// Token: 0x0400174D RID: 5965
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400174E RID: 5966
		private static readonly IntPtr NativeMethodInfoPtr_ResetAuthorization_Private_Void_0;

		// Token: 0x0400174F RID: 5967
		private static readonly IntPtr NativeMethodInfoPtr_SetSpecialHeaders_Private_Void_String_String_0;

		// Token: 0x04001750 RID: 5968
		private static readonly IntPtr NativeMethodInfoPtr_set_Accept_Public_set_Void_String_0;

		// Token: 0x04001751 RID: 5969
		private static readonly IntPtr NativeMethodInfoPtr_get_Address_Public_get_Uri_0;

		// Token: 0x04001752 RID: 5970
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowAutoRedirect_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04001753 RID: 5971
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowWriteStreamBuffering_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04001754 RID: 5972
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowWriteStreamBuffering_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04001755 RID: 5973
		private static readonly IntPtr NativeMethodInfoPtr_get_AutomaticDecompression_Public_get_DecompressionMethods_0;

		// Token: 0x04001756 RID: 5974
		private static readonly IntPtr NativeMethodInfoPtr_set_AutomaticDecompression_Public_set_Void_DecompressionMethods_0;

		// Token: 0x04001757 RID: 5975
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalAllowBuffering_Internal_get_Boolean_0;

		// Token: 0x04001758 RID: 5976
		private static readonly IntPtr NativeMethodInfoPtr_get_MethodWithBuffer_Private_get_Boolean_0;

		// Token: 0x04001759 RID: 5977
		private static readonly IntPtr NativeMethodInfoPtr_get_TlsProvider_Internal_get_MobileTlsProvider_0;

		// Token: 0x0400175A RID: 5978
		private static readonly IntPtr NativeMethodInfoPtr_get_TlsSettings_Internal_get_MonoTlsSettings_0;

		// Token: 0x0400175B RID: 5979
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0;

		// Token: 0x0400175C RID: 5980
		private static readonly IntPtr NativeMethodInfoPtr_set_Connection_Public_set_Void_String_0;

		// Token: 0x0400175D RID: 5981
		private static readonly IntPtr NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_set_Void_String_0;

		// Token: 0x0400175E RID: 5982
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentLength_Public_Virtual_get_Int64_0;

		// Token: 0x0400175F RID: 5983
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentLength_Public_Virtual_set_Void_Int64_0;

		// Token: 0x04001760 RID: 5984
		private static readonly IntPtr NativeMethodInfoPtr_set_InternalContentLength_Internal_set_Void_Int64_0;

		// Token: 0x04001761 RID: 5985
		private static readonly IntPtr NativeMethodInfoPtr_get_ThrowOnError_Internal_get_Boolean_0;

		// Token: 0x04001762 RID: 5986
		private static readonly IntPtr NativeMethodInfoPtr_set_ThrowOnError_Internal_set_Void_Boolean_0;

		// Token: 0x04001763 RID: 5987
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentType_Public_Virtual_set_Void_String_0;

		// Token: 0x04001764 RID: 5988
		private static readonly IntPtr NativeMethodInfoPtr_set_CookieContainer_Public_Virtual_New_set_Void_CookieContainer_0;

		// Token: 0x04001765 RID: 5989
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Public_Virtual_get_ICredentials_0;

		// Token: 0x04001766 RID: 5990
		private static readonly IntPtr NativeMethodInfoPtr_set_Credentials_Public_Virtual_set_Void_ICredentials_0;

		// Token: 0x04001767 RID: 5991
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultMaximumErrorResponseLength_Public_Static_get_Int32_0;

		// Token: 0x04001768 RID: 5992
		private static readonly IntPtr NativeMethodInfoPtr_set_Expect_Public_set_Void_String_0;

		// Token: 0x04001769 RID: 5993
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0;

		// Token: 0x0400176A RID: 5994
		private static readonly IntPtr NativeMethodInfoPtr_set_Headers_Public_Virtual_set_Void_WebHeaderCollection_0;

		// Token: 0x0400176B RID: 5995
		private static readonly IntPtr NativeMethodInfoPtr_get_Host_Public_get_String_0;

		// Token: 0x0400176C RID: 5996
		private static readonly IntPtr NativeMethodInfoPtr_set_Host_Public_set_Void_String_0;

		// Token: 0x0400176D RID: 5997
		private static readonly IntPtr NativeMethodInfoPtr_TryGetHostUri_Private_Boolean_String_byref_Uri_0;

		// Token: 0x0400176E RID: 5998
		private static readonly IntPtr NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0;

		// Token: 0x0400176F RID: 5999
		private static readonly IntPtr NativeMethodInfoPtr_set_KeepAlive_Public_set_Void_Boolean_0;

		// Token: 0x04001770 RID: 6000
		private static readonly IntPtr NativeMethodInfoPtr_set_MaximumAutomaticRedirections_Public_set_Void_Int32_0;

		// Token: 0x04001771 RID: 6001
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultMaximumResponseHeadersLength_Public_Static_get_Int32_0;

		// Token: 0x04001772 RID: 6002
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadWriteTimeout_Public_get_Int32_0;

		// Token: 0x04001773 RID: 6003
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_Virtual_get_String_0;

		// Token: 0x04001774 RID: 6004
		private static readonly IntPtr NativeMethodInfoPtr_set_Method_Public_Virtual_set_Void_String_0;

		// Token: 0x04001775 RID: 6005
		private static readonly IntPtr NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x04001776 RID: 6006
		private static readonly IntPtr NativeMethodInfoPtr_get_ProtocolVersion_Public_get_Version_0;

		// Token: 0x04001777 RID: 6007
		private static readonly IntPtr NativeMethodInfoPtr_set_ProtocolVersion_Public_set_Void_Version_0;

		// Token: 0x04001778 RID: 6008
		private static readonly IntPtr NativeMethodInfoPtr_get_Proxy_Public_Virtual_get_IWebProxy_0;

		// Token: 0x04001779 RID: 6009
		private static readonly IntPtr NativeMethodInfoPtr_set_Proxy_Public_Virtual_set_Void_IWebProxy_0;

		// Token: 0x0400177A RID: 6010
		private static readonly IntPtr NativeMethodInfoPtr_set_Referer_Public_set_Void_String_0;

		// Token: 0x0400177B RID: 6011
		private static readonly IntPtr NativeMethodInfoPtr_get_RequestUri_Public_Virtual_get_Uri_0;

		// Token: 0x0400177C RID: 6012
		private static readonly IntPtr NativeMethodInfoPtr_get_SendChunked_Public_get_Boolean_0;

		// Token: 0x0400177D RID: 6013
		private static readonly IntPtr NativeMethodInfoPtr_set_SendChunked_Public_set_Void_Boolean_0;

		// Token: 0x0400177E RID: 6014
		private static readonly IntPtr NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0;

		// Token: 0x0400177F RID: 6015
		private static readonly IntPtr NativeMethodInfoPtr_get_ServicePointNoLock_Internal_get_ServicePoint_0;

		// Token: 0x04001780 RID: 6016
		private static readonly IntPtr NativeMethodInfoPtr_get_Timeout_Public_Virtual_get_Int32_0;

		// Token: 0x04001781 RID: 6017
		private static readonly IntPtr NativeMethodInfoPtr_set_Timeout_Public_Virtual_set_Void_Int32_0;

		// Token: 0x04001782 RID: 6018
		private static readonly IntPtr NativeMethodInfoPtr_get_TransferEncoding_Public_get_String_0;

		// Token: 0x04001783 RID: 6019
		private static readonly IntPtr NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_get_Boolean_0;

		// Token: 0x04001784 RID: 6020
		private static readonly IntPtr NativeMethodInfoPtr_set_UserAgent_Public_set_Void_String_0;

		// Token: 0x04001785 RID: 6021
		private static readonly IntPtr NativeMethodInfoPtr_get_UnsafeAuthenticatedConnectionSharing_Public_get_Boolean_0;

		// Token: 0x04001786 RID: 6022
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpectContinue_Internal_get_Boolean_0;

		// Token: 0x04001787 RID: 6023
		private static readonly IntPtr NativeMethodInfoPtr_set_ExpectContinue_Internal_set_Void_Boolean_0;

		// Token: 0x04001788 RID: 6024
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthUri_Internal_get_Uri_0;

		// Token: 0x04001789 RID: 6025
		private static readonly IntPtr NativeMethodInfoPtr_get_ProxyQuery_Internal_get_Boolean_0;

		// Token: 0x0400178A RID: 6026
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerCertValidationCallback_Internal_get_ServerCertValidationCallback_0;

		// Token: 0x0400178B RID: 6027
		private static readonly IntPtr NativeMethodInfoPtr_GetServicePoint_Internal_ServicePoint_0;

		// Token: 0x0400178C RID: 6028
		private static readonly IntPtr NativeMethodInfoPtr_SendRequest_Private_WebOperation_Boolean_BufferOffsetSize_CancellationToken_0;

		// Token: 0x0400178D RID: 6029
		private static readonly IntPtr NativeMethodInfoPtr_MyGetRequestStreamAsync_Private_Task_1_Stream_CancellationToken_0;

		// Token: 0x0400178E RID: 6030
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x0400178F RID: 6031
		private static readonly IntPtr NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_Stream_IAsyncResult_0;

		// Token: 0x04001790 RID: 6032
		private static readonly IntPtr NativeMethodInfoPtr_GetRequestStreamAsync_Public_Virtual_Task_1_Stream_0;

		// Token: 0x04001791 RID: 6033
		private static readonly IntPtr NativeMethodInfoPtr_RunWithTimeout_Internal_Static_Task_1_T_Func_2_CancellationToken_Task_1_T_Int32_Action_Func_1_Boolean_CancellationToken_0;

		// Token: 0x04001792 RID: 6034
		private static readonly IntPtr NativeMethodInfoPtr_RunWithTimeoutWorker_Private_Static_Task_1_T_Task_1_T_Int32_Action_Func_1_Boolean_CancellationTokenSource_0;

		// Token: 0x04001793 RID: 6035
		private static readonly IntPtr NativeMethodInfoPtr_RunWithTimeout_Private_Task_1_T_Func_2_CancellationToken_Task_1_T_0;

		// Token: 0x04001794 RID: 6036
		private static readonly IntPtr NativeMethodInfoPtr_MyGetResponseAsync_Private_Task_1_HttpWebResponse_CancellationToken_0;

		// Token: 0x04001795 RID: 6037
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseFromData_Private_Task_1_ValueTuple_5_HttpWebResponse_Boolean_Boolean_BufferOffsetSize_WebOperation_WebResponseStream_CancellationToken_0;

		// Token: 0x04001796 RID: 6038
		private static readonly IntPtr NativeMethodInfoPtr_FlattenException_Internal_Static_Exception_Exception_0;

		// Token: 0x04001797 RID: 6039
		private static readonly IntPtr NativeMethodInfoPtr_GetWebException_Private_WebException_Exception_0;

		// Token: 0x04001798 RID: 6040
		private static readonly IntPtr NativeMethodInfoPtr_GetWebException_Private_Static_WebException_Exception_Boolean_0;

		// Token: 0x04001799 RID: 6041
		private static readonly IntPtr NativeMethodInfoPtr_CreateRequestAbortedException_Internal_Static_WebException_0;

		// Token: 0x0400179A RID: 6042
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x0400179B RID: 6043
		private static readonly IntPtr NativeMethodInfoPtr_EndGetResponse_Public_Virtual_WebResponse_IAsyncResult_0;

		// Token: 0x0400179C RID: 6044
		private static readonly IntPtr NativeMethodInfoPtr_GetResponse_Public_Virtual_WebResponse_0;

		// Token: 0x0400179D RID: 6045
		private static readonly IntPtr NativeMethodInfoPtr_set_FinishedReading_Internal_set_Void_Boolean_0;

		// Token: 0x0400179E RID: 6046
		private static readonly IntPtr NativeMethodInfoPtr_get_Aborted_Internal_get_Boolean_0;

		// Token: 0x0400179F RID: 6047
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Public_Virtual_Void_0;

		// Token: 0x040017A0 RID: 6048
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040017A1 RID: 6049
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Protected_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040017A2 RID: 6050
		private static readonly IntPtr NativeMethodInfoPtr_CheckRequestStarted_Private_Void_0;

		// Token: 0x040017A3 RID: 6051
		private static readonly IntPtr NativeMethodInfoPtr_DoContinueDelegate_Internal_Void_Int32_WebHeaderCollection_0;

		// Token: 0x040017A4 RID: 6052
		private static readonly IntPtr NativeMethodInfoPtr_RewriteRedirectToGet_Private_Void_0;

		// Token: 0x040017A5 RID: 6053
		private static readonly IntPtr NativeMethodInfoPtr_Redirect_Private_Boolean_HttpStatusCode_WebResponse_0;

		// Token: 0x040017A6 RID: 6054
		private static readonly IntPtr NativeMethodInfoPtr_GetHeaders_Private_String_0;

		// Token: 0x040017A7 RID: 6055
		private static readonly IntPtr NativeMethodInfoPtr_DoPreAuthenticate_Private_Void_0;

		// Token: 0x040017A8 RID: 6056
		private static readonly IntPtr NativeMethodInfoPtr_GetRequestHeaders_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x040017A9 RID: 6057
		private static readonly IntPtr NativeMethodInfoPtr_HandleNtlmAuth_Private_ValueTuple_2_WebOperation_Boolean_WebResponseStream_HttpWebResponse_BufferOffsetSize_CancellationToken_0;

		// Token: 0x040017AA RID: 6058
		private static readonly IntPtr NativeMethodInfoPtr_CheckAuthorization_Private_Boolean_WebResponse_HttpStatusCode_0;

		// Token: 0x040017AB RID: 6059
		private static readonly IntPtr NativeMethodInfoPtr_GetRewriteHandler_Private_ValueTuple_2_Task_1_BufferOffsetSize_WebException_HttpWebResponse_Boolean_0;

		// Token: 0x040017AC RID: 6060
		private static readonly IntPtr NativeMethodInfoPtr_CheckFinalStatus_Private_ValueTuple_4_Boolean_Boolean_Task_1_BufferOffsetSize_WebException_HttpWebResponse_0;

		// Token: 0x040017AD RID: 6061
		private static readonly IntPtr NativeMethodInfoPtr__RunWithTimeout_b__242_0_Private_Boolean_0;

		// Token: 0x040017AE RID: 6062
		private static readonly IntPtr NativeMethodInfoPtr__GetRewriteHandler_b__271_0_Private_Task_1_BufferOffsetSize_0;

		// Token: 0x040017AF RID: 6063
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001F4 RID: 500
		public enum NtlmAuthState
		{
			// Token: 0x040017B1 RID: 6065
			None,
			// Token: 0x040017B2 RID: 6066
			Challenge,
			// Token: 0x040017B3 RID: 6067
			Response
		}

		// Token: 0x020001F5 RID: 501
		public sealed class AuthorizationState : ValueType
		{
			// Token: 0x170008FA RID: 2298
			// (get) Token: 0x06001D2B RID: 7467 RVA: 0x00094EA0 File Offset: 0x000930A0
			public unsafe bool IsCompleted
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170008FB RID: 2299
			// (get) Token: 0x06001D2C RID: 7468 RVA: 0x00094EF8 File Offset: 0x000930F8
			public unsafe HttpWebRequest.NtlmAuthState NtlmAuthState
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_get_NtlmAuthState_Public_get_NtlmAuthState_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170008FC RID: 2300
			// (get) Token: 0x06001D2D RID: 7469 RVA: 0x00094F50 File Offset: 0x00093150
			public unsafe bool IsNtlmAuthenticated
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_get_IsNtlmAuthenticated_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001D2E RID: 7470 RVA: 0x00094FA8 File Offset: 0x000931A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596829, XrefRangeEnd = 596830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AuthorizationState(HttpWebRequest request, bool isProxy)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isProxy;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D2F RID: 7471 RVA: 0x00095024 File Offset: 0x00093224
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 596857, RefRangeEnd = 596860, XrefRangeStart = 596830, XrefRangeEnd = 596857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CheckAuthorization(WebResponse response, HttpStatusCode code)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_CheckAuthorization_Public_Boolean_WebResponse_HttpStatusCode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001D30 RID: 7472 RVA: 0x000950A4 File Offset: 0x000932A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596860, XrefRangeEnd = 596866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D31 RID: 7473 RVA: 0x000950EC File Offset: 0x000932EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596866, XrefRangeEnd = 596879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06001D32 RID: 7474 RVA: 0x0009513C File Offset: 0x0009333C
			// Note: this type is marked as 'beforefieldinit'.
			static AuthorizationState()
			{
				Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "AuthorizationState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr);
				HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, "request");
				HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_isProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, "isProxy");
				HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_isCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, "isCompleted");
				HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_ntlm_auth_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, "ntlm_auth_state");
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100666997);
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_get_NtlmAuthState_Public_get_NtlmAuthState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100666998);
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_get_IsNtlmAuthenticated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100666999);
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100667000);
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_CheckAuthorization_Public_Boolean_WebResponse_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100667001);
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100667002);
				HttpWebRequest.AuthorizationState.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr, 100667003);
			}

			// Token: 0x06001D33 RID: 7475 RVA: 0x000042F3 File Offset: 0x000024F3
			public AuthorizationState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001D34 RID: 7476 RVA: 0x00095243 File Offset: 0x00093443
			public AuthorizationState()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest.AuthorizationState>.NativeClassPtr))
			{
			}

			// Token: 0x170008F6 RID: 2294
			// (get) Token: 0x06001D35 RID: 7477 RVA: 0x00095258 File Offset: 0x00093458
			// (set) Token: 0x06001D36 RID: 7478 RVA: 0x0009528C File Offset: 0x0009348C
			public unsafe HttpWebRequest request
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_request);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_request), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008F7 RID: 2295
			// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000952B4 File Offset: 0x000934B4
			// (set) Token: 0x06001D38 RID: 7480 RVA: 0x000952DC File Offset: 0x000934DC
			public unsafe bool isProxy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_isProxy);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_isProxy)) = value;
				}
			}

			// Token: 0x170008F8 RID: 2296
			// (get) Token: 0x06001D39 RID: 7481 RVA: 0x00095300 File Offset: 0x00093500
			// (set) Token: 0x06001D3A RID: 7482 RVA: 0x00095328 File Offset: 0x00093528
			public unsafe bool isCompleted
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_isCompleted);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_isCompleted)) = value;
				}
			}

			// Token: 0x170008F9 RID: 2297
			// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0009534C File Offset: 0x0009354C
			// (set) Token: 0x06001D3C RID: 7484 RVA: 0x00095374 File Offset: 0x00093574
			public unsafe HttpWebRequest.NtlmAuthState ntlm_auth_state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_ntlm_auth_state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.AuthorizationState.NativeFieldInfoPtr_ntlm_auth_state)) = value;
				}
			}

			// Token: 0x040017B4 RID: 6068
			private static readonly IntPtr NativeFieldInfoPtr_request;

			// Token: 0x040017B5 RID: 6069
			private static readonly IntPtr NativeFieldInfoPtr_isProxy;

			// Token: 0x040017B6 RID: 6070
			private static readonly IntPtr NativeFieldInfoPtr_isCompleted;

			// Token: 0x040017B7 RID: 6071
			private static readonly IntPtr NativeFieldInfoPtr_ntlm_auth_state;

			// Token: 0x040017B8 RID: 6072
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

			// Token: 0x040017B9 RID: 6073
			private static readonly IntPtr NativeMethodInfoPtr_get_NtlmAuthState_Public_get_NtlmAuthState_0;

			// Token: 0x040017BA RID: 6074
			private static readonly IntPtr NativeMethodInfoPtr_get_IsNtlmAuthenticated_Public_get_Boolean_0;

			// Token: 0x040017BB RID: 6075
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_Boolean_0;

			// Token: 0x040017BC RID: 6076
			private static readonly IntPtr NativeMethodInfoPtr_CheckAuthorization_Public_Boolean_WebResponse_HttpStatusCode_0;

			// Token: 0x040017BD RID: 6077
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

			// Token: 0x040017BE RID: 6078
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x020001F6 RID: 502
		[ObfuscatedName("System.Net.HttpWebRequest/<>c__241`1")]
		[Serializable]
		public sealed class __c__241<T> : Object
		{
			// Token: 0x06001D3D RID: 7485 RVA: 0x00095398 File Offset: 0x00093598
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__241()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.__c__241<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D3E RID: 7486 RVA: 0x000953E4 File Offset: 0x000935E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596879, XrefRangeEnd = 596883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Nullable<int> _RunWithTimeoutWorker_b__241_0(Task<T> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.__c__241<T>.NativeMethodInfoPtr__RunWithTimeoutWorker_b__241_0_Internal_Nullable_1_Int32_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new Nullable<int>(intPtr);
				}
			}

			// Token: 0x06001D3F RID: 7487 RVA: 0x00095448 File Offset: 0x00093648
			// Note: this type is marked as 'beforefieldinit'.
			static __c__241()
			{
				Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "<>c__241`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr);
				HttpWebRequest.__c__241<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr, "<>9");
				HttpWebRequest.__c__241<T>.NativeFieldInfoPtr___9__241_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr, "<>9__241_0");
				HttpWebRequest.__c__241<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr, 100667005);
				HttpWebRequest.__c__241<T>.NativeMethodInfoPtr__RunWithTimeoutWorker_b__241_0_Internal_Nullable_1_Int32_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.__c__241<T>>.NativeClassPtr, 100667006);
			}

			// Token: 0x06001D40 RID: 7488 RVA: 0x0000257C File Offset: 0x0000077C
			public __c__241(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008FD RID: 2301
			// (get) Token: 0x06001D41 RID: 7489 RVA: 0x00095500 File Offset: 0x00093700
			// (set) Token: 0x06001D42 RID: 7490 RVA: 0x0009552B File Offset: 0x0009372B
			public unsafe static HttpWebRequest.__c__241<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpWebRequest.__c__241<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest.__c__241<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpWebRequest.__c__241<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008FE RID: 2302
			// (get) Token: 0x06001D43 RID: 7491 RVA: 0x00095540 File Offset: 0x00093740
			// (set) Token: 0x06001D44 RID: 7492 RVA: 0x0009556B File Offset: 0x0009376B
			public unsafe static Func<Task<T>, Nullable<int>> __9__241_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpWebRequest.__c__241<T>.NativeFieldInfoPtr___9__241_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<T>, Nullable<int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpWebRequest.__c__241<T>.NativeFieldInfoPtr___9__241_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040017BF RID: 6079
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040017C0 RID: 6080
			private static readonly IntPtr NativeFieldInfoPtr___9__241_0;

			// Token: 0x040017C1 RID: 6081
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040017C2 RID: 6082
			private static readonly IntPtr NativeMethodInfoPtr__RunWithTimeoutWorker_b__241_0_Internal_Nullable_1_Int32_Task_1_T_0;
		}

		// Token: 0x020001F7 RID: 503
		[ObfuscatedName("System.Net.HttpWebRequest/<RunWithTimeoutWorker>d__241`1")]
		public sealed class _RunWithTimeoutWorker_d__241<T> : ValueType
		{
			// Token: 0x06001D45 RID: 7493 RVA: 0x00095580 File Offset: 0x00093780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596883, XrefRangeEnd = 596903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D46 RID: 7494 RVA: 0x000955C8 File Offset: 0x000937C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596903, XrefRangeEnd = 596923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001D47 RID: 7495 RVA: 0x00095628 File Offset: 0x00093828
			// Note: this type is marked as 'beforefieldinit'.
			static _RunWithTimeoutWorker_d__241()
			{
				Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "<RunWithTimeoutWorker>d__241`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr);
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "<>1__state");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "<>t__builder");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_workerTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "workerTask");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "timeout");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_cts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "cts");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_abort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "abort");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_aborted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "aborted");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, "<>u__1");
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, 100667007);
				HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr, 100667008);
			}

			// Token: 0x06001D48 RID: 7496 RVA: 0x000042F3 File Offset: 0x000024F3
			public _RunWithTimeoutWorker_d__241(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001D49 RID: 7497 RVA: 0x00095756 File Offset: 0x00093956
			public _RunWithTimeoutWorker_d__241()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest._RunWithTimeoutWorker_d__241<T>>.NativeClassPtr))
			{
			}

			// Token: 0x170008FF RID: 2303
			// (get) Token: 0x06001D4A RID: 7498 RVA: 0x00095768 File Offset: 0x00093968
			// (set) Token: 0x06001D4B RID: 7499 RVA: 0x00095790 File Offset: 0x00093990
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000900 RID: 2304
			// (get) Token: 0x06001D4C RID: 7500 RVA: 0x000957B4 File Offset: 0x000939B4
			// (set) Token: 0x06001D4D RID: 7501 RVA: 0x000957E8 File Offset: 0x000939E8
			public unsafe AsyncTaskMethodBuilder<T> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000901 RID: 2305
			// (get) Token: 0x06001D4E RID: 7502 RVA: 0x00095810 File Offset: 0x00093A10
			// (set) Token: 0x06001D4F RID: 7503 RVA: 0x00095844 File Offset: 0x00093A44
			public unsafe Task<T> workerTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_workerTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_workerTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000902 RID: 2306
			// (get) Token: 0x06001D50 RID: 7504 RVA: 0x0009586C File Offset: 0x00093A6C
			// (set) Token: 0x06001D51 RID: 7505 RVA: 0x00095894 File Offset: 0x00093A94
			public unsafe int timeout
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_timeout);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_timeout)) = value;
				}
			}

			// Token: 0x17000903 RID: 2307
			// (get) Token: 0x06001D52 RID: 7506 RVA: 0x000958B8 File Offset: 0x00093AB8
			// (set) Token: 0x06001D53 RID: 7507 RVA: 0x000958EC File Offset: 0x00093AEC
			public unsafe CancellationTokenSource cts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_cts);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_cts), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000904 RID: 2308
			// (get) Token: 0x06001D54 RID: 7508 RVA: 0x00095914 File Offset: 0x00093B14
			// (set) Token: 0x06001D55 RID: 7509 RVA: 0x00095948 File Offset: 0x00093B48
			public unsafe Action abort
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_abort);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_abort), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000905 RID: 2309
			// (get) Token: 0x06001D56 RID: 7510 RVA: 0x00095970 File Offset: 0x00093B70
			// (set) Token: 0x06001D57 RID: 7511 RVA: 0x000959A4 File Offset: 0x00093BA4
			public unsafe Func<bool> aborted
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_aborted);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr_aborted), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000906 RID: 2310
			// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000959CC File Offset: 0x00093BCC
			// (set) Token: 0x06001D59 RID: 7513 RVA: 0x00095A00 File Offset: 0x00093C00
			public unsafe ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._RunWithTimeoutWorker_d__241<T>.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040017C3 RID: 6083
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040017C4 RID: 6084
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040017C5 RID: 6085
			private static readonly IntPtr NativeFieldInfoPtr_workerTask;

			// Token: 0x040017C6 RID: 6086
			private static readonly IntPtr NativeFieldInfoPtr_timeout;

			// Token: 0x040017C7 RID: 6087
			private static readonly IntPtr NativeFieldInfoPtr_cts;

			// Token: 0x040017C8 RID: 6088
			private static readonly IntPtr NativeFieldInfoPtr_abort;

			// Token: 0x040017C9 RID: 6089
			private static readonly IntPtr NativeFieldInfoPtr_aborted;

			// Token: 0x040017CA RID: 6090
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040017CB RID: 6091
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040017CC RID: 6092
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x020001F8 RID: 504
		[ObfuscatedName("System.Net.HttpWebRequest/<MyGetResponseAsync>d__243")]
		public sealed class _MyGetResponseAsync_d__243 : ValueType
		{
			// Token: 0x06001D5A RID: 7514 RVA: 0x00095A28 File Offset: 0x00093C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596923, XrefRangeEnd = 597062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest._MyGetResponseAsync_d__243.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D5B RID: 7515 RVA: 0x00095A70 File Offset: 0x00093C70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597062, XrefRangeEnd = 597068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest._MyGetResponseAsync_d__243.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001D5C RID: 7516 RVA: 0x00095AD0 File Offset: 0x00093CD0
			// Note: this type is marked as 'beforefieldinit'.
			static _MyGetResponseAsync_d__243()
			{
				Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "<MyGetResponseAsync>d__243");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr);
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>1__state");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>t__builder");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_field_Public_HttpWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>4__this");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "cancellationToken");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__completion_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<completion>5__2");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__operation_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<operation>5__3");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__throwMe_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<throwMe>5__4");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__response_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<response>5__5");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__stream_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<stream>5__6");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__redirect_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<redirect>5__7");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__mustReadAll_5__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<mustReadAll>5__8");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__ntlm_5__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<ntlm>5__9");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__writeBuffer_5__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<writeBuffer>5__10");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>u__1");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>u__2");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>u__3");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, "<>u__4");
				HttpWebRequest._MyGetResponseAsync_d__243.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, 100667009);
				HttpWebRequest._MyGetResponseAsync_d__243.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr, 100667010);
			}

			// Token: 0x06001D5D RID: 7517 RVA: 0x000042F3 File Offset: 0x000024F3
			public _MyGetResponseAsync_d__243(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001D5E RID: 7518 RVA: 0x00095C77 File Offset: 0x00093E77
			public _MyGetResponseAsync_d__243()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest._MyGetResponseAsync_d__243>.NativeClassPtr))
			{
			}

			// Token: 0x17000907 RID: 2311
			// (get) Token: 0x06001D5F RID: 7519 RVA: 0x00095C8C File Offset: 0x00093E8C
			// (set) Token: 0x06001D60 RID: 7520 RVA: 0x00095CB4 File Offset: 0x00093EB4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000908 RID: 2312
			// (get) Token: 0x06001D61 RID: 7521 RVA: 0x00095CD8 File Offset: 0x00093ED8
			// (set) Token: 0x06001D62 RID: 7522 RVA: 0x00095D0C File Offset: 0x00093F0C
			public unsafe AsyncTaskMethodBuilder<HttpWebResponse> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<HttpWebResponse>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000909 RID: 2313
			// (get) Token: 0x06001D63 RID: 7523 RVA: 0x00095D34 File Offset: 0x00093F34
			// (set) Token: 0x06001D64 RID: 7524 RVA: 0x00095D68 File Offset: 0x00093F68
			public unsafe HttpWebRequest field_Public_HttpWebRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_field_Public_HttpWebRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_field_Public_HttpWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700090A RID: 2314
			// (get) Token: 0x06001D65 RID: 7525 RVA: 0x00095D90 File Offset: 0x00093F90
			// (set) Token: 0x06001D66 RID: 7526 RVA: 0x00095DC2 File Offset: 0x00093FC2
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700090B RID: 2315
			// (get) Token: 0x06001D67 RID: 7527 RVA: 0x00095DF8 File Offset: 0x00093FF8
			// (set) Token: 0x06001D68 RID: 7528 RVA: 0x00095E2C File Offset: 0x0009402C
			public unsafe WebCompletionSource _completion_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__completion_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__completion_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700090C RID: 2316
			// (get) Token: 0x06001D69 RID: 7529 RVA: 0x00095E54 File Offset: 0x00094054
			// (set) Token: 0x06001D6A RID: 7530 RVA: 0x00095E88 File Offset: 0x00094088
			public unsafe WebOperation _operation_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__operation_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__operation_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700090D RID: 2317
			// (get) Token: 0x06001D6B RID: 7531 RVA: 0x00095EB0 File Offset: 0x000940B0
			// (set) Token: 0x06001D6C RID: 7532 RVA: 0x00095EE4 File Offset: 0x000940E4
			public unsafe WebException _throwMe_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__throwMe_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__throwMe_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700090E RID: 2318
			// (get) Token: 0x06001D6D RID: 7533 RVA: 0x00095F0C File Offset: 0x0009410C
			// (set) Token: 0x06001D6E RID: 7534 RVA: 0x00095F40 File Offset: 0x00094140
			public unsafe HttpWebResponse _response_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__response_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebResponse>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__response_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700090F RID: 2319
			// (get) Token: 0x06001D6F RID: 7535 RVA: 0x00095F68 File Offset: 0x00094168
			// (set) Token: 0x06001D70 RID: 7536 RVA: 0x00095F9C File Offset: 0x0009419C
			public unsafe WebResponseStream _stream_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__stream_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__stream_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000910 RID: 2320
			// (get) Token: 0x06001D71 RID: 7537 RVA: 0x00095FC4 File Offset: 0x000941C4
			// (set) Token: 0x06001D72 RID: 7538 RVA: 0x00095FEC File Offset: 0x000941EC
			public unsafe bool _redirect_5__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__redirect_5__7);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__redirect_5__7)) = value;
				}
			}

			// Token: 0x17000911 RID: 2321
			// (get) Token: 0x06001D73 RID: 7539 RVA: 0x00096010 File Offset: 0x00094210
			// (set) Token: 0x06001D74 RID: 7540 RVA: 0x00096038 File Offset: 0x00094238
			public unsafe bool _mustReadAll_5__8
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__mustReadAll_5__8);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__mustReadAll_5__8)) = value;
				}
			}

			// Token: 0x17000912 RID: 2322
			// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0009605C File Offset: 0x0009425C
			// (set) Token: 0x06001D76 RID: 7542 RVA: 0x00096090 File Offset: 0x00094290
			public unsafe WebOperation _ntlm_5__9
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__ntlm_5__9);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__ntlm_5__9), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000913 RID: 2323
			// (get) Token: 0x06001D77 RID: 7543 RVA: 0x000960B8 File Offset: 0x000942B8
			// (set) Token: 0x06001D78 RID: 7544 RVA: 0x000960EC File Offset: 0x000942EC
			public unsafe BufferOffsetSize _writeBuffer_5__10
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__writeBuffer_5__10);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr__writeBuffer_5__10), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000914 RID: 2324
			// (get) Token: 0x06001D79 RID: 7545 RVA: 0x00096114 File Offset: 0x00094314
			// (set) Token: 0x06001D7A RID: 7546 RVA: 0x00096148 File Offset: 0x00094348
			public unsafe ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000915 RID: 2325
			// (get) Token: 0x06001D7B RID: 7547 RVA: 0x00096170 File Offset: 0x00094370
			// (set) Token: 0x06001D7C RID: 7548 RVA: 0x000961A2 File Offset: 0x000943A2
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000916 RID: 2326
			// (get) Token: 0x06001D7D RID: 7549 RVA: 0x000961D8 File Offset: 0x000943D8
			// (set) Token: 0x06001D7E RID: 7550 RVA: 0x0009620C File Offset: 0x0009440C
			public unsafe TaskAwaiter<WebResponseStream> __u__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<WebResponseStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000917 RID: 2327
			// (get) Token: 0x06001D7F RID: 7551 RVA: 0x00096234 File Offset: 0x00094434
			// (set) Token: 0x06001D80 RID: 7552 RVA: 0x00096268 File Offset: 0x00094468
			public unsafe ConfiguredTaskAwaitable<ValueTuple<HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation>>.ConfiguredTaskAwaiter __u__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<ValueTuple<HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation>>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._MyGetResponseAsync_d__243.NativeFieldInfoPtr___u__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040017CD RID: 6093
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040017CE RID: 6094
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040017CF RID: 6095
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpWebRequest_0;

			// Token: 0x040017D0 RID: 6096
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040017D1 RID: 6097
			private static readonly IntPtr NativeFieldInfoPtr__completion_5__2;

			// Token: 0x040017D2 RID: 6098
			private static readonly IntPtr NativeFieldInfoPtr__operation_5__3;

			// Token: 0x040017D3 RID: 6099
			private static readonly IntPtr NativeFieldInfoPtr__throwMe_5__4;

			// Token: 0x040017D4 RID: 6100
			private static readonly IntPtr NativeFieldInfoPtr__response_5__5;

			// Token: 0x040017D5 RID: 6101
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__6;

			// Token: 0x040017D6 RID: 6102
			private static readonly IntPtr NativeFieldInfoPtr__redirect_5__7;

			// Token: 0x040017D7 RID: 6103
			private static readonly IntPtr NativeFieldInfoPtr__mustReadAll_5__8;

			// Token: 0x040017D8 RID: 6104
			private static readonly IntPtr NativeFieldInfoPtr__ntlm_5__9;

			// Token: 0x040017D9 RID: 6105
			private static readonly IntPtr NativeFieldInfoPtr__writeBuffer_5__10;

			// Token: 0x040017DA RID: 6106
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040017DB RID: 6107
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040017DC RID: 6108
			private static readonly IntPtr NativeFieldInfoPtr___u__3;

			// Token: 0x040017DD RID: 6109
			private static readonly IntPtr NativeFieldInfoPtr___u__4;

			// Token: 0x040017DE RID: 6110
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040017DF RID: 6111
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x020001F9 RID: 505
		[ObfuscatedName("System.Net.HttpWebRequest/<GetResponseFromData>d__244")]
		public sealed class _GetResponseFromData_d__244 : ValueType
		{
			// Token: 0x06001D81 RID: 7553 RVA: 0x00096290 File Offset: 0x00094490
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597068, XrefRangeEnd = 597131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest._GetResponseFromData_d__244.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D82 RID: 7554 RVA: 0x000962D8 File Offset: 0x000944D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597131, XrefRangeEnd = 597137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest._GetResponseFromData_d__244.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001D83 RID: 7555 RVA: 0x00096338 File Offset: 0x00094538
			// Note: this type is marked as 'beforefieldinit'.
			static _GetResponseFromData_d__244()
			{
				Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "<GetResponseFromData>d__244");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr);
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<>1__state");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<>t__builder");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_field_Public_HttpWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<>4__this");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "stream");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "cancellationToken");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__response_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<response>5__2");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__throwMe_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<throwMe>5__3");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__redirect_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<redirect>5__4");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__mustReadAll_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<mustReadAll>5__5");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<>u__1");
				HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, "<>u__2");
				HttpWebRequest._GetResponseFromData_d__244.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, 100667011);
				HttpWebRequest._GetResponseFromData_d__244.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr, 100667012);
			}

			// Token: 0x06001D84 RID: 7556 RVA: 0x000042F3 File Offset: 0x000024F3
			public _GetResponseFromData_d__244(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001D85 RID: 7557 RVA: 0x00096467 File Offset: 0x00094667
			public _GetResponseFromData_d__244()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest._GetResponseFromData_d__244>.NativeClassPtr))
			{
			}

			// Token: 0x17000918 RID: 2328
			// (get) Token: 0x06001D86 RID: 7558 RVA: 0x0009647C File Offset: 0x0009467C
			// (set) Token: 0x06001D87 RID: 7559 RVA: 0x000964A4 File Offset: 0x000946A4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000919 RID: 2329
			// (get) Token: 0x06001D88 RID: 7560 RVA: 0x000964C8 File Offset: 0x000946C8
			// (set) Token: 0x06001D89 RID: 7561 RVA: 0x000964FC File Offset: 0x000946FC
			public unsafe AsyncTaskMethodBuilder<ValueTuple<HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<ValueTuple<HttpWebResponse, bool, bool, BufferOffsetSize, WebOperation>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091A RID: 2330
			// (get) Token: 0x06001D8A RID: 7562 RVA: 0x00096524 File Offset: 0x00094724
			// (set) Token: 0x06001D8B RID: 7563 RVA: 0x00096558 File Offset: 0x00094758
			public unsafe HttpWebRequest field_Public_HttpWebRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_field_Public_HttpWebRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_field_Public_HttpWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091B RID: 2331
			// (get) Token: 0x06001D8C RID: 7564 RVA: 0x00096580 File Offset: 0x00094780
			// (set) Token: 0x06001D8D RID: 7565 RVA: 0x000965B4 File Offset: 0x000947B4
			public unsafe WebResponseStream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091C RID: 2332
			// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000965DC File Offset: 0x000947DC
			// (set) Token: 0x06001D8F RID: 7567 RVA: 0x0009660E File Offset: 0x0009480E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700091D RID: 2333
			// (get) Token: 0x06001D90 RID: 7568 RVA: 0x00096644 File Offset: 0x00094844
			// (set) Token: 0x06001D91 RID: 7569 RVA: 0x00096678 File Offset: 0x00094878
			public unsafe HttpWebResponse _response_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__response_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebResponse>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__response_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091E RID: 2334
			// (get) Token: 0x06001D92 RID: 7570 RVA: 0x000966A0 File Offset: 0x000948A0
			// (set) Token: 0x06001D93 RID: 7571 RVA: 0x000966D4 File Offset: 0x000948D4
			public unsafe WebException _throwMe_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__throwMe_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__throwMe_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091F RID: 2335
			// (get) Token: 0x06001D94 RID: 7572 RVA: 0x000966FC File Offset: 0x000948FC
			// (set) Token: 0x06001D95 RID: 7573 RVA: 0x00096724 File Offset: 0x00094924
			public unsafe bool _redirect_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__redirect_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__redirect_5__4)) = value;
				}
			}

			// Token: 0x17000920 RID: 2336
			// (get) Token: 0x06001D96 RID: 7574 RVA: 0x00096748 File Offset: 0x00094948
			// (set) Token: 0x06001D97 RID: 7575 RVA: 0x00096770 File Offset: 0x00094970
			public unsafe bool _mustReadAll_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__mustReadAll_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr__mustReadAll_5__5)) = value;
				}
			}

			// Token: 0x17000921 RID: 2337
			// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00096794 File Offset: 0x00094994
			// (set) Token: 0x06001D99 RID: 7577 RVA: 0x000967C6 File Offset: 0x000949C6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000922 RID: 2338
			// (get) Token: 0x06001D9A RID: 7578 RVA: 0x000967FC File Offset: 0x000949FC
			// (set) Token: 0x06001D9B RID: 7579 RVA: 0x00096830 File Offset: 0x00094A30
			public unsafe ConfiguredTaskAwaitable<BufferOffsetSize>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<BufferOffsetSize>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest._GetResponseFromData_d__244.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040017E0 RID: 6112
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040017E1 RID: 6113
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040017E2 RID: 6114
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpWebRequest_0;

			// Token: 0x040017E3 RID: 6115
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x040017E4 RID: 6116
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040017E5 RID: 6117
			private static readonly IntPtr NativeFieldInfoPtr__response_5__2;

			// Token: 0x040017E6 RID: 6118
			private static readonly IntPtr NativeFieldInfoPtr__throwMe_5__3;

			// Token: 0x040017E7 RID: 6119
			private static readonly IntPtr NativeFieldInfoPtr__redirect_5__4;

			// Token: 0x040017E8 RID: 6120
			private static readonly IntPtr NativeFieldInfoPtr__mustReadAll_5__5;

			// Token: 0x040017E9 RID: 6121
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040017EA RID: 6122
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040017EB RID: 6123
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040017EC RID: 6124
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x020001FA RID: 506
		[ObfuscatedName("System.Net.HttpWebRequest/<<GetRewriteHandler>b__271_0>d")]
		public sealed class __GetRewriteHandler_b__271_0_d : ValueType
		{
			// Token: 0x06001D9C RID: 7580 RVA: 0x00096858 File Offset: 0x00094A58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597137, XrefRangeEnd = 597160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D9D RID: 7581 RVA: 0x000968A0 File Offset: 0x00094AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 597160, XrefRangeEnd = 597166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001D9E RID: 7582 RVA: 0x00096900 File Offset: 0x00094B00
			// Note: this type is marked as 'beforefieldinit'.
			static __GetRewriteHandler_b__271_0_d()
			{
				Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr, "<<GetRewriteHandler>b__271_0>d");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr);
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, "<>1__state");
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, "<>t__builder");
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr_field_Public_HttpWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, "<>4__this");
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr__ms_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, "<ms>5__2");
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, "<>u__1");
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, 100667013);
				HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr, 100667014);
			}

			// Token: 0x06001D9F RID: 7583 RVA: 0x000042F3 File Offset: 0x000024F3
			public __GetRewriteHandler_b__271_0_d(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001DA0 RID: 7584 RVA: 0x000969B7 File Offset: 0x00094BB7
			public __GetRewriteHandler_b__271_0_d()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequest.__GetRewriteHandler_b__271_0_d>.NativeClassPtr))
			{
			}

			// Token: 0x17000923 RID: 2339
			// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x000969CC File Offset: 0x00094BCC
			// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x000969F4 File Offset: 0x00094BF4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000924 RID: 2340
			// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x00096A18 File Offset: 0x00094C18
			// (set) Token: 0x06001DA4 RID: 7588 RVA: 0x00096A4C File Offset: 0x00094C4C
			public unsafe AsyncTaskMethodBuilder<BufferOffsetSize> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<BufferOffsetSize>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000925 RID: 2341
			// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x00096A74 File Offset: 0x00094C74
			// (set) Token: 0x06001DA6 RID: 7590 RVA: 0x00096AA8 File Offset: 0x00094CA8
			public unsafe HttpWebRequest field_Public_HttpWebRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr_field_Public_HttpWebRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr_field_Public_HttpWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000926 RID: 2342
			// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x00096AD0 File Offset: 0x00094CD0
			// (set) Token: 0x06001DA8 RID: 7592 RVA: 0x00096B04 File Offset: 0x00094D04
			public unsafe MemoryStream _ms_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr__ms_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr__ms_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000927 RID: 2343
			// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x00096B2C File Offset: 0x00094D2C
			// (set) Token: 0x06001DAA RID: 7594 RVA: 0x00096B5E File Offset: 0x00094D5E
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpWebRequest.__GetRewriteHandler_b__271_0_d.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040017ED RID: 6125
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040017EE RID: 6126
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040017EF RID: 6127
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpWebRequest_0;

			// Token: 0x040017F0 RID: 6128
			private static readonly IntPtr NativeFieldInfoPtr__ms_5__2;

			// Token: 0x040017F1 RID: 6129
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040017F2 RID: 6130
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040017F3 RID: 6131
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x020001FB RID: 507
		private sealed class MethodInfoStoreGeneric_RunWithTimeout_Internal_Static_Task_1_T_Func_2_CancellationToken_Task_1_T_Int32_Action_Func_1_Boolean_CancellationToken_0<T>
		{
			// Token: 0x040017F4 RID: 6132
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpWebRequest.NativeMethodInfoPtr_RunWithTimeout_Internal_Static_Task_1_T_Func_2_CancellationToken_Task_1_T_Int32_Action_Func_1_Boolean_CancellationToken_0, Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FC RID: 508
		private sealed class MethodInfoStoreGeneric_RunWithTimeoutWorker_Private_Static_Task_1_T_Task_1_T_Int32_Action_Func_1_Boolean_CancellationTokenSource_0<T>
		{
			// Token: 0x040017F5 RID: 6133
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpWebRequest.NativeMethodInfoPtr_RunWithTimeoutWorker_Private_Static_Task_1_T_Task_1_T_Int32_Action_Func_1_Boolean_CancellationTokenSource_0, Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FD RID: 509
		private sealed class MethodInfoStoreGeneric_RunWithTimeout_Private_Task_1_T_Func_2_CancellationToken_Task_1_T_0<T>
		{
			// Token: 0x040017F6 RID: 6134
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpWebRequest.NativeMethodInfoPtr_RunWithTimeout_Private_Task_1_T_Func_2_CancellationToken_Task_1_T_0, Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FE RID: 510
		private sealed class MethodInfoStoreGeneric__RunWithTimeout_b__242_0_Private_Boolean_0<T>
		{
			// Token: 0x040017F7 RID: 6135
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpWebRequest.NativeMethodInfoPtr__RunWithTimeout_b__242_0_Private_Boolean_0, Il2CppClassPointerStore<HttpWebRequest>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
