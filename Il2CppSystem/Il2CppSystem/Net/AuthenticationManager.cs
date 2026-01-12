using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Net
{
	// Token: 0x020001E2 RID: 482
	public class AuthenticationManager : Object
	{
		// Token: 0x06001B9A RID: 7066 RVA: 0x0008D14C File Offset: 0x0008B34C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595928, RefRangeEnd = 595930, XrefRangeStart = 595891, XrefRangeEnd = 595928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureModules()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticationManager.NativeMethodInfoPtr_EnsureModules_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x0008D180 File Offset: 0x0008B380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 595955, RefRangeEnd = 595956, XrefRangeStart = 595930, XrefRangeEnd = 595955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(challenge);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(request);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticationManager.NativeMethodInfoPtr_Authenticate_Public_Static_Authorization_String_WebRequest_ICredentials_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x0008D210 File Offset: 0x0008B410
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595997, RefRangeEnd = 595999, XrefRangeStart = 595956, XrefRangeEnd = 595997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Authorization DoAuthenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(challenge);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(request);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticationManager.NativeMethodInfoPtr_DoAuthenticate_Private_Static_Authorization_String_WebRequest_ICredentials_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x0008D2A0 File Offset: 0x0008B4A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 596027, RefRangeEnd = 596029, XrefRangeStart = 595999, XrefRangeEnd = 596027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticationManager.NativeMethodInfoPtr_PreAuthenticate_Public_Static_Authorization_WebRequest_ICredentials_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x0008D318 File Offset: 0x0008B518
		// Note: this type is marked as 'beforefieldinit'.
		static AuthenticationManager()
		{
			Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "AuthenticationManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr);
			AuthenticationManager.NativeFieldInfoPtr_modules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, "modules");
			AuthenticationManager.NativeFieldInfoPtr_locker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, "locker");
			AuthenticationManager.NativeFieldInfoPtr_credential_policy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, "credential_policy");
			AuthenticationManager.NativeMethodInfoPtr_EnsureModules_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, 100666815);
			AuthenticationManager.NativeMethodInfoPtr_Authenticate_Public_Static_Authorization_String_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, 100666816);
			AuthenticationManager.NativeMethodInfoPtr_DoAuthenticate_Private_Static_Authorization_String_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, 100666817);
			AuthenticationManager.NativeMethodInfoPtr_PreAuthenticate_Public_Static_Authorization_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticationManager>.NativeClassPtr, 100666818);
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x0000257C File Offset: 0x0000077C
		public AuthenticationManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x0008D3D4 File Offset: 0x0008B5D4
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x0008D3FF File Offset: 0x0008B5FF
		public unsafe static ArrayList modules
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AuthenticationManager.NativeFieldInfoPtr_modules, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AuthenticationManager.NativeFieldInfoPtr_modules, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x0008D414 File Offset: 0x0008B614
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x0008D43F File Offset: 0x0008B63F
		public unsafe static Object locker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AuthenticationManager.NativeFieldInfoPtr_locker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AuthenticationManager.NativeFieldInfoPtr_locker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x0008D454 File Offset: 0x0008B654
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x0008D47F File Offset: 0x0008B67F
		public unsafe static ICredentialPolicy credential_policy
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AuthenticationManager.NativeFieldInfoPtr_credential_policy, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentialPolicy>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AuthenticationManager.NativeFieldInfoPtr_credential_policy, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400169C RID: 5788
		private static readonly IntPtr NativeFieldInfoPtr_modules;

		// Token: 0x0400169D RID: 5789
		private static readonly IntPtr NativeFieldInfoPtr_locker;

		// Token: 0x0400169E RID: 5790
		private static readonly IntPtr NativeFieldInfoPtr_credential_policy;

		// Token: 0x0400169F RID: 5791
		private static readonly IntPtr NativeMethodInfoPtr_EnsureModules_Private_Static_Void_0;

		// Token: 0x040016A0 RID: 5792
		private static readonly IntPtr NativeMethodInfoPtr_Authenticate_Public_Static_Authorization_String_WebRequest_ICredentials_0;

		// Token: 0x040016A1 RID: 5793
		private static readonly IntPtr NativeMethodInfoPtr_DoAuthenticate_Private_Static_Authorization_String_WebRequest_ICredentials_0;

		// Token: 0x040016A2 RID: 5794
		private static readonly IntPtr NativeMethodInfoPtr_PreAuthenticate_Public_Static_Authorization_WebRequest_ICredentials_0;
	}
}
