using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Sockets;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net
{
	// Token: 0x0200017E RID: 382
	public class FtpControlStream : CommandStream
	{
		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x00071EB4 File Offset: 0x000700B4
		// (set) Token: 0x060015FF RID: 5631 RVA: 0x00071F0C File Offset: 0x0007010C
		public unsafe NetworkCredential Credentials
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 589575, RefRangeEnd = 589579, XrefRangeStart = 589573, XrefRangeEnd = 589575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_Credentials_Internal_get_NetworkCredential_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NetworkCredential>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589579, XrefRangeEnd = 589585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_set_Credentials_Internal_set_Void_NetworkCredential_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00071F68 File Offset: 0x00070168
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 589599, RefRangeEnd = 589601, XrefRangeStart = 589585, XrefRangeEnd = 589599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FtpControlStream(TcpClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr__ctor_Internal_Void_TcpClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00071FCC File Offset: 0x000701CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589603, RefRangeEnd = 589604, XrefRangeStart = 589601, XrefRangeEnd = 589603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AbortConnect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_AbortConnect_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00072010 File Offset: 0x00070210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589604, XrefRangeEnd = 589623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AcceptCallback(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_AcceptCallback_Private_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x0007205C File Offset: 0x0007025C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589623, XrefRangeEnd = 589634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConnectCallback(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_ConnectCallback_Private_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x000720A8 File Offset: 0x000702A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589634, XrefRangeEnd = 589644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SSLHandshakeCallback(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_SSLHandshakeCallback_Private_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x000720F4 File Offset: 0x000702F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589644, XrefRangeEnd = 589666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommandStream.PipelineInstruction QueueOrCreateFtpDataStream(ref Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_QueueOrCreateFtpDataStream_Private_PipelineInstruction_byref_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				stream = ((intPtr4 == 0) ? null : new Stream(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x0007217C File Offset: 0x0007037C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589666, XrefRangeEnd = 589676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ClearState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpControlStream.NativeMethodInfoPtr_ClearState_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000721CC File Offset: 0x000703CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589676, XrefRangeEnd = 589784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override CommandStream.PipelineInstruction PipelineCallback(CommandStream.PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(response);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpControlStream.NativeMethodInfoPtr_PipelineCallback_Protected_Virtual_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new Stream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000722A4 File Offset: 0x000704A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589784, XrefRangeEnd = 590069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<CommandStream.PipelineEntry> BuildCommandsList(WebRequest req)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(req);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpControlStream.NativeMethodInfoPtr_BuildCommandsList_Protected_Virtual_Il2CppReferenceArray_1_PipelineEntry_WebRequest_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CommandStream.PipelineEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x0007231C File Offset: 0x0007051C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590155, RefRangeEnd = 590156, XrefRangeStart = 590069, XrefRangeEnd = 590155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommandStream.PipelineInstruction QueueOrCreateDataConection(CommandStream.PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream, out bool isSocketReady)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(response);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isSocketReady;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_QueueOrCreateDataConection_Private_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new Stream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x000723FC File Offset: 0x000705FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590156, XrefRangeEnd = 590174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetPathInfo(FtpControlStream.GetPathOption pathOption, Uri uri, out string path, out string directory, out string filename)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pathOption;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uri);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetPathInfo_Private_Static_Void_GetPathOption_Uri_byref_String_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			path = IL2CPP.Il2CppStringToManaged(intPtr);
			directory = IL2CPP.Il2CppStringToManaged(intPtr2);
			filename = IL2CPP.Il2CppStringToManaged(intPtr3);
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x000724D0 File Offset: 0x000706D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590196, RefRangeEnd = 590197, XrefRangeStart = 590174, XrefRangeEnd = 590196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string FormatAddress(IPAddress address, int Port)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_FormatAddress_Private_String_IPAddress_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00072548 File Offset: 0x00070748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590197, XrefRangeEnd = 590210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string FormatAddressV6(IPAddress address, int port)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_FormatAddressV6_Private_String_IPAddress_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x000725C0 File Offset: 0x000707C0
		public unsafe long ContentLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_ContentLength_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x00072610 File Offset: 0x00070810
		public unsafe DateTime LastModified
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_LastModified_Internal_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00072660 File Offset: 0x00070860
		public unsafe Uri ResponseUri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_ResponseUri_Internal_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x000726B8 File Offset: 0x000708B8
		public unsafe string BannerMessage
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 590210, RefRangeEnd = 590211, XrefRangeStart = 590210, XrefRangeEnd = 590210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_BannerMessage_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00072704 File Offset: 0x00070904
		public unsafe string WelcomeMessage
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 590211, RefRangeEnd = 590212, XrefRangeStart = 590211, XrefRangeEnd = 590211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_WelcomeMessage_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00072750 File Offset: 0x00070950
		public unsafe string ExitMessage
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 590212, RefRangeEnd = 590216, XrefRangeStart = 590212, XrefRangeEnd = 590212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_get_ExitMessage_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x0007279C File Offset: 0x0007099C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590216, XrefRangeEnd = 590235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetContentLengthFrom213Response(string responseString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(responseString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetContentLengthFrom213Response_Private_Int64_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00072804 File Offset: 0x00070A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590270, RefRangeEnd = 590271, XrefRangeStart = 590235, XrefRangeEnd = 590270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime GetLastModifiedFrom213Response(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetLastModifiedFrom213Response_Private_DateTime_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0007286C File Offset: 0x00070A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590271, XrefRangeEnd = 590312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryUpdateResponseUri(string str, FtpWebRequest request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(request);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_TryUpdateResponseUri_Private_Void_String_FtpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000728E0 File Offset: 0x00070AE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590312, XrefRangeEnd = 590321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryUpdateContentLength(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_TryUpdateContentLength_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0007293C File Offset: 0x00070B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590321, XrefRangeEnd = 590326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLoginDirectory(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetLoginDirectory_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000729A0 File Offset: 0x00070BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590344, RefRangeEnd = 590345, XrefRangeStart = 590326, XrefRangeEnd = 590344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPortV4(string responseString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(responseString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetPortV4_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00072A08 File Offset: 0x00070C08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590379, RefRangeEnd = 590380, XrefRangeStart = 590345, XrefRangeEnd = 590379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPortV6(string responseString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(responseString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetPortV6_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00072A70 File Offset: 0x00070C70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590409, RefRangeEnd = 590410, XrefRangeStart = 590380, XrefRangeEnd = 590409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateFtpListenerSocket(FtpWebRequest request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_CreateFtpListenerSocket_Private_Void_FtpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00072ACC File Offset: 0x00070CCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590430, RefRangeEnd = 590431, XrefRangeStart = 590410, XrefRangeEnd = 590430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPortCommandLine(FtpWebRequest request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_GetPortCommandLine_Private_String_FtpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00072B30 File Offset: 0x00070D30
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 590444, RefRangeEnd = 590458, XrefRangeStart = 590431, XrefRangeEnd = 590444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string FormatFtpCommand(string command, string parameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(command);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parameter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_FormatFtpCommand_Private_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00072BAC File Offset: 0x00070DAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590462, RefRangeEnd = 590463, XrefRangeStart = 590458, XrefRangeEnd = 590462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Socket CreateFtpDataSocket(FtpWebRequest request, Socket templateSocket)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(templateSocket);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_CreateFtpDataSocket_Protected_Socket_FtpWebRequest_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr3) : null;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00072C34 File Offset: 0x00070E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590463, XrefRangeEnd = 590515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CheckValid(ResponseDescription response, ref int validThrough, ref int completeLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &validThrough;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &completeLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FtpControlStream.NativeMethodInfoPtr_CheckValid_Protected_Virtual_Boolean_ResponseDescription_byref_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00072CD0 File Offset: 0x00070ED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 590519, RefRangeEnd = 590520, XrefRangeStart = 590515, XrefRangeEnd = 590519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TriState IsFtpDataStreamWriteable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.NativeMethodInfoPtr_IsFtpDataStreamWriteable_Private_TriState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00072D20 File Offset: 0x00070F20
		// Note: this type is marked as 'beforefieldinit'.
		static FtpControlStream()
		{
			Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "FtpControlStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr);
			FtpControlStream.NativeFieldInfoPtr__dataSocket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_dataSocket");
			FtpControlStream.NativeFieldInfoPtr__passiveEndPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_passiveEndPoint");
			FtpControlStream.NativeFieldInfoPtr__tlsStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_tlsStream");
			FtpControlStream.NativeFieldInfoPtr__bannerMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_bannerMessage");
			FtpControlStream.NativeFieldInfoPtr__welcomeMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_welcomeMessage");
			FtpControlStream.NativeFieldInfoPtr__exitMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_exitMessage");
			FtpControlStream.NativeFieldInfoPtr__credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_credentials");
			FtpControlStream.NativeFieldInfoPtr__currentTypeSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_currentTypeSetting");
			FtpControlStream.NativeFieldInfoPtr__contentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_contentLength");
			FtpControlStream.NativeFieldInfoPtr__lastModified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_lastModified");
			FtpControlStream.NativeFieldInfoPtr__dataHandshakeStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_dataHandshakeStarted");
			FtpControlStream.NativeFieldInfoPtr__loginDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_loginDirectory");
			FtpControlStream.NativeFieldInfoPtr__establishedServerDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_establishedServerDirectory");
			FtpControlStream.NativeFieldInfoPtr__requestedServerDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_requestedServerDirectory");
			FtpControlStream.NativeFieldInfoPtr__responseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_responseUri");
			FtpControlStream.NativeFieldInfoPtr__loginState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "_loginState");
			FtpControlStream.NativeFieldInfoPtr_StatusCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "StatusCode");
			FtpControlStream.NativeFieldInfoPtr_StatusLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "StatusLine");
			FtpControlStream.NativeFieldInfoPtr_s_acceptCallbackDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "s_acceptCallbackDelegate");
			FtpControlStream.NativeFieldInfoPtr_s_connectCallbackDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "s_connectCallbackDelegate");
			FtpControlStream.NativeFieldInfoPtr_s_SSLHandshakeCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "s_SSLHandshakeCallback");
			FtpControlStream.NativeMethodInfoPtr_get_Credentials_Internal_get_NetworkCredential_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666164);
			FtpControlStream.NativeMethodInfoPtr_set_Credentials_Internal_set_Void_NetworkCredential_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666165);
			FtpControlStream.NativeMethodInfoPtr__ctor_Internal_Void_TcpClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666166);
			FtpControlStream.NativeMethodInfoPtr_AbortConnect_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666167);
			FtpControlStream.NativeMethodInfoPtr_AcceptCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666168);
			FtpControlStream.NativeMethodInfoPtr_ConnectCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666169);
			FtpControlStream.NativeMethodInfoPtr_SSLHandshakeCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666170);
			FtpControlStream.NativeMethodInfoPtr_QueueOrCreateFtpDataStream_Private_PipelineInstruction_byref_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666171);
			FtpControlStream.NativeMethodInfoPtr_ClearState_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666172);
			FtpControlStream.NativeMethodInfoPtr_PipelineCallback_Protected_Virtual_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666173);
			FtpControlStream.NativeMethodInfoPtr_BuildCommandsList_Protected_Virtual_Il2CppReferenceArray_1_PipelineEntry_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666174);
			FtpControlStream.NativeMethodInfoPtr_QueueOrCreateDataConection_Private_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666175);
			FtpControlStream.NativeMethodInfoPtr_GetPathInfo_Private_Static_Void_GetPathOption_Uri_byref_String_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666176);
			FtpControlStream.NativeMethodInfoPtr_FormatAddress_Private_String_IPAddress_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666177);
			FtpControlStream.NativeMethodInfoPtr_FormatAddressV6_Private_String_IPAddress_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666178);
			FtpControlStream.NativeMethodInfoPtr_get_ContentLength_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666179);
			FtpControlStream.NativeMethodInfoPtr_get_LastModified_Internal_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666180);
			FtpControlStream.NativeMethodInfoPtr_get_ResponseUri_Internal_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666181);
			FtpControlStream.NativeMethodInfoPtr_get_BannerMessage_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666182);
			FtpControlStream.NativeMethodInfoPtr_get_WelcomeMessage_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666183);
			FtpControlStream.NativeMethodInfoPtr_get_ExitMessage_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666184);
			FtpControlStream.NativeMethodInfoPtr_GetContentLengthFrom213Response_Private_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666185);
			FtpControlStream.NativeMethodInfoPtr_GetLastModifiedFrom213Response_Private_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666186);
			FtpControlStream.NativeMethodInfoPtr_TryUpdateResponseUri_Private_Void_String_FtpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666187);
			FtpControlStream.NativeMethodInfoPtr_TryUpdateContentLength_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666188);
			FtpControlStream.NativeMethodInfoPtr_GetLoginDirectory_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666189);
			FtpControlStream.NativeMethodInfoPtr_GetPortV4_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666190);
			FtpControlStream.NativeMethodInfoPtr_GetPortV6_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666191);
			FtpControlStream.NativeMethodInfoPtr_CreateFtpListenerSocket_Private_Void_FtpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666192);
			FtpControlStream.NativeMethodInfoPtr_GetPortCommandLine_Private_String_FtpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666193);
			FtpControlStream.NativeMethodInfoPtr_FormatFtpCommand_Private_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666194);
			FtpControlStream.NativeMethodInfoPtr_CreateFtpDataSocket_Protected_Socket_FtpWebRequest_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666195);
			FtpControlStream.NativeMethodInfoPtr_CheckValid_Protected_Virtual_Boolean_ResponseDescription_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666196);
			FtpControlStream.NativeMethodInfoPtr_IsFtpDataStreamWriteable_Private_TriState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, 100666197);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x0007319C File Offset: 0x0007139C
		public FtpControlStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x000731A8 File Offset: 0x000713A8
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x000731DC File Offset: 0x000713DC
		public unsafe Socket _dataSocket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__dataSocket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__dataSocket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x00073204 File Offset: 0x00071404
		// (set) Token: 0x06001625 RID: 5669 RVA: 0x00073238 File Offset: 0x00071438
		public unsafe IPEndPoint _passiveEndPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__passiveEndPoint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPEndPoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__passiveEndPoint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x00073260 File Offset: 0x00071460
		// (set) Token: 0x06001627 RID: 5671 RVA: 0x00073294 File Offset: 0x00071494
		public unsafe TlsStream _tlsStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__tlsStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TlsStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__tlsStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x000732BC File Offset: 0x000714BC
		// (set) Token: 0x06001629 RID: 5673 RVA: 0x000732F0 File Offset: 0x000714F0
		public unsafe StringBuilder _bannerMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__bannerMessage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__bannerMessage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x00073318 File Offset: 0x00071518
		// (set) Token: 0x0600162B RID: 5675 RVA: 0x0007334C File Offset: 0x0007154C
		public unsafe StringBuilder _welcomeMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__welcomeMessage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__welcomeMessage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x00073374 File Offset: 0x00071574
		// (set) Token: 0x0600162D RID: 5677 RVA: 0x000733A8 File Offset: 0x000715A8
		public unsafe StringBuilder _exitMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__exitMessage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__exitMessage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x000733D0 File Offset: 0x000715D0
		// (set) Token: 0x0600162F RID: 5679 RVA: 0x00073404 File Offset: 0x00071604
		public unsafe WeakReference _credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x0007342C File Offset: 0x0007162C
		// (set) Token: 0x06001631 RID: 5681 RVA: 0x00073455 File Offset: 0x00071655
		public unsafe string _currentTypeSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__currentTypeSetting);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__currentTypeSetting), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x0007347C File Offset: 0x0007167C
		// (set) Token: 0x06001633 RID: 5683 RVA: 0x000734A4 File Offset: 0x000716A4
		public unsafe long _contentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__contentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__contentLength)) = value;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x000734C8 File Offset: 0x000716C8
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x000734F0 File Offset: 0x000716F0
		public unsafe DateTime _lastModified
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__lastModified);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__lastModified)) = value;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x00073514 File Offset: 0x00071714
		// (set) Token: 0x06001637 RID: 5687 RVA: 0x0007353C File Offset: 0x0007173C
		public unsafe bool _dataHandshakeStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__dataHandshakeStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__dataHandshakeStarted)) = value;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x00073560 File Offset: 0x00071760
		// (set) Token: 0x06001639 RID: 5689 RVA: 0x00073589 File Offset: 0x00071789
		public unsafe string _loginDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__loginDirectory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__loginDirectory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x000735B0 File Offset: 0x000717B0
		// (set) Token: 0x0600163B RID: 5691 RVA: 0x000735D9 File Offset: 0x000717D9
		public unsafe string _establishedServerDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__establishedServerDirectory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__establishedServerDirectory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x00073600 File Offset: 0x00071800
		// (set) Token: 0x0600163D RID: 5693 RVA: 0x00073629 File Offset: 0x00071829
		public unsafe string _requestedServerDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__requestedServerDirectory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__requestedServerDirectory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x00073650 File Offset: 0x00071850
		// (set) Token: 0x0600163F RID: 5695 RVA: 0x00073684 File Offset: 0x00071884
		public unsafe Uri _responseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__responseUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__responseUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x000736AC File Offset: 0x000718AC
		// (set) Token: 0x06001641 RID: 5697 RVA: 0x000736D4 File Offset: 0x000718D4
		public unsafe FtpLoginState _loginState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__loginState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr__loginState)) = value;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x000736F8 File Offset: 0x000718F8
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x00073720 File Offset: 0x00071920
		public unsafe FtpStatusCode StatusCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr_StatusCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr_StatusCode)) = value;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x00073744 File Offset: 0x00071944
		// (set) Token: 0x06001645 RID: 5701 RVA: 0x0007376D File Offset: 0x0007196D
		public unsafe string StatusLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr_StatusLine);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.NativeFieldInfoPtr_StatusLine), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x00073794 File Offset: 0x00071994
		// (set) Token: 0x06001647 RID: 5703 RVA: 0x000737BF File Offset: 0x000719BF
		public unsafe static AsyncCallback s_acceptCallbackDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FtpControlStream.NativeFieldInfoPtr_s_acceptCallbackDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FtpControlStream.NativeFieldInfoPtr_s_acceptCallbackDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x000737D4 File Offset: 0x000719D4
		// (set) Token: 0x06001649 RID: 5705 RVA: 0x000737FF File Offset: 0x000719FF
		public unsafe static AsyncCallback s_connectCallbackDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FtpControlStream.NativeFieldInfoPtr_s_connectCallbackDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FtpControlStream.NativeFieldInfoPtr_s_connectCallbackDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x00073814 File Offset: 0x00071A14
		// (set) Token: 0x0600164B RID: 5707 RVA: 0x0007383F File Offset: 0x00071A3F
		public unsafe static AsyncCallback s_SSLHandshakeCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FtpControlStream.NativeFieldInfoPtr_s_SSLHandshakeCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FtpControlStream.NativeFieldInfoPtr_s_SSLHandshakeCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001214 RID: 4628
		private static readonly IntPtr NativeFieldInfoPtr__dataSocket;

		// Token: 0x04001215 RID: 4629
		private static readonly IntPtr NativeFieldInfoPtr__passiveEndPoint;

		// Token: 0x04001216 RID: 4630
		private static readonly IntPtr NativeFieldInfoPtr__tlsStream;

		// Token: 0x04001217 RID: 4631
		private static readonly IntPtr NativeFieldInfoPtr__bannerMessage;

		// Token: 0x04001218 RID: 4632
		private static readonly IntPtr NativeFieldInfoPtr__welcomeMessage;

		// Token: 0x04001219 RID: 4633
		private static readonly IntPtr NativeFieldInfoPtr__exitMessage;

		// Token: 0x0400121A RID: 4634
		private static readonly IntPtr NativeFieldInfoPtr__credentials;

		// Token: 0x0400121B RID: 4635
		private static readonly IntPtr NativeFieldInfoPtr__currentTypeSetting;

		// Token: 0x0400121C RID: 4636
		private static readonly IntPtr NativeFieldInfoPtr__contentLength;

		// Token: 0x0400121D RID: 4637
		private static readonly IntPtr NativeFieldInfoPtr__lastModified;

		// Token: 0x0400121E RID: 4638
		private static readonly IntPtr NativeFieldInfoPtr__dataHandshakeStarted;

		// Token: 0x0400121F RID: 4639
		private static readonly IntPtr NativeFieldInfoPtr__loginDirectory;

		// Token: 0x04001220 RID: 4640
		private static readonly IntPtr NativeFieldInfoPtr__establishedServerDirectory;

		// Token: 0x04001221 RID: 4641
		private static readonly IntPtr NativeFieldInfoPtr__requestedServerDirectory;

		// Token: 0x04001222 RID: 4642
		private static readonly IntPtr NativeFieldInfoPtr__responseUri;

		// Token: 0x04001223 RID: 4643
		private static readonly IntPtr NativeFieldInfoPtr__loginState;

		// Token: 0x04001224 RID: 4644
		private static readonly IntPtr NativeFieldInfoPtr_StatusCode;

		// Token: 0x04001225 RID: 4645
		private static readonly IntPtr NativeFieldInfoPtr_StatusLine;

		// Token: 0x04001226 RID: 4646
		private static readonly IntPtr NativeFieldInfoPtr_s_acceptCallbackDelegate;

		// Token: 0x04001227 RID: 4647
		private static readonly IntPtr NativeFieldInfoPtr_s_connectCallbackDelegate;

		// Token: 0x04001228 RID: 4648
		private static readonly IntPtr NativeFieldInfoPtr_s_SSLHandshakeCallback;

		// Token: 0x04001229 RID: 4649
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Internal_get_NetworkCredential_0;

		// Token: 0x0400122A RID: 4650
		private static readonly IntPtr NativeMethodInfoPtr_set_Credentials_Internal_set_Void_NetworkCredential_0;

		// Token: 0x0400122B RID: 4651
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TcpClient_0;

		// Token: 0x0400122C RID: 4652
		private static readonly IntPtr NativeMethodInfoPtr_AbortConnect_Internal_Void_0;

		// Token: 0x0400122D RID: 4653
		private static readonly IntPtr NativeMethodInfoPtr_AcceptCallback_Private_Static_Void_IAsyncResult_0;

		// Token: 0x0400122E RID: 4654
		private static readonly IntPtr NativeMethodInfoPtr_ConnectCallback_Private_Static_Void_IAsyncResult_0;

		// Token: 0x0400122F RID: 4655
		private static readonly IntPtr NativeMethodInfoPtr_SSLHandshakeCallback_Private_Static_Void_IAsyncResult_0;

		// Token: 0x04001230 RID: 4656
		private static readonly IntPtr NativeMethodInfoPtr_QueueOrCreateFtpDataStream_Private_PipelineInstruction_byref_Stream_0;

		// Token: 0x04001231 RID: 4657
		private static readonly IntPtr NativeMethodInfoPtr_ClearState_Protected_Virtual_Void_0;

		// Token: 0x04001232 RID: 4658
		private static readonly IntPtr NativeMethodInfoPtr_PipelineCallback_Protected_Virtual_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_0;

		// Token: 0x04001233 RID: 4659
		private static readonly IntPtr NativeMethodInfoPtr_BuildCommandsList_Protected_Virtual_Il2CppReferenceArray_1_PipelineEntry_WebRequest_0;

		// Token: 0x04001234 RID: 4660
		private static readonly IntPtr NativeMethodInfoPtr_QueueOrCreateDataConection_Private_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_byref_Boolean_0;

		// Token: 0x04001235 RID: 4661
		private static readonly IntPtr NativeMethodInfoPtr_GetPathInfo_Private_Static_Void_GetPathOption_Uri_byref_String_byref_String_byref_String_0;

		// Token: 0x04001236 RID: 4662
		private static readonly IntPtr NativeMethodInfoPtr_FormatAddress_Private_String_IPAddress_Int32_0;

		// Token: 0x04001237 RID: 4663
		private static readonly IntPtr NativeMethodInfoPtr_FormatAddressV6_Private_String_IPAddress_Int32_0;

		// Token: 0x04001238 RID: 4664
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentLength_Internal_get_Int64_0;

		// Token: 0x04001239 RID: 4665
		private static readonly IntPtr NativeMethodInfoPtr_get_LastModified_Internal_get_DateTime_0;

		// Token: 0x0400123A RID: 4666
		private static readonly IntPtr NativeMethodInfoPtr_get_ResponseUri_Internal_get_Uri_0;

		// Token: 0x0400123B RID: 4667
		private static readonly IntPtr NativeMethodInfoPtr_get_BannerMessage_Internal_get_String_0;

		// Token: 0x0400123C RID: 4668
		private static readonly IntPtr NativeMethodInfoPtr_get_WelcomeMessage_Internal_get_String_0;

		// Token: 0x0400123D RID: 4669
		private static readonly IntPtr NativeMethodInfoPtr_get_ExitMessage_Internal_get_String_0;

		// Token: 0x0400123E RID: 4670
		private static readonly IntPtr NativeMethodInfoPtr_GetContentLengthFrom213Response_Private_Int64_String_0;

		// Token: 0x0400123F RID: 4671
		private static readonly IntPtr NativeMethodInfoPtr_GetLastModifiedFrom213Response_Private_DateTime_String_0;

		// Token: 0x04001240 RID: 4672
		private static readonly IntPtr NativeMethodInfoPtr_TryUpdateResponseUri_Private_Void_String_FtpWebRequest_0;

		// Token: 0x04001241 RID: 4673
		private static readonly IntPtr NativeMethodInfoPtr_TryUpdateContentLength_Private_Void_String_0;

		// Token: 0x04001242 RID: 4674
		private static readonly IntPtr NativeMethodInfoPtr_GetLoginDirectory_Private_String_String_0;

		// Token: 0x04001243 RID: 4675
		private static readonly IntPtr NativeMethodInfoPtr_GetPortV4_Private_Int32_String_0;

		// Token: 0x04001244 RID: 4676
		private static readonly IntPtr NativeMethodInfoPtr_GetPortV6_Private_Int32_String_0;

		// Token: 0x04001245 RID: 4677
		private static readonly IntPtr NativeMethodInfoPtr_CreateFtpListenerSocket_Private_Void_FtpWebRequest_0;

		// Token: 0x04001246 RID: 4678
		private static readonly IntPtr NativeMethodInfoPtr_GetPortCommandLine_Private_String_FtpWebRequest_0;

		// Token: 0x04001247 RID: 4679
		private static readonly IntPtr NativeMethodInfoPtr_FormatFtpCommand_Private_String_String_String_0;

		// Token: 0x04001248 RID: 4680
		private static readonly IntPtr NativeMethodInfoPtr_CreateFtpDataSocket_Protected_Socket_FtpWebRequest_Socket_0;

		// Token: 0x04001249 RID: 4681
		private static readonly IntPtr NativeMethodInfoPtr_CheckValid_Protected_Virtual_Boolean_ResponseDescription_byref_Int32_byref_Int32_0;

		// Token: 0x0400124A RID: 4682
		private static readonly IntPtr NativeMethodInfoPtr_IsFtpDataStreamWriteable_Private_TriState_0;

		// Token: 0x0200017F RID: 383
		public enum GetPathOption
		{
			// Token: 0x0400124C RID: 4684
			Normal,
			// Token: 0x0400124D RID: 4685
			AssumeFilename,
			// Token: 0x0400124E RID: 4686
			AssumeNoFilename
		}

		// Token: 0x02000180 RID: 384
		[ObfuscatedName("System.Net.FtpControlStream/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFtTltlUnique : Object
		{
			// Token: 0x0600164C RID: 5708 RVA: 0x00073854 File Offset: 0x00071A54
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFtTltlUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600164D RID: 5709 RVA: 0x000738A0 File Offset: 0x00071AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589567, XrefRangeEnd = 589573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _PipelineCallback_b__0(IAsyncResult ar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeMethodInfoPtr__PipelineCallback_b__0_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600164E RID: 5710 RVA: 0x000738FC File Offset: 0x00071AFC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFtTltlUnique()
			{
				Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FtpControlStream>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr);
				FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeFieldInfoPtr_field_Public_FtpControlStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr, "<>4__this");
				FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeFieldInfoPtr_tlsStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr, "tlsStream");
				FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr, 100666199);
				FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeMethodInfoPtr__PipelineCallback_b__0_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique>.NativeClassPtr, 100666200);
			}

			// Token: 0x0600164F RID: 5711 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedFtTltlUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000682 RID: 1666
			// (get) Token: 0x06001650 RID: 5712 RVA: 0x00073978 File Offset: 0x00071B78
			// (set) Token: 0x06001651 RID: 5713 RVA: 0x000739AC File Offset: 0x00071BAC
			public unsafe FtpControlStream field_Public_FtpControlStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeFieldInfoPtr_field_Public_FtpControlStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FtpControlStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeFieldInfoPtr_field_Public_FtpControlStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000683 RID: 1667
			// (get) Token: 0x06001652 RID: 5714 RVA: 0x000739D4 File Offset: 0x00071BD4
			// (set) Token: 0x06001653 RID: 5715 RVA: 0x00073A08 File Offset: 0x00071C08
			public unsafe TlsStream tlsStream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeFieldInfoPtr_tlsStream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TlsStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpControlStream.ObjectCompilerGeneratedNPrivateSealedFtTltlUnique.NativeFieldInfoPtr_tlsStream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400124F RID: 4687
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FtpControlStream_0;

			// Token: 0x04001250 RID: 4688
			private static readonly IntPtr NativeFieldInfoPtr_tlsStream;

			// Token: 0x04001251 RID: 4689
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001252 RID: 4690
			private static readonly IntPtr NativeMethodInfoPtr__PipelineCallback_b__0_Internal_Void_IAsyncResult_0;
		}
	}
}
