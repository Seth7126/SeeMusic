using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000273 RID: 627
	[StructLayout(2)]
	public struct Win32ThreadPoolNativeOverlapped
	{
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x000B4418 File Offset: 0x000B2618
		public unsafe Win32ThreadPoolNativeOverlapped.OverlappedData Data
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1290475, RefRangeEnd = 1290481, XrefRangeStart = 1290471, XrefRangeEnd = 1290475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_get_Data_Internal_get_OverlappedData_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped.OverlappedData>(intPtr3) : null;
			}
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x000B4460 File Offset: 0x000B2660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290488, RefRangeEnd = 1290489, XrefRangeStart = 1290481, XrefRangeEnd = 1290488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Win32ThreadPoolNativeOverlapped* Allocate(IOCompletionCallback callback, Object state, Object pinData, PreAllocatedOverlapped preAllocated)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pinData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(preAllocated);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_Allocate_Internal_Static_ptr_Win32ThreadPoolNativeOverlapped_IOCompletionCallback_Object_Object_PreAllocatedOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped*>(intPtr3) : null;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x000B4508 File Offset: 0x000B2708
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290508, RefRangeEnd = 1290509, XrefRangeStart = 1290489, XrefRangeEnd = 1290508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Win32ThreadPoolNativeOverlapped* AllocateNew()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_AllocateNew_Private_Static_ptr_Win32ThreadPoolNativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped*>(intPtr3) : null;
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000B4550 File Offset: 0x000B2750
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290546, RefRangeEnd = 1290547, XrefRangeStart = 1290509, XrefRangeEnd = 1290546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData(IOCompletionCallback callback, Object state, Object pinData, PreAllocatedOverlapped preAllocated)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pinData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(preAllocated);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_SetData_Private_Void_IOCompletionCallback_Object_Object_PreAllocatedOverlapped_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000B45E4 File Offset: 0x000B27E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290567, RefRangeEnd = 1290568, XrefRangeStart = 1290547, XrefRangeEnd = 1290567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Free(Win32ThreadPoolNativeOverlapped* overlapped)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_Free_Internal_Static_Void_ptr_Win32ThreadPoolNativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000B4630 File Offset: 0x000B2830
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeOverlapped* ToNativeOverlapped(Win32ThreadPoolNativeOverlapped* overlapped)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_ToNativeOverlapped_Internal_Static_ptr_NativeOverlapped_ptr_Win32ThreadPoolNativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeOverlapped*>(intPtr3) : null;
			}
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000B4690 File Offset: 0x000B2890
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Win32ThreadPoolNativeOverlapped* FromNativeOverlapped(NativeOverlapped* overlapped)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_FromNativeOverlapped_Internal_Static_ptr_Win32ThreadPoolNativeOverlapped_ptr_NativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped*>(intPtr3) : null;
			}
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000B46F0 File Offset: 0x000B28F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290606, RefRangeEnd = 1290607, XrefRangeStart = 1290568, XrefRangeEnd = 1290606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompleteWithCallback(uint errorCode, uint bytesWritten, Win32ThreadPoolNativeOverlapped* overlapped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytesWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_CompleteWithCallback_Internal_Static_Void_UInt32_UInt32_ptr_Win32ThreadPoolNativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000B4760 File Offset: 0x000B2960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290607, XrefRangeEnd = 1290618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnExecutionContextCallback(Object state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_OnExecutionContextCallback_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000B47AC File Offset: 0x000B29AC
		// Note: this type is marked as 'beforefieldinit'.
		static Win32ThreadPoolNativeOverlapped()
		{
			Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Win32ThreadPoolNativeOverlapped");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_t_executionContextCallbackArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "t_executionContextCallbackArgs");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_executionContextCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "s_executionContextCallback");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_dataArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "s_dataArray");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_dataCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "s_dataCount");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_freeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "s_freeList");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr__overlapped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "_overlapped");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr__nextFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "_nextFree");
			Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr__dataIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "_dataIndex");
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_get_Data_Internal_get_OverlappedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667946);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_Allocate_Internal_Static_ptr_Win32ThreadPoolNativeOverlapped_IOCompletionCallback_Object_Object_PreAllocatedOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667947);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_AllocateNew_Private_Static_ptr_Win32ThreadPoolNativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667948);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_SetData_Private_Void_IOCompletionCallback_Object_Object_PreAllocatedOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667949);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_Free_Internal_Static_Void_ptr_Win32ThreadPoolNativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667950);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_ToNativeOverlapped_Internal_Static_ptr_NativeOverlapped_ptr_Win32ThreadPoolNativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667951);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_FromNativeOverlapped_Internal_Static_ptr_Win32ThreadPoolNativeOverlapped_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667952);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_CompleteWithCallback_Internal_Static_Void_UInt32_UInt32_ptr_Win32ThreadPoolNativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667953);
			Win32ThreadPoolNativeOverlapped.NativeMethodInfoPtr_OnExecutionContextCallback_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, 100667954);
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000B4926 File Offset: 0x000B2B26
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, ref this));
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x000B4938 File Offset: 0x000B2B38
		// (set) Token: 0x06001E75 RID: 7797 RVA: 0x000B4963 File Offset: 0x000B2B63
		public unsafe static Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs t_executionContextCallbackArgs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_t_executionContextCallbackArgs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_t_executionContextCallbackArgs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x000B4978 File Offset: 0x000B2B78
		// (set) Token: 0x06001E77 RID: 7799 RVA: 0x000B49A3 File Offset: 0x000B2BA3
		public unsafe static ContextCallback s_executionContextCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_executionContextCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_executionContextCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x000B49B8 File Offset: 0x000B2BB8
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x000B49E3 File Offset: 0x000B2BE3
		public unsafe static Il2CppReferenceArray<Win32ThreadPoolNativeOverlapped.OverlappedData> s_dataArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_dataArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Win32ThreadPoolNativeOverlapped.OverlappedData>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_dataArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000B49F8 File Offset: 0x000B2BF8
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x000B4A16 File Offset: 0x000B2C16
		public unsafe static int s_dataCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_dataCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_dataCount, (void*)(&value));
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000B4A28 File Offset: 0x000B2C28
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x000B4A46 File Offset: 0x000B2C46
		public unsafe static IntPtr s_freeList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_freeList, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32ThreadPoolNativeOverlapped.NativeFieldInfoPtr_s_freeList, (void*)(&value));
			}
		}

		// Token: 0x04001D80 RID: 7552
		private static readonly IntPtr NativeFieldInfoPtr_t_executionContextCallbackArgs;

		// Token: 0x04001D81 RID: 7553
		private static readonly IntPtr NativeFieldInfoPtr_s_executionContextCallback;

		// Token: 0x04001D82 RID: 7554
		private static readonly IntPtr NativeFieldInfoPtr_s_dataArray;

		// Token: 0x04001D83 RID: 7555
		private static readonly IntPtr NativeFieldInfoPtr_s_dataCount;

		// Token: 0x04001D84 RID: 7556
		private static readonly IntPtr NativeFieldInfoPtr_s_freeList;

		// Token: 0x04001D85 RID: 7557
		private static readonly IntPtr NativeFieldInfoPtr__overlapped;

		// Token: 0x04001D86 RID: 7558
		private static readonly IntPtr NativeFieldInfoPtr__nextFree;

		// Token: 0x04001D87 RID: 7559
		private static readonly IntPtr NativeFieldInfoPtr__dataIndex;

		// Token: 0x04001D88 RID: 7560
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Internal_get_OverlappedData_0;

		// Token: 0x04001D89 RID: 7561
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Internal_Static_ptr_Win32ThreadPoolNativeOverlapped_IOCompletionCallback_Object_Object_PreAllocatedOverlapped_0;

		// Token: 0x04001D8A RID: 7562
		private static readonly IntPtr NativeMethodInfoPtr_AllocateNew_Private_Static_ptr_Win32ThreadPoolNativeOverlapped_0;

		// Token: 0x04001D8B RID: 7563
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Private_Void_IOCompletionCallback_Object_Object_PreAllocatedOverlapped_0;

		// Token: 0x04001D8C RID: 7564
		private static readonly IntPtr NativeMethodInfoPtr_Free_Internal_Static_Void_ptr_Win32ThreadPoolNativeOverlapped_0;

		// Token: 0x04001D8D RID: 7565
		private static readonly IntPtr NativeMethodInfoPtr_ToNativeOverlapped_Internal_Static_ptr_NativeOverlapped_ptr_Win32ThreadPoolNativeOverlapped_0;

		// Token: 0x04001D8E RID: 7566
		private static readonly IntPtr NativeMethodInfoPtr_FromNativeOverlapped_Internal_Static_ptr_Win32ThreadPoolNativeOverlapped_ptr_NativeOverlapped_0;

		// Token: 0x04001D8F RID: 7567
		private static readonly IntPtr NativeMethodInfoPtr_CompleteWithCallback_Internal_Static_Void_UInt32_UInt32_ptr_Win32ThreadPoolNativeOverlapped_0;

		// Token: 0x04001D90 RID: 7568
		private static readonly IntPtr NativeMethodInfoPtr_OnExecutionContextCallback_Private_Static_Void_Object_0;

		// Token: 0x04001D91 RID: 7569
		[FieldOffset(0)]
		public NativeOverlapped _overlapped;

		// Token: 0x04001D92 RID: 7570
		[FieldOffset(32)]
		public IntPtr _nextFree;

		// Token: 0x04001D93 RID: 7571
		[FieldOffset(40)]
		public int _dataIndex;

		// Token: 0x02000274 RID: 628
		public class ExecutionContextCallbackArgs : Object
		{
			// Token: 0x06001E7E RID: 7806 RVA: 0x000B4A58 File Offset: 0x000B2C58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExecutionContextCallbackArgs()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E7F RID: 7807 RVA: 0x000B4AA4 File Offset: 0x000B2CA4
			// Note: this type is marked as 'beforefieldinit'.
			static ExecutionContextCallbackArgs()
			{
				Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "ExecutionContextCallbackArgs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr);
				Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__errorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr, "_errorCode");
				Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__bytesWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr, "_bytesWritten");
				Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__overlapped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr, "_overlapped");
				Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr, "_data");
				Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs>.NativeClassPtr, 100667955);
			}

			// Token: 0x06001E80 RID: 7808 RVA: 0x0000215C File Offset: 0x0000035C
			public ExecutionContextCallbackArgs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005A6 RID: 1446
			// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000B4B34 File Offset: 0x000B2D34
			// (set) Token: 0x06001E82 RID: 7810 RVA: 0x000B4B5C File Offset: 0x000B2D5C
			public unsafe uint _errorCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__errorCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__errorCode)) = value;
				}
			}

			// Token: 0x170005A7 RID: 1447
			// (get) Token: 0x06001E83 RID: 7811 RVA: 0x000B4B80 File Offset: 0x000B2D80
			// (set) Token: 0x06001E84 RID: 7812 RVA: 0x000B4BA8 File Offset: 0x000B2DA8
			public unsafe uint _bytesWritten
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__bytesWritten);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__bytesWritten)) = value;
				}
			}

			// Token: 0x170005A8 RID: 1448
			// (get) Token: 0x06001E85 RID: 7813 RVA: 0x000B4BCC File Offset: 0x000B2DCC
			// (set) Token: 0x06001E86 RID: 7814 RVA: 0x000B4C00 File Offset: 0x000B2E00
			public unsafe Win32ThreadPoolNativeOverlapped* _overlapped
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__overlapped);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__overlapped), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005A9 RID: 1449
			// (get) Token: 0x06001E87 RID: 7815 RVA: 0x000B4C28 File Offset: 0x000B2E28
			// (set) Token: 0x06001E88 RID: 7816 RVA: 0x000B4C5C File Offset: 0x000B2E5C
			public unsafe Win32ThreadPoolNativeOverlapped.OverlappedData _data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped.OverlappedData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001D94 RID: 7572
			private static readonly IntPtr NativeFieldInfoPtr__errorCode;

			// Token: 0x04001D95 RID: 7573
			private static readonly IntPtr NativeFieldInfoPtr__bytesWritten;

			// Token: 0x04001D96 RID: 7574
			private static readonly IntPtr NativeFieldInfoPtr__overlapped;

			// Token: 0x04001D97 RID: 7575
			private static readonly IntPtr NativeFieldInfoPtr__data;

			// Token: 0x04001D98 RID: 7576
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000275 RID: 629
		public class OverlappedData : Object
		{
			// Token: 0x06001E89 RID: 7817 RVA: 0x000B4C84 File Offset: 0x000B2E84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290458, XrefRangeEnd = 1290471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E8A RID: 7818 RVA: 0x000B4CC8 File Offset: 0x000B2EC8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OverlappedData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E8B RID: 7819 RVA: 0x000B4D14 File Offset: 0x000B2F14
			// Note: this type is marked as 'beforefieldinit'.
			static OverlappedData()
			{
				Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped>.NativeClassPtr, "OverlappedData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr);
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__pinnedData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_pinnedData");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_callback");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_state");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__executionContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_executionContext");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__boundHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_boundHandle");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__preAllocated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_preAllocated");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, "_completed");
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, 100667956);
				Win32ThreadPoolNativeOverlapped.OverlappedData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32ThreadPoolNativeOverlapped.OverlappedData>.NativeClassPtr, 100667957);
			}

			// Token: 0x06001E8C RID: 7820 RVA: 0x0000215C File Offset: 0x0000035C
			public OverlappedData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005AA RID: 1450
			// (get) Token: 0x06001E8D RID: 7821 RVA: 0x000B4DF4 File Offset: 0x000B2FF4
			// (set) Token: 0x06001E8E RID: 7822 RVA: 0x000B4E28 File Offset: 0x000B3028
			public unsafe Il2CppStructArray<GCHandle> _pinnedData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__pinnedData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GCHandle>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__pinnedData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005AB RID: 1451
			// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000B4E50 File Offset: 0x000B3050
			// (set) Token: 0x06001E90 RID: 7824 RVA: 0x000B4E84 File Offset: 0x000B3084
			public unsafe IOCompletionCallback _callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOCompletionCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005AC RID: 1452
			// (get) Token: 0x06001E91 RID: 7825 RVA: 0x000B4EAC File Offset: 0x000B30AC
			// (set) Token: 0x06001E92 RID: 7826 RVA: 0x000B4EE0 File Offset: 0x000B30E0
			public unsafe Object _state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__state);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005AD RID: 1453
			// (get) Token: 0x06001E93 RID: 7827 RVA: 0x000B4F08 File Offset: 0x000B3108
			// (set) Token: 0x06001E94 RID: 7828 RVA: 0x000B4F3C File Offset: 0x000B313C
			public unsafe ExecutionContext _executionContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__executionContext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__executionContext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005AE RID: 1454
			// (get) Token: 0x06001E95 RID: 7829 RVA: 0x000B4F64 File Offset: 0x000B3164
			// (set) Token: 0x06001E96 RID: 7830 RVA: 0x000B4F98 File Offset: 0x000B3198
			public unsafe ThreadPoolBoundHandle _boundHandle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__boundHandle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolBoundHandle>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__boundHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005AF RID: 1455
			// (get) Token: 0x06001E97 RID: 7831 RVA: 0x000B4FC0 File Offset: 0x000B31C0
			// (set) Token: 0x06001E98 RID: 7832 RVA: 0x000B4FF4 File Offset: 0x000B31F4
			public unsafe PreAllocatedOverlapped _preAllocated
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__preAllocated);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PreAllocatedOverlapped>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__preAllocated), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x06001E99 RID: 7833 RVA: 0x000B501C File Offset: 0x000B321C
			// (set) Token: 0x06001E9A RID: 7834 RVA: 0x000B5044 File Offset: 0x000B3244
			public unsafe bool _completed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__completed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32ThreadPoolNativeOverlapped.OverlappedData.NativeFieldInfoPtr__completed)) = value;
				}
			}

			// Token: 0x04001D99 RID: 7577
			private static readonly IntPtr NativeFieldInfoPtr__pinnedData;

			// Token: 0x04001D9A RID: 7578
			private static readonly IntPtr NativeFieldInfoPtr__callback;

			// Token: 0x04001D9B RID: 7579
			private static readonly IntPtr NativeFieldInfoPtr__state;

			// Token: 0x04001D9C RID: 7580
			private static readonly IntPtr NativeFieldInfoPtr__executionContext;

			// Token: 0x04001D9D RID: 7581
			private static readonly IntPtr NativeFieldInfoPtr__boundHandle;

			// Token: 0x04001D9E RID: 7582
			private static readonly IntPtr NativeFieldInfoPtr__preAllocated;

			// Token: 0x04001D9F RID: 7583
			private static readonly IntPtr NativeFieldInfoPtr__completed;

			// Token: 0x04001DA0 RID: 7584
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

			// Token: 0x04001DA1 RID: 7585
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
