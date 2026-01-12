using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000094 RID: 148
	public sealed class RuntimeThread : Object
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x0001F270 File Offset: 0x0001D470
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeThread(Thread t)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr__ctor_Private_Void_Thread_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001F2D4 File Offset: 0x0001D4D4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetThreadPoolThread()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_ResetThreadPoolThread_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001F318 File Offset: 0x0001D518
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192851, RefRangeEnd = 1192853, XrefRangeStart = 1192846, XrefRangeEnd = 1192851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeThread InitializeThreadPoolThread()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_InitializeThreadPoolThread_Public_Static_RuntimeThread_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeThread>(intPtr3) : null;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001F360 File Offset: 0x0001D560
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192862, RefRangeEnd = 1192863, XrefRangeStart = 1192853, XrefRangeEnd = 1192862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeThread Create(ParameterizedThreadStart start, int maxStackSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxStackSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_Create_Public_Static_RuntimeThread_ParameterizedThreadStart_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeThread>(intPtr3) : null;
		}

		// Token: 0x17000139 RID: 313
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x0001F3D4 File Offset: 0x0001D5D4
		public unsafe bool IsBackground
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1192865, RefRangeEnd = 1192866, XrefRangeStart = 1192863, XrefRangeEnd = 1192865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_set_IsBackground_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001F428 File Offset: 0x0001D628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192868, RefRangeEnd = 1192869, XrefRangeStart = 1192866, XrefRangeEnd = 1192868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_Start_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001F484 File Offset: 0x0001D684
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1116809, RefRangeEnd = 1116810, XrefRangeStart = 1116809, XrefRangeEnd = 1116810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sleep(int millisecondsTimeout)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001F4CC File Offset: 0x0001D6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192872, RefRangeEnd = 1192873, XrefRangeStart = 1192869, XrefRangeEnd = 1192872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Yield()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_Yield_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001F510 File Offset: 0x0001D710
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192874, RefRangeEnd = 1192875, XrefRangeStart = 1192873, XrefRangeEnd = 1192874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SpinWait(int iterations)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iterations;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_SpinWait_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001F564 File Offset: 0x0001D764
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCurrentProcessorId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeThread.NativeMethodInfoPtr_GetCurrentProcessorId_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001F5A8 File Offset: 0x0001D7A8
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeThread()
		{
			Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Internal.Runtime.Augments", "RuntimeThread");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr);
			RuntimeThread.NativeFieldInfoPtr_OptimalMaxSpinWaitsPerSpinIteration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, "OptimalMaxSpinWaitsPerSpinIteration");
			RuntimeThread.NativeFieldInfoPtr_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, "thread");
			RuntimeThread.NativeMethodInfoPtr__ctor_Private_Void_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663949);
			RuntimeThread.NativeMethodInfoPtr_ResetThreadPoolThread_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663950);
			RuntimeThread.NativeMethodInfoPtr_InitializeThreadPoolThread_Public_Static_RuntimeThread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663951);
			RuntimeThread.NativeMethodInfoPtr_Create_Public_Static_RuntimeThread_ParameterizedThreadStart_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663952);
			RuntimeThread.NativeMethodInfoPtr_set_IsBackground_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663953);
			RuntimeThread.NativeMethodInfoPtr_Start_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663954);
			RuntimeThread.NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663955);
			RuntimeThread.NativeMethodInfoPtr_Yield_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663956);
			RuntimeThread.NativeMethodInfoPtr_SpinWait_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663957);
			RuntimeThread.NativeMethodInfoPtr_GetCurrentProcessorId_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeThread>.NativeClassPtr, 100663958);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeThread(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001F6C8 File Offset: 0x0001D8C8
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001F6E6 File Offset: 0x0001D8E6
		public unsafe static int OptimalMaxSpinWaitsPerSpinIteration
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RuntimeThread.NativeFieldInfoPtr_OptimalMaxSpinWaitsPerSpinIteration, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeThread.NativeFieldInfoPtr_OptimalMaxSpinWaitsPerSpinIteration, (void*)(&value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001F6F8 File Offset: 0x0001D8F8
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001F72C File Offset: 0x0001D92C
		public unsafe Thread thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeThread.NativeFieldInfoPtr_thread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeThread.NativeFieldInfoPtr_thread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeFieldInfoPtr_OptimalMaxSpinWaitsPerSpinIteration;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeFieldInfoPtr_thread;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Thread_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_ResetThreadPoolThread_Public_Void_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_InitializeThreadPoolThread_Public_Static_RuntimeThread_0;

		// Token: 0x04000574 RID: 1396
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_RuntimeThread_ParameterizedThreadStart_Int32_0;

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_set_IsBackground_Public_set_Void_Boolean_0;

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_Object_0;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeMethodInfoPtr_Yield_Public_Static_Boolean_0;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeMethodInfoPtr_SpinWait_Public_Static_Boolean_Int32_0;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentProcessorId_Public_Static_Int32_0;
	}
}
