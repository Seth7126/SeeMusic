using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000366 RID: 870
	public sealed class ConnectionCompletionSource : PipeCompletionSource<VoidResult>
	{
		// Token: 0x06001CC4 RID: 7364 RVA: 0x000A199C File Offset: 0x0009FB9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876508, XrefRangeEnd = 876516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConnectionCompletionSource(NamedPipeServerStream server)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(server);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConnectionCompletionSource.NativeMethodInfoPtr__ctor_Internal_Void_NamedPipeServerStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000A1A00 File Offset: 0x0009FC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876516, XrefRangeEnd = 876520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCompletedSynchronously()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConnectionCompletionSource.NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000A1A44 File Offset: 0x0009FC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876520, XrefRangeEnd = 876523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AsyncCallback(uint errorCode, uint numBytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConnectionCompletionSource.NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_Void_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000A1AAC File Offset: 0x0009FCAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876523, XrefRangeEnd = 876529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleError(int errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConnectionCompletionSource.NativeMethodInfoPtr_HandleError_Protected_Virtual_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000A1B00 File Offset: 0x0009FD00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876529, XrefRangeEnd = 876539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleUnexpectedCancellation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConnectionCompletionSource.NativeMethodInfoPtr_HandleUnexpectedCancellation_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x000A1B44 File Offset: 0x0009FD44
		// Note: this type is marked as 'beforefieldinit'.
		static ConnectionCompletionSource()
		{
			Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "ConnectionCompletionSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr);
			ConnectionCompletionSource.NativeFieldInfoPtr__serverStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr, "_serverStream");
			ConnectionCompletionSource.NativeMethodInfoPtr__ctor_Internal_Void_NamedPipeServerStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr, 100666871);
			ConnectionCompletionSource.NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr, 100666872);
			ConnectionCompletionSource.NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr, 100666873);
			ConnectionCompletionSource.NativeMethodInfoPtr_HandleError_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr, 100666874);
			ConnectionCompletionSource.NativeMethodInfoPtr_HandleUnexpectedCancellation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConnectionCompletionSource>.NativeClassPtr, 100666875);
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x000A1BEC File Offset: 0x0009FDEC
		public ConnectionCompletionSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x000A1BF8 File Offset: 0x0009FDF8
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x000A1C2C File Offset: 0x0009FE2C
		public unsafe NamedPipeServerStream _serverStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConnectionCompletionSource.NativeFieldInfoPtr__serverStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamedPipeServerStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConnectionCompletionSource.NativeFieldInfoPtr__serverStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001375 RID: 4981
		private static readonly IntPtr NativeFieldInfoPtr__serverStream;

		// Token: 0x04001376 RID: 4982
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_NamedPipeServerStream_0;

		// Token: 0x04001377 RID: 4983
		private static readonly IntPtr NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Virtual_Void_0;

		// Token: 0x04001378 RID: 4984
		private static readonly IntPtr NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_Void_UInt32_UInt32_0;

		// Token: 0x04001379 RID: 4985
		private static readonly IntPtr NativeMethodInfoPtr_HandleError_Protected_Virtual_Void_Int32_0;

		// Token: 0x0400137A RID: 4986
		private static readonly IntPtr NativeMethodInfoPtr_HandleUnexpectedCancellation_Protected_Virtual_Void_0;
	}
}
