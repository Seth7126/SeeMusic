using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021C RID: 540
	public static class PointerId : Object
	{
		// Token: 0x06001B69 RID: 7017 RVA: 0x0008267C File Offset: 0x0008087C
		// Note: this type is marked as 'beforefieldinit'.
		static PointerId()
		{
			Il2CppClassPointerStore<PointerId>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerId>.NativeClassPtr);
			PointerId.NativeFieldInfoPtr_maxPointers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "maxPointers");
			PointerId.NativeFieldInfoPtr_invalidPointerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "invalidPointerId");
			PointerId.NativeFieldInfoPtr_mousePointerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "mousePointerId");
			PointerId.NativeFieldInfoPtr_touchPointerIdBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "touchPointerIdBase");
			PointerId.NativeFieldInfoPtr_touchPointerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "touchPointerCount");
			PointerId.NativeFieldInfoPtr_penPointerIdBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "penPointerIdBase");
			PointerId.NativeFieldInfoPtr_penPointerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "penPointerCount");
			PointerId.NativeFieldInfoPtr_hoveringPointers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerId>.NativeClassPtr, "hoveringPointers");
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000022B4 File Offset: 0x000004B4
		public PointerId(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x0008274C File Offset: 0x0008094C
		// (set) Token: 0x06001B6C RID: 7020 RVA: 0x0008276A File Offset: 0x0008096A
		public unsafe static int maxPointers
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_maxPointers, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_maxPointers, (void*)(&value));
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x0008277C File Offset: 0x0008097C
		// (set) Token: 0x06001B6E RID: 7022 RVA: 0x0008279A File Offset: 0x0008099A
		public unsafe static int invalidPointerId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_invalidPointerId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_invalidPointerId, (void*)(&value));
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001B6F RID: 7023 RVA: 0x000827AC File Offset: 0x000809AC
		// (set) Token: 0x06001B70 RID: 7024 RVA: 0x000827CA File Offset: 0x000809CA
		public unsafe static int mousePointerId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_mousePointerId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_mousePointerId, (void*)(&value));
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001B71 RID: 7025 RVA: 0x000827DC File Offset: 0x000809DC
		// (set) Token: 0x06001B72 RID: 7026 RVA: 0x000827FA File Offset: 0x000809FA
		public unsafe static int touchPointerIdBase
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_touchPointerIdBase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_touchPointerIdBase, (void*)(&value));
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x0008280C File Offset: 0x00080A0C
		// (set) Token: 0x06001B74 RID: 7028 RVA: 0x0008282A File Offset: 0x00080A2A
		public unsafe static int touchPointerCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_touchPointerCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_touchPointerCount, (void*)(&value));
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001B75 RID: 7029 RVA: 0x0008283C File Offset: 0x00080A3C
		// (set) Token: 0x06001B76 RID: 7030 RVA: 0x0008285A File Offset: 0x00080A5A
		public unsafe static int penPointerIdBase
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_penPointerIdBase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_penPointerIdBase, (void*)(&value));
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001B77 RID: 7031 RVA: 0x0008286C File Offset: 0x00080A6C
		// (set) Token: 0x06001B78 RID: 7032 RVA: 0x0008288A File Offset: 0x00080A8A
		public unsafe static int penPointerCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_penPointerCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_penPointerCount, (void*)(&value));
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x0008289C File Offset: 0x00080A9C
		// (set) Token: 0x06001B7A RID: 7034 RVA: 0x000828C7 File Offset: 0x00080AC7
		public unsafe static Il2CppStructArray<int> hoveringPointers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerId.NativeFieldInfoPtr_hoveringPointers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerId.NativeFieldInfoPtr_hoveringPointers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012E4 RID: 4836
		private static readonly IntPtr NativeFieldInfoPtr_maxPointers;

		// Token: 0x040012E5 RID: 4837
		private static readonly IntPtr NativeFieldInfoPtr_invalidPointerId;

		// Token: 0x040012E6 RID: 4838
		private static readonly IntPtr NativeFieldInfoPtr_mousePointerId;

		// Token: 0x040012E7 RID: 4839
		private static readonly IntPtr NativeFieldInfoPtr_touchPointerIdBase;

		// Token: 0x040012E8 RID: 4840
		private static readonly IntPtr NativeFieldInfoPtr_touchPointerCount;

		// Token: 0x040012E9 RID: 4841
		private static readonly IntPtr NativeFieldInfoPtr_penPointerIdBase;

		// Token: 0x040012EA RID: 4842
		private static readonly IntPtr NativeFieldInfoPtr_penPointerCount;

		// Token: 0x040012EB RID: 4843
		private static readonly IntPtr NativeFieldInfoPtr_hoveringPointers;
	}
}
