using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200027B RID: 635
	[StructLayout(2)]
	public struct SpinLock
	{
		// Token: 0x06001EF6 RID: 7926 RVA: 0x000B6834 File Offset: 0x000B4A34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290959, RefRangeEnd = 1290961, XrefRangeStart = 1290956, XrefRangeEnd = 1290959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpinLock(bool enableThreadOwnerTracking)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enableThreadOwnerTracking;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000B687C File Offset: 0x000B4A7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1290969, RefRangeEnd = 1290973, XrefRangeStart = 1290961, XrefRangeEnd = 1290969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enter(ref bool lockTaken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lockTaken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_Enter_Public_Void_byref_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000B68C4 File Offset: 0x000B4AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290981, RefRangeEnd = 1290982, XrefRangeStart = 1290973, XrefRangeEnd = 1290981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryEnter(int millisecondsTimeout, ref bool lockTaken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lockTaken;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_TryEnter_Public_Void_Int32_byref_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000B6920 File Offset: 0x000B4B20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1291026, RefRangeEnd = 1291028, XrefRangeStart = 1290982, XrefRangeEnd = 1291026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lockTaken;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_ContinueTryEnter_Private_Void_Int32_byref_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000B697C File Offset: 0x000B4B7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291039, RefRangeEnd = 1291040, XrefRangeStart = 1291028, XrefRangeEnd = 1291039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DecrementWaiters()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_DecrementWaiters_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000B69B0 File Offset: 0x000B4BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291040, XrefRangeEnd = 1291063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lockTaken;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_ContinueTryEnterWithThreadTracking_Private_Void_Int32_UInt32_byref_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000B6A1C File Offset: 0x000B4C1C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1291072, RefRangeEnd = 1291086, XrefRangeStart = 1291063, XrefRangeEnd = 1291072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Exit(bool useMemoryBarrier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useMemoryBarrier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_Exit_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000B6A64 File Offset: 0x000B4C64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291093, RefRangeEnd = 1291094, XrefRangeStart = 1291086, XrefRangeEnd = 1291093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitSlowPath(bool useMemoryBarrier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useMemoryBarrier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_ExitSlowPath_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000B6AAC File Offset: 0x000B4CAC
		public unsafe bool IsHeldByCurrentThread
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1291101, RefRangeEnd = 1291102, XrefRangeStart = 1291094, XrefRangeEnd = 1291101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_get_IsHeldByCurrentThread_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001EFF RID: 7935 RVA: 0x000B6AF0 File Offset: 0x000B4CF0
		public unsafe bool IsThreadOwnerTrackingEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291102, XrefRangeEnd = 1291103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinLock.NativeMethodInfoPtr_get_IsThreadOwnerTrackingEnabled_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x000B6B34 File Offset: 0x000B4D34
		// Note: this type is marked as 'beforefieldinit'.
		static SpinLock()
		{
			Il2CppClassPointerStore<SpinLock>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SpinLock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpinLock>.NativeClassPtr);
			SpinLock.NativeFieldInfoPtr_m_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, "m_owner");
			SpinLock.NativeFieldInfoPtr_MAXIMUM_WAITERS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, "MAXIMUM_WAITERS");
			SpinLock.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667988);
			SpinLock.NativeMethodInfoPtr_Enter_Public_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667989);
			SpinLock.NativeMethodInfoPtr_TryEnter_Public_Void_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667990);
			SpinLock.NativeMethodInfoPtr_ContinueTryEnter_Private_Void_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667991);
			SpinLock.NativeMethodInfoPtr_DecrementWaiters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667992);
			SpinLock.NativeMethodInfoPtr_ContinueTryEnterWithThreadTracking_Private_Void_Int32_UInt32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667993);
			SpinLock.NativeMethodInfoPtr_Exit_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667994);
			SpinLock.NativeMethodInfoPtr_ExitSlowPath_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667995);
			SpinLock.NativeMethodInfoPtr_get_IsHeldByCurrentThread_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667996);
			SpinLock.NativeMethodInfoPtr_get_IsThreadOwnerTrackingEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, 100667997);
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000B6C54 File Offset: 0x000B4E54
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, ref this));
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001F02 RID: 7938 RVA: 0x000B6C68 File Offset: 0x000B4E68
		// (set) Token: 0x06001F03 RID: 7939 RVA: 0x000B6C86 File Offset: 0x000B4E86
		public unsafe static int MAXIMUM_WAITERS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpinLock.NativeFieldInfoPtr_MAXIMUM_WAITERS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpinLock.NativeFieldInfoPtr_MAXIMUM_WAITERS, (void*)(&value));
			}
		}

		// Token: 0x04001DD8 RID: 7640
		private static readonly IntPtr NativeFieldInfoPtr_m_owner;

		// Token: 0x04001DD9 RID: 7641
		private static readonly IntPtr NativeFieldInfoPtr_MAXIMUM_WAITERS;

		// Token: 0x04001DDA RID: 7642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04001DDB RID: 7643
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Public_Void_byref_Boolean_0;

		// Token: 0x04001DDC RID: 7644
		private static readonly IntPtr NativeMethodInfoPtr_TryEnter_Public_Void_Int32_byref_Boolean_0;

		// Token: 0x04001DDD RID: 7645
		private static readonly IntPtr NativeMethodInfoPtr_ContinueTryEnter_Private_Void_Int32_byref_Boolean_0;

		// Token: 0x04001DDE RID: 7646
		private static readonly IntPtr NativeMethodInfoPtr_DecrementWaiters_Private_Void_0;

		// Token: 0x04001DDF RID: 7647
		private static readonly IntPtr NativeMethodInfoPtr_ContinueTryEnterWithThreadTracking_Private_Void_Int32_UInt32_byref_Boolean_0;

		// Token: 0x04001DE0 RID: 7648
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Public_Void_Boolean_0;

		// Token: 0x04001DE1 RID: 7649
		private static readonly IntPtr NativeMethodInfoPtr_ExitSlowPath_Private_Void_Boolean_0;

		// Token: 0x04001DE2 RID: 7650
		private static readonly IntPtr NativeMethodInfoPtr_get_IsHeldByCurrentThread_Public_get_Boolean_0;

		// Token: 0x04001DE3 RID: 7651
		private static readonly IntPtr NativeMethodInfoPtr_get_IsThreadOwnerTrackingEnabled_Public_get_Boolean_0;

		// Token: 0x04001DE4 RID: 7652
		[FieldOffset(0)]
		public int m_owner;

		// Token: 0x0200027C RID: 636
		public class SystemThreading_SpinLockDebugView : Object
		{
			// Token: 0x06001F04 RID: 7940 RVA: 0x000B6C96 File Offset: 0x000B4E96
			// Note: this type is marked as 'beforefieldinit'.
			static SystemThreading_SpinLockDebugView()
			{
				Il2CppClassPointerStore<SpinLock.SystemThreading_SpinLockDebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpinLock>.NativeClassPtr, "SystemThreading_SpinLockDebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpinLock.SystemThreading_SpinLockDebugView>.NativeClassPtr);
			}

			// Token: 0x06001F05 RID: 7941 RVA: 0x0000215C File Offset: 0x0000035C
			public SystemThreading_SpinLockDebugView(IntPtr pointer)
				: base(pointer)
			{
			}
		}
	}
}
