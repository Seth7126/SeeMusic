using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000376 RID: 886
	public sealed class ReadWriteCompletionSource : PipeCompletionSource<int>
	{
		// Token: 0x06001D8C RID: 7564 RVA: 0x000A5D7C File Offset: 0x000A3F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877204, XrefRangeEnd = 877208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadWriteCompletionSource(PipeStream stream, ReadOnlyMemory<byte> bufferToPin, bool isWrite)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufferToPin);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isWrite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadWriteCompletionSource.NativeMethodInfoPtr__ctor_Internal_Void_PipeStream_ReadOnlyMemory_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x000A5E0C File Offset: 0x000A400C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877208, XrefRangeEnd = 877213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCompletedSynchronously()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadWriteCompletionSource.NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x000A5E50 File Offset: 0x000A4050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877213, XrefRangeEnd = 877216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadWriteCompletionSource.NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_Void_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x000A5EB8 File Offset: 0x000A40B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877216, XrefRangeEnd = 877221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleError(int errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadWriteCompletionSource.NativeMethodInfoPtr_HandleError_Protected_Virtual_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x000A5F0C File Offset: 0x000A410C
		// Note: this type is marked as 'beforefieldinit'.
		static ReadWriteCompletionSource()
		{
			Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "ReadWriteCompletionSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr);
			ReadWriteCompletionSource.NativeFieldInfoPtr__isWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, "_isWrite");
			ReadWriteCompletionSource.NativeFieldInfoPtr__pipeStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, "_pipeStream");
			ReadWriteCompletionSource.NativeFieldInfoPtr__isMessageComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, "_isMessageComplete");
			ReadWriteCompletionSource.NativeFieldInfoPtr__numBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, "_numBytes");
			ReadWriteCompletionSource.NativeMethodInfoPtr__ctor_Internal_Void_PipeStream_ReadOnlyMemory_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, 100666973);
			ReadWriteCompletionSource.NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, 100666974);
			ReadWriteCompletionSource.NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, 100666975);
			ReadWriteCompletionSource.NativeMethodInfoPtr_HandleError_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadWriteCompletionSource>.NativeClassPtr, 100666976);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x000A5FDC File Offset: 0x000A41DC
		public ReadWriteCompletionSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x000A5FE8 File Offset: 0x000A41E8
		// (set) Token: 0x06001D93 RID: 7571 RVA: 0x000A6010 File Offset: 0x000A4210
		public unsafe bool _isWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__isWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__isWrite)) = value;
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x000A6034 File Offset: 0x000A4234
		// (set) Token: 0x06001D95 RID: 7573 RVA: 0x000A6068 File Offset: 0x000A4268
		public unsafe PipeStream _pipeStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__pipeStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PipeStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__pipeStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001D96 RID: 7574 RVA: 0x000A6090 File Offset: 0x000A4290
		// (set) Token: 0x06001D97 RID: 7575 RVA: 0x000A60B8 File Offset: 0x000A42B8
		public unsafe bool _isMessageComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__isMessageComplete);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__isMessageComplete)) = value;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x000A60DC File Offset: 0x000A42DC
		// (set) Token: 0x06001D99 RID: 7577 RVA: 0x000A6104 File Offset: 0x000A4304
		public unsafe int _numBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__numBytes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadWriteCompletionSource.NativeFieldInfoPtr__numBytes)) = value;
			}
		}

		// Token: 0x04001422 RID: 5154
		private static readonly IntPtr NativeFieldInfoPtr__isWrite;

		// Token: 0x04001423 RID: 5155
		private static readonly IntPtr NativeFieldInfoPtr__pipeStream;

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeFieldInfoPtr__isMessageComplete;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeFieldInfoPtr__numBytes;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PipeStream_ReadOnlyMemory_1_Byte_Boolean_0;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Virtual_Void_0;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_Void_UInt32_UInt32_0;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeMethodInfoPtr_HandleError_Protected_Virtual_Void_Int32_0;
	}
}
