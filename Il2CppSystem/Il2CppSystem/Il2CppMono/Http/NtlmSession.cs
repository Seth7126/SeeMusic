using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Protocol.Ntlm;
using Il2CppSystem;
using Il2CppSystem.Net;

namespace Il2CppMono.Http
{
	// Token: 0x02000065 RID: 101
	public class NtlmSession : Object
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00013ED0 File Offset: 0x000120D0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NtlmSession()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NtlmSession>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NtlmSession.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00013F1C File Offset: 0x0001211C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562693, RefRangeEnd = 562694, XrefRangeStart = 562641, XrefRangeEnd = 562693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(challenge);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(webRequest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NtlmSession.NativeMethodInfoPtr_Authenticate_Public_Authorization_String_WebRequest_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00013FBC File Offset: 0x000121BC
		// Note: this type is marked as 'beforefieldinit'.
		static NtlmSession()
		{
			Il2CppClassPointerStore<NtlmSession>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Http", "NtlmSession");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NtlmSession>.NativeClassPtr);
			NtlmSession.NativeFieldInfoPtr_message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NtlmSession>.NativeClassPtr, "message");
			NtlmSession.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NtlmSession>.NativeClassPtr, 100663669);
			NtlmSession.NativeMethodInfoPtr_Authenticate_Public_Authorization_String_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NtlmSession>.NativeClassPtr, 100663670);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000257C File Offset: 0x0000077C
		public NtlmSession(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00014028 File Offset: 0x00012228
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0001405C File Offset: 0x0001225C
		public unsafe MessageBase message
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NtlmSession.NativeFieldInfoPtr_message);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MessageBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NtlmSession.NativeFieldInfoPtr_message), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_message;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_Authenticate_Public_Authorization_String_WebRequest_ICredentials_0;
	}
}
