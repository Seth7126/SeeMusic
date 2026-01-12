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
	// Token: 0x02000177 RID: 375
	public class CommandStream : NetworkStreamWrapper
	{
		// Token: 0x060015A0 RID: 5536 RVA: 0x00070320 File Offset: 0x0006E520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589310, XrefRangeEnd = 589318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommandStream(TcpClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommandStream>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr__ctor_Internal_Void_TcpClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00070384 File Offset: 0x0006E584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589318, XrefRangeEnd = 589345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Abort(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandStream.NativeMethodInfoPtr_Abort_Internal_Virtual_New_Void_Exception_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x000703E8 File Offset: 0x0006E5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589345, XrefRangeEnd = 589361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00070448 File Offset: 0x0006E648
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 589364, RefRangeEnd = 589372, XrefRangeStart = 589361, XrefRangeEnd = 589364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeRequestCallback(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_InvokeRequestCallback_Protected_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x000704A4 File Offset: 0x0006E6A4
		public unsafe bool RecoverableFailure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_get_RecoverableFailure_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x000704F4 File Offset: 0x0006E6F4
		[CallerCount(0)]
		public unsafe void MarkAsRecoverableFailure()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_MarkAsRecoverableFailure_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x00070538 File Offset: 0x0006E738
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589374, RefRangeEnd = 589375, XrefRangeStart = 589372, XrefRangeEnd = 589374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream SubmitRequest(WebRequest request, bool isAsync, bool readInitalResponseOnConnect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAsync;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readInitalResponseOnConnect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_SubmitRequest_Internal_Stream_WebRequest_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x000705CC File Offset: 0x0006E7CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589375, XrefRangeEnd = 589376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandStream.NativeMethodInfoPtr_ClearState_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x0007061C File Offset: 0x0006E81C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<CommandStream.PipelineEntry> BuildCommandsList(WebRequest request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandStream.NativeMethodInfoPtr_BuildCommandsList_Protected_Virtual_New_Il2CppReferenceArray_1_PipelineEntry_WebRequest_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CommandStream.PipelineEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00070694 File Offset: 0x0006E894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589376, XrefRangeEnd = 589380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception GenerateException(string message, WebExceptionStatus status, Exception innerException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref status;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_GenerateException_Protected_Exception_String_WebExceptionStatus_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0007072C File Offset: 0x0006E92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589380, XrefRangeEnd = 589388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception GenerateException(FtpStatusCode code, string statusDescription, Exception innerException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(statusDescription);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_GenerateException_Protected_Exception_FtpStatusCode_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x000707C4 File Offset: 0x0006E9C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 589394, RefRangeEnd = 589397, XrefRangeStart = 589388, XrefRangeEnd = 589394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitCommandPipeline(WebRequest request, Il2CppReferenceArray<CommandStream.PipelineEntry> commands, bool isAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commands);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_InitCommandPipeline_Protected_Void_WebRequest_Il2CppReferenceArray_1_PipelineEntry_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00070848 File Offset: 0x0006EA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589399, RefRangeEnd = 589400, XrefRangeStart = 589397, XrefRangeEnd = 589399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckContinuePipeline()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_CheckContinuePipeline_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0007088C File Offset: 0x0006EA8C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 589434, RefRangeEnd = 589443, XrefRangeStart = 589400, XrefRangeEnd = 589434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream ContinueCommandPipeline()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_ContinueCommandPipeline_Protected_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x000708E4 File Offset: 0x0006EAE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589446, RefRangeEnd = 589447, XrefRangeStart = 589443, XrefRangeEnd = 589446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PostSendCommandProcessing(ref Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_PostSendCommandProcessing_Private_Boolean_byref_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				stream = ((intPtr4 == 0) ? null : new Stream(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0007096C File Offset: 0x0006EB6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589456, RefRangeEnd = 589457, XrefRangeStart = 589447, XrefRangeEnd = 589456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PostReadCommandProcessing(ref Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_PostReadCommandProcessing_Private_Boolean_byref_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				stream = ((intPtr4 == 0) ? null : new Stream(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x000709F4 File Offset: 0x0006EBF4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual CommandStream.PipelineInstruction PipelineCallback(CommandStream.PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandStream.NativeMethodInfoPtr_PipelineCallback_Protected_Virtual_New_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new Stream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00070ACC File Offset: 0x0006ECCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589457, XrefRangeEnd = 589465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReadCallback(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_ReadCallback_Private_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00070B18 File Offset: 0x0006ED18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589465, XrefRangeEnd = 589475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteCallback(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_WriteCallback_Private_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x00070B64 File Offset: 0x0006ED64
		// (set) Token: 0x060015B4 RID: 5556 RVA: 0x00070BBC File Offset: 0x0006EDBC
		public unsafe Encoding Encoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_get_Encoding_Protected_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589475, XrefRangeEnd = 589478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_set_Encoding_Protected_set_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00070C18 File Offset: 0x0006EE18
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CheckValid(ResponseDescription response, ref int validThrough, ref int completeLength)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandStream.NativeMethodInfoPtr_CheckValid_Protected_Virtual_New_Boolean_ResponseDescription_byref_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x00070CB4 File Offset: 0x0006EEB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589504, RefRangeEnd = 589505, XrefRangeStart = 589478, XrefRangeEnd = 589504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResponseDescription ReceiveCommandResponse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_ReceiveCommandResponse_Private_ResponseDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResponseDescription>(intPtr3) : null;
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00070D0C File Offset: 0x0006EF0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 589542, RefRangeEnd = 589544, XrefRangeStart = 589505, XrefRangeEnd = 589542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReceiveCommandResponseCallback(ReceiveState state, int bytesRead)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytesRead;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.NativeMethodInfoPtr_ReceiveCommandResponseCallback_Private_Void_ReceiveState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00070D78 File Offset: 0x0006EF78
		// Note: this type is marked as 'beforefieldinit'.
		static CommandStream()
		{
			Il2CppClassPointerStore<CommandStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "CommandStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandStream>.NativeClassPtr);
			CommandStream.NativeFieldInfoPtr_s_writeCallbackDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "s_writeCallbackDelegate");
			CommandStream.NativeFieldInfoPtr_s_readCallbackDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "s_readCallbackDelegate");
			CommandStream.NativeFieldInfoPtr__recoverableFailure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_recoverableFailure");
			CommandStream.NativeFieldInfoPtr__request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_request");
			CommandStream.NativeFieldInfoPtr__isAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_isAsync");
			CommandStream.NativeFieldInfoPtr__aborted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_aborted");
			CommandStream.NativeFieldInfoPtr__commands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_commands");
			CommandStream.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_index");
			CommandStream.NativeFieldInfoPtr__doRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_doRead");
			CommandStream.NativeFieldInfoPtr__doSend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_doSend");
			CommandStream.NativeFieldInfoPtr__currentResponseDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_currentResponseDescription");
			CommandStream.NativeFieldInfoPtr__abortReason = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_abortReason");
			CommandStream.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_buffer");
			CommandStream.NativeFieldInfoPtr__encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_encoding");
			CommandStream.NativeFieldInfoPtr__decoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "_decoder");
			CommandStream.NativeMethodInfoPtr__ctor_Internal_Void_TcpClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666129);
			CommandStream.NativeMethodInfoPtr_Abort_Internal_Virtual_New_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666130);
			CommandStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666131);
			CommandStream.NativeMethodInfoPtr_InvokeRequestCallback_Protected_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666132);
			CommandStream.NativeMethodInfoPtr_get_RecoverableFailure_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666133);
			CommandStream.NativeMethodInfoPtr_MarkAsRecoverableFailure_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666134);
			CommandStream.NativeMethodInfoPtr_SubmitRequest_Internal_Stream_WebRequest_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666135);
			CommandStream.NativeMethodInfoPtr_ClearState_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666136);
			CommandStream.NativeMethodInfoPtr_BuildCommandsList_Protected_Virtual_New_Il2CppReferenceArray_1_PipelineEntry_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666137);
			CommandStream.NativeMethodInfoPtr_GenerateException_Protected_Exception_String_WebExceptionStatus_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666138);
			CommandStream.NativeMethodInfoPtr_GenerateException_Protected_Exception_FtpStatusCode_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666139);
			CommandStream.NativeMethodInfoPtr_InitCommandPipeline_Protected_Void_WebRequest_Il2CppReferenceArray_1_PipelineEntry_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666140);
			CommandStream.NativeMethodInfoPtr_CheckContinuePipeline_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666141);
			CommandStream.NativeMethodInfoPtr_ContinueCommandPipeline_Protected_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666142);
			CommandStream.NativeMethodInfoPtr_PostSendCommandProcessing_Private_Boolean_byref_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666143);
			CommandStream.NativeMethodInfoPtr_PostReadCommandProcessing_Private_Boolean_byref_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666144);
			CommandStream.NativeMethodInfoPtr_PipelineCallback_Protected_Virtual_New_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666145);
			CommandStream.NativeMethodInfoPtr_ReadCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666146);
			CommandStream.NativeMethodInfoPtr_WriteCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666147);
			CommandStream.NativeMethodInfoPtr_get_Encoding_Protected_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666148);
			CommandStream.NativeMethodInfoPtr_set_Encoding_Protected_set_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666149);
			CommandStream.NativeMethodInfoPtr_CheckValid_Protected_Virtual_New_Boolean_ResponseDescription_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666150);
			CommandStream.NativeMethodInfoPtr_ReceiveCommandResponse_Private_ResponseDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666151);
			CommandStream.NativeMethodInfoPtr_ReceiveCommandResponseCallback_Private_Void_ReceiveState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, 100666152);
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000710B4 File Offset: 0x0006F2B4
		public CommandStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x000710C0 File Offset: 0x0006F2C0
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x000710EB File Offset: 0x0006F2EB
		public unsafe static AsyncCallback s_writeCallbackDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandStream.NativeFieldInfoPtr_s_writeCallbackDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandStream.NativeFieldInfoPtr_s_writeCallbackDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x00071100 File Offset: 0x0006F300
		// (set) Token: 0x060015BD RID: 5565 RVA: 0x0007112B File Offset: 0x0006F32B
		public unsafe static AsyncCallback s_readCallbackDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandStream.NativeFieldInfoPtr_s_readCallbackDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandStream.NativeFieldInfoPtr_s_readCallbackDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x00071140 File Offset: 0x0006F340
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x00071168 File Offset: 0x0006F368
		public unsafe bool _recoverableFailure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__recoverableFailure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__recoverableFailure)) = value;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x0007118C File Offset: 0x0006F38C
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x000711C0 File Offset: 0x0006F3C0
		public unsafe WebRequest _request
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__request);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__request), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x000711E8 File Offset: 0x0006F3E8
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x00071210 File Offset: 0x0006F410
		public unsafe bool _isAsync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__isAsync);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__isAsync)) = value;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00071234 File Offset: 0x0006F434
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x0007125C File Offset: 0x0006F45C
		public unsafe bool _aborted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__aborted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__aborted)) = value;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00071280 File Offset: 0x0006F480
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x000712B4 File Offset: 0x0006F4B4
		public unsafe Il2CppReferenceArray<CommandStream.PipelineEntry> _commands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__commands);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CommandStream.PipelineEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__commands), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x000712DC File Offset: 0x0006F4DC
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x00071304 File Offset: 0x0006F504
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00071328 File Offset: 0x0006F528
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x00071350 File Offset: 0x0006F550
		public unsafe bool _doRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__doRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__doRead)) = value;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00071374 File Offset: 0x0006F574
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x0007139C File Offset: 0x0006F59C
		public unsafe bool _doSend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__doSend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__doSend)) = value;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x000713C0 File Offset: 0x0006F5C0
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x000713F4 File Offset: 0x0006F5F4
		public unsafe ResponseDescription _currentResponseDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__currentResponseDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResponseDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__currentResponseDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x0007141C File Offset: 0x0006F61C
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x00071445 File Offset: 0x0006F645
		public unsafe string _abortReason
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__abortReason);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__abortReason), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x0007146C File Offset: 0x0006F66C
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x00071495 File Offset: 0x0006F695
		public unsafe string _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__buffer);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__buffer), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x000714BC File Offset: 0x0006F6BC
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x000714F0 File Offset: 0x0006F6F0
		public unsafe Encoding _encoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__encoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00071518 File Offset: 0x0006F718
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x0007154C File Offset: 0x0006F74C
		public unsafe Decoder _decoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__decoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Decoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.NativeFieldInfoPtr__decoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011C8 RID: 4552
		private static readonly IntPtr NativeFieldInfoPtr_s_writeCallbackDelegate;

		// Token: 0x040011C9 RID: 4553
		private static readonly IntPtr NativeFieldInfoPtr_s_readCallbackDelegate;

		// Token: 0x040011CA RID: 4554
		private static readonly IntPtr NativeFieldInfoPtr__recoverableFailure;

		// Token: 0x040011CB RID: 4555
		private static readonly IntPtr NativeFieldInfoPtr__request;

		// Token: 0x040011CC RID: 4556
		private static readonly IntPtr NativeFieldInfoPtr__isAsync;

		// Token: 0x040011CD RID: 4557
		private static readonly IntPtr NativeFieldInfoPtr__aborted;

		// Token: 0x040011CE RID: 4558
		private static readonly IntPtr NativeFieldInfoPtr__commands;

		// Token: 0x040011CF RID: 4559
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x040011D0 RID: 4560
		private static readonly IntPtr NativeFieldInfoPtr__doRead;

		// Token: 0x040011D1 RID: 4561
		private static readonly IntPtr NativeFieldInfoPtr__doSend;

		// Token: 0x040011D2 RID: 4562
		private static readonly IntPtr NativeFieldInfoPtr__currentResponseDescription;

		// Token: 0x040011D3 RID: 4563
		private static readonly IntPtr NativeFieldInfoPtr__abortReason;

		// Token: 0x040011D4 RID: 4564
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeFieldInfoPtr__encoding;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeFieldInfoPtr__decoder;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TcpClient_0;

		// Token: 0x040011D8 RID: 4568
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Internal_Virtual_New_Void_Exception_0;

		// Token: 0x040011D9 RID: 4569
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x040011DA RID: 4570
		private static readonly IntPtr NativeMethodInfoPtr_InvokeRequestCallback_Protected_Void_Object_0;

		// Token: 0x040011DB RID: 4571
		private static readonly IntPtr NativeMethodInfoPtr_get_RecoverableFailure_Internal_get_Boolean_0;

		// Token: 0x040011DC RID: 4572
		private static readonly IntPtr NativeMethodInfoPtr_MarkAsRecoverableFailure_Protected_Void_0;

		// Token: 0x040011DD RID: 4573
		private static readonly IntPtr NativeMethodInfoPtr_SubmitRequest_Internal_Stream_WebRequest_Boolean_Boolean_0;

		// Token: 0x040011DE RID: 4574
		private static readonly IntPtr NativeMethodInfoPtr_ClearState_Protected_Virtual_New_Void_0;

		// Token: 0x040011DF RID: 4575
		private static readonly IntPtr NativeMethodInfoPtr_BuildCommandsList_Protected_Virtual_New_Il2CppReferenceArray_1_PipelineEntry_WebRequest_0;

		// Token: 0x040011E0 RID: 4576
		private static readonly IntPtr NativeMethodInfoPtr_GenerateException_Protected_Exception_String_WebExceptionStatus_Exception_0;

		// Token: 0x040011E1 RID: 4577
		private static readonly IntPtr NativeMethodInfoPtr_GenerateException_Protected_Exception_FtpStatusCode_String_Exception_0;

		// Token: 0x040011E2 RID: 4578
		private static readonly IntPtr NativeMethodInfoPtr_InitCommandPipeline_Protected_Void_WebRequest_Il2CppReferenceArray_1_PipelineEntry_Boolean_0;

		// Token: 0x040011E3 RID: 4579
		private static readonly IntPtr NativeMethodInfoPtr_CheckContinuePipeline_Internal_Void_0;

		// Token: 0x040011E4 RID: 4580
		private static readonly IntPtr NativeMethodInfoPtr_ContinueCommandPipeline_Protected_Stream_0;

		// Token: 0x040011E5 RID: 4581
		private static readonly IntPtr NativeMethodInfoPtr_PostSendCommandProcessing_Private_Boolean_byref_Stream_0;

		// Token: 0x040011E6 RID: 4582
		private static readonly IntPtr NativeMethodInfoPtr_PostReadCommandProcessing_Private_Boolean_byref_Stream_0;

		// Token: 0x040011E7 RID: 4583
		private static readonly IntPtr NativeMethodInfoPtr_PipelineCallback_Protected_Virtual_New_PipelineInstruction_PipelineEntry_ResponseDescription_Boolean_byref_Stream_0;

		// Token: 0x040011E8 RID: 4584
		private static readonly IntPtr NativeMethodInfoPtr_ReadCallback_Private_Static_Void_IAsyncResult_0;

		// Token: 0x040011E9 RID: 4585
		private static readonly IntPtr NativeMethodInfoPtr_WriteCallback_Private_Static_Void_IAsyncResult_0;

		// Token: 0x040011EA RID: 4586
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Protected_get_Encoding_0;

		// Token: 0x040011EB RID: 4587
		private static readonly IntPtr NativeMethodInfoPtr_set_Encoding_Protected_set_Void_Encoding_0;

		// Token: 0x040011EC RID: 4588
		private static readonly IntPtr NativeMethodInfoPtr_CheckValid_Protected_Virtual_New_Boolean_ResponseDescription_byref_Int32_byref_Int32_0;

		// Token: 0x040011ED RID: 4589
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveCommandResponse_Private_ResponseDescription_0;

		// Token: 0x040011EE RID: 4590
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveCommandResponseCallback_Private_Void_ReceiveState_Int32_0;

		// Token: 0x02000178 RID: 376
		public enum PipelineInstruction
		{
			// Token: 0x040011F0 RID: 4592
			Abort,
			// Token: 0x040011F1 RID: 4593
			Advance,
			// Token: 0x040011F2 RID: 4594
			Pause,
			// Token: 0x040011F3 RID: 4595
			Reread,
			// Token: 0x040011F4 RID: 4596
			GiveStream
		}

		// Token: 0x02000179 RID: 377
		[Flags]
		public enum PipelineEntryFlags
		{
			// Token: 0x040011F6 RID: 4598
			UserCommand = 1,
			// Token: 0x040011F7 RID: 4599
			GiveDataStream = 2,
			// Token: 0x040011F8 RID: 4600
			CreateDataConnection = 4,
			// Token: 0x040011F9 RID: 4601
			DontLogParameter = 8
		}

		// Token: 0x0200017A RID: 378
		public class PipelineEntry : Object
		{
			// Token: 0x060015D8 RID: 5592 RVA: 0x00071574 File Offset: 0x0006F774
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PipelineEntry(string command)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(command);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.PipelineEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060015D9 RID: 5593 RVA: 0x000715D8 File Offset: 0x0006F7D8
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 424026, RefRangeEnd = 424048, XrefRangeStart = 424026, XrefRangeEnd = 424048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PipelineEntry(string command, CommandStream.PipelineEntryFlags flags)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(command);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.PipelineEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_PipelineEntryFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015DA RID: 5594 RVA: 0x00071650 File Offset: 0x0006F850
			[CallerCount(0)]
			public unsafe bool HasFlag(CommandStream.PipelineEntryFlags flags)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref flags;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandStream.PipelineEntry.NativeMethodInfoPtr_HasFlag_Internal_Boolean_PipelineEntryFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015DB RID: 5595 RVA: 0x000716B4 File Offset: 0x0006F8B4
			// Note: this type is marked as 'beforefieldinit'.
			static PipelineEntry()
			{
				Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommandStream>.NativeClassPtr, "PipelineEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr);
				CommandStream.PipelineEntry.NativeFieldInfoPtr_Command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr, "Command");
				CommandStream.PipelineEntry.NativeFieldInfoPtr_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr, "Flags");
				CommandStream.PipelineEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr, 100666154);
				CommandStream.PipelineEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_PipelineEntryFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr, 100666155);
				CommandStream.PipelineEntry.NativeMethodInfoPtr_HasFlag_Internal_Boolean_PipelineEntryFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandStream.PipelineEntry>.NativeClassPtr, 100666156);
			}

			// Token: 0x060015DC RID: 5596 RVA: 0x0000257C File Offset: 0x0000077C
			public PipelineEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000656 RID: 1622
			// (get) Token: 0x060015DD RID: 5597 RVA: 0x00071744 File Offset: 0x0006F944
			// (set) Token: 0x060015DE RID: 5598 RVA: 0x0007176D File Offset: 0x0006F96D
			public unsafe string Command
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.PipelineEntry.NativeFieldInfoPtr_Command);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.PipelineEntry.NativeFieldInfoPtr_Command), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000657 RID: 1623
			// (get) Token: 0x060015DF RID: 5599 RVA: 0x00071794 File Offset: 0x0006F994
			// (set) Token: 0x060015E0 RID: 5600 RVA: 0x000717BC File Offset: 0x0006F9BC
			public unsafe CommandStream.PipelineEntryFlags Flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.PipelineEntry.NativeFieldInfoPtr_Flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandStream.PipelineEntry.NativeFieldInfoPtr_Flags)) = value;
				}
			}

			// Token: 0x040011FA RID: 4602
			private static readonly IntPtr NativeFieldInfoPtr_Command;

			// Token: 0x040011FB RID: 4603
			private static readonly IntPtr NativeFieldInfoPtr_Flags;

			// Token: 0x040011FC RID: 4604
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

			// Token: 0x040011FD RID: 4605
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_PipelineEntryFlags_0;

			// Token: 0x040011FE RID: 4606
			private static readonly IntPtr NativeMethodInfoPtr_HasFlag_Internal_Boolean_PipelineEntryFlags_0;
		}
	}
}
