using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Net.Sockets;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net
{
	// Token: 0x02000185 RID: 389
	public sealed class FtpWebRequest : WebRequest
	{
		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x00074F14 File Offset: 0x00073114
		public unsafe FtpMethodInfo MethodInfo
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_MethodInfo_Internal_get_FtpMethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FtpMethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001690 RID: 5776 RVA: 0x00074F6C File Offset: 0x0007316C
		// (set) Token: 0x06001691 RID: 5777 RVA: 0x00074FB8 File Offset: 0x000731B8
		public unsafe override string Method
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 590686, RefRangeEnd = 590687, XrefRangeStart = 590686, XrefRangeEnd = 590686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_Method_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590687, XrefRangeEnd = 590693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_Method_Public_Virtual_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001692 RID: 5778 RVA: 0x00075014 File Offset: 0x00073214
		public unsafe string RenameTo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_RenameTo_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001693 RID: 5779 RVA: 0x00075060 File Offset: 0x00073260
		// (set) Token: 0x06001694 RID: 5780 RVA: 0x000750B8 File Offset: 0x000732B8
		public unsafe override ICredentials Credentials
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_Credentials_Public_Virtual_get_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590693, XrefRangeEnd = 590720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_Credentials_Public_Virtual_set_Void_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x00075114 File Offset: 0x00073314
		public unsafe override Uri RequestUri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_RequestUri_Public_Virtual_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x0007516C File Offset: 0x0007336C
		// (set) Token: 0x06001697 RID: 5783 RVA: 0x000751BC File Offset: 0x000733BC
		public unsafe override int Timeout
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_Timeout_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590720, XrefRangeEnd = 590721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_Timeout_Public_Virtual_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x00075210 File Offset: 0x00073410
		public unsafe int RemainingTimeout
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_RemainingTimeout_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001699 RID: 5785 RVA: 0x00075260 File Offset: 0x00073460
		public unsafe int ReadWriteTimeout
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_ReadWriteTimeout_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x000752B0 File Offset: 0x000734B0
		public unsafe long ContentOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_ContentOffset_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x00075300 File Offset: 0x00073500
		// (set) Token: 0x0600169C RID: 5788 RVA: 0x00075350 File Offset: 0x00073550
		public unsafe override long ContentLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_ContentLength_Public_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_ContentLength_Public_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x000753A4 File Offset: 0x000735A4
		// (set) Token: 0x0600169E RID: 5790 RVA: 0x000753FC File Offset: 0x000735FC
		public unsafe override IWebProxy Proxy
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_Proxy_Public_Virtual_get_IWebProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_Proxy_Public_Virtual_set_Void_IWebProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (set) Token: 0x0600169F RID: 5791 RVA: 0x00075458 File Offset: 0x00073658
		public unsafe override string ConnectionGroupName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590721, XrefRangeEnd = 590729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060016A0 RID: 5792 RVA: 0x000754B4 File Offset: 0x000736B4
		public unsafe bool Aborted
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_Aborted_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x00075504 File Offset: 0x00073704
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590822, RefRangeEnd = 590823, XrefRangeStart = 590729, XrefRangeEnd = 590822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FtpWebRequest(Uri uri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr__ctor_Internal_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x00075568 File Offset: 0x00073768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590823, XrefRangeEnd = 590885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override WebResponse GetResponse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_GetResponse_Public_Virtual_WebResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebResponse>(intPtr3) : null;
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x000755C0 File Offset: 0x000737C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590885, XrefRangeEnd = 590940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x00075648 File Offset: 0x00073848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590940, XrefRangeEnd = 590956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_EndGetResponse_Public_Virtual_WebResponse_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebResponse>(intPtr3) : null;
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x000756B8 File Offset: 0x000738B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590956, XrefRangeEnd = 590993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00075740 File Offset: 0x00073940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590993, XrefRangeEnd = 591009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Stream EndGetRequestStream(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_Stream_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x000757B0 File Offset: 0x000739B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 591060, RefRangeEnd = 591063, XrefRangeStart = 591009, XrefRangeEnd = 591060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SubmitRequest(bool isAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isAsync;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_SubmitRequest_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00075804 File Offset: 0x00073A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591073, RefRangeEnd = 591074, XrefRangeStart = 591063, XrefRangeEnd = 591073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception TranslateConnectException(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_TranslateConnectException_Private_Exception_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00075874 File Offset: 0x00073A74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591074, XrefRangeEnd = 591080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateConnectionAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_CreateConnectionAsync_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x000758B8 File Offset: 0x00073AB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591091, RefRangeEnd = 591093, XrefRangeStart = 591080, XrefRangeEnd = 591091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FtpControlStream CreateConnection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_CreateConnection_Private_FtpControlStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FtpControlStream>(intPtr3) : null;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00075910 File Offset: 0x00073B10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591105, RefRangeEnd = 591107, XrefRangeStart = 591093, XrefRangeEnd = 591105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream TimedSubmitRequestHelper(bool isAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isAsync;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_TimedSubmitRequestHelper_Private_Stream_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00075978 File Offset: 0x00073B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591107, XrefRangeEnd = 591126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TimerCallback(TimerThread.Timer timer, int timeNoticed, Object context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeNoticed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_TimerCallback_Private_Void_Timer_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x000759FC File Offset: 0x00073BFC
		public unsafe TimerThread.Queue TimerQueue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591126, XrefRangeEnd = 591131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_TimerQueue_Private_get_Queue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.Queue>(intPtr3) : null;
			}
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x00075A54 File Offset: 0x00073C54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591158, RefRangeEnd = 591160, XrefRangeStart = 591131, XrefRangeEnd = 591158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AttemptedRecovery(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_AttemptedRecovery_Private_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x00075ABC File Offset: 0x00073CBC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 591199, RefRangeEnd = 591205, XrefRangeStart = 591160, XrefRangeEnd = 591199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetException(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_SetException_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00075B18 File Offset: 0x00073D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591205, XrefRangeEnd = 591206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_CheckError_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00075B5C File Offset: 0x00073D5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591207, RefRangeEnd = 591209, XrefRangeStart = 591206, XrefRangeEnd = 591207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RequestCallback(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_RequestCallback_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00075BB8 File Offset: 0x00073DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591209, XrefRangeEnd = 591253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SyncRequestCallback(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_SyncRequestCallback_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00075C14 File Offset: 0x00073E14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591359, RefRangeEnd = 591361, XrefRangeStart = 591253, XrefRangeEnd = 591359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AsyncRequestCallback(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_AsyncRequestCallback_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00075C70 File Offset: 0x00073E70
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 591401, RefRangeEnd = 591408, XrefRangeStart = 591361, XrefRangeEnd = 591401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FtpWebRequest.RequestStage FinishRequestStage(FtpWebRequest.RequestStage stage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_FinishRequestStage_Private_RequestStage_RequestStage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x00075CD4 File Offset: 0x00073ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591408, XrefRangeEnd = 591445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Abort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_Abort_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006CC RID: 1740
		// (set) Token: 0x060016B6 RID: 5814 RVA: 0x00075D18 File Offset: 0x00073F18
		public unsafe override RequestCachePolicy CachePolicy
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_CachePolicy_Public_Virtual_set_Void_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060016B7 RID: 5815 RVA: 0x00075D74 File Offset: 0x00073F74
		public unsafe bool UseBinary
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_UseBinary_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00075DC4 File Offset: 0x00073FC4
		public unsafe bool UsePassive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_UsePassive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060016B9 RID: 5817 RVA: 0x00075E14 File Offset: 0x00074014
		public unsafe X509CertificateCollection ClientCertificates
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 591464, RefRangeEnd = 591466, XrefRangeStart = 591445, XrefRangeEnd = 591464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00075E6C File Offset: 0x0007406C
		public unsafe bool EnableSsl
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_EnableSsl_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x00075EBC File Offset: 0x000740BC
		// (set) Token: 0x060016BC RID: 5820 RVA: 0x00075F14 File Offset: 0x00074114
		public unsafe override WebHeaderCollection Headers
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591466, XrefRangeEnd = 591475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_Headers_Public_Virtual_set_Void_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (set) Token: 0x060016BD RID: 5821 RVA: 0x00075F70 File Offset: 0x00074170
		public unsafe override string ContentType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591475, XrefRangeEnd = 591478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_ContentType_Public_Virtual_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x00075FCC File Offset: 0x000741CC
		public unsafe override bool UseDefaultCredentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591478, XrefRangeEnd = 591481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (set) Token: 0x060016BF RID: 5823 RVA: 0x0007601C File Offset: 0x0007421C
		public unsafe override bool PreAuthenticate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591481, XrefRangeEnd = 591484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x00076070 File Offset: 0x00074270
		public unsafe bool InUse
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_get_InUse_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x000760C0 File Offset: 0x000742C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 591538, RefRangeEnd = 591544, XrefRangeStart = 591484, XrefRangeEnd = 591538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureFtpWebResponse(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_EnsureFtpWebResponse_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x0007611C File Offset: 0x0007431C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591544, XrefRangeEnd = 591548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DataStreamClosed(CloseExState closeState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref closeState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.NativeMethodInfoPtr_DataStreamClosed_Internal_Void_CloseExState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x00076170 File Offset: 0x00074370
		// Note: this type is marked as 'beforefieldinit'.
		static FtpWebRequest()
		{
			Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "FtpWebRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr);
			FtpWebRequest.NativeFieldInfoPtr__syncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_syncObject");
			FtpWebRequest.NativeFieldInfoPtr__authInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_authInfo");
			FtpWebRequest.NativeFieldInfoPtr__uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_uri");
			FtpWebRequest.NativeFieldInfoPtr__methodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_methodInfo");
			FtpWebRequest.NativeFieldInfoPtr__renameTo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_renameTo");
			FtpWebRequest.NativeFieldInfoPtr__getRequestStreamStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_getRequestStreamStarted");
			FtpWebRequest.NativeFieldInfoPtr__getResponseStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_getResponseStarted");
			FtpWebRequest.NativeFieldInfoPtr__startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_startTime");
			FtpWebRequest.NativeFieldInfoPtr__timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_timeout");
			FtpWebRequest.NativeFieldInfoPtr__remainingTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_remainingTimeout");
			FtpWebRequest.NativeFieldInfoPtr__contentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_contentLength");
			FtpWebRequest.NativeFieldInfoPtr__contentOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_contentOffset");
			FtpWebRequest.NativeFieldInfoPtr__clientCertificates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_clientCertificates");
			FtpWebRequest.NativeFieldInfoPtr__passive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_passive");
			FtpWebRequest.NativeFieldInfoPtr__binary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_binary");
			FtpWebRequest.NativeFieldInfoPtr__connectionGroupName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_connectionGroupName");
			FtpWebRequest.NativeFieldInfoPtr__async = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_async");
			FtpWebRequest.NativeFieldInfoPtr__aborted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_aborted");
			FtpWebRequest.NativeFieldInfoPtr__timedOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_timedOut");
			FtpWebRequest.NativeFieldInfoPtr__exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_exception");
			FtpWebRequest.NativeFieldInfoPtr__timerQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_timerQueue");
			FtpWebRequest.NativeFieldInfoPtr__timerCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_timerCallback");
			FtpWebRequest.NativeFieldInfoPtr__enableSsl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_enableSsl");
			FtpWebRequest.NativeFieldInfoPtr__connection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_connection");
			FtpWebRequest.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_stream");
			FtpWebRequest.NativeFieldInfoPtr__requestStage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_requestStage");
			FtpWebRequest.NativeFieldInfoPtr__onceFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_onceFailed");
			FtpWebRequest.NativeFieldInfoPtr__ftpRequestHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_ftpRequestHeaders");
			FtpWebRequest.NativeFieldInfoPtr__ftpWebResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_ftpWebResponse");
			FtpWebRequest.NativeFieldInfoPtr__readWriteTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_readWriteTimeout");
			FtpWebRequest.NativeFieldInfoPtr__writeAsyncResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_writeAsyncResult");
			FtpWebRequest.NativeFieldInfoPtr__readAsyncResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_readAsyncResult");
			FtpWebRequest.NativeFieldInfoPtr__requestCompleteAsyncResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "_requestCompleteAsyncResult");
			FtpWebRequest.NativeFieldInfoPtr_s_defaultFtpNetworkCredential = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "s_defaultFtpNetworkCredential");
			FtpWebRequest.NativeFieldInfoPtr_s_DefaultTimerQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "s_DefaultTimerQueue");
			FtpWebRequest.NativeMethodInfoPtr_get_MethodInfo_Internal_get_FtpMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666235);
			FtpWebRequest.NativeMethodInfoPtr_get_Method_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666236);
			FtpWebRequest.NativeMethodInfoPtr_set_Method_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666237);
			FtpWebRequest.NativeMethodInfoPtr_get_RenameTo_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666238);
			FtpWebRequest.NativeMethodInfoPtr_get_Credentials_Public_Virtual_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666239);
			FtpWebRequest.NativeMethodInfoPtr_set_Credentials_Public_Virtual_set_Void_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666240);
			FtpWebRequest.NativeMethodInfoPtr_get_RequestUri_Public_Virtual_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666241);
			FtpWebRequest.NativeMethodInfoPtr_get_Timeout_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666242);
			FtpWebRequest.NativeMethodInfoPtr_set_Timeout_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666243);
			FtpWebRequest.NativeMethodInfoPtr_get_RemainingTimeout_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666244);
			FtpWebRequest.NativeMethodInfoPtr_get_ReadWriteTimeout_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666245);
			FtpWebRequest.NativeMethodInfoPtr_get_ContentOffset_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666246);
			FtpWebRequest.NativeMethodInfoPtr_get_ContentLength_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666247);
			FtpWebRequest.NativeMethodInfoPtr_set_ContentLength_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666248);
			FtpWebRequest.NativeMethodInfoPtr_get_Proxy_Public_Virtual_get_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666249);
			FtpWebRequest.NativeMethodInfoPtr_set_Proxy_Public_Virtual_set_Void_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666250);
			FtpWebRequest.NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666251);
			FtpWebRequest.NativeMethodInfoPtr_get_Aborted_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666252);
			FtpWebRequest.NativeMethodInfoPtr__ctor_Internal_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666253);
			FtpWebRequest.NativeMethodInfoPtr_GetResponse_Public_Virtual_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666254);
			FtpWebRequest.NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666255);
			FtpWebRequest.NativeMethodInfoPtr_EndGetResponse_Public_Virtual_WebResponse_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666256);
			FtpWebRequest.NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666257);
			FtpWebRequest.NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_Stream_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666258);
			FtpWebRequest.NativeMethodInfoPtr_SubmitRequest_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666259);
			FtpWebRequest.NativeMethodInfoPtr_TranslateConnectException_Private_Exception_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666260);
			FtpWebRequest.NativeMethodInfoPtr_CreateConnectionAsync_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666261);
			FtpWebRequest.NativeMethodInfoPtr_CreateConnection_Private_FtpControlStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666262);
			FtpWebRequest.NativeMethodInfoPtr_TimedSubmitRequestHelper_Private_Stream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666263);
			FtpWebRequest.NativeMethodInfoPtr_TimerCallback_Private_Void_Timer_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666264);
			FtpWebRequest.NativeMethodInfoPtr_get_TimerQueue_Private_get_Queue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666265);
			FtpWebRequest.NativeMethodInfoPtr_AttemptedRecovery_Private_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666266);
			FtpWebRequest.NativeMethodInfoPtr_SetException_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666267);
			FtpWebRequest.NativeMethodInfoPtr_CheckError_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666268);
			FtpWebRequest.NativeMethodInfoPtr_RequestCallback_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666269);
			FtpWebRequest.NativeMethodInfoPtr_SyncRequestCallback_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666270);
			FtpWebRequest.NativeMethodInfoPtr_AsyncRequestCallback_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666271);
			FtpWebRequest.NativeMethodInfoPtr_FinishRequestStage_Private_RequestStage_RequestStage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666272);
			FtpWebRequest.NativeMethodInfoPtr_Abort_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666273);
			FtpWebRequest.NativeMethodInfoPtr_set_CachePolicy_Public_Virtual_set_Void_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666274);
			FtpWebRequest.NativeMethodInfoPtr_get_UseBinary_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666275);
			FtpWebRequest.NativeMethodInfoPtr_get_UsePassive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666276);
			FtpWebRequest.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666277);
			FtpWebRequest.NativeMethodInfoPtr_get_EnableSsl_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666278);
			FtpWebRequest.NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666279);
			FtpWebRequest.NativeMethodInfoPtr_set_Headers_Public_Virtual_set_Void_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666280);
			FtpWebRequest.NativeMethodInfoPtr_set_ContentType_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666281);
			FtpWebRequest.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666282);
			FtpWebRequest.NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666283);
			FtpWebRequest.NativeMethodInfoPtr_get_InUse_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666284);
			FtpWebRequest.NativeMethodInfoPtr_EnsureFtpWebResponse_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666285);
			FtpWebRequest.NativeMethodInfoPtr_DataStreamClosed_Internal_Void_CloseExState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, 100666286);
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0007686C File Offset: 0x00074A6C
		public FtpWebRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x00076878 File Offset: 0x00074A78
		// (set) Token: 0x060016C6 RID: 5830 RVA: 0x000768AC File Offset: 0x00074AAC
		public unsafe Object _syncObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__syncObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__syncObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x000768D4 File Offset: 0x00074AD4
		// (set) Token: 0x060016C8 RID: 5832 RVA: 0x00076908 File Offset: 0x00074B08
		public unsafe ICredentials _authInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__authInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__authInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x00076930 File Offset: 0x00074B30
		// (set) Token: 0x060016CA RID: 5834 RVA: 0x00076964 File Offset: 0x00074B64
		public unsafe Uri _uri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__uri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__uri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x0007698C File Offset: 0x00074B8C
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x000769C0 File Offset: 0x00074BC0
		public unsafe FtpMethodInfo _methodInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__methodInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FtpMethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__methodInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x000769E8 File Offset: 0x00074BE8
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x00076A11 File Offset: 0x00074C11
		public unsafe string _renameTo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__renameTo);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__renameTo), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00076A38 File Offset: 0x00074C38
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x00076A60 File Offset: 0x00074C60
		public unsafe bool _getRequestStreamStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__getRequestStreamStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__getRequestStreamStarted)) = value;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00076A84 File Offset: 0x00074C84
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x00076AAC File Offset: 0x00074CAC
		public unsafe bool _getResponseStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__getResponseStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__getResponseStarted)) = value;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00076AD0 File Offset: 0x00074CD0
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x00076AF8 File Offset: 0x00074CF8
		public unsafe DateTime _startTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__startTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__startTime)) = value;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00076B1C File Offset: 0x00074D1C
		// (set) Token: 0x060016D6 RID: 5846 RVA: 0x00076B44 File Offset: 0x00074D44
		public unsafe int _timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timeout)) = value;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00076B68 File Offset: 0x00074D68
		// (set) Token: 0x060016D8 RID: 5848 RVA: 0x00076B90 File Offset: 0x00074D90
		public unsafe int _remainingTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__remainingTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__remainingTimeout)) = value;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x00076BB4 File Offset: 0x00074DB4
		// (set) Token: 0x060016DA RID: 5850 RVA: 0x00076BDC File Offset: 0x00074DDC
		public unsafe long _contentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__contentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__contentLength)) = value;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00076C00 File Offset: 0x00074E00
		// (set) Token: 0x060016DC RID: 5852 RVA: 0x00076C28 File Offset: 0x00074E28
		public unsafe long _contentOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__contentOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__contentOffset)) = value;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00076C4C File Offset: 0x00074E4C
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x00076C80 File Offset: 0x00074E80
		public unsafe X509CertificateCollection _clientCertificates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__clientCertificates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__clientCertificates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x00076CA8 File Offset: 0x00074EA8
		// (set) Token: 0x060016E0 RID: 5856 RVA: 0x00076CD0 File Offset: 0x00074ED0
		public unsafe bool _passive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__passive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__passive)) = value;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00076CF4 File Offset: 0x00074EF4
		// (set) Token: 0x060016E2 RID: 5858 RVA: 0x00076D1C File Offset: 0x00074F1C
		public unsafe bool _binary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__binary);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__binary)) = value;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x00076D40 File Offset: 0x00074F40
		// (set) Token: 0x060016E4 RID: 5860 RVA: 0x00076D69 File Offset: 0x00074F69
		public unsafe string _connectionGroupName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__connectionGroupName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__connectionGroupName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x00076D90 File Offset: 0x00074F90
		// (set) Token: 0x060016E6 RID: 5862 RVA: 0x00076DB8 File Offset: 0x00074FB8
		public unsafe bool _async
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__async);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__async)) = value;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00076DDC File Offset: 0x00074FDC
		// (set) Token: 0x060016E8 RID: 5864 RVA: 0x00076E04 File Offset: 0x00075004
		public unsafe bool _aborted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__aborted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__aborted)) = value;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00076E28 File Offset: 0x00075028
		// (set) Token: 0x060016EA RID: 5866 RVA: 0x00076E50 File Offset: 0x00075050
		public unsafe bool _timedOut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timedOut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timedOut)) = value;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x00076E74 File Offset: 0x00075074
		// (set) Token: 0x060016EC RID: 5868 RVA: 0x00076EA8 File Offset: 0x000750A8
		public unsafe Exception _exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__exception);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__exception), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x00076ED0 File Offset: 0x000750D0
		// (set) Token: 0x060016EE RID: 5870 RVA: 0x00076F04 File Offset: 0x00075104
		public unsafe TimerThread.Queue _timerQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timerQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.Queue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timerQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x00076F2C File Offset: 0x0007512C
		// (set) Token: 0x060016F0 RID: 5872 RVA: 0x00076F60 File Offset: 0x00075160
		public unsafe TimerThread.Callback _timerCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timerCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.Callback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__timerCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x00076F88 File Offset: 0x00075188
		// (set) Token: 0x060016F2 RID: 5874 RVA: 0x00076FB0 File Offset: 0x000751B0
		public unsafe bool _enableSsl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__enableSsl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__enableSsl)) = value;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00076FD4 File Offset: 0x000751D4
		// (set) Token: 0x060016F4 RID: 5876 RVA: 0x00077008 File Offset: 0x00075208
		public unsafe FtpControlStream _connection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__connection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FtpControlStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__connection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x00077030 File Offset: 0x00075230
		// (set) Token: 0x060016F6 RID: 5878 RVA: 0x00077064 File Offset: 0x00075264
		public unsafe Stream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x0007708C File Offset: 0x0007528C
		// (set) Token: 0x060016F8 RID: 5880 RVA: 0x000770B4 File Offset: 0x000752B4
		public unsafe FtpWebRequest.RequestStage _requestStage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__requestStage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__requestStage)) = value;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060016F9 RID: 5881 RVA: 0x000770D8 File Offset: 0x000752D8
		// (set) Token: 0x060016FA RID: 5882 RVA: 0x00077100 File Offset: 0x00075300
		public unsafe bool _onceFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__onceFailed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__onceFailed)) = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x00077124 File Offset: 0x00075324
		// (set) Token: 0x060016FC RID: 5884 RVA: 0x00077158 File Offset: 0x00075358
		public unsafe WebHeaderCollection _ftpRequestHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__ftpRequestHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__ftpRequestHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x00077180 File Offset: 0x00075380
		// (set) Token: 0x060016FE RID: 5886 RVA: 0x000771B4 File Offset: 0x000753B4
		public unsafe FtpWebResponse _ftpWebResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__ftpWebResponse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FtpWebResponse>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__ftpWebResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x000771DC File Offset: 0x000753DC
		// (set) Token: 0x06001700 RID: 5888 RVA: 0x00077204 File Offset: 0x00075404
		public unsafe int _readWriteTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__readWriteTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__readWriteTimeout)) = value;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x00077228 File Offset: 0x00075428
		// (set) Token: 0x06001702 RID: 5890 RVA: 0x0007725C File Offset: 0x0007545C
		public unsafe ContextAwareResult _writeAsyncResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__writeAsyncResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextAwareResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__writeAsyncResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x00077284 File Offset: 0x00075484
		// (set) Token: 0x06001704 RID: 5892 RVA: 0x000772B8 File Offset: 0x000754B8
		public unsafe LazyAsyncResult _readAsyncResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__readAsyncResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyAsyncResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__readAsyncResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x000772E0 File Offset: 0x000754E0
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x00077314 File Offset: 0x00075514
		public unsafe LazyAsyncResult _requestCompleteAsyncResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__requestCompleteAsyncResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyAsyncResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest.NativeFieldInfoPtr__requestCompleteAsyncResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x0007733C File Offset: 0x0007553C
		// (set) Token: 0x06001708 RID: 5896 RVA: 0x00077367 File Offset: 0x00075567
		public unsafe static NetworkCredential s_defaultFtpNetworkCredential
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FtpWebRequest.NativeFieldInfoPtr_s_defaultFtpNetworkCredential, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetworkCredential>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FtpWebRequest.NativeFieldInfoPtr_s_defaultFtpNetworkCredential, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x0007737C File Offset: 0x0007557C
		// (set) Token: 0x0600170A RID: 5898 RVA: 0x000773A7 File Offset: 0x000755A7
		public new unsafe static TimerThread.Queue s_DefaultTimerQueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FtpWebRequest.NativeFieldInfoPtr_s_DefaultTimerQueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.Queue>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FtpWebRequest.NativeFieldInfoPtr_s_DefaultTimerQueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001299 RID: 4761
		private static readonly IntPtr NativeFieldInfoPtr__syncObject;

		// Token: 0x0400129A RID: 4762
		private static readonly IntPtr NativeFieldInfoPtr__authInfo;

		// Token: 0x0400129B RID: 4763
		private static readonly IntPtr NativeFieldInfoPtr__uri;

		// Token: 0x0400129C RID: 4764
		private static readonly IntPtr NativeFieldInfoPtr__methodInfo;

		// Token: 0x0400129D RID: 4765
		private static readonly IntPtr NativeFieldInfoPtr__renameTo;

		// Token: 0x0400129E RID: 4766
		private static readonly IntPtr NativeFieldInfoPtr__getRequestStreamStarted;

		// Token: 0x0400129F RID: 4767
		private static readonly IntPtr NativeFieldInfoPtr__getResponseStarted;

		// Token: 0x040012A0 RID: 4768
		private static readonly IntPtr NativeFieldInfoPtr__startTime;

		// Token: 0x040012A1 RID: 4769
		private static readonly IntPtr NativeFieldInfoPtr__timeout;

		// Token: 0x040012A2 RID: 4770
		private static readonly IntPtr NativeFieldInfoPtr__remainingTimeout;

		// Token: 0x040012A3 RID: 4771
		private static readonly IntPtr NativeFieldInfoPtr__contentLength;

		// Token: 0x040012A4 RID: 4772
		private static readonly IntPtr NativeFieldInfoPtr__contentOffset;

		// Token: 0x040012A5 RID: 4773
		private static readonly IntPtr NativeFieldInfoPtr__clientCertificates;

		// Token: 0x040012A6 RID: 4774
		private static readonly IntPtr NativeFieldInfoPtr__passive;

		// Token: 0x040012A7 RID: 4775
		private static readonly IntPtr NativeFieldInfoPtr__binary;

		// Token: 0x040012A8 RID: 4776
		private static readonly IntPtr NativeFieldInfoPtr__connectionGroupName;

		// Token: 0x040012A9 RID: 4777
		private static readonly IntPtr NativeFieldInfoPtr__async;

		// Token: 0x040012AA RID: 4778
		private static readonly IntPtr NativeFieldInfoPtr__aborted;

		// Token: 0x040012AB RID: 4779
		private static readonly IntPtr NativeFieldInfoPtr__timedOut;

		// Token: 0x040012AC RID: 4780
		private static readonly IntPtr NativeFieldInfoPtr__exception;

		// Token: 0x040012AD RID: 4781
		private static readonly IntPtr NativeFieldInfoPtr__timerQueue;

		// Token: 0x040012AE RID: 4782
		private static readonly IntPtr NativeFieldInfoPtr__timerCallback;

		// Token: 0x040012AF RID: 4783
		private static readonly IntPtr NativeFieldInfoPtr__enableSsl;

		// Token: 0x040012B0 RID: 4784
		private static readonly IntPtr NativeFieldInfoPtr__connection;

		// Token: 0x040012B1 RID: 4785
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x040012B2 RID: 4786
		private static readonly IntPtr NativeFieldInfoPtr__requestStage;

		// Token: 0x040012B3 RID: 4787
		private static readonly IntPtr NativeFieldInfoPtr__onceFailed;

		// Token: 0x040012B4 RID: 4788
		private static readonly IntPtr NativeFieldInfoPtr__ftpRequestHeaders;

		// Token: 0x040012B5 RID: 4789
		private static readonly IntPtr NativeFieldInfoPtr__ftpWebResponse;

		// Token: 0x040012B6 RID: 4790
		private static readonly IntPtr NativeFieldInfoPtr__readWriteTimeout;

		// Token: 0x040012B7 RID: 4791
		private static readonly IntPtr NativeFieldInfoPtr__writeAsyncResult;

		// Token: 0x040012B8 RID: 4792
		private static readonly IntPtr NativeFieldInfoPtr__readAsyncResult;

		// Token: 0x040012B9 RID: 4793
		private static readonly IntPtr NativeFieldInfoPtr__requestCompleteAsyncResult;

		// Token: 0x040012BA RID: 4794
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultFtpNetworkCredential;

		// Token: 0x040012BB RID: 4795
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultTimerQueue;

		// Token: 0x040012BC RID: 4796
		private static readonly IntPtr NativeMethodInfoPtr_get_MethodInfo_Internal_get_FtpMethodInfo_0;

		// Token: 0x040012BD RID: 4797
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_Virtual_get_String_0;

		// Token: 0x040012BE RID: 4798
		private static readonly IntPtr NativeMethodInfoPtr_set_Method_Public_Virtual_set_Void_String_0;

		// Token: 0x040012BF RID: 4799
		private static readonly IntPtr NativeMethodInfoPtr_get_RenameTo_Public_get_String_0;

		// Token: 0x040012C0 RID: 4800
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Public_Virtual_get_ICredentials_0;

		// Token: 0x040012C1 RID: 4801
		private static readonly IntPtr NativeMethodInfoPtr_set_Credentials_Public_Virtual_set_Void_ICredentials_0;

		// Token: 0x040012C2 RID: 4802
		private static readonly IntPtr NativeMethodInfoPtr_get_RequestUri_Public_Virtual_get_Uri_0;

		// Token: 0x040012C3 RID: 4803
		private static readonly IntPtr NativeMethodInfoPtr_get_Timeout_Public_Virtual_get_Int32_0;

		// Token: 0x040012C4 RID: 4804
		private static readonly IntPtr NativeMethodInfoPtr_set_Timeout_Public_Virtual_set_Void_Int32_0;

		// Token: 0x040012C5 RID: 4805
		private static readonly IntPtr NativeMethodInfoPtr_get_RemainingTimeout_Internal_get_Int32_0;

		// Token: 0x040012C6 RID: 4806
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadWriteTimeout_Public_get_Int32_0;

		// Token: 0x040012C7 RID: 4807
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentOffset_Public_get_Int64_0;

		// Token: 0x040012C8 RID: 4808
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentLength_Public_Virtual_get_Int64_0;

		// Token: 0x040012C9 RID: 4809
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentLength_Public_Virtual_set_Void_Int64_0;

		// Token: 0x040012CA RID: 4810
		private static readonly IntPtr NativeMethodInfoPtr_get_Proxy_Public_Virtual_get_IWebProxy_0;

		// Token: 0x040012CB RID: 4811
		private static readonly IntPtr NativeMethodInfoPtr_set_Proxy_Public_Virtual_set_Void_IWebProxy_0;

		// Token: 0x040012CC RID: 4812
		private static readonly IntPtr NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_set_Void_String_0;

		// Token: 0x040012CD RID: 4813
		private static readonly IntPtr NativeMethodInfoPtr_get_Aborted_Internal_get_Boolean_0;

		// Token: 0x040012CE RID: 4814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Uri_0;

		// Token: 0x040012CF RID: 4815
		private static readonly IntPtr NativeMethodInfoPtr_GetResponse_Public_Virtual_WebResponse_0;

		// Token: 0x040012D0 RID: 4816
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x040012D1 RID: 4817
		private static readonly IntPtr NativeMethodInfoPtr_EndGetResponse_Public_Virtual_WebResponse_IAsyncResult_0;

		// Token: 0x040012D2 RID: 4818
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x040012D3 RID: 4819
		private static readonly IntPtr NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_Stream_IAsyncResult_0;

		// Token: 0x040012D4 RID: 4820
		private static readonly IntPtr NativeMethodInfoPtr_SubmitRequest_Private_Void_Boolean_0;

		// Token: 0x040012D5 RID: 4821
		private static readonly IntPtr NativeMethodInfoPtr_TranslateConnectException_Private_Exception_Exception_0;

		// Token: 0x040012D6 RID: 4822
		private static readonly IntPtr NativeMethodInfoPtr_CreateConnectionAsync_Private_Void_0;

		// Token: 0x040012D7 RID: 4823
		private static readonly IntPtr NativeMethodInfoPtr_CreateConnection_Private_FtpControlStream_0;

		// Token: 0x040012D8 RID: 4824
		private static readonly IntPtr NativeMethodInfoPtr_TimedSubmitRequestHelper_Private_Stream_Boolean_0;

		// Token: 0x040012D9 RID: 4825
		private static readonly IntPtr NativeMethodInfoPtr_TimerCallback_Private_Void_Timer_Int32_Object_0;

		// Token: 0x040012DA RID: 4826
		private static readonly IntPtr NativeMethodInfoPtr_get_TimerQueue_Private_get_Queue_0;

		// Token: 0x040012DB RID: 4827
		private static readonly IntPtr NativeMethodInfoPtr_AttemptedRecovery_Private_Boolean_Exception_0;

		// Token: 0x040012DC RID: 4828
		private static readonly IntPtr NativeMethodInfoPtr_SetException_Private_Void_Exception_0;

		// Token: 0x040012DD RID: 4829
		private static readonly IntPtr NativeMethodInfoPtr_CheckError_Private_Void_0;

		// Token: 0x040012DE RID: 4830
		private static readonly IntPtr NativeMethodInfoPtr_RequestCallback_Internal_Void_Object_0;

		// Token: 0x040012DF RID: 4831
		private static readonly IntPtr NativeMethodInfoPtr_SyncRequestCallback_Private_Void_Object_0;

		// Token: 0x040012E0 RID: 4832
		private static readonly IntPtr NativeMethodInfoPtr_AsyncRequestCallback_Private_Void_Object_0;

		// Token: 0x040012E1 RID: 4833
		private static readonly IntPtr NativeMethodInfoPtr_FinishRequestStage_Private_RequestStage_RequestStage_0;

		// Token: 0x040012E2 RID: 4834
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Public_Virtual_Void_0;

		// Token: 0x040012E3 RID: 4835
		private static readonly IntPtr NativeMethodInfoPtr_set_CachePolicy_Public_Virtual_set_Void_RequestCachePolicy_0;

		// Token: 0x040012E4 RID: 4836
		private static readonly IntPtr NativeMethodInfoPtr_get_UseBinary_Public_get_Boolean_0;

		// Token: 0x040012E5 RID: 4837
		private static readonly IntPtr NativeMethodInfoPtr_get_UsePassive_Public_get_Boolean_0;

		// Token: 0x040012E6 RID: 4838
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0;

		// Token: 0x040012E7 RID: 4839
		private static readonly IntPtr NativeMethodInfoPtr_get_EnableSsl_Public_get_Boolean_0;

		// Token: 0x040012E8 RID: 4840
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_Virtual_get_WebHeaderCollection_0;

		// Token: 0x040012E9 RID: 4841
		private static readonly IntPtr NativeMethodInfoPtr_set_Headers_Public_Virtual_set_Void_WebHeaderCollection_0;

		// Token: 0x040012EA RID: 4842
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentType_Public_Virtual_set_Void_String_0;

		// Token: 0x040012EB RID: 4843
		private static readonly IntPtr NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_get_Boolean_0;

		// Token: 0x040012EC RID: 4844
		private static readonly IntPtr NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x040012ED RID: 4845
		private static readonly IntPtr NativeMethodInfoPtr_get_InUse_Private_get_Boolean_0;

		// Token: 0x040012EE RID: 4846
		private static readonly IntPtr NativeMethodInfoPtr_EnsureFtpWebResponse_Private_Void_Exception_0;

		// Token: 0x040012EF RID: 4847
		private static readonly IntPtr NativeMethodInfoPtr_DataStreamClosed_Internal_Void_CloseExState_0;

		// Token: 0x02000186 RID: 390
		public enum RequestStage
		{
			// Token: 0x040012F1 RID: 4849
			CheckForError,
			// Token: 0x040012F2 RID: 4850
			RequestStarted,
			// Token: 0x040012F3 RID: 4851
			WriteReady,
			// Token: 0x040012F4 RID: 4852
			ReadReady,
			// Token: 0x040012F5 RID: 4853
			ReleaseConnection
		}

		// Token: 0x02000187 RID: 391
		[ObfuscatedName("System.Net.FtpWebRequest/<CreateConnectionAsync>d__86")]
		public sealed class _CreateConnectionAsync_d__86 : ValueType
		{
			// Token: 0x0600170B RID: 5899 RVA: 0x000773BC File Offset: 0x000755BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590656, XrefRangeEnd = 590682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest._CreateConnectionAsync_d__86.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600170C RID: 5900 RVA: 0x00077404 File Offset: 0x00075604
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest._CreateConnectionAsync_d__86.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600170D RID: 5901 RVA: 0x00077464 File Offset: 0x00075664
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateConnectionAsync_d__86()
			{
				Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "<CreateConnectionAsync>d__86");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr);
				FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, "<>1__state");
				FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, "<>t__builder");
				FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr_field_Public_FtpWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, "<>4__this");
				FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, "<client>5__2");
				FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, "<>u__1");
				FtpWebRequest._CreateConnectionAsync_d__86.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, 100666288);
				FtpWebRequest._CreateConnectionAsync_d__86.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr, 100666289);
			}

			// Token: 0x0600170E RID: 5902 RVA: 0x000042F3 File Offset: 0x000024F3
			public _CreateConnectionAsync_d__86(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600170F RID: 5903 RVA: 0x0007751B File Offset: 0x0007571B
			public _CreateConnectionAsync_d__86()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpWebRequest._CreateConnectionAsync_d__86>.NativeClassPtr))
			{
			}

			// Token: 0x170006D6 RID: 1750
			// (get) Token: 0x06001710 RID: 5904 RVA: 0x00077530 File Offset: 0x00075730
			// (set) Token: 0x06001711 RID: 5905 RVA: 0x00077558 File Offset: 0x00075758
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170006D7 RID: 1751
			// (get) Token: 0x06001712 RID: 5906 RVA: 0x0007757C File Offset: 0x0007577C
			// (set) Token: 0x06001713 RID: 5907 RVA: 0x000775AE File Offset: 0x000757AE
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170006D8 RID: 1752
			// (get) Token: 0x06001714 RID: 5908 RVA: 0x000775E4 File Offset: 0x000757E4
			// (set) Token: 0x06001715 RID: 5909 RVA: 0x00077618 File Offset: 0x00075818
			public unsafe FtpWebRequest field_Public_FtpWebRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr_field_Public_FtpWebRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FtpWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr_field_Public_FtpWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D9 RID: 1753
			// (get) Token: 0x06001716 RID: 5910 RVA: 0x00077640 File Offset: 0x00075840
			// (set) Token: 0x06001717 RID: 5911 RVA: 0x00077674 File Offset: 0x00075874
			public unsafe TcpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TcpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DA RID: 1754
			// (get) Token: 0x06001718 RID: 5912 RVA: 0x0007769C File Offset: 0x0007589C
			// (set) Token: 0x06001719 RID: 5913 RVA: 0x000776CE File Offset: 0x000758CE
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpWebRequest._CreateConnectionAsync_d__86.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040012F6 RID: 4854
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040012F7 RID: 4855
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040012F8 RID: 4856
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FtpWebRequest_0;

			// Token: 0x040012F9 RID: 4857
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x040012FA RID: 4858
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040012FB RID: 4859
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040012FC RID: 4860
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000188 RID: 392
		[ObfuscatedName("System.Net.FtpWebRequest/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique : Object
		{
			// Token: 0x0600171A RID: 5914 RVA: 0x00077704 File Offset: 0x00075904
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600171B RID: 5915 RVA: 0x00077750 File Offset: 0x00075950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590682, XrefRangeEnd = 590686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe X509CertificateCollection _get_ClientCertificates_b__114_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeMethodInfoPtr__get_ClientCertificates_b__114_0_Internal_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}

			// Token: 0x0600171C RID: 5916 RVA: 0x000777A8 File Offset: 0x000759A8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique()
			{
				Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FtpWebRequest>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr);
				FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr, "<>9");
				FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeFieldInfoPtr___9__114_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr, "<>9__114_0");
				FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr, 100666291);
				FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeMethodInfoPtr__get_ClientCertificates_b__114_0_Internal_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>.NativeClassPtr, 100666292);
			}

			// Token: 0x0600171D RID: 5917 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006DB RID: 1755
			// (get) Token: 0x0600171E RID: 5918 RVA: 0x00077824 File Offset: 0x00075A24
			// (set) Token: 0x0600171F RID: 5919 RVA: 0x0007784F File Offset: 0x00075A4F
			public unsafe static FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DC RID: 1756
			// (get) Token: 0x06001720 RID: 5920 RVA: 0x00077864 File Offset: 0x00075A64
			// (set) Token: 0x06001721 RID: 5921 RVA: 0x0007788F File Offset: 0x00075A8F
			public unsafe static Func<X509CertificateCollection> __9__114_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeFieldInfoPtr___9__114_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<X509CertificateCollection>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FtpWebRequest.ObjectCompilerGeneratedNPrivateSealedObFu1X5Unique.NativeFieldInfoPtr___9__114_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040012FD RID: 4861
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040012FE RID: 4862
			private static readonly IntPtr NativeFieldInfoPtr___9__114_0;

			// Token: 0x040012FF RID: 4863
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001300 RID: 4864
			private static readonly IntPtr NativeMethodInfoPtr__get_ClientCertificates_b__114_0_Internal_X509CertificateCollection_0;
		}
	}
}
