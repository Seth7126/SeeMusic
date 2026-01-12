using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.X509
{
	// Token: 0x02000019 RID: 25
	public sealed class X509StoreManager : Object
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B5FC File Offset: 0x000097FC
		public unsafe static string CurrentUserPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105139, XrefRangeEnd = 1105159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_CurrentUserPath_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000B638 File Offset: 0x00009838
		public unsafe static string LocalMachinePath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105159, XrefRangeEnd = 1105179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_LocalMachinePath_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B674 File Offset: 0x00009874
		public unsafe static string NewCurrentUserPath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1105199, RefRangeEnd = 1105201, XrefRangeStart = 1105179, XrefRangeEnd = 1105199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_NewCurrentUserPath_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B6B0 File Offset: 0x000098B0
		public unsafe static string NewLocalMachinePath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1105221, RefRangeEnd = 1105223, XrefRangeStart = 1105201, XrefRangeEnd = 1105221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_NewLocalMachinePath_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000B6EC File Offset: 0x000098EC
		public unsafe static X509Stores CurrentUser
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1105254, RefRangeEnd = 1105256, XrefRangeStart = 1105223, XrefRangeEnd = 1105254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_CurrentUser_Public_Static_get_X509Stores_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Stores>(intPtr3) : null;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B734 File Offset: 0x00009934
		public unsafe static X509Stores LocalMachine
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1105287, RefRangeEnd = 1105289, XrefRangeStart = 1105256, XrefRangeEnd = 1105287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_LocalMachine_Public_Static_get_X509Stores_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Stores>(intPtr3) : null;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000B77C File Offset: 0x0000997C
		public unsafe static X509CertificateCollection TrustedRootCertificates
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1105365, RefRangeEnd = 1105366, XrefRangeStart = 1105289, XrefRangeEnd = 1105365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509StoreManager.NativeMethodInfoPtr_get_TrustedRootCertificates_Public_Static_get_X509CertificateCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000B7C4 File Offset: 0x000099C4
		// Note: this type is marked as 'beforefieldinit'.
		static X509StoreManager()
		{
			Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.X509", "X509StoreManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr);
			X509StoreManager.NativeFieldInfoPtr__userPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, "_userPath");
			X509StoreManager.NativeFieldInfoPtr__localMachinePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, "_localMachinePath");
			X509StoreManager.NativeFieldInfoPtr__newUserPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, "_newUserPath");
			X509StoreManager.NativeFieldInfoPtr__newLocalMachinePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, "_newLocalMachinePath");
			X509StoreManager.NativeFieldInfoPtr__userStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, "_userStore");
			X509StoreManager.NativeFieldInfoPtr__machineStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, "_machineStore");
			X509StoreManager.NativeMethodInfoPtr_get_CurrentUserPath_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663518);
			X509StoreManager.NativeMethodInfoPtr_get_LocalMachinePath_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663519);
			X509StoreManager.NativeMethodInfoPtr_get_NewCurrentUserPath_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663520);
			X509StoreManager.NativeMethodInfoPtr_get_NewLocalMachinePath_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663521);
			X509StoreManager.NativeMethodInfoPtr_get_CurrentUser_Public_Static_get_X509Stores_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663522);
			X509StoreManager.NativeMethodInfoPtr_get_LocalMachine_Public_Static_get_X509Stores_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663523);
			X509StoreManager.NativeMethodInfoPtr_get_TrustedRootCertificates_Public_Static_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509StoreManager>.NativeClassPtr, 100663524);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002190 File Offset: 0x00000390
		public X509StoreManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000B8F8 File Offset: 0x00009AF8
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000B918 File Offset: 0x00009B18
		public unsafe static string _userPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509StoreManager.NativeFieldInfoPtr__userPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509StoreManager.NativeFieldInfoPtr__userPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B930 File Offset: 0x00009B30
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000B950 File Offset: 0x00009B50
		public unsafe static string _localMachinePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509StoreManager.NativeFieldInfoPtr__localMachinePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509StoreManager.NativeFieldInfoPtr__localMachinePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000B968 File Offset: 0x00009B68
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000B988 File Offset: 0x00009B88
		public unsafe static string _newUserPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509StoreManager.NativeFieldInfoPtr__newUserPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509StoreManager.NativeFieldInfoPtr__newUserPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		public unsafe static string _newLocalMachinePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509StoreManager.NativeFieldInfoPtr__newLocalMachinePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509StoreManager.NativeFieldInfoPtr__newLocalMachinePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000B9D8 File Offset: 0x00009BD8
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000BA03 File Offset: 0x00009C03
		public unsafe static X509Stores _userStore
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509StoreManager.NativeFieldInfoPtr__userStore, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Stores>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509StoreManager.NativeFieldInfoPtr__userStore, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000BA18 File Offset: 0x00009C18
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000BA43 File Offset: 0x00009C43
		public unsafe static X509Stores _machineStore
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509StoreManager.NativeFieldInfoPtr__machineStore, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Stores>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509StoreManager.NativeFieldInfoPtr__machineStore, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr__userPath;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr__localMachinePath;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr__newUserPath;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr__newLocalMachinePath;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr__userStore;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeFieldInfoPtr__machineStore;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUserPath_Internal_Static_get_String_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalMachinePath_Internal_Static_get_String_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_get_NewCurrentUserPath_Internal_Static_get_String_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_get_NewLocalMachinePath_Internal_Static_get_String_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUser_Public_Static_get_X509Stores_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalMachine_Public_Static_get_X509Stores_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_get_TrustedRootCertificates_Public_Static_get_X509CertificateCollection_0;
	}
}
