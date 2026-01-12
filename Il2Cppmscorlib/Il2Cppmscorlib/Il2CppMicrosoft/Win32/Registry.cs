using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.Win32
{
	// Token: 0x0200007A RID: 122
	public static class Registry : Object
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0001BAA8 File Offset: 0x00019CA8
		// Note: this type is marked as 'beforefieldinit'.
		static Registry()
		{
			Il2CppClassPointerStore<Registry>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32", "Registry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Registry>.NativeClassPtr);
			Registry.NativeFieldInfoPtr_CurrentUser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "CurrentUser");
			Registry.NativeFieldInfoPtr_LocalMachine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "LocalMachine");
			Registry.NativeFieldInfoPtr_ClassesRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "ClassesRoot");
			Registry.NativeFieldInfoPtr_Users = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "Users");
			Registry.NativeFieldInfoPtr_PerformanceData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "PerformanceData");
			Registry.NativeFieldInfoPtr_CurrentConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "CurrentConfig");
			Registry.NativeFieldInfoPtr_DynData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Registry>.NativeClassPtr, "DynData");
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0000215C File Offset: 0x0000035C
		public Registry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001BB64 File Offset: 0x00019D64
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001BB8F File Offset: 0x00019D8F
		public unsafe static RegistryKey CurrentUser
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_CurrentUser, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_CurrentUser, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001BBA4 File Offset: 0x00019DA4
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0001BBCF File Offset: 0x00019DCF
		public unsafe static RegistryKey LocalMachine
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_LocalMachine, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_LocalMachine, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0001BBE4 File Offset: 0x00019DE4
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x0001BC0F File Offset: 0x00019E0F
		public unsafe static RegistryKey ClassesRoot
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_ClassesRoot, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_ClassesRoot, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001BC24 File Offset: 0x00019E24
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x0001BC4F File Offset: 0x00019E4F
		public unsafe static RegistryKey Users
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_Users, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_Users, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0001BC64 File Offset: 0x00019E64
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0001BC8F File Offset: 0x00019E8F
		public unsafe static RegistryKey PerformanceData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_PerformanceData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_PerformanceData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001BCA4 File Offset: 0x00019EA4
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0001BCCF File Offset: 0x00019ECF
		public unsafe static RegistryKey CurrentConfig
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_CurrentConfig, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_CurrentConfig, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001BCE4 File Offset: 0x00019EE4
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0001BD0F File Offset: 0x00019F0F
		public unsafe static RegistryKey DynData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Registry.NativeFieldInfoPtr_DynData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Registry.NativeFieldInfoPtr_DynData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeFieldInfoPtr_CurrentUser;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeFieldInfoPtr_LocalMachine;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeFieldInfoPtr_ClassesRoot;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeFieldInfoPtr_Users;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeFieldInfoPtr_PerformanceData;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeFieldInfoPtr_CurrentConfig;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeFieldInfoPtr_DynData;
	}
}
