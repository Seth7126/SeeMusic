using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core
{
	// Token: 0x0200000A RID: 10
	public static class UnityThreadUtils : Object
	{
		// Token: 0x17000016 RID: 22
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000030A4 File Offset: 0x000012A4
		public unsafe static TaskScheduler UnityThreadScheduler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185487, XrefRangeEnd = 1185491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityThreadUtils.NativeMethodInfoPtr_set_UnityThreadScheduler_Private_Static_set_Void_TaskScheduler_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000030F0 File Offset: 0x000012F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185491, XrefRangeEnd = 1185504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CaptureUnityThreadInfo()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityThreadUtils.NativeMethodInfoPtr_CaptureUnityThreadInfo_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003124 File Offset: 0x00001324
		public unsafe static bool IsRunningOnUnityThread
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1185508, RefRangeEnd = 1185509, XrefRangeStart = 1185504, XrefRangeEnd = 1185508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityThreadUtils.NativeMethodInfoPtr_get_IsRunningOnUnityThread_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003168 File Offset: 0x00001368
		// Note: this type is marked as 'beforefieldinit'.
		static UnityThreadUtils()
		{
			Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.dll", "Unity.Services.Core", "UnityThreadUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr);
			UnityThreadUtils.NativeFieldInfoPtr_s_UnityThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr, "s_UnityThreadId");
			UnityThreadUtils.NativeFieldInfoPtr_field_Private_Static_TaskScheduler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr, "<UnityThreadScheduler>k__BackingField");
			UnityThreadUtils.NativeMethodInfoPtr_set_UnityThreadScheduler_Private_Static_set_Void_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr, 100663323);
			UnityThreadUtils.NativeMethodInfoPtr_CaptureUnityThreadInfo_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr, 100663324);
			UnityThreadUtils.NativeMethodInfoPtr_get_IsRunningOnUnityThread_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityThreadUtils>.NativeClassPtr, 100663325);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000021D8 File Offset: 0x000003D8
		public UnityThreadUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000031FC File Offset: 0x000013FC
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000321A File Offset: 0x0000141A
		public unsafe static int s_UnityThreadId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UnityThreadUtils.NativeFieldInfoPtr_s_UnityThreadId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityThreadUtils.NativeFieldInfoPtr_s_UnityThreadId, (void*)(&value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000322C File Offset: 0x0000142C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003257 File Offset: 0x00001457
		public unsafe static TaskScheduler field_Private_Static_TaskScheduler_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityThreadUtils.NativeFieldInfoPtr_field_Private_Static_TaskScheduler_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityThreadUtils.NativeFieldInfoPtr_field_Private_Static_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_s_UnityThreadId;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_TaskScheduler_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_set_UnityThreadScheduler_Private_Static_set_Void_TaskScheduler_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_CaptureUnityThreadInfo_Private_Static_Void_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunningOnUnityThread_Public_Static_get_Boolean_0;
	}
}
