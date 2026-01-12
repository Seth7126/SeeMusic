using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x020000A0 RID: 160
	public static class MonoBtlsX509StoreManager : Object
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x00020CB0 File Offset: 0x0001EEB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565995, RefRangeEnd = 565996, XrefRangeStart = 565945, XrefRangeEnd = 565995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreManager.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00020CE4 File Offset: 0x0001EEE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565996, XrefRangeEnd = 566035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoInitialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreManager.NativeMethodInfoPtr_DoInitialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00020D18 File Offset: 0x0001EF18
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 566038, RefRangeEnd = 566060, XrefRangeStart = 566035, XrefRangeEnd = 566038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetStorePath(MonoBtlsX509StoreType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreManager.NativeMethodInfoPtr_GetStorePath_Public_Static_String_MonoBtlsX509StoreType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00020D68 File Offset: 0x0001EF68
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509StoreManager()
		{
			Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509StoreManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr);
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "initialized");
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineTrustedRootPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "machineTrustedRootPath");
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineIntermediateCAPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "machineIntermediateCAPath");
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineUntrustedPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "machineUntrustedPath");
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_userTrustedRootPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "userTrustedRootPath");
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_userIntermediateCAPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "userIntermediateCAPath");
			MonoBtlsX509StoreManager.NativeFieldInfoPtr_userUntrustedPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, "userUntrustedPath");
			MonoBtlsX509StoreManager.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, 100664050);
			MonoBtlsX509StoreManager.NativeMethodInfoPtr_DoInitialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, 100664051);
			MonoBtlsX509StoreManager.NativeMethodInfoPtr_GetStorePath_Public_Static_String_MonoBtlsX509StoreType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreManager>.NativeClassPtr, 100664052);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoBtlsX509StoreManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00020E60 File Offset: 0x0001F060
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00020E7E File Offset: 0x0001F07E
		public unsafe static bool initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_initialized, (void*)(&value));
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00020E90 File Offset: 0x0001F090
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00020EB0 File Offset: 0x0001F0B0
		public unsafe static string machineTrustedRootPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineTrustedRootPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineTrustedRootPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00020EE8 File Offset: 0x0001F0E8
		public unsafe static string machineIntermediateCAPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineIntermediateCAPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineIntermediateCAPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00020F00 File Offset: 0x0001F100
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00020F20 File Offset: 0x0001F120
		public unsafe static string machineUntrustedPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineUntrustedPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_machineUntrustedPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00020F38 File Offset: 0x0001F138
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00020F58 File Offset: 0x0001F158
		public unsafe static string userTrustedRootPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_userTrustedRootPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_userTrustedRootPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00020F70 File Offset: 0x0001F170
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x00020F90 File Offset: 0x0001F190
		public unsafe static string userIntermediateCAPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_userIntermediateCAPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_userIntermediateCAPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00020FA8 File Offset: 0x0001F1A8
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00020FC8 File Offset: 0x0001F1C8
		public unsafe static string userUntrustedPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_userUntrustedPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsX509StoreManager.NativeFieldInfoPtr_userUntrustedPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeFieldInfoPtr_machineTrustedRootPath;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeFieldInfoPtr_machineIntermediateCAPath;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeFieldInfoPtr_machineUntrustedPath;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeFieldInfoPtr_userTrustedRootPath;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeFieldInfoPtr_userIntermediateCAPath;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeFieldInfoPtr_userUntrustedPath;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_DoInitialize_Private_Static_Void_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr_GetStorePath_Public_Static_String_MonoBtlsX509StoreType_0;
	}
}
