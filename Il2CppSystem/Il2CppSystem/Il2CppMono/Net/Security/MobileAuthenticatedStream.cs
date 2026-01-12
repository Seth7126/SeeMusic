using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Interface;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Security.Authentication;
using Il2CppSystem.Security.Cryptography.X509Certificates;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppMono.Net.Security
{
	// Token: 0x02000051 RID: 81
	public class MobileAuthenticatedStream : AuthenticatedStream
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000D284 File Offset: 0x0000B484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561817, RefRangeEnd = 561818, XrefRangeStart = 561795, XrefRangeEnd = 561817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MobileAuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveInnerStreamOpen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(owner);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_SslStream_MonoTlsSettings_MobileTlsProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000D344 File Offset: 0x0000B544
		public unsafe virtual SslStream SslStream
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_get_SslStream_Public_Virtual_Final_New_get_SslStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SslStream>(intPtr3) : null;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000D39C File Offset: 0x0000B59C
		public unsafe MonoTlsSettings Settings
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_get_Settings_Public_get_MonoTlsSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000D3F4 File Offset: 0x0000B5F4
		public unsafe MobileTlsProvider Provider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_get_Provider_Public_get_MobileTlsProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr3) : null;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000D44C File Offset: 0x0000B64C
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000D498 File Offset: 0x0000B698
		public unsafe string TargetHost
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_get_TargetHost_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_set_TargetHost_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D4F4 File Offset: 0x0000B6F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561819, RefRangeEnd = 561820, XrefRangeStart = 561818, XrefRangeEnd = 561819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckThrow(bool authSuccessCheck, bool shutdownCheck = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref authSuccessCheck;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shutdownCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_CheckThrow_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000D55C File Offset: 0x0000B75C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561831, RefRangeEnd = 561832, XrefRangeStart = 561820, XrefRangeEnd = 561831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetSSPIException(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_GetSSPIException_Internal_Static_Exception_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 561842, RefRangeEnd = 561845, XrefRangeStart = 561832, XrefRangeEnd = 561842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetIOException(Exception e, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_GetIOException_Internal_Static_Exception_Exception_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000D634 File Offset: 0x0000B834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561845, XrefRangeEnd = 561852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetInternalError()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_GetInternalError_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000D67C File Offset: 0x0000B87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561852, XrefRangeEnd = 561859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetInvalidNestedCallException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_GetInvalidNestedCallException_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 561861, RefRangeEnd = 561866, XrefRangeStart = 561859, XrefRangeEnd = 561861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionDispatchInfo SetException(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_SetException_Internal_ExceptionDispatchInfo_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000D734 File Offset: 0x0000B934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561876, RefRangeEnd = 561877, XrefRangeStart = 561866, XrefRangeEnd = 561876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clientCertificates);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabledSslProtocols;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkCertificateRevocation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_AuthenticateAsClient_Public_Void_String_X509CertificateCollection_SslProtocols_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000D7CC File Offset: 0x0000B9CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 561887, RefRangeEnd = 561889, XrefRangeStart = 561877, XrefRangeEnd = 561887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clientCertificates);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabledSslProtocols;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkCertificateRevocation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_AuthenticateAsClientAsync_Public_Virtual_Final_New_Task_String_X509CertificateCollection_SslProtocols_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000D878 File Offset: 0x0000BA78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 561901, RefRangeEnd = 561903, XrefRangeStart = 561889, XrefRangeEnd = 561901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ProcessAuthentication(bool runSynchronously, MonoSslAuthenticationOptions options, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref runSynchronously;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessAuthentication_Private_Task_Boolean_MonoSslAuthenticationOptions_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000D918 File Offset: 0x0000BB18
		[CallerCount(0)]
		public unsafe virtual MobileTlsContext CreateContext(MonoSslAuthenticationOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_CreateContext_Protected_Abstract_Virtual_New_MobileTlsContext_MonoSslAuthenticationOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsContext>(intPtr3) : null;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000D990 File Offset: 0x0000BB90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561903, XrefRangeEnd = 561916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Il2CppStructArray<byte> buffer, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000DA28 File Offset: 0x0000BC28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561916, XrefRangeEnd = 561929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(Il2CppStructArray<byte> buffer, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561929, XrefRangeEnd = 561935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<int> ReadAsync(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000DB70 File Offset: 0x0000BD70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561935, XrefRangeEnd = 561941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task WriteAsync(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 561957, RefRangeEnd = 561961, XrefRangeStart = 561941, XrefRangeEnd = 561957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> StartOperation(MobileAuthenticatedStream.OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncRequest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_StartOperation_Private_Task_1_Int32_OperationType_AsyncProtocolRequest_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000DCCC File Offset: 0x0000BECC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 561980, RefRangeEnd = 561982, XrefRangeStart = 561961, XrefRangeEnd = 561980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalRead(Il2CppStructArray<byte> buffer, int offset, int size, out bool outWantMore)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outWantMore;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_InternalRead_Internal_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000DD70 File Offset: 0x0000BF70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561982, XrefRangeEnd = 561987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<int, bool> InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_InternalRead_Private_ValueTuple_2_Int32_Boolean_AsyncProtocolRequest_BufferOffsetSize_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<int, bool>(intPtr);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000DE28 File Offset: 0x0000C028
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 561996, RefRangeEnd = 561998, XrefRangeStart = 561987, XrefRangeEnd = 561996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalWrite(Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_InternalWrite_Internal_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000DEB8 File Offset: 0x0000C0B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562002, RefRangeEnd = 562003, XrefRangeStart = 561998, XrefRangeEnd = 562002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_InternalWrite_Private_Boolean_AsyncProtocolRequest_BufferOffsetSize2_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000DF78 File Offset: 0x0000C178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562003, XrefRangeEnd = 562018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sync;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requestedSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_InnerRead_Internal_Task_1_Int32_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000E010 File Offset: 0x0000C210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562018, XrefRangeEnd = 562029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task InnerWrite(bool sync, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sync;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_InnerWrite_Internal_Task_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000E098 File Offset: 0x0000C298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562040, RefRangeEnd = 562041, XrefRangeStart = 562029, XrefRangeEnd = 562040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status, bool renegotiate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renegotiate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessHandshake_Internal_AsyncOperationStatus_AsyncOperationStatus_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000E110 File Offset: 0x0000C310
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562046, RefRangeEnd = 562047, XrefRangeStart = 562041, XrefRangeEnd = 562046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<int, bool> ProcessRead(BufferOffsetSize userBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(userBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessRead_Internal_ValueTuple_2_Int32_Boolean_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, bool>(intPtr);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000E174 File Offset: 0x0000C374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562052, RefRangeEnd = 562053, XrefRangeStart = 562047, XrefRangeEnd = 562052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<int, bool> ProcessWrite(BufferOffsetSize userBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(userBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessWrite_Internal_ValueTuple_2_Int32_Boolean_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, bool>(intPtr);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		public unsafe override bool IsAuthenticated
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562053, XrefRangeEnd = 562057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_IsAuthenticated_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000E234 File Offset: 0x0000C434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562057, XrefRangeEnd = 562076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000E294 File Offset: 0x0000C494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000E2E4 File Offset: 0x0000C4E4
		public unsafe virtual X509Certificate LocalCertificate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 562082, RefRangeEnd = 562083, XrefRangeStart = 562076, XrefRangeEnd = 562082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_get_LocalCertificate_Public_Virtual_Final_New_get_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000E33C File Offset: 0x0000C53C
		public unsafe virtual X509Certificate InternalLocalCertificate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 562091, RefRangeEnd = 562092, XrefRangeStart = 562083, XrefRangeEnd = 562091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr_get_InternalLocalCertificate_Public_Virtual_Final_New_get_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000E394 File Offset: 0x0000C594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562092, XrefRangeEnd = 562098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long Seek(long offset, SeekOrigin origin)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000E414 File Offset: 0x0000C614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetLength(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000E474 File Offset: 0x0000C674
		public unsafe override bool CanRead
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		public unsafe override bool CanTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562098, XrefRangeEnd = 562099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanTimeout_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000E52C File Offset: 0x0000C72C
		public unsafe override bool CanWrite
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000E588 File Offset: 0x0000C788
		public unsafe override bool CanSeek
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
		public unsafe override long Length
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000E640 File Offset: 0x0000C840
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000E69C File Offset: 0x0000C89C
		public unsafe override long Position
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562099, XrefRangeEnd = 562105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000E758 File Offset: 0x0000C958
		public unsafe override int ReadTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562105, XrefRangeEnd = 562106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_ReadTimeout_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562106, XrefRangeEnd = 562107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_set_ReadTimeout_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000E814 File Offset: 0x0000CA14
		public unsafe override int WriteTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562107, XrefRangeEnd = 562108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_get_WriteTimeout_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562108, XrefRangeEnd = 562109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MobileAuthenticatedStream.NativeMethodInfoPtr_set_WriteTimeout_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000E874 File Offset: 0x0000CA74
		[CallerCount(0)]
		public unsafe void _InnerWrite_b__67_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.NativeMethodInfoPtr__InnerWrite_b__67_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
		// Note: this type is marked as 'beforefieldinit'.
		static MobileAuthenticatedStream()
		{
			Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "MobileAuthenticatedStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr);
			MobileAuthenticatedStream.NativeFieldInfoPtr_xobileTlsContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "xobileTlsContext");
			MobileAuthenticatedStream.NativeFieldInfoPtr_lastException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "lastException");
			MobileAuthenticatedStream.NativeFieldInfoPtr_asyncHandshakeRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "asyncHandshakeRequest");
			MobileAuthenticatedStream.NativeFieldInfoPtr_asyncReadRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "asyncReadRequest");
			MobileAuthenticatedStream.NativeFieldInfoPtr_asyncWriteRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "asyncWriteRequest");
			MobileAuthenticatedStream.NativeFieldInfoPtr_readBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "readBuffer");
			MobileAuthenticatedStream.NativeFieldInfoPtr_writeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "writeBuffer");
			MobileAuthenticatedStream.NativeFieldInfoPtr_ioLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "ioLock");
			MobileAuthenticatedStream.NativeFieldInfoPtr_closeRequested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "closeRequested");
			MobileAuthenticatedStream.NativeFieldInfoPtr_shutdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "shutdown");
			MobileAuthenticatedStream.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "operation");
			MobileAuthenticatedStream.NativeFieldInfoPtr_uniqueNameInteger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "uniqueNameInteger");
			MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_SslStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<SslStream>k__BackingField");
			MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_MonoTlsSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<Settings>k__BackingField");
			MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_MobileTlsProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<Provider>k__BackingField");
			MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<TargetHost>k__BackingField");
			MobileAuthenticatedStream.NativeFieldInfoPtr_nextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "nextId");
			MobileAuthenticatedStream.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "ID");
			MobileAuthenticatedStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_SslStream_MonoTlsSettings_MobileTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663518);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_SslStream_Public_Virtual_Final_New_get_SslStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663519);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_Settings_Public_get_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663520);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_Provider_Public_get_MobileTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663521);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_TargetHost_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663522);
			MobileAuthenticatedStream.NativeMethodInfoPtr_set_TargetHost_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663523);
			MobileAuthenticatedStream.NativeMethodInfoPtr_CheckThrow_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663524);
			MobileAuthenticatedStream.NativeMethodInfoPtr_GetSSPIException_Internal_Static_Exception_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663525);
			MobileAuthenticatedStream.NativeMethodInfoPtr_GetIOException_Internal_Static_Exception_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663526);
			MobileAuthenticatedStream.NativeMethodInfoPtr_GetInternalError_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663527);
			MobileAuthenticatedStream.NativeMethodInfoPtr_GetInvalidNestedCallException_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663528);
			MobileAuthenticatedStream.NativeMethodInfoPtr_SetException_Internal_ExceptionDispatchInfo_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663529);
			MobileAuthenticatedStream.NativeMethodInfoPtr_AuthenticateAsClient_Public_Void_String_X509CertificateCollection_SslProtocols_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663530);
			MobileAuthenticatedStream.NativeMethodInfoPtr_AuthenticateAsClientAsync_Public_Virtual_Final_New_Task_String_X509CertificateCollection_SslProtocols_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663531);
			MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessAuthentication_Private_Task_Boolean_MonoSslAuthenticationOptions_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663532);
			MobileAuthenticatedStream.NativeMethodInfoPtr_CreateContext_Protected_Abstract_Virtual_New_MobileTlsContext_MonoSslAuthenticationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663533);
			MobileAuthenticatedStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663534);
			MobileAuthenticatedStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663535);
			MobileAuthenticatedStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663536);
			MobileAuthenticatedStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663537);
			MobileAuthenticatedStream.NativeMethodInfoPtr_StartOperation_Private_Task_1_Int32_OperationType_AsyncProtocolRequest_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663538);
			MobileAuthenticatedStream.NativeMethodInfoPtr_InternalRead_Internal_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663539);
			MobileAuthenticatedStream.NativeMethodInfoPtr_InternalRead_Private_ValueTuple_2_Int32_Boolean_AsyncProtocolRequest_BufferOffsetSize_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663540);
			MobileAuthenticatedStream.NativeMethodInfoPtr_InternalWrite_Internal_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663541);
			MobileAuthenticatedStream.NativeMethodInfoPtr_InternalWrite_Private_Boolean_AsyncProtocolRequest_BufferOffsetSize2_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663542);
			MobileAuthenticatedStream.NativeMethodInfoPtr_InnerRead_Internal_Task_1_Int32_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663543);
			MobileAuthenticatedStream.NativeMethodInfoPtr_InnerWrite_Internal_Task_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663544);
			MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessHandshake_Internal_AsyncOperationStatus_AsyncOperationStatus_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663545);
			MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessRead_Internal_ValueTuple_2_Int32_Boolean_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663546);
			MobileAuthenticatedStream.NativeMethodInfoPtr_ProcessWrite_Internal_ValueTuple_2_Int32_Boolean_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663547);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_IsAuthenticated_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663548);
			MobileAuthenticatedStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663549);
			MobileAuthenticatedStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663550);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_LocalCertificate_Public_Virtual_Final_New_get_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663551);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_InternalLocalCertificate_Public_Virtual_Final_New_get_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663552);
			MobileAuthenticatedStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663553);
			MobileAuthenticatedStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663554);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663555);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanTimeout_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663556);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663557);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663558);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663559);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663560);
			MobileAuthenticatedStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663561);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_ReadTimeout_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663562);
			MobileAuthenticatedStream.NativeMethodInfoPtr_set_ReadTimeout_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663563);
			MobileAuthenticatedStream.NativeMethodInfoPtr_get_WriteTimeout_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663564);
			MobileAuthenticatedStream.NativeMethodInfoPtr_set_WriteTimeout_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663565);
			MobileAuthenticatedStream.NativeMethodInfoPtr__InnerWrite_b__67_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, 100663567);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000EE24 File Offset: 0x0000D024
		public MobileAuthenticatedStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000EE30 File Offset: 0x0000D030
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000EE64 File Offset: 0x0000D064
		public unsafe MobileTlsContext xobileTlsContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_xobileTlsContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileTlsContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_xobileTlsContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000EE8C File Offset: 0x0000D08C
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000EEC0 File Offset: 0x0000D0C0
		public unsafe ExceptionDispatchInfo lastException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_lastException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_lastException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000EF1C File Offset: 0x0000D11C
		public unsafe AsyncProtocolRequest asyncHandshakeRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_asyncHandshakeRequest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_asyncHandshakeRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000EF44 File Offset: 0x0000D144
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000EF78 File Offset: 0x0000D178
		public unsafe AsyncProtocolRequest asyncReadRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_asyncReadRequest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_asyncReadRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000EFA0 File Offset: 0x0000D1A0
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		public unsafe AsyncProtocolRequest asyncWriteRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_asyncWriteRequest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_asyncWriteRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000EFFC File Offset: 0x0000D1FC
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000F030 File Offset: 0x0000D230
		public unsafe BufferOffsetSize2 readBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_readBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize2>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_readBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000F058 File Offset: 0x0000D258
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000F08C File Offset: 0x0000D28C
		public unsafe BufferOffsetSize2 writeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_writeBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize2>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_writeBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000F0B4 File Offset: 0x0000D2B4
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000F0E8 File Offset: 0x0000D2E8
		public unsafe Object ioLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_ioLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_ioLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000F110 File Offset: 0x0000D310
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000F138 File Offset: 0x0000D338
		public unsafe int closeRequested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_closeRequested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_closeRequested)) = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000F15C File Offset: 0x0000D35C
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000F184 File Offset: 0x0000D384
		public unsafe bool shutdown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_shutdown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_shutdown)) = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
		public unsafe MobileAuthenticatedStream.Operation operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_operation)) = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000F1F4 File Offset: 0x0000D3F4
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000F212 File Offset: 0x0000D412
		public unsafe static int uniqueNameInteger
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MobileAuthenticatedStream.NativeFieldInfoPtr_uniqueNameInteger, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MobileAuthenticatedStream.NativeFieldInfoPtr_uniqueNameInteger, (void*)(&value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000F224 File Offset: 0x0000D424
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000F258 File Offset: 0x0000D458
		public unsafe SslStream field_Private_SslStream_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_SslStream_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SslStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_SslStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000F280 File Offset: 0x0000D480
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000F2B4 File Offset: 0x0000D4B4
		public unsafe MonoTlsSettings field_Private_MonoTlsSettings_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_MonoTlsSettings_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_MonoTlsSettings_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000F2DC File Offset: 0x0000D4DC
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000F310 File Offset: 0x0000D510
		public unsafe MobileTlsProvider field_Private_MobileTlsProvider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_MobileTlsProvider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_MobileTlsProvider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000F338 File Offset: 0x0000D538
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000F361 File Offset: 0x0000D561
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000F388 File Offset: 0x0000D588
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000F3A6 File Offset: 0x0000D5A6
		public unsafe static int nextId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MobileAuthenticatedStream.NativeFieldInfoPtr_nextId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MobileAuthenticatedStream.NativeFieldInfoPtr_nextId, (void*)(&value));
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000F3E0 File Offset: 0x0000D5E0
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeFieldInfoPtr_xobileTlsContext;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_lastException;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr_asyncHandshakeRequest;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr_asyncReadRequest;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeFieldInfoPtr_asyncWriteRequest;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeFieldInfoPtr_readBuffer;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeFieldInfoPtr_writeBuffer;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeFieldInfoPtr_ioLock;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeFieldInfoPtr_closeRequested;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_shutdown;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_operation;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr_uniqueNameInteger;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SslStream_0;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MonoTlsSettings_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MobileTlsProvider_0;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_nextId;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_SslStream_MonoTlsSettings_MobileTlsProvider_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_get_SslStream_Public_Virtual_Final_New_get_SslStream_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_get_Settings_Public_get_MonoTlsSettings_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_get_Provider_Public_get_MobileTlsProvider_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetHost_Internal_get_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetHost_Private_set_Void_String_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_CheckThrow_Internal_Void_Boolean_Boolean_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_GetSSPIException_Internal_Static_Exception_Exception_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_GetIOException_Internal_Static_Exception_Exception_String_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_GetInternalError_Internal_Static_Exception_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_GetInvalidNestedCallException_Internal_Static_Exception_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_SetException_Internal_ExceptionDispatchInfo_Exception_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_AuthenticateAsClient_Public_Void_String_X509CertificateCollection_SslProtocols_Boolean_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_AuthenticateAsClientAsync_Public_Virtual_Final_New_Task_String_X509CertificateCollection_SslProtocols_Boolean_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_ProcessAuthentication_Private_Task_Boolean_MonoSslAuthenticationOptions_CancellationToken_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_CreateContext_Protected_Abstract_Virtual_New_MobileTlsContext_MonoSslAuthenticationOptions_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_StartOperation_Private_Task_1_Int32_OperationType_AsyncProtocolRequest_CancellationToken_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_InternalRead_Internal_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Boolean_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_InternalRead_Private_ValueTuple_2_Int32_Boolean_AsyncProtocolRequest_BufferOffsetSize_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_InternalWrite_Internal_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_InternalWrite_Private_Boolean_AsyncProtocolRequest_BufferOffsetSize2_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_InnerRead_Internal_Task_1_Int32_Boolean_Int32_CancellationToken_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_InnerWrite_Internal_Task_Boolean_CancellationToken_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_ProcessHandshake_Internal_AsyncOperationStatus_AsyncOperationStatus_Boolean_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_ProcessRead_Internal_ValueTuple_2_Int32_Boolean_BufferOffsetSize_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_ProcessWrite_Internal_ValueTuple_2_Int32_Boolean_BufferOffsetSize_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAuthenticated_Public_Virtual_get_Boolean_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalCertificate_Public_Virtual_Final_New_get_X509Certificate_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalLocalCertificate_Public_Virtual_Final_New_get_X509Certificate_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_get_CanTimeout_Public_Virtual_get_Boolean_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadTimeout_Public_Virtual_get_Int32_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_set_ReadTimeout_Public_Virtual_set_Void_Int32_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteTimeout_Public_Virtual_get_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_set_WriteTimeout_Public_Virtual_set_Void_Int32_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr__InnerWrite_b__67_0_Private_Void_0;

		// Token: 0x02000052 RID: 82
		public enum Operation
		{
			// Token: 0x040001CE RID: 462
			None,
			// Token: 0x040001CF RID: 463
			Handshake,
			// Token: 0x040001D0 RID: 464
			Authenticated,
			// Token: 0x040001D1 RID: 465
			Renegotiate,
			// Token: 0x040001D2 RID: 466
			Read,
			// Token: 0x040001D3 RID: 467
			Write,
			// Token: 0x040001D4 RID: 468
			Close
		}

		// Token: 0x02000053 RID: 83
		public enum OperationType
		{
			// Token: 0x040001D6 RID: 470
			Read,
			// Token: 0x040001D7 RID: 471
			Write,
			// Token: 0x040001D8 RID: 472
			Renegotiate,
			// Token: 0x040001D9 RID: 473
			Shutdown
		}

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("Mono.Net.Security.MobileAuthenticatedStream/<ProcessAuthentication>d__48")]
		public sealed class _ProcessAuthentication_d__48 : ValueType
		{
			// Token: 0x060002AD RID: 685 RVA: 0x0000F404 File Offset: 0x0000D604
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561577, XrefRangeEnd = 561642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002AE RID: 686 RVA: 0x0000F44C File Offset: 0x0000D64C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561642, XrefRangeEnd = 561646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002AF RID: 687 RVA: 0x0000F4AC File Offset: 0x0000D6AC
			// Note: this type is marked as 'beforefieldinit'.
			static _ProcessAuthentication_d__48()
			{
				Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<ProcessAuthentication>d__48");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr);
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "<>1__state");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "<>t__builder");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "options");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "<>4__this");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_runSynchronously = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "runSynchronously");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "cancellationToken");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, "<>u__1");
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, 100663568);
				MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr, 100663569);
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ProcessAuthentication_d__48(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002B1 RID: 689 RVA: 0x0000F58B File Offset: 0x0000D78B
			public _ProcessAuthentication_d__48()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MobileAuthenticatedStream._ProcessAuthentication_d__48>.NativeClassPtr))
			{
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000F5A0 File Offset: 0x0000D7A0
			// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000F5EC File Offset: 0x0000D7EC
			// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000F61E File Offset: 0x0000D81E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000F654 File Offset: 0x0000D854
			// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000F688 File Offset: 0x0000D888
			public unsafe MonoSslAuthenticationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoSslAuthenticationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000F6B0 File Offset: 0x0000D8B0
			// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
			public unsafe MobileAuthenticatedStream field_Public_MobileAuthenticatedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060002BA RID: 698 RVA: 0x0000F70C File Offset: 0x0000D90C
			// (set) Token: 0x060002BB RID: 699 RVA: 0x0000F734 File Offset: 0x0000D934
			public unsafe bool runSynchronously
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_runSynchronously);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_runSynchronously)) = value;
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060002BC RID: 700 RVA: 0x0000F758 File Offset: 0x0000D958
			// (set) Token: 0x060002BD RID: 701 RVA: 0x0000F78A File Offset: 0x0000D98A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060002BE RID: 702 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
			// (set) Token: 0x060002BF RID: 703 RVA: 0x0000F7F4 File Offset: 0x0000D9F4
			public unsafe ConfiguredTaskAwaitable<AsyncProtocolResult>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<AsyncProtocolResult>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._ProcessAuthentication_d__48.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0;

			// Token: 0x040001DE RID: 478
			private static readonly IntPtr NativeFieldInfoPtr_runSynchronously;

			// Token: 0x040001DF RID: 479
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040001E0 RID: 480
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001E1 RID: 481
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("Mono.Net.Security.MobileAuthenticatedStream/<StartOperation>d__57")]
		public sealed class _StartOperation_d__57 : ValueType
		{
			// Token: 0x060002C0 RID: 704 RVA: 0x0000F81C File Offset: 0x0000DA1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561646, XrefRangeEnd = 561703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._StartOperation_d__57.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002C1 RID: 705 RVA: 0x0000F864 File Offset: 0x0000DA64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561703, XrefRangeEnd = 561709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._StartOperation_d__57.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
			// Note: this type is marked as 'beforefieldinit'.
			static _StartOperation_d__57()
			{
				Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<StartOperation>d__57");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr);
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "<>1__state");
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "<>t__builder");
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "<>4__this");
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "type");
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_asyncRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "asyncRequest");
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "cancellationToken");
				MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, "<>u__1");
				MobileAuthenticatedStream._StartOperation_d__57.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, 100663570);
				MobileAuthenticatedStream._StartOperation_d__57.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr, 100663571);
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x000042F3 File Offset: 0x000024F3
			public _StartOperation_d__57(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002C4 RID: 708 RVA: 0x0000F9A3 File Offset: 0x0000DBA3
			public _StartOperation_d__57()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MobileAuthenticatedStream._StartOperation_d__57>.NativeClassPtr))
			{
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
			// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000FA04 File Offset: 0x0000DC04
			// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000FA38 File Offset: 0x0000DC38
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000FA60 File Offset: 0x0000DC60
			// (set) Token: 0x060002CA RID: 714 RVA: 0x0000FA94 File Offset: 0x0000DC94
			public unsafe MobileAuthenticatedStream field_Public_MobileAuthenticatedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060002CB RID: 715 RVA: 0x0000FABC File Offset: 0x0000DCBC
			// (set) Token: 0x060002CC RID: 716 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
			public unsafe MobileAuthenticatedStream.OperationType type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_type);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_type)) = value;
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060002CD RID: 717 RVA: 0x0000FB08 File Offset: 0x0000DD08
			// (set) Token: 0x060002CE RID: 718 RVA: 0x0000FB3C File Offset: 0x0000DD3C
			public unsafe AsyncProtocolRequest asyncRequest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_asyncRequest);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_asyncRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x060002CF RID: 719 RVA: 0x0000FB64 File Offset: 0x0000DD64
			// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000FB96 File Offset: 0x0000DD96
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000FBCC File Offset: 0x0000DDCC
			// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000FC00 File Offset: 0x0000DE00
			public unsafe ConfiguredTaskAwaitable<AsyncProtocolResult>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<AsyncProtocolResult>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._StartOperation_d__57.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001E3 RID: 483
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001E4 RID: 484
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001E5 RID: 485
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0;

			// Token: 0x040001E6 RID: 486
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040001E7 RID: 487
			private static readonly IntPtr NativeFieldInfoPtr_asyncRequest;

			// Token: 0x040001E8 RID: 488
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040001E9 RID: 489
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001EA RID: 490
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001EB RID: 491
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000056 RID: 86
		[ObfuscatedName("Mono.Net.Security.MobileAuthenticatedStream/<>c__DisplayClass66_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMoInleUnique : Object
		{
			// Token: 0x060002D3 RID: 723 RVA: 0x0000FC28 File Offset: 0x0000DE28
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMoInleUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002D4 RID: 724 RVA: 0x0000FC74 File Offset: 0x0000DE74
			[CallerCount(0)]
			public unsafe int _InnerRead_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeMethodInfoPtr__InnerRead_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002D5 RID: 725 RVA: 0x0000FCC4 File Offset: 0x0000DEC4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMoInleUnique()
			{
				Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<>c__DisplayClass66_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr);
				MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr, "<>4__this");
				MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeFieldInfoPtr_len = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr, "len");
				MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr, 100663572);
				MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeMethodInfoPtr__InnerRead_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique>.NativeClassPtr, 100663573);
			}

			// Token: 0x060002D6 RID: 726 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedMoInleUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000FD40 File Offset: 0x0000DF40
			// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000FD74 File Offset: 0x0000DF74
			public unsafe MobileAuthenticatedStream field_Public_MobileAuthenticatedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000FD9C File Offset: 0x0000DF9C
			// (set) Token: 0x060002DA RID: 730 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
			public unsafe int len
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeFieldInfoPtr_len);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream.ObjectCompilerGeneratedNPrivateSealedMoInleUnique.NativeFieldInfoPtr_len)) = value;
				}
			}

			// Token: 0x040001EC RID: 492
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0;

			// Token: 0x040001ED RID: 493
			private static readonly IntPtr NativeFieldInfoPtr_len;

			// Token: 0x040001EE RID: 494
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001EF RID: 495
			private static readonly IntPtr NativeMethodInfoPtr__InnerRead_b__0_Internal_Int32_0;
		}

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("Mono.Net.Security.MobileAuthenticatedStream/<InnerRead>d__66")]
		public sealed class _InnerRead_d__66 : ValueType
		{
			// Token: 0x060002DB RID: 731 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561709, XrefRangeEnd = 561753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._InnerRead_d__66.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002DC RID: 732 RVA: 0x0000FE30 File Offset: 0x0000E030
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561753, XrefRangeEnd = 561759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._InnerRead_d__66.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002DD RID: 733 RVA: 0x0000FE90 File Offset: 0x0000E090
			// Note: this type is marked as 'beforefieldinit'.
			static _InnerRead_d__66()
			{
				Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<InnerRead>d__66");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr);
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "<>1__state");
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "<>t__builder");
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "<>4__this");
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "cancellationToken");
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_requestedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "requestedSize");
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_sync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "sync");
				MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, "<>u__1");
				MobileAuthenticatedStream._InnerRead_d__66.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, 100663574);
				MobileAuthenticatedStream._InnerRead_d__66.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr, 100663575);
			}

			// Token: 0x060002DE RID: 734 RVA: 0x000042F3 File Offset: 0x000024F3
			public _InnerRead_d__66(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002DF RID: 735 RVA: 0x0000FF6F File Offset: 0x0000E16F
			public _InnerRead_d__66()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerRead_d__66>.NativeClassPtr))
			{
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000FF84 File Offset: 0x0000E184
			// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000FFAC File Offset: 0x0000E1AC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000FFD0 File Offset: 0x0000E1D0
			// (set) Token: 0x060002E3 RID: 739 RVA: 0x00010004 File Offset: 0x0000E204
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060002E4 RID: 740 RVA: 0x0001002C File Offset: 0x0000E22C
			// (set) Token: 0x060002E5 RID: 741 RVA: 0x00010060 File Offset: 0x0000E260
			public unsafe MobileAuthenticatedStream field_Public_MobileAuthenticatedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x060002E6 RID: 742 RVA: 0x00010088 File Offset: 0x0000E288
			// (set) Token: 0x060002E7 RID: 743 RVA: 0x000100BA File Offset: 0x0000E2BA
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x060002E8 RID: 744 RVA: 0x000100F0 File Offset: 0x0000E2F0
			// (set) Token: 0x060002E9 RID: 745 RVA: 0x00010118 File Offset: 0x0000E318
			public unsafe int requestedSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_requestedSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_requestedSize)) = value;
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x060002EA RID: 746 RVA: 0x0001013C File Offset: 0x0000E33C
			// (set) Token: 0x060002EB RID: 747 RVA: 0x00010164 File Offset: 0x0000E364
			public unsafe bool sync
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_sync);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr_sync)) = value;
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x060002EC RID: 748 RVA: 0x00010188 File Offset: 0x0000E388
			// (set) Token: 0x060002ED RID: 749 RVA: 0x000101BC File Offset: 0x0000E3BC
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerRead_d__66.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001F0 RID: 496
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0;

			// Token: 0x040001F3 RID: 499
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040001F4 RID: 500
			private static readonly IntPtr NativeFieldInfoPtr_requestedSize;

			// Token: 0x040001F5 RID: 501
			private static readonly IntPtr NativeFieldInfoPtr_sync;

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001F7 RID: 503
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000058 RID: 88
		[ObfuscatedName("Mono.Net.Security.MobileAuthenticatedStream/<InnerWrite>d__67")]
		public sealed class _InnerWrite_d__67 : ValueType
		{
			// Token: 0x060002EE RID: 750 RVA: 0x000101E4 File Offset: 0x0000E3E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561759, XrefRangeEnd = 561791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._InnerWrite_d__67.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EF RID: 751 RVA: 0x0001022C File Offset: 0x0000E42C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561791, XrefRangeEnd = 561795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MobileAuthenticatedStream._InnerWrite_d__67.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002F0 RID: 752 RVA: 0x0001028C File Offset: 0x0000E48C
			// Note: this type is marked as 'beforefieldinit'.
			static _InnerWrite_d__67()
			{
				Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MobileAuthenticatedStream>.NativeClassPtr, "<InnerWrite>d__67");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr);
				MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, "<>1__state");
				MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, "<>t__builder");
				MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, "cancellationToken");
				MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, "<>4__this");
				MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_sync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, "sync");
				MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, "<>u__1");
				MobileAuthenticatedStream._InnerWrite_d__67.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, 100663576);
				MobileAuthenticatedStream._InnerWrite_d__67.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr, 100663577);
			}

			// Token: 0x060002F1 RID: 753 RVA: 0x000042F3 File Offset: 0x000024F3
			public _InnerWrite_d__67(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002F2 RID: 754 RVA: 0x00010357 File Offset: 0x0000E557
			public _InnerWrite_d__67()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MobileAuthenticatedStream._InnerWrite_d__67>.NativeClassPtr))
			{
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x0001036C File Offset: 0x0000E56C
			// (set) Token: 0x060002F4 RID: 756 RVA: 0x00010394 File Offset: 0x0000E594
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x000103B8 File Offset: 0x0000E5B8
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x000103EA File Offset: 0x0000E5EA
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x00010420 File Offset: 0x0000E620
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x00010452 File Offset: 0x0000E652
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x00010488 File Offset: 0x0000E688
			// (set) Token: 0x060002FA RID: 762 RVA: 0x000104BC File Offset: 0x0000E6BC
			public unsafe MobileAuthenticatedStream field_Public_MobileAuthenticatedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060002FB RID: 763 RVA: 0x000104E4 File Offset: 0x0000E6E4
			// (set) Token: 0x060002FC RID: 764 RVA: 0x0001050C File Offset: 0x0000E70C
			public unsafe bool sync
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_sync);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr_sync)) = value;
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060002FD RID: 765 RVA: 0x00010530 File Offset: 0x0000E730
			// (set) Token: 0x060002FE RID: 766 RVA: 0x00010562 File Offset: 0x0000E762
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MobileAuthenticatedStream._InnerWrite_d__67.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001FA RID: 506
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040001FC RID: 508
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MobileAuthenticatedStream_0;

			// Token: 0x040001FD RID: 509
			private static readonly IntPtr NativeFieldInfoPtr_sync;

			// Token: 0x040001FE RID: 510
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001FF RID: 511
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000200 RID: 512
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
