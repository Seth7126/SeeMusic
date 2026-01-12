using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000195 RID: 405
	public class IAuthenticationModule : Il2CppObjectBase
	{
		// Token: 0x060017A4 RID: 6052 RVA: 0x0007A204 File Offset: 0x00078404
		[CallerCount(0)]
		public unsafe virtual Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(challenge);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(request);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAuthenticationModule.NativeMethodInfoPtr_Authenticate_Public_Abstract_Virtual_New_Authorization_String_WebRequest_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0007A2AC File Offset: 0x000784AC
		[CallerCount(0)]
		public unsafe virtual Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAuthenticationModule.NativeMethodInfoPtr_PreAuthenticate_Public_Abstract_Virtual_New_Authorization_WebRequest_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x0007A33C File Offset: 0x0007853C
		public unsafe virtual string AuthenticationType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAuthenticationModule.NativeMethodInfoPtr_get_AuthenticationType_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0007A394 File Offset: 0x00078594
		// Note: this type is marked as 'beforefieldinit'.
		static IAuthenticationModule()
		{
			Il2CppClassPointerStore<IAuthenticationModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "IAuthenticationModule");
			IAuthenticationModule.NativeMethodInfoPtr_Authenticate_Public_Abstract_Virtual_New_Authorization_String_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAuthenticationModule>.NativeClassPtr, 100666355);
			IAuthenticationModule.NativeMethodInfoPtr_PreAuthenticate_Public_Abstract_Virtual_New_Authorization_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAuthenticationModule>.NativeClassPtr, 100666356);
			IAuthenticationModule.NativeMethodInfoPtr_get_AuthenticationType_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAuthenticationModule>.NativeClassPtr, 100666357);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IAuthenticationModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013AE RID: 5038
		private static readonly IntPtr NativeMethodInfoPtr_Authenticate_Public_Abstract_Virtual_New_Authorization_String_WebRequest_ICredentials_0;

		// Token: 0x040013AF RID: 5039
		private static readonly IntPtr NativeMethodInfoPtr_PreAuthenticate_Public_Abstract_Virtual_New_Authorization_WebRequest_ICredentials_0;

		// Token: 0x040013B0 RID: 5040
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthenticationType_Public_Abstract_Virtual_New_get_String_0;
	}
}
