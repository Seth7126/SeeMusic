using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000008 RID: 8
	public static class AsyncHelper : Object
	{
		// Token: 0x0600001C RID: 28 RVA: 0x000025E0 File Offset: 0x000007E0
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncHelper()
		{
			Il2CppClassPointerStore<AsyncHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "AsyncHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncHelper>.NativeClassPtr);
			AsyncHelper.NativeFieldInfoPtr_DoneTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncHelper>.NativeClassPtr, "DoneTask");
			AsyncHelper.NativeFieldInfoPtr_DoneTaskTrue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncHelper>.NativeClassPtr, "DoneTaskTrue");
			AsyncHelper.NativeFieldInfoPtr_DoneTaskFalse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncHelper>.NativeClassPtr, "DoneTaskFalse");
			AsyncHelper.NativeFieldInfoPtr_DoneTaskZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncHelper>.NativeClassPtr, "DoneTaskZero");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000021EC File Offset: 0x000003EC
		public AsyncHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002660 File Offset: 0x00000860
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000268B File Offset: 0x0000088B
		public unsafe static Task DoneTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncHelper.NativeFieldInfoPtr_DoneTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncHelper.NativeFieldInfoPtr_DoneTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000026A0 File Offset: 0x000008A0
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000026CB File Offset: 0x000008CB
		public unsafe static Task<bool> DoneTaskTrue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncHelper.NativeFieldInfoPtr_DoneTaskTrue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncHelper.NativeFieldInfoPtr_DoneTaskTrue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000026E0 File Offset: 0x000008E0
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000270B File Offset: 0x0000090B
		public unsafe static Task<bool> DoneTaskFalse
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncHelper.NativeFieldInfoPtr_DoneTaskFalse, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncHelper.NativeFieldInfoPtr_DoneTaskFalse, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000274B File Offset: 0x0000094B
		public unsafe static Task<int> DoneTaskZero
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncHelper.NativeFieldInfoPtr_DoneTaskZero, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncHelper.NativeFieldInfoPtr_DoneTaskZero, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_DoneTask;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_DoneTaskTrue;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_DoneTaskFalse;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_DoneTaskZero;
	}
}
