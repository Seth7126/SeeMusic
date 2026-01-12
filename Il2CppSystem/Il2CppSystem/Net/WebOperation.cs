using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x02000221 RID: 545
	public class WebOperation : Object
	{
		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000A36C4 File Offset: 0x000A18C4
		public unsafe HttpWebRequest Request
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_Request_Public_get_HttpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x000A371C File Offset: 0x000A191C
		// (set) Token: 0x06002084 RID: 8324 RVA: 0x000A3774 File Offset: 0x000A1974
		public unsafe WebConnection Connection
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_Connection_Public_get_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebConnection>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_set_Connection_Private_set_Void_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x000A37D0 File Offset: 0x000A19D0
		// (set) Token: 0x06002086 RID: 8326 RVA: 0x000A3828 File Offset: 0x000A1A28
		public unsafe ServicePoint ServicePoint
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_set_ServicePoint_Private_set_Void_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x000A3884 File Offset: 0x000A1A84
		public unsafe BufferOffsetSize WriteBuffer
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_WriteBuffer_Public_get_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr3) : null;
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x000A38DC File Offset: 0x000A1ADC
		public unsafe bool IsNtlmChallenge
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_IsNtlmChallenge_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000A392C File Offset: 0x000A1B2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 600616, RefRangeEnd = 600618, XrefRangeStart = 600581, XrefRangeEnd = 600616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebOperation(HttpWebRequest request, BufferOffsetSize writeBuffer, bool isNtlmChallenge, CancellationToken cancellationToken)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebOperation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writeBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNtlmChallenge;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_BufferOffsetSize_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x000A39D8 File Offset: 0x000A1BD8
		public unsafe bool Aborted
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 600620, RefRangeEnd = 600621, XrefRangeStart = 600618, XrefRangeEnd = 600620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_Aborted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x000A3A28 File Offset: 0x000A1C28
		public unsafe bool Closed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600621, XrefRangeEnd = 600623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_Closed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000A3A78 File Offset: 0x000A1C78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 600627, RefRangeEnd = 600628, XrefRangeStart = 600623, XrefRangeEnd = 600627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Abort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_Abort_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000A3ABC File Offset: 0x000A1CBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 600631, RefRangeEnd = 600634, XrefRangeStart = 600628, XrefRangeEnd = 600631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000A3B00 File Offset: 0x000A1D00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 600648, RefRangeEnd = 600652, XrefRangeStart = 600634, XrefRangeEnd = 600648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCanceled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_SetCanceled_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000A3B44 File Offset: 0x000A1D44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 600662, RefRangeEnd = 600664, XrefRangeStart = 600652, XrefRangeEnd = 600662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetError(Exception error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_SetError_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000A3BA0 File Offset: 0x000A1DA0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 600676, RefRangeEnd = 600684, XrefRangeStart = 600664, XrefRangeEnd = 600676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<ExceptionDispatchInfo, bool> SetDisposed(ref ExceptionDispatchInfo field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(field);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_SetDisposed_Private_ValueTuple_2_ExceptionDispatchInfo_Boolean_byref_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				field = ((intPtr4 == 0) ? null : new ExceptionDispatchInfo(intPtr4));
				return new ValueTuple<ExceptionDispatchInfo, bool>(intPtr2);
			}
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000A3C24 File Offset: 0x000A1E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600684, XrefRangeEnd = 600690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionDispatchInfo CheckDisposed(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_CheckDisposed_Internal_ExceptionDispatchInfo_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000A3C98 File Offset: 0x000A1E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600690, XrefRangeEnd = 600695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000A3CDC File Offset: 0x000A1EDC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 600704, RefRangeEnd = 600711, XrefRangeStart = 600695, XrefRangeEnd = 600704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfDisposed(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000A3D3C File Offset: 0x000A1F3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 600716, RefRangeEnd = 600719, XrefRangeStart = 600711, XrefRangeEnd = 600716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfClosedOrDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_ThrowIfClosedOrDisposed_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000A3D80 File Offset: 0x000A1F80
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 600728, RefRangeEnd = 600745, XrefRangeStart = 600719, XrefRangeEnd = 600728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfClosedOrDisposed(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_ThrowIfClosedOrDisposed_Internal_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000A3DE0 File Offset: 0x000A1FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600745, XrefRangeEnd = 600748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionDispatchInfo CheckThrowDisposed(bool throwIt, ref ExceptionDispatchInfo field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref throwIt;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(field);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_CheckThrowDisposed_Private_ExceptionDispatchInfo_Boolean_byref_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			field = ((intPtr4 == 0) ? null : new ExceptionDispatchInfo(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr5) : null;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000A3E80 File Offset: 0x000A2080
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 600766, RefRangeEnd = 600768, XrefRangeStart = 600748, XrefRangeEnd = 600766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRequest(ServicePoint servicePoint, WebConnection connection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(servicePoint);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(connection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_RegisterRequest_Internal_Void_ServicePoint_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000A3EF4 File Offset: 0x000A20F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 600773, RefRangeEnd = 600774, XrefRangeStart = 600768, XrefRangeEnd = 600773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPriorityRequest(WebOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_SetPriorityRequest_Public_Void_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000A3F50 File Offset: 0x000A2150
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 600788, RefRangeEnd = 600789, XrefRangeStart = 600774, XrefRangeEnd = 600788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> GetRequestStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_GetRequestStream_Public_Task_1_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x000A3FA8 File Offset: 0x000A21A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 600793, RefRangeEnd = 600794, XrefRangeStart = 600789, XrefRangeEnd = 600793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<WebRequestStream> GetRequestStreamInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_GetRequestStreamInternal_Internal_Task_1_WebRequestStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<WebRequestStream>>(intPtr3) : null;
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000A4000 File Offset: 0x000A2200
		public unsafe WebRequestStream WriteStream
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 600799, RefRangeEnd = 600800, XrefRangeStart = 600794, XrefRangeEnd = 600799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_WriteStream_Public_get_WebRequestStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr3) : null;
			}
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000A4058 File Offset: 0x000A2258
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 600804, RefRangeEnd = 600805, XrefRangeStart = 600800, XrefRangeEnd = 600804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<WebResponseStream> GetResponseStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_GetResponseStream_Public_Task_1_WebResponseStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<WebResponseStream>>(intPtr3) : null;
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x000A40B0 File Offset: 0x000A22B0
		public unsafe WebCompletionSource<ValueTuple<bool, WebOperation>> Finished
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_get_Finished_Internal_get_WebCompletionSource_1_ValueTuple_2_Boolean_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<ValueTuple<bool, WebOperation>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x000A4108 File Offset: 0x000A2308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600805, XrefRangeEnd = 600811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Run()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_Run_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x000A414C File Offset: 0x000A234C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600811, XrefRangeEnd = 600816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteRequestWritten(WebRequestStream stream, Exception error = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_CompleteRequestWritten_Internal_Void_WebRequestStream_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000A41C0 File Offset: 0x000A23C0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 600834, RefRangeEnd = 600841, XrefRangeStart = 600816, XrefRangeEnd = 600834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Finish(bool ok, Exception error = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ok;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr_Finish_Internal_Void_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000A422C File Offset: 0x000A242C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600841, XrefRangeEnd = 600842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RegisterRequest_b__48_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation.NativeMethodInfoPtr__RegisterRequest_b__48_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000A4270 File Offset: 0x000A2470
		// Note: this type is marked as 'beforefieldinit'.
		static WebOperation()
		{
			Il2CppClassPointerStore<WebOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebOperation>.NativeClassPtr);
			WebOperation.NativeFieldInfoPtr_field_Private_HttpWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<Request>k__BackingField");
			WebOperation.NativeFieldInfoPtr_field_Private_WebConnection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<Connection>k__BackingField");
			WebOperation.NativeFieldInfoPtr_field_Private_ServicePoint_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<ServicePoint>k__BackingField");
			WebOperation.NativeFieldInfoPtr_field_Private_BufferOffsetSize_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<WriteBuffer>k__BackingField");
			WebOperation.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<IsNtlmChallenge>k__BackingField");
			WebOperation.NativeFieldInfoPtr_cts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "cts");
			WebOperation.NativeFieldInfoPtr_requestTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "requestTask");
			WebOperation.NativeFieldInfoPtr_requestWrittenTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "requestWrittenTask");
			WebOperation.NativeFieldInfoPtr_responseTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "responseTask");
			WebOperation.NativeFieldInfoPtr_finishedTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "finishedTask");
			WebOperation.NativeFieldInfoPtr_writeStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "writeStream");
			WebOperation.NativeFieldInfoPtr_responseStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "responseStream");
			WebOperation.NativeFieldInfoPtr_disposedInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "disposedInfo");
			WebOperation.NativeFieldInfoPtr_closedInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "closedInfo");
			WebOperation.NativeFieldInfoPtr_priorityRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "priorityRequest");
			WebOperation.NativeFieldInfoPtr_requestSent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "requestSent");
			WebOperation.NativeFieldInfoPtr_finished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "finished");
			WebOperation.NativeMethodInfoPtr_get_Request_Public_get_HttpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667257);
			WebOperation.NativeMethodInfoPtr_get_Connection_Public_get_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667258);
			WebOperation.NativeMethodInfoPtr_set_Connection_Private_set_Void_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667259);
			WebOperation.NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667260);
			WebOperation.NativeMethodInfoPtr_set_ServicePoint_Private_set_Void_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667261);
			WebOperation.NativeMethodInfoPtr_get_WriteBuffer_Public_get_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667262);
			WebOperation.NativeMethodInfoPtr_get_IsNtlmChallenge_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667263);
			WebOperation.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_BufferOffsetSize_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667264);
			WebOperation.NativeMethodInfoPtr_get_Aborted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667265);
			WebOperation.NativeMethodInfoPtr_get_Closed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667266);
			WebOperation.NativeMethodInfoPtr_Abort_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667267);
			WebOperation.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667268);
			WebOperation.NativeMethodInfoPtr_SetCanceled_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667269);
			WebOperation.NativeMethodInfoPtr_SetError_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667270);
			WebOperation.NativeMethodInfoPtr_SetDisposed_Private_ValueTuple_2_ExceptionDispatchInfo_Boolean_byref_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667271);
			WebOperation.NativeMethodInfoPtr_CheckDisposed_Internal_ExceptionDispatchInfo_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667272);
			WebOperation.NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667273);
			WebOperation.NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667274);
			WebOperation.NativeMethodInfoPtr_ThrowIfClosedOrDisposed_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667275);
			WebOperation.NativeMethodInfoPtr_ThrowIfClosedOrDisposed_Internal_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667276);
			WebOperation.NativeMethodInfoPtr_CheckThrowDisposed_Private_ExceptionDispatchInfo_Boolean_byref_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667277);
			WebOperation.NativeMethodInfoPtr_RegisterRequest_Internal_Void_ServicePoint_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667278);
			WebOperation.NativeMethodInfoPtr_SetPriorityRequest_Public_Void_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667279);
			WebOperation.NativeMethodInfoPtr_GetRequestStream_Public_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667280);
			WebOperation.NativeMethodInfoPtr_GetRequestStreamInternal_Internal_Task_1_WebRequestStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667281);
			WebOperation.NativeMethodInfoPtr_get_WriteStream_Public_get_WebRequestStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667282);
			WebOperation.NativeMethodInfoPtr_GetResponseStream_Public_Task_1_WebResponseStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667283);
			WebOperation.NativeMethodInfoPtr_get_Finished_Internal_get_WebCompletionSource_1_ValueTuple_2_Boolean_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667284);
			WebOperation.NativeMethodInfoPtr_Run_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667285);
			WebOperation.NativeMethodInfoPtr_CompleteRequestWritten_Internal_Void_WebRequestStream_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667286);
			WebOperation.NativeMethodInfoPtr_Finish_Internal_Void_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667287);
			WebOperation.NativeMethodInfoPtr__RegisterRequest_b__48_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, 100667288);
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x0000257C File Offset: 0x0000077C
		public WebOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000A4674 File Offset: 0x000A2874
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x000A46A8 File Offset: 0x000A28A8
		public unsafe HttpWebRequest field_Private_HttpWebRequest_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_HttpWebRequest_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_HttpWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000A46D0 File Offset: 0x000A28D0
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x000A4704 File Offset: 0x000A2904
		public unsafe WebConnection field_Private_WebConnection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_WebConnection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_WebConnection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000A472C File Offset: 0x000A292C
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x000A4760 File Offset: 0x000A2960
		public unsafe ServicePoint field_Private_ServicePoint_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_ServicePoint_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_ServicePoint_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x000A4788 File Offset: 0x000A2988
		// (set) Token: 0x060020AB RID: 8363 RVA: 0x000A47BC File Offset: 0x000A29BC
		public unsafe BufferOffsetSize field_Private_BufferOffsetSize_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_BufferOffsetSize_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_BufferOffsetSize_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x000A47E4 File Offset: 0x000A29E4
		// (set) Token: 0x060020AD RID: 8365 RVA: 0x000A480C File Offset: 0x000A2A0C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x000A4830 File Offset: 0x000A2A30
		// (set) Token: 0x060020AF RID: 8367 RVA: 0x000A4864 File Offset: 0x000A2A64
		public unsafe CancellationTokenSource cts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_cts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_cts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x000A488C File Offset: 0x000A2A8C
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x000A48C0 File Offset: 0x000A2AC0
		public unsafe WebCompletionSource<WebRequestStream> requestTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_requestTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<WebRequestStream>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_requestTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x000A48E8 File Offset: 0x000A2AE8
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x000A491C File Offset: 0x000A2B1C
		public unsafe WebCompletionSource<WebRequestStream> requestWrittenTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_requestWrittenTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<WebRequestStream>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_requestWrittenTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x000A4944 File Offset: 0x000A2B44
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x000A4978 File Offset: 0x000A2B78
		public unsafe WebCompletionSource<WebResponseStream> responseTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_responseTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<WebResponseStream>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_responseTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000A49A0 File Offset: 0x000A2BA0
		// (set) Token: 0x060020B7 RID: 8375 RVA: 0x000A49D4 File Offset: 0x000A2BD4
		public unsafe WebCompletionSource<ValueTuple<bool, WebOperation>> finishedTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_finishedTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<ValueTuple<bool, WebOperation>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_finishedTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x000A49FC File Offset: 0x000A2BFC
		// (set) Token: 0x060020B9 RID: 8377 RVA: 0x000A4A30 File Offset: 0x000A2C30
		public unsafe WebRequestStream writeStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_writeStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_writeStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x000A4A58 File Offset: 0x000A2C58
		// (set) Token: 0x060020BB RID: 8379 RVA: 0x000A4A8C File Offset: 0x000A2C8C
		public unsafe WebResponseStream responseStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_responseStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_responseStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x060020BC RID: 8380 RVA: 0x000A4AB4 File Offset: 0x000A2CB4
		// (set) Token: 0x060020BD RID: 8381 RVA: 0x000A4AE8 File Offset: 0x000A2CE8
		public unsafe ExceptionDispatchInfo disposedInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_disposedInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_disposedInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x000A4B10 File Offset: 0x000A2D10
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x000A4B44 File Offset: 0x000A2D44
		public unsafe ExceptionDispatchInfo closedInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_closedInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_closedInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000A4B6C File Offset: 0x000A2D6C
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x000A4BA0 File Offset: 0x000A2DA0
		public unsafe WebOperation priorityRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_priorityRequest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_priorityRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x000A4BC8 File Offset: 0x000A2DC8
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x000A4BF0 File Offset: 0x000A2DF0
		public unsafe int requestSent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_requestSent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_requestSent)) = value;
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x000A4C14 File Offset: 0x000A2E14
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x000A4C3C File Offset: 0x000A2E3C
		public unsafe int finished
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_finished);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation.NativeFieldInfoPtr_finished)) = value;
			}
		}

		// Token: 0x040019CB RID: 6603
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HttpWebRequest_0;

		// Token: 0x040019CC RID: 6604
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_WebConnection_0;

		// Token: 0x040019CD RID: 6605
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServicePoint_0;

		// Token: 0x040019CE RID: 6606
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BufferOffsetSize_0;

		// Token: 0x040019CF RID: 6607
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040019D0 RID: 6608
		private static readonly IntPtr NativeFieldInfoPtr_cts;

		// Token: 0x040019D1 RID: 6609
		private static readonly IntPtr NativeFieldInfoPtr_requestTask;

		// Token: 0x040019D2 RID: 6610
		private static readonly IntPtr NativeFieldInfoPtr_requestWrittenTask;

		// Token: 0x040019D3 RID: 6611
		private static readonly IntPtr NativeFieldInfoPtr_responseTask;

		// Token: 0x040019D4 RID: 6612
		private static readonly IntPtr NativeFieldInfoPtr_finishedTask;

		// Token: 0x040019D5 RID: 6613
		private static readonly IntPtr NativeFieldInfoPtr_writeStream;

		// Token: 0x040019D6 RID: 6614
		private static readonly IntPtr NativeFieldInfoPtr_responseStream;

		// Token: 0x040019D7 RID: 6615
		private static readonly IntPtr NativeFieldInfoPtr_disposedInfo;

		// Token: 0x040019D8 RID: 6616
		private static readonly IntPtr NativeFieldInfoPtr_closedInfo;

		// Token: 0x040019D9 RID: 6617
		private static readonly IntPtr NativeFieldInfoPtr_priorityRequest;

		// Token: 0x040019DA RID: 6618
		private static readonly IntPtr NativeFieldInfoPtr_requestSent;

		// Token: 0x040019DB RID: 6619
		private static readonly IntPtr NativeFieldInfoPtr_finished;

		// Token: 0x040019DC RID: 6620
		private static readonly IntPtr NativeMethodInfoPtr_get_Request_Public_get_HttpWebRequest_0;

		// Token: 0x040019DD RID: 6621
		private static readonly IntPtr NativeMethodInfoPtr_get_Connection_Public_get_WebConnection_0;

		// Token: 0x040019DE RID: 6622
		private static readonly IntPtr NativeMethodInfoPtr_set_Connection_Private_set_Void_WebConnection_0;

		// Token: 0x040019DF RID: 6623
		private static readonly IntPtr NativeMethodInfoPtr_get_ServicePoint_Public_get_ServicePoint_0;

		// Token: 0x040019E0 RID: 6624
		private static readonly IntPtr NativeMethodInfoPtr_set_ServicePoint_Private_set_Void_ServicePoint_0;

		// Token: 0x040019E1 RID: 6625
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteBuffer_Public_get_BufferOffsetSize_0;

		// Token: 0x040019E2 RID: 6626
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNtlmChallenge_Public_get_Boolean_0;

		// Token: 0x040019E3 RID: 6627
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_BufferOffsetSize_Boolean_CancellationToken_0;

		// Token: 0x040019E4 RID: 6628
		private static readonly IntPtr NativeMethodInfoPtr_get_Aborted_Public_get_Boolean_0;

		// Token: 0x040019E5 RID: 6629
		private static readonly IntPtr NativeMethodInfoPtr_get_Closed_Public_get_Boolean_0;

		// Token: 0x040019E6 RID: 6630
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Public_Void_0;

		// Token: 0x040019E7 RID: 6631
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x040019E8 RID: 6632
		private static readonly IntPtr NativeMethodInfoPtr_SetCanceled_Private_Void_0;

		// Token: 0x040019E9 RID: 6633
		private static readonly IntPtr NativeMethodInfoPtr_SetError_Private_Void_Exception_0;

		// Token: 0x040019EA RID: 6634
		private static readonly IntPtr NativeMethodInfoPtr_SetDisposed_Private_ValueTuple_2_ExceptionDispatchInfo_Boolean_byref_ExceptionDispatchInfo_0;

		// Token: 0x040019EB RID: 6635
		private static readonly IntPtr NativeMethodInfoPtr_CheckDisposed_Internal_ExceptionDispatchInfo_CancellationToken_0;

		// Token: 0x040019EC RID: 6636
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_0;

		// Token: 0x040019ED RID: 6637
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_CancellationToken_0;

		// Token: 0x040019EE RID: 6638
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfClosedOrDisposed_Internal_Void_0;

		// Token: 0x040019EF RID: 6639
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfClosedOrDisposed_Internal_Void_CancellationToken_0;

		// Token: 0x040019F0 RID: 6640
		private static readonly IntPtr NativeMethodInfoPtr_CheckThrowDisposed_Private_ExceptionDispatchInfo_Boolean_byref_ExceptionDispatchInfo_0;

		// Token: 0x040019F1 RID: 6641
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRequest_Internal_Void_ServicePoint_WebConnection_0;

		// Token: 0x040019F2 RID: 6642
		private static readonly IntPtr NativeMethodInfoPtr_SetPriorityRequest_Public_Void_WebOperation_0;

		// Token: 0x040019F3 RID: 6643
		private static readonly IntPtr NativeMethodInfoPtr_GetRequestStream_Public_Task_1_Stream_0;

		// Token: 0x040019F4 RID: 6644
		private static readonly IntPtr NativeMethodInfoPtr_GetRequestStreamInternal_Internal_Task_1_WebRequestStream_0;

		// Token: 0x040019F5 RID: 6645
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteStream_Public_get_WebRequestStream_0;

		// Token: 0x040019F6 RID: 6646
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseStream_Public_Task_1_WebResponseStream_0;

		// Token: 0x040019F7 RID: 6647
		private static readonly IntPtr NativeMethodInfoPtr_get_Finished_Internal_get_WebCompletionSource_1_ValueTuple_2_Boolean_WebOperation_0;

		// Token: 0x040019F8 RID: 6648
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Void_0;

		// Token: 0x040019F9 RID: 6649
		private static readonly IntPtr NativeMethodInfoPtr_CompleteRequestWritten_Internal_Void_WebRequestStream_Exception_0;

		// Token: 0x040019FA RID: 6650
		private static readonly IntPtr NativeMethodInfoPtr_Finish_Internal_Void_Boolean_Exception_0;

		// Token: 0x040019FB RID: 6651
		private static readonly IntPtr NativeMethodInfoPtr__RegisterRequest_b__48_0_Private_Void_0;

		// Token: 0x02000222 RID: 546
		[ObfuscatedName("System.Net.WebOperation/<GetRequestStream>d__50")]
		public sealed class _GetRequestStream_d__50 : ValueType
		{
			// Token: 0x060020C6 RID: 8390 RVA: 0x000A4C60 File Offset: 0x000A2E60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600439, XrefRangeEnd = 600460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation._GetRequestStream_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020C7 RID: 8391 RVA: 0x000A4CA8 File Offset: 0x000A2EA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600460, XrefRangeEnd = 600466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation._GetRequestStream_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060020C8 RID: 8392 RVA: 0x000A4D08 File Offset: 0x000A2F08
			// Note: this type is marked as 'beforefieldinit'.
			static _GetRequestStream_d__50()
			{
				Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<GetRequestStream>d__50");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr);
				WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr, "<>1__state");
				WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr, "<>t__builder");
				WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr_field_Public_WebOperation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr, "<>4__this");
				WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr, "<>u__1");
				WebOperation._GetRequestStream_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr, 100667289);
				WebOperation._GetRequestStream_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr, 100667290);
			}

			// Token: 0x060020C9 RID: 8393 RVA: 0x000042F3 File Offset: 0x000024F3
			public _GetRequestStream_d__50(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060020CA RID: 8394 RVA: 0x000A4DAB File Offset: 0x000A2FAB
			public _GetRequestStream_d__50()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebOperation._GetRequestStream_d__50>.NativeClassPtr))
			{
			}

			// Token: 0x17000A50 RID: 2640
			// (get) Token: 0x060020CB RID: 8395 RVA: 0x000A4DC0 File Offset: 0x000A2FC0
			// (set) Token: 0x060020CC RID: 8396 RVA: 0x000A4DE8 File Offset: 0x000A2FE8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A51 RID: 2641
			// (get) Token: 0x060020CD RID: 8397 RVA: 0x000A4E0C File Offset: 0x000A300C
			// (set) Token: 0x060020CE RID: 8398 RVA: 0x000A4E40 File Offset: 0x000A3040
			public unsafe AsyncTaskMethodBuilder<Stream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A52 RID: 2642
			// (get) Token: 0x060020CF RID: 8399 RVA: 0x000A4E68 File Offset: 0x000A3068
			// (set) Token: 0x060020D0 RID: 8400 RVA: 0x000A4E9C File Offset: 0x000A309C
			public unsafe WebOperation field_Public_WebOperation_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr_field_Public_WebOperation_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr_field_Public_WebOperation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A53 RID: 2643
			// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000A4EC4 File Offset: 0x000A30C4
			// (set) Token: 0x060020D2 RID: 8402 RVA: 0x000A4EF8 File Offset: 0x000A30F8
			public unsafe ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._GetRequestStream_d__50.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040019FC RID: 6652
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040019FD RID: 6653
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040019FE RID: 6654
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebOperation_0;

			// Token: 0x040019FF RID: 6655
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A00 RID: 6656
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A01 RID: 6657
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000223 RID: 547
		[ObfuscatedName("System.Net.WebOperation/<Run>d__58")]
		public sealed class _Run_d__58 : ValueType
		{
			// Token: 0x060020D3 RID: 8403 RVA: 0x000A4F20 File Offset: 0x000A3120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600466, XrefRangeEnd = 600581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation._Run_d__58.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020D4 RID: 8404 RVA: 0x000A4F68 File Offset: 0x000A3168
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebOperation._Run_d__58.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060020D5 RID: 8405 RVA: 0x000A4FC8 File Offset: 0x000A31C8
			// Note: this type is marked as 'beforefieldinit'.
			static _Run_d__58()
			{
				Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebOperation>.NativeClassPtr, "<Run>d__58");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr);
				WebOperation._Run_d__58.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<>1__state");
				WebOperation._Run_d__58.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<>t__builder");
				WebOperation._Run_d__58.NativeFieldInfoPtr_field_Public_WebOperation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<>4__this");
				WebOperation._Run_d__58.NativeFieldInfoPtr__requestStream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<requestStream>5__2");
				WebOperation._Run_d__58.NativeFieldInfoPtr__stream_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<stream>5__3");
				WebOperation._Run_d__58.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<>u__1");
				WebOperation._Run_d__58.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, "<>u__2");
				WebOperation._Run_d__58.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, 100667291);
				WebOperation._Run_d__58.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr, 100667292);
			}

			// Token: 0x060020D6 RID: 8406 RVA: 0x000042F3 File Offset: 0x000024F3
			public _Run_d__58(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060020D7 RID: 8407 RVA: 0x000A50A7 File Offset: 0x000A32A7
			public _Run_d__58()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebOperation._Run_d__58>.NativeClassPtr))
			{
			}

			// Token: 0x17000A54 RID: 2644
			// (get) Token: 0x060020D8 RID: 8408 RVA: 0x000A50BC File Offset: 0x000A32BC
			// (set) Token: 0x060020D9 RID: 8409 RVA: 0x000A50E4 File Offset: 0x000A32E4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A55 RID: 2645
			// (get) Token: 0x060020DA RID: 8410 RVA: 0x000A5108 File Offset: 0x000A3308
			// (set) Token: 0x060020DB RID: 8411 RVA: 0x000A513A File Offset: 0x000A333A
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A56 RID: 2646
			// (get) Token: 0x060020DC RID: 8412 RVA: 0x000A5170 File Offset: 0x000A3370
			// (set) Token: 0x060020DD RID: 8413 RVA: 0x000A51A4 File Offset: 0x000A33A4
			public unsafe WebOperation field_Public_WebOperation_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr_field_Public_WebOperation_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr_field_Public_WebOperation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A57 RID: 2647
			// (get) Token: 0x060020DE RID: 8414 RVA: 0x000A51CC File Offset: 0x000A33CC
			// (set) Token: 0x060020DF RID: 8415 RVA: 0x000A5200 File Offset: 0x000A3400
			public unsafe WebRequestStream _requestStream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr__requestStream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr__requestStream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A58 RID: 2648
			// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000A5228 File Offset: 0x000A3428
			// (set) Token: 0x060020E1 RID: 8417 RVA: 0x000A525C File Offset: 0x000A345C
			public unsafe WebResponseStream _stream_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr__stream_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr__stream_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A59 RID: 2649
			// (get) Token: 0x060020E2 RID: 8418 RVA: 0x000A5284 File Offset: 0x000A3484
			// (set) Token: 0x060020E3 RID: 8419 RVA: 0x000A52B8 File Offset: 0x000A34B8
			public unsafe ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<WebRequestStream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A5A RID: 2650
			// (get) Token: 0x060020E4 RID: 8420 RVA: 0x000A52E0 File Offset: 0x000A34E0
			// (set) Token: 0x060020E5 RID: 8421 RVA: 0x000A5312 File Offset: 0x000A3512
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebOperation._Run_d__58.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A02 RID: 6658
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A03 RID: 6659
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A04 RID: 6660
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebOperation_0;

			// Token: 0x04001A05 RID: 6661
			private static readonly IntPtr NativeFieldInfoPtr__requestStream_5__2;

			// Token: 0x04001A06 RID: 6662
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__3;

			// Token: 0x04001A07 RID: 6663
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A08 RID: 6664
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001A09 RID: 6665
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A0A RID: 6666
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
