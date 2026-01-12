using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200029A RID: 666
	public static class ThreadPoolGlobals : Object
	{
		// Token: 0x06002087 RID: 8327 RVA: 0x000BE274 File Offset: 0x000BC474
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPoolGlobals()
		{
			Il2CppClassPointerStore<ThreadPoolGlobals>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadPoolGlobals");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolGlobals>.NativeClassPtr);
			ThreadPoolGlobals.NativeFieldInfoPtr_processorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolGlobals>.NativeClassPtr, "processorCount");
			ThreadPoolGlobals.NativeFieldInfoPtr_vmTpInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolGlobals>.NativeClassPtr, "vmTpInitialized");
			ThreadPoolGlobals.NativeFieldInfoPtr_enableWorkerTracking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolGlobals>.NativeClassPtr, "enableWorkerTracking");
			ThreadPoolGlobals.NativeFieldInfoPtr_workQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolGlobals>.NativeClassPtr, "workQueue");
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadPoolGlobals(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06002089 RID: 8329 RVA: 0x000BE2F4 File Offset: 0x000BC4F4
		// (set) Token: 0x0600208A RID: 8330 RVA: 0x000BE312 File Offset: 0x000BC512
		public unsafe static int processorCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolGlobals.NativeFieldInfoPtr_processorCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolGlobals.NativeFieldInfoPtr_processorCount, (void*)(&value));
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x000BE324 File Offset: 0x000BC524
		// (set) Token: 0x0600208C RID: 8332 RVA: 0x000BE342 File Offset: 0x000BC542
		public unsafe static bool vmTpInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolGlobals.NativeFieldInfoPtr_vmTpInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolGlobals.NativeFieldInfoPtr_vmTpInitialized, (void*)(&value));
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x000BE354 File Offset: 0x000BC554
		// (set) Token: 0x0600208E RID: 8334 RVA: 0x000BE372 File Offset: 0x000BC572
		public unsafe static bool enableWorkerTracking
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolGlobals.NativeFieldInfoPtr_enableWorkerTracking, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolGlobals.NativeFieldInfoPtr_enableWorkerTracking, (void*)(&value));
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600208F RID: 8335 RVA: 0x000BE384 File Offset: 0x000BC584
		// (set) Token: 0x06002090 RID: 8336 RVA: 0x000BE3AF File Offset: 0x000BC5AF
		public unsafe static ThreadPoolWorkQueue workQueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolGlobals.NativeFieldInfoPtr_workQueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolGlobals.NativeFieldInfoPtr_workQueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001EF8 RID: 7928
		private static readonly IntPtr NativeFieldInfoPtr_processorCount;

		// Token: 0x04001EF9 RID: 7929
		private static readonly IntPtr NativeFieldInfoPtr_vmTpInitialized;

		// Token: 0x04001EFA RID: 7930
		private static readonly IntPtr NativeFieldInfoPtr_enableWorkerTracking;

		// Token: 0x04001EFB RID: 7931
		private static readonly IntPtr NativeFieldInfoPtr_workQueue;
	}
}
