using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000242 RID: 578
	[Serializable]
	public class AbandonedMutexException : SystemException
	{
		// Token: 0x06001CD2 RID: 7378 RVA: 0x000AD120 File Offset: 0x000AB320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289026, RefRangeEnd = 1289027, XrefRangeStart = 1289023, XrefRangeEnd = 1289026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbandonedMutexException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbandonedMutexException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x000AD16C File Offset: 0x000AB36C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289034, RefRangeEnd = 1289035, XrefRangeStart = 1289027, XrefRangeEnd = 1289034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbandonedMutexException(int location, WaitHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref location;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbandonedMutexException.NativeMethodInfoPtr__ctor_Public_Void_Int32_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000AD1E4 File Offset: 0x000AB3E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289035, XrefRangeEnd = 1289036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbandonedMutexException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbandonedMutexException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000AD264 File Offset: 0x000AB464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289036, XrefRangeEnd = 1289040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupException(int location, WaitHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref location;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbandonedMutexException.NativeMethodInfoPtr_SetupException_Private_Void_Int32_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000AD2D0 File Offset: 0x000AB4D0
		// Note: this type is marked as 'beforefieldinit'.
		static AbandonedMutexException()
		{
			Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "AbandonedMutexException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr);
			AbandonedMutexException.NativeFieldInfoPtr__mutexIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr, "_mutexIndex");
			AbandonedMutexException.NativeFieldInfoPtr__mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr, "_mutex");
			AbandonedMutexException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr, 100667774);
			AbandonedMutexException.NativeMethodInfoPtr__ctor_Public_Void_Int32_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr, 100667775);
			AbandonedMutexException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr, 100667776);
			AbandonedMutexException.NativeMethodInfoPtr_SetupException_Private_Void_Int32_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbandonedMutexException>.NativeClassPtr, 100667777);
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x0000B268 File Offset: 0x00009468
		public AbandonedMutexException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x000AD378 File Offset: 0x000AB578
		// (set) Token: 0x06001CD9 RID: 7385 RVA: 0x000AD3A0 File Offset: 0x000AB5A0
		public unsafe int _mutexIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbandonedMutexException.NativeFieldInfoPtr__mutexIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbandonedMutexException.NativeFieldInfoPtr__mutexIndex)) = value;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001CDA RID: 7386 RVA: 0x000AD3C4 File Offset: 0x000AB5C4
		// (set) Token: 0x06001CDB RID: 7387 RVA: 0x000AD3F8 File Offset: 0x000AB5F8
		public unsafe Mutex _mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbandonedMutexException.NativeFieldInfoPtr__mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mutex>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbandonedMutexException.NativeFieldInfoPtr__mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001C74 RID: 7284
		private static readonly IntPtr NativeFieldInfoPtr__mutexIndex;

		// Token: 0x04001C75 RID: 7285
		private static readonly IntPtr NativeFieldInfoPtr__mutex;

		// Token: 0x04001C76 RID: 7286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001C77 RID: 7287
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_WaitHandle_0;

		// Token: 0x04001C78 RID: 7288
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001C79 RID: 7289
		private static readonly IntPtr NativeMethodInfoPtr_SetupException_Private_Void_Int32_WaitHandle_0;
	}
}
