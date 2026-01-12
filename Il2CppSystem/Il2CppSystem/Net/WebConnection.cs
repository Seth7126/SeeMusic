using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Net.Security;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Sockets;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x02000217 RID: 535
	public class WebConnection : Object
	{
		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06001F75 RID: 8053 RVA: 0x0009E9C4 File Offset: 0x0009CBC4
		public unsafe ServicePoint ServicePoint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
			}
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x0009EA1C File Offset: 0x0009CC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599803, XrefRangeEnd = 599805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebConnection(ServicePoint sPoint)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sPoint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr__ctor_Public_Void_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x0009EA80 File Offset: 0x0009CC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599805, XrefRangeEnd = 599806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanReuse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_CanReuse_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x0009EAD0 File Offset: 0x0009CCD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599806, XrefRangeEnd = 599808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckReusable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_CheckReusable_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x0009EB20 File Offset: 0x0009CD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599808, XrefRangeEnd = 599820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Connect(WebOperation operation, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_Connect_Private_Task_WebOperation_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x0009EBAC File Offset: 0x0009CDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599820, XrefRangeEnd = 599836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<bool> CreateStream(WebOperation operation, bool reused, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reused;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_CreateStream_Private_Task_1_Boolean_WebOperation_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x0009EC4C File Offset: 0x0009CE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599836, XrefRangeEnd = 599852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<WebRequestStream> InitConnection(WebOperation operation, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_InitConnection_Internal_Task_1_WebRequestStream_WebOperation_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<WebRequestStream>>(intPtr3) : null;
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x0009ECD8 File Offset: 0x0009CED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599852, XrefRangeEnd = 599857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebException GetException(WebExceptionStatus status, Exception error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_GetException_Internal_Static_WebException_WebExceptionStatus_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x0009ED4C File Offset: 0x0009CF4C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 599865, RefRangeEnd = 599868, XrefRangeStart = 599857, XrefRangeEnd = 599865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ReadLine(Il2CppStructArray<byte> buffer, ref int start, int max, ref string output)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(output);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_ReadLine_Internal_Static_Boolean_Il2CppStructArray_1_Byte_byref_Int32_Int32_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			output = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0009EDFC File Offset: 0x0009CFFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599899, RefRangeEnd = 599900, XrefRangeStart = 599868, XrefRangeEnd = 599899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanReuseConnection(WebOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_CanReuseConnection_Internal_Boolean_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x0009EE64 File Offset: 0x0009D064
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 599921, RefRangeEnd = 599923, XrefRangeStart = 599900, XrefRangeEnd = 599921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PrepareSharingNtlm(WebOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_PrepareSharingNtlm_Private_Boolean_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x0009EECC File Offset: 0x0009D0CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599929, RefRangeEnd = 599930, XrefRangeStart = 599923, XrefRangeEnd = 599929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x0009EF10 File Offset: 0x0009D110
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 599936, RefRangeEnd = 599942, XrefRangeStart = 599930, XrefRangeEnd = 599936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close(bool reset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_Close_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x0009EF64 File Offset: 0x0009D164
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599956, RefRangeEnd = 599957, XrefRangeStart = 599942, XrefRangeEnd = 599956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseSocket()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_CloseSocket_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001F83 RID: 8067 RVA: 0x0009EFA8 File Offset: 0x0009D1A8
		public unsafe bool Closed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_get_Closed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x0009EFF8 File Offset: 0x0009D1F8
		public unsafe DateTime IdleSince
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_get_IdleSince_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x0009F048 File Offset: 0x0009D248
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599976, RefRangeEnd = 599977, XrefRangeStart = 599957, XrefRangeEnd = 599976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartOperation(WebOperation operation, bool reused)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reused;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_StartOperation_Public_Boolean_WebOperation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x0009F0C4 File Offset: 0x0009D2C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599989, RefRangeEnd = 599990, XrefRangeStart = 599977, XrefRangeEnd = 599989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Continue(WebOperation next)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(next);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_Continue_Public_Boolean_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x0009F12C File Offset: 0x0009D32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599990, XrefRangeEnd = 599992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x0009F180 File Offset: 0x0009D380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x0009F1C4 File Offset: 0x0009D3C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599992, XrefRangeEnd = 599993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetNtlm()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_ResetNtlm_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x0009F208 File Offset: 0x0009D408
		// (set) Token: 0x06001F8B RID: 8075 RVA: 0x0009F258 File Offset: 0x0009D458
		public unsafe bool NtlmAuthenticated
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_get_NtlmAuthenticated_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_set_NtlmAuthenticated_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x0009F2AC File Offset: 0x0009D4AC
		// (set) Token: 0x06001F8D RID: 8077 RVA: 0x0009F304 File Offset: 0x0009D504
		public unsafe NetworkCredential NtlmCredential
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_get_NtlmCredential_Internal_get_NetworkCredential_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NetworkCredential>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_set_NtlmCredential_Internal_set_Void_NetworkCredential_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001F8E RID: 8078 RVA: 0x0009F360 File Offset: 0x0009D560
		// (set) Token: 0x06001F8F RID: 8079 RVA: 0x0009F3B0 File Offset: 0x0009D5B0
		public unsafe bool UnsafeAuthenticatedConnectionSharing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_get_UnsafeAuthenticatedConnectionSharing_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.NativeMethodInfoPtr_set_UnsafeAuthenticatedConnectionSharing_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0009F404 File Offset: 0x0009D604
		// Note: this type is marked as 'beforefieldinit'.
		static WebConnection()
		{
			Il2CppClassPointerStore<WebConnection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebConnection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnection>.NativeClassPtr);
			WebConnection.NativeFieldInfoPtr_ntlm_credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "ntlm_credentials");
			WebConnection.NativeFieldInfoPtr_ntlm_authenticated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "ntlm_authenticated");
			WebConnection.NativeFieldInfoPtr_unsafe_sharing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "unsafe_sharing");
			WebConnection.NativeFieldInfoPtr_networkStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "networkStream");
			WebConnection.NativeFieldInfoPtr_socket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "socket");
			WebConnection.NativeFieldInfoPtr_monoTlsStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "monoTlsStream");
			WebConnection.NativeFieldInfoPtr_tunnel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "tunnel");
			WebConnection.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "disposed");
			WebConnection.NativeFieldInfoPtr_field_Private_ServicePoint_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "<ServicePoint>k__BackingField");
			WebConnection.NativeFieldInfoPtr_idleSince = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "idleSince");
			WebConnection.NativeFieldInfoPtr_currentOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "currentOperation");
			WebConnection.NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667166);
			WebConnection.NativeMethodInfoPtr__ctor_Public_Void_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667167);
			WebConnection.NativeMethodInfoPtr_CanReuse_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667168);
			WebConnection.NativeMethodInfoPtr_CheckReusable_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667169);
			WebConnection.NativeMethodInfoPtr_Connect_Private_Task_WebOperation_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667170);
			WebConnection.NativeMethodInfoPtr_CreateStream_Private_Task_1_Boolean_WebOperation_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667171);
			WebConnection.NativeMethodInfoPtr_InitConnection_Internal_Task_1_WebRequestStream_WebOperation_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667172);
			WebConnection.NativeMethodInfoPtr_GetException_Internal_Static_WebException_WebExceptionStatus_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667173);
			WebConnection.NativeMethodInfoPtr_ReadLine_Internal_Static_Boolean_Il2CppStructArray_1_Byte_byref_Int32_Int32_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667174);
			WebConnection.NativeMethodInfoPtr_CanReuseConnection_Internal_Boolean_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667175);
			WebConnection.NativeMethodInfoPtr_PrepareSharingNtlm_Private_Boolean_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667176);
			WebConnection.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667177);
			WebConnection.NativeMethodInfoPtr_Close_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667178);
			WebConnection.NativeMethodInfoPtr_CloseSocket_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667179);
			WebConnection.NativeMethodInfoPtr_get_Closed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667180);
			WebConnection.NativeMethodInfoPtr_get_IdleSince_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667181);
			WebConnection.NativeMethodInfoPtr_StartOperation_Public_Boolean_WebOperation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667182);
			WebConnection.NativeMethodInfoPtr_Continue_Public_Boolean_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667183);
			WebConnection.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667184);
			WebConnection.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667185);
			WebConnection.NativeMethodInfoPtr_ResetNtlm_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667186);
			WebConnection.NativeMethodInfoPtr_get_NtlmAuthenticated_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667187);
			WebConnection.NativeMethodInfoPtr_set_NtlmAuthenticated_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667188);
			WebConnection.NativeMethodInfoPtr_get_NtlmCredential_Internal_get_NetworkCredential_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667189);
			WebConnection.NativeMethodInfoPtr_set_NtlmCredential_Internal_set_Void_NetworkCredential_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667190);
			WebConnection.NativeMethodInfoPtr_get_UnsafeAuthenticatedConnectionSharing_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667191);
			WebConnection.NativeMethodInfoPtr_set_UnsafeAuthenticatedConnectionSharing_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, 100667192);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x0000257C File Offset: 0x0000077C
		public WebConnection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001F92 RID: 8082 RVA: 0x0009F72C File Offset: 0x0009D92C
		// (set) Token: 0x06001F93 RID: 8083 RVA: 0x0009F760 File Offset: 0x0009D960
		public unsafe NetworkCredential ntlm_credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_ntlm_credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetworkCredential>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_ntlm_credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x0009F788 File Offset: 0x0009D988
		// (set) Token: 0x06001F95 RID: 8085 RVA: 0x0009F7B0 File Offset: 0x0009D9B0
		public unsafe bool ntlm_authenticated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_ntlm_authenticated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_ntlm_authenticated)) = value;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001F96 RID: 8086 RVA: 0x0009F7D4 File Offset: 0x0009D9D4
		// (set) Token: 0x06001F97 RID: 8087 RVA: 0x0009F7FC File Offset: 0x0009D9FC
		public unsafe bool unsafe_sharing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_unsafe_sharing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_unsafe_sharing)) = value;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001F98 RID: 8088 RVA: 0x0009F820 File Offset: 0x0009DA20
		// (set) Token: 0x06001F99 RID: 8089 RVA: 0x0009F854 File Offset: 0x0009DA54
		public unsafe Stream networkStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_networkStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_networkStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x0009F87C File Offset: 0x0009DA7C
		// (set) Token: 0x06001F9B RID: 8091 RVA: 0x0009F8B0 File Offset: 0x0009DAB0
		public unsafe Socket socket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_socket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_socket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06001F9C RID: 8092 RVA: 0x0009F8D8 File Offset: 0x0009DAD8
		// (set) Token: 0x06001F9D RID: 8093 RVA: 0x0009F90C File Offset: 0x0009DB0C
		public unsafe MonoTlsStream monoTlsStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_monoTlsStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_monoTlsStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x0009F934 File Offset: 0x0009DB34
		// (set) Token: 0x06001F9F RID: 8095 RVA: 0x0009F968 File Offset: 0x0009DB68
		public unsafe WebConnectionTunnel tunnel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_tunnel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnectionTunnel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_tunnel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06001FA0 RID: 8096 RVA: 0x0009F990 File Offset: 0x0009DB90
		// (set) Token: 0x06001FA1 RID: 8097 RVA: 0x0009F9B8 File Offset: 0x0009DBB8
		public unsafe int disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x0009F9DC File Offset: 0x0009DBDC
		// (set) Token: 0x06001FA3 RID: 8099 RVA: 0x0009FA10 File Offset: 0x0009DC10
		public unsafe ServicePoint field_Private_ServicePoint_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_field_Private_ServicePoint_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_field_Private_ServicePoint_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x0009FA38 File Offset: 0x0009DC38
		// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x0009FA60 File Offset: 0x0009DC60
		public unsafe DateTime idleSince
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_idleSince);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_idleSince)) = value;
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x0009FA84 File Offset: 0x0009DC84
		// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x0009FAB8 File Offset: 0x0009DCB8
		public unsafe WebOperation currentOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_currentOperation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection.NativeFieldInfoPtr_currentOperation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400191F RID: 6431
		private static readonly IntPtr NativeFieldInfoPtr_ntlm_credentials;

		// Token: 0x04001920 RID: 6432
		private static readonly IntPtr NativeFieldInfoPtr_ntlm_authenticated;

		// Token: 0x04001921 RID: 6433
		private static readonly IntPtr NativeFieldInfoPtr_unsafe_sharing;

		// Token: 0x04001922 RID: 6434
		private static readonly IntPtr NativeFieldInfoPtr_networkStream;

		// Token: 0x04001923 RID: 6435
		private static readonly IntPtr NativeFieldInfoPtr_socket;

		// Token: 0x04001924 RID: 6436
		private static readonly IntPtr NativeFieldInfoPtr_monoTlsStream;

		// Token: 0x04001925 RID: 6437
		private static readonly IntPtr NativeFieldInfoPtr_tunnel;

		// Token: 0x04001926 RID: 6438
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04001927 RID: 6439
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServicePoint_0;

		// Token: 0x04001928 RID: 6440
		private static readonly IntPtr NativeFieldInfoPtr_idleSince;

		// Token: 0x04001929 RID: 6441
		private static readonly IntPtr NativeFieldInfoPtr_currentOperation;

		// Token: 0x0400192A RID: 6442
		private static readonly IntPtr NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0;

		// Token: 0x0400192B RID: 6443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ServicePoint_0;

		// Token: 0x0400192C RID: 6444
		private static readonly IntPtr NativeMethodInfoPtr_CanReuse_Private_Boolean_0;

		// Token: 0x0400192D RID: 6445
		private static readonly IntPtr NativeMethodInfoPtr_CheckReusable_Private_Boolean_0;

		// Token: 0x0400192E RID: 6446
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Private_Task_WebOperation_CancellationToken_0;

		// Token: 0x0400192F RID: 6447
		private static readonly IntPtr NativeMethodInfoPtr_CreateStream_Private_Task_1_Boolean_WebOperation_Boolean_CancellationToken_0;

		// Token: 0x04001930 RID: 6448
		private static readonly IntPtr NativeMethodInfoPtr_InitConnection_Internal_Task_1_WebRequestStream_WebOperation_CancellationToken_0;

		// Token: 0x04001931 RID: 6449
		private static readonly IntPtr NativeMethodInfoPtr_GetException_Internal_Static_WebException_WebExceptionStatus_Exception_0;

		// Token: 0x04001932 RID: 6450
		private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Internal_Static_Boolean_Il2CppStructArray_1_Byte_byref_Int32_Int32_byref_String_0;

		// Token: 0x04001933 RID: 6451
		private static readonly IntPtr NativeMethodInfoPtr_CanReuseConnection_Internal_Boolean_WebOperation_0;

		// Token: 0x04001934 RID: 6452
		private static readonly IntPtr NativeMethodInfoPtr_PrepareSharingNtlm_Private_Boolean_WebOperation_0;

		// Token: 0x04001935 RID: 6453
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04001936 RID: 6454
		private static readonly IntPtr NativeMethodInfoPtr_Close_Private_Void_Boolean_0;

		// Token: 0x04001937 RID: 6455
		private static readonly IntPtr NativeMethodInfoPtr_CloseSocket_Private_Void_0;

		// Token: 0x04001938 RID: 6456
		private static readonly IntPtr NativeMethodInfoPtr_get_Closed_Public_get_Boolean_0;

		// Token: 0x04001939 RID: 6457
		private static readonly IntPtr NativeMethodInfoPtr_get_IdleSince_Public_get_DateTime_0;

		// Token: 0x0400193A RID: 6458
		private static readonly IntPtr NativeMethodInfoPtr_StartOperation_Public_Boolean_WebOperation_Boolean_0;

		// Token: 0x0400193B RID: 6459
		private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Boolean_WebOperation_0;

		// Token: 0x0400193C RID: 6460
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x0400193D RID: 6461
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400193E RID: 6462
		private static readonly IntPtr NativeMethodInfoPtr_ResetNtlm_Private_Void_0;

		// Token: 0x0400193F RID: 6463
		private static readonly IntPtr NativeMethodInfoPtr_get_NtlmAuthenticated_Internal_get_Boolean_0;

		// Token: 0x04001940 RID: 6464
		private static readonly IntPtr NativeMethodInfoPtr_set_NtlmAuthenticated_Internal_set_Void_Boolean_0;

		// Token: 0x04001941 RID: 6465
		private static readonly IntPtr NativeMethodInfoPtr_get_NtlmCredential_Internal_get_NetworkCredential_0;

		// Token: 0x04001942 RID: 6466
		private static readonly IntPtr NativeMethodInfoPtr_set_NtlmCredential_Internal_set_Void_NetworkCredential_0;

		// Token: 0x04001943 RID: 6467
		private static readonly IntPtr NativeMethodInfoPtr_get_UnsafeAuthenticatedConnectionSharing_Internal_get_Boolean_0;

		// Token: 0x04001944 RID: 6468
		private static readonly IntPtr NativeMethodInfoPtr_set_UnsafeAuthenticatedConnectionSharing_Internal_set_Void_Boolean_0;

		// Token: 0x02000218 RID: 536
		[ObfuscatedName("System.Net.WebConnection/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique : Object
		{
			// Token: 0x06001FA8 RID: 8104 RVA: 0x0009FAE0 File Offset: 0x0009DCE0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FA9 RID: 8105 RVA: 0x0009FB2C File Offset: 0x0009DD2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599578, XrefRangeEnd = 599583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult _Connect_b__16_0(IPEndPoint targetEndPoint, AsyncCallback callback, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetEndPoint);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeMethodInfoPtr__Connect_b__16_0_Internal_IAsyncResult_IPEndPoint_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06001FAA RID: 8106 RVA: 0x0009FBCC File Offset: 0x0009DDCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599583, XrefRangeEnd = 599591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Connect_b__16_1(IAsyncResult asyncResult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeMethodInfoPtr__Connect_b__16_1_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001FAB RID: 8107 RVA: 0x0009FC28 File Offset: 0x0009DE28
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique()
			{
				Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr);
				WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr, "<>9");
				WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr, "<>9__16_0");
				WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9__16_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr, "<>9__16_1");
				WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr, 100667194);
				WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeMethodInfoPtr__Connect_b__16_0_Internal_IAsyncResult_IPEndPoint_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr, 100667195);
				WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeMethodInfoPtr__Connect_b__16_1_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>.NativeClassPtr, 100667196);
			}

			// Token: 0x06001FAC RID: 8108 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170009DF RID: 2527
			// (get) Token: 0x06001FAD RID: 8109 RVA: 0x0009FCCC File Offset: 0x0009DECC
			// (set) Token: 0x06001FAE RID: 8110 RVA: 0x0009FCF7 File Offset: 0x0009DEF7
			public unsafe static WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009E0 RID: 2528
			// (get) Token: 0x06001FAF RID: 8111 RVA: 0x0009FD0C File Offset: 0x0009DF0C
			// (set) Token: 0x06001FB0 RID: 8112 RVA: 0x0009FD37 File Offset: 0x0009DF37
			public unsafe static Func<IPEndPoint, AsyncCallback, Object, IAsyncResult> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IPEndPoint, AsyncCallback, Object, IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009E1 RID: 2529
			// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x0009FD4C File Offset: 0x0009DF4C
			// (set) Token: 0x06001FB2 RID: 8114 RVA: 0x0009FD77 File Offset: 0x0009DF77
			public unsafe static Action<IAsyncResult> __9__16_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9__16_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WebConnection.ObjectCompilerGeneratedNPrivateSealedObFu4IPAsIAObAc1IAUnique.NativeFieldInfoPtr___9__16_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001945 RID: 6469
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001946 RID: 6470
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x04001947 RID: 6471
			private static readonly IntPtr NativeFieldInfoPtr___9__16_1;

			// Token: 0x04001948 RID: 6472
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001949 RID: 6473
			private static readonly IntPtr NativeMethodInfoPtr__Connect_b__16_0_Internal_IAsyncResult_IPEndPoint_AsyncCallback_Object_0;

			// Token: 0x0400194A RID: 6474
			private static readonly IntPtr NativeMethodInfoPtr__Connect_b__16_1_Internal_Void_IAsyncResult_0;
		}

		// Token: 0x02000219 RID: 537
		[ObfuscatedName("System.Net.WebConnection/<Connect>d__16")]
		public sealed class _Connect_d__16 : ValueType
		{
			// Token: 0x06001FB3 RID: 8115 RVA: 0x0009FD8C File Offset: 0x0009DF8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599591, XrefRangeEnd = 599647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection._Connect_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FB4 RID: 8116 RVA: 0x0009FDD4 File Offset: 0x0009DFD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599647, XrefRangeEnd = 599651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection._Connect_d__16.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001FB5 RID: 8117 RVA: 0x0009FE34 File Offset: 0x0009E034
			// Note: this type is marked as 'beforefieldinit'.
			static _Connect_d__16()
			{
				Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "<Connect>d__16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr);
				WebConnection._Connect_d__16.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<>1__state");
				WebConnection._Connect_d__16.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<>t__builder");
				WebConnection._Connect_d__16.NativeFieldInfoPtr_field_Public_WebConnection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<>4__this");
				WebConnection._Connect_d__16.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "operation");
				WebConnection._Connect_d__16.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "cancellationToken");
				WebConnection._Connect_d__16.NativeFieldInfoPtr__connectException_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<connectException>5__2");
				WebConnection._Connect_d__16.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<>7__wrap2");
				WebConnection._Connect_d__16.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<>7__wrap3");
				WebConnection._Connect_d__16.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, "<>u__1");
				WebConnection._Connect_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, 100667197);
				WebConnection._Connect_d__16.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr, 100667198);
			}

			// Token: 0x06001FB6 RID: 8118 RVA: 0x000042F3 File Offset: 0x000024F3
			public _Connect_d__16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001FB7 RID: 8119 RVA: 0x0009FF3B File Offset: 0x0009E13B
			public _Connect_d__16()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnection._Connect_d__16>.NativeClassPtr))
			{
			}

			// Token: 0x170009E2 RID: 2530
			// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x0009FF50 File Offset: 0x0009E150
			// (set) Token: 0x06001FB9 RID: 8121 RVA: 0x0009FF78 File Offset: 0x0009E178
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170009E3 RID: 2531
			// (get) Token: 0x06001FBA RID: 8122 RVA: 0x0009FF9C File Offset: 0x0009E19C
			// (set) Token: 0x06001FBB RID: 8123 RVA: 0x0009FFCE File Offset: 0x0009E1CE
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009E4 RID: 2532
			// (get) Token: 0x06001FBC RID: 8124 RVA: 0x000A0004 File Offset: 0x0009E204
			// (set) Token: 0x06001FBD RID: 8125 RVA: 0x000A0038 File Offset: 0x0009E238
			public unsafe WebConnection field_Public_WebConnection_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_field_Public_WebConnection_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_field_Public_WebConnection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009E5 RID: 2533
			// (get) Token: 0x06001FBE RID: 8126 RVA: 0x000A0060 File Offset: 0x0009E260
			// (set) Token: 0x06001FBF RID: 8127 RVA: 0x000A0094 File Offset: 0x0009E294
			public unsafe WebOperation operation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_operation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_operation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009E6 RID: 2534
			// (get) Token: 0x06001FC0 RID: 8128 RVA: 0x000A00BC File Offset: 0x0009E2BC
			// (set) Token: 0x06001FC1 RID: 8129 RVA: 0x000A00EE File Offset: 0x0009E2EE
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009E7 RID: 2535
			// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x000A0124 File Offset: 0x0009E324
			// (set) Token: 0x06001FC3 RID: 8131 RVA: 0x000A0158 File Offset: 0x0009E358
			public unsafe Exception _connectException_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr__connectException_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr__connectException_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009E8 RID: 2536
			// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x000A0180 File Offset: 0x0009E380
			// (set) Token: 0x06001FC5 RID: 8133 RVA: 0x000A01B4 File Offset: 0x0009E3B4
			public unsafe Il2CppReferenceArray<IPAddress> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009E9 RID: 2537
			// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x000A01DC File Offset: 0x0009E3DC
			// (set) Token: 0x06001FC7 RID: 8135 RVA: 0x000A0204 File Offset: 0x0009E404
			public unsafe int __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___7__wrap3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___7__wrap3)) = value;
				}
			}

			// Token: 0x170009EA RID: 2538
			// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x000A0228 File Offset: 0x0009E428
			// (set) Token: 0x06001FC9 RID: 8137 RVA: 0x000A025A File Offset: 0x0009E45A
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._Connect_d__16.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400194B RID: 6475
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400194C RID: 6476
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400194D RID: 6477
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebConnection_0;

			// Token: 0x0400194E RID: 6478
			private static readonly IntPtr NativeFieldInfoPtr_operation;

			// Token: 0x0400194F RID: 6479
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001950 RID: 6480
			private static readonly IntPtr NativeFieldInfoPtr__connectException_5__2;

			// Token: 0x04001951 RID: 6481
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04001952 RID: 6482
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x04001953 RID: 6483
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001954 RID: 6484
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001955 RID: 6485
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200021A RID: 538
		[ObfuscatedName("System.Net.WebConnection/<CreateStream>d__18")]
		public sealed class _CreateStream_d__18 : ValueType
		{
			// Token: 0x06001FCA RID: 8138 RVA: 0x000A0290 File Offset: 0x0009E490
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599651, XrefRangeEnd = 599720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection._CreateStream_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FCB RID: 8139 RVA: 0x000A02D8 File Offset: 0x0009E4D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599720, XrefRangeEnd = 599726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection._CreateStream_d__18.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001FCC RID: 8140 RVA: 0x000A0338 File Offset: 0x0009E538
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateStream_d__18()
			{
				Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "<CreateStream>d__18");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr);
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "<>1__state");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "<>t__builder");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr_field_Public_WebConnection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "<>4__this");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "operation");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr_reused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "reused");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "cancellationToken");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "<stream>5__2");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "<>u__1");
				WebConnection._CreateStream_d__18.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, "<>u__2");
				WebConnection._CreateStream_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, 100667199);
				WebConnection._CreateStream_d__18.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr, 100667200);
			}

			// Token: 0x06001FCD RID: 8141 RVA: 0x000042F3 File Offset: 0x000024F3
			public _CreateStream_d__18(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001FCE RID: 8142 RVA: 0x000A043F File Offset: 0x0009E63F
			public _CreateStream_d__18()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnection._CreateStream_d__18>.NativeClassPtr))
			{
			}

			// Token: 0x170009EB RID: 2539
			// (get) Token: 0x06001FCF RID: 8143 RVA: 0x000A0454 File Offset: 0x0009E654
			// (set) Token: 0x06001FD0 RID: 8144 RVA: 0x000A047C File Offset: 0x0009E67C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170009EC RID: 2540
			// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x000A04A0 File Offset: 0x0009E6A0
			// (set) Token: 0x06001FD2 RID: 8146 RVA: 0x000A04D4 File Offset: 0x0009E6D4
			public unsafe AsyncTaskMethodBuilder<bool> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009ED RID: 2541
			// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x000A04FC File Offset: 0x0009E6FC
			// (set) Token: 0x06001FD4 RID: 8148 RVA: 0x000A0530 File Offset: 0x0009E730
			public unsafe WebConnection field_Public_WebConnection_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_field_Public_WebConnection_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_field_Public_WebConnection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009EE RID: 2542
			// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x000A0558 File Offset: 0x0009E758
			// (set) Token: 0x06001FD6 RID: 8150 RVA: 0x000A058C File Offset: 0x0009E78C
			public unsafe WebOperation operation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_operation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_operation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009EF RID: 2543
			// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x000A05B4 File Offset: 0x0009E7B4
			// (set) Token: 0x06001FD8 RID: 8152 RVA: 0x000A05DC File Offset: 0x0009E7DC
			public unsafe bool reused
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_reused);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_reused)) = value;
				}
			}

			// Token: 0x170009F0 RID: 2544
			// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x000A0600 File Offset: 0x0009E800
			// (set) Token: 0x06001FDA RID: 8154 RVA: 0x000A0632 File Offset: 0x0009E832
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009F1 RID: 2545
			// (get) Token: 0x06001FDB RID: 8155 RVA: 0x000A0668 File Offset: 0x0009E868
			// (set) Token: 0x06001FDC RID: 8156 RVA: 0x000A069C File Offset: 0x0009E89C
			public unsafe NetworkStream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetworkStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009F2 RID: 2546
			// (get) Token: 0x06001FDD RID: 8157 RVA: 0x000A06C4 File Offset: 0x0009E8C4
			// (set) Token: 0x06001FDE RID: 8158 RVA: 0x000A06F6 File Offset: 0x0009E8F6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009F3 RID: 2547
			// (get) Token: 0x06001FDF RID: 8159 RVA: 0x000A072C File Offset: 0x0009E92C
			// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x000A0760 File Offset: 0x0009E960
			public unsafe ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._CreateStream_d__18.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001956 RID: 6486
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001957 RID: 6487
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001958 RID: 6488
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebConnection_0;

			// Token: 0x04001959 RID: 6489
			private static readonly IntPtr NativeFieldInfoPtr_operation;

			// Token: 0x0400195A RID: 6490
			private static readonly IntPtr NativeFieldInfoPtr_reused;

			// Token: 0x0400195B RID: 6491
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400195C RID: 6492
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x0400195D RID: 6493
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400195E RID: 6494
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400195F RID: 6495
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001960 RID: 6496
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200021B RID: 539
		[ObfuscatedName("System.Net.WebConnection/<InitConnection>d__19")]
		public sealed class _InitConnection_d__19 : ValueType
		{
			// Token: 0x06001FE1 RID: 8161 RVA: 0x000A0788 File Offset: 0x0009E988
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599726, XrefRangeEnd = 599797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection._InitConnection_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FE2 RID: 8162 RVA: 0x000A07D0 File Offset: 0x0009E9D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599797, XrefRangeEnd = 599803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnection._InitConnection_d__19.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001FE3 RID: 8163 RVA: 0x000A0830 File Offset: 0x0009EA30
			// Note: this type is marked as 'beforefieldinit'.
			static _InitConnection_d__19()
			{
				Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebConnection>.NativeClassPtr, "<InitConnection>d__19");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr);
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "<>1__state");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "<>t__builder");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "operation");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "cancellationToken");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr_field_Public_WebConnection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "<>4__this");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr__reused_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "<reused>5__2");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "<>u__1");
				WebConnection._InitConnection_d__19.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, "<>u__2");
				WebConnection._InitConnection_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, 100667201);
				WebConnection._InitConnection_d__19.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr, 100667202);
			}

			// Token: 0x06001FE4 RID: 8164 RVA: 0x000042F3 File Offset: 0x000024F3
			public _InitConnection_d__19(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001FE5 RID: 8165 RVA: 0x000A0923 File Offset: 0x0009EB23
			public _InitConnection_d__19()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnection._InitConnection_d__19>.NativeClassPtr))
			{
			}

			// Token: 0x170009F4 RID: 2548
			// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x000A0938 File Offset: 0x0009EB38
			// (set) Token: 0x06001FE7 RID: 8167 RVA: 0x000A0960 File Offset: 0x0009EB60
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170009F5 RID: 2549
			// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x000A0984 File Offset: 0x0009EB84
			// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x000A09B8 File Offset: 0x0009EBB8
			public unsafe AsyncTaskMethodBuilder<WebRequestStream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<WebRequestStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009F6 RID: 2550
			// (get) Token: 0x06001FEA RID: 8170 RVA: 0x000A09E0 File Offset: 0x0009EBE0
			// (set) Token: 0x06001FEB RID: 8171 RVA: 0x000A0A14 File Offset: 0x0009EC14
			public unsafe WebOperation operation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_operation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_operation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009F7 RID: 2551
			// (get) Token: 0x06001FEC RID: 8172 RVA: 0x000A0A3C File Offset: 0x0009EC3C
			// (set) Token: 0x06001FED RID: 8173 RVA: 0x000A0A6E File Offset: 0x0009EC6E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009F8 RID: 2552
			// (get) Token: 0x06001FEE RID: 8174 RVA: 0x000A0AA4 File Offset: 0x0009ECA4
			// (set) Token: 0x06001FEF RID: 8175 RVA: 0x000A0AD8 File Offset: 0x0009ECD8
			public unsafe WebConnection field_Public_WebConnection_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_field_Public_WebConnection_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr_field_Public_WebConnection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009F9 RID: 2553
			// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x000A0B00 File Offset: 0x0009ED00
			// (set) Token: 0x06001FF1 RID: 8177 RVA: 0x000A0B28 File Offset: 0x0009ED28
			public unsafe bool _reused_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr__reused_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr__reused_5__2)) = value;
				}
			}

			// Token: 0x170009FA RID: 2554
			// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x000A0B4C File Offset: 0x0009ED4C
			// (set) Token: 0x06001FF3 RID: 8179 RVA: 0x000A0B7E File Offset: 0x0009ED7E
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009FB RID: 2555
			// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x000A0BB4 File Offset: 0x0009EDB4
			// (set) Token: 0x06001FF5 RID: 8181 RVA: 0x000A0BE8 File Offset: 0x0009EDE8
			public unsafe ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnection._InitConnection_d__19.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001961 RID: 6497
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001962 RID: 6498
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001963 RID: 6499
			private static readonly IntPtr NativeFieldInfoPtr_operation;

			// Token: 0x04001964 RID: 6500
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001965 RID: 6501
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebConnection_0;

			// Token: 0x04001966 RID: 6502
			private static readonly IntPtr NativeFieldInfoPtr__reused_5__2;

			// Token: 0x04001967 RID: 6503
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001968 RID: 6504
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001969 RID: 6505
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400196A RID: 6506
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
