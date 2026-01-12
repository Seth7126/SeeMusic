using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Diagnostics.Tracing;

namespace Il2CppSystem.Buffers
{
	// Token: 0x02000749 RID: 1865
	public sealed class ArrayPoolEventSource : EventSource
	{
		// Token: 0x06005B8E RID: 23438 RVA: 0x001F318C File Offset: 0x001F138C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365677, XrefRangeEnd = 1365682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayPoolEventSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPoolEventSource.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B8F RID: 23439 RVA: 0x001F31D8 File Offset: 0x001F13D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1365687, RefRangeEnd = 1365688, XrefRangeStart = 1365682, XrefRangeEnd = 1365687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref poolId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bucketId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPoolEventSource.NativeMethodInfoPtr_BufferRented_Internal_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B90 RID: 23440 RVA: 0x001F3268 File Offset: 0x001F1468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365688, XrefRangeEnd = 1365694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, ArrayPoolEventSource.BufferAllocatedReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref poolId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bucketId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPoolEventSource.NativeMethodInfoPtr_BufferAllocated_Internal_Void_Int32_Int32_Int32_Int32_BufferAllocatedReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B91 RID: 23441 RVA: 0x001F3308 File Offset: 0x001F1508
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1365695, RefRangeEnd = 1365696, XrefRangeStart = 1365694, XrefRangeEnd = 1365695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BufferReturned(int bufferId, int bufferSize, int poolId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref poolId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPoolEventSource.NativeMethodInfoPtr_BufferReturned_Internal_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B92 RID: 23442 RVA: 0x001F3384 File Offset: 0x001F1584
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1365697, RefRangeEnd = 1365699, XrefRangeStart = 1365696, XrefRangeEnd = 1365697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BufferTrimmed(int bufferId, int bufferSize, int poolId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref poolId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPoolEventSource.NativeMethodInfoPtr_BufferTrimmed_Internal_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B93 RID: 23443 RVA: 0x001F3400 File Offset: 0x001F1600
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1365711, RefRangeEnd = 1365712, XrefRangeStart = 1365699, XrefRangeEnd = 1365711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BufferTrimPoll(int milliseconds, int pressure)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref milliseconds;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pressure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPoolEventSource.NativeMethodInfoPtr_BufferTrimPoll_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B94 RID: 23444 RVA: 0x001F3468 File Offset: 0x001F1668
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayPoolEventSource()
		{
			Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "ArrayPoolEventSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr);
			ArrayPoolEventSource.NativeFieldInfoPtr_Log = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, "Log");
			ArrayPoolEventSource.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, 100675589);
			ArrayPoolEventSource.NativeMethodInfoPtr_BufferRented_Internal_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, 100675590);
			ArrayPoolEventSource.NativeMethodInfoPtr_BufferAllocated_Internal_Void_Int32_Int32_Int32_Int32_BufferAllocatedReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, 100675591);
			ArrayPoolEventSource.NativeMethodInfoPtr_BufferReturned_Internal_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, 100675592);
			ArrayPoolEventSource.NativeMethodInfoPtr_BufferTrimmed_Internal_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, 100675593);
			ArrayPoolEventSource.NativeMethodInfoPtr_BufferTrimPoll_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPoolEventSource>.NativeClassPtr, 100675594);
		}

		// Token: 0x06005B95 RID: 23445 RVA: 0x000CAE78 File Offset: 0x000C9078
		public ArrayPoolEventSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06005B96 RID: 23446 RVA: 0x001F3524 File Offset: 0x001F1724
		// (set) Token: 0x06005B97 RID: 23447 RVA: 0x001F354F File Offset: 0x001F174F
		public unsafe static ArrayPoolEventSource Log
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ArrayPoolEventSource.NativeFieldInfoPtr_Log, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayPoolEventSource>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ArrayPoolEventSource.NativeFieldInfoPtr_Log, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004C8A RID: 19594
		private static readonly IntPtr NativeFieldInfoPtr_Log;

		// Token: 0x04004C8B RID: 19595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04004C8C RID: 19596
		private static readonly IntPtr NativeMethodInfoPtr_BufferRented_Internal_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004C8D RID: 19597
		private static readonly IntPtr NativeMethodInfoPtr_BufferAllocated_Internal_Void_Int32_Int32_Int32_Int32_BufferAllocatedReason_0;

		// Token: 0x04004C8E RID: 19598
		private static readonly IntPtr NativeMethodInfoPtr_BufferReturned_Internal_Void_Int32_Int32_Int32_0;

		// Token: 0x04004C8F RID: 19599
		private static readonly IntPtr NativeMethodInfoPtr_BufferTrimmed_Internal_Void_Int32_Int32_Int32_0;

		// Token: 0x04004C90 RID: 19600
		private static readonly IntPtr NativeMethodInfoPtr_BufferTrimPoll_Internal_Void_Int32_Int32_0;

		// Token: 0x0200074A RID: 1866
		public enum BufferAllocatedReason
		{
			// Token: 0x04004C92 RID: 19602
			Pooled,
			// Token: 0x04004C93 RID: 19603
			OverMaximumSize,
			// Token: 0x04004C94 RID: 19604
			PoolExhausted
		}
	}
}
