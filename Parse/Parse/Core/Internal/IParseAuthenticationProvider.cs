using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000107 RID: 263
	public class IParseAuthenticationProvider : Il2CppObjectBase
	{
		// Token: 0x060009C5 RID: 2501 RVA: 0x000338C8 File Offset: 0x00031AC8
		[CallerCount(0)]
		public unsafe virtual Task<IDictionary<string, Object>> AuthenticateAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAuthenticationProvider.NativeMethodInfoPtr_AuthenticateAsync_Public_Abstract_Virtual_New_Task_1_IDictionary_2_String_Object_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IDictionary<string, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00033948 File Offset: 0x00031B48
		[CallerCount(0)]
		public unsafe virtual void Deauthenticate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAuthenticationProvider.NativeMethodInfoPtr_Deauthenticate_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00033998 File Offset: 0x00031B98
		[CallerCount(0)]
		public unsafe virtual bool RestoreAuthentication(IDictionary<string, Object> authData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(authData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAuthenticationProvider.NativeMethodInfoPtr_RestoreAuthentication_Public_Abstract_Virtual_New_Boolean_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00033A0C File Offset: 0x00031C0C
		public unsafe virtual string AuthType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAuthenticationProvider.NativeMethodInfoPtr_get_AuthType_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00033A64 File Offset: 0x00031C64
		// Note: this type is marked as 'beforefieldinit'.
		static IParseAuthenticationProvider()
		{
			Il2CppClassPointerStore<IParseAuthenticationProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseAuthenticationProvider");
			IParseAuthenticationProvider.NativeMethodInfoPtr_AuthenticateAsync_Public_Abstract_Virtual_New_Task_1_IDictionary_2_String_Object_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAuthenticationProvider>.NativeClassPtr, 100664470);
			IParseAuthenticationProvider.NativeMethodInfoPtr_Deauthenticate_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAuthenticationProvider>.NativeClassPtr, 100664471);
			IParseAuthenticationProvider.NativeMethodInfoPtr_RestoreAuthentication_Public_Abstract_Virtual_New_Boolean_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAuthenticationProvider>.NativeClassPtr, 100664472);
			IParseAuthenticationProvider.NativeMethodInfoPtr_get_AuthType_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAuthenticationProvider>.NativeClassPtr, 100664473);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseAuthenticationProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_AuthenticateAsync_Public_Abstract_Virtual_New_Task_1_IDictionary_2_String_Object_CancellationToken_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_Deauthenticate_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_RestoreAuthentication_Public_Abstract_Virtual_New_Boolean_IDictionary_2_String_Object_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthType_Public_Abstract_Virtual_New_get_String_0;
	}
}
