using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000154 RID: 340
	public class IParseSessionController : Il2CppObjectBase
	{
		// Token: 0x06000CCC RID: 3276 RVA: 0x000439CC File Offset: 0x00041BCC
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> GetSessionAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseSessionController.NativeMethodInfoPtr_GetSessionAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00043A64 File Offset: 0x00041C64
		[CallerCount(0)]
		public unsafe virtual Task RevokeAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseSessionController.NativeMethodInfoPtr_RevokeAsync_Public_Abstract_Virtual_New_Task_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00043AFC File Offset: 0x00041CFC
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> UpgradeToRevocableSessionAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseSessionController.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00043B94 File Offset: 0x00041D94
		[CallerCount(0)]
		public unsafe virtual bool IsRevocableSessionToken(string sessionToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseSessionController.NativeMethodInfoPtr_IsRevocableSessionToken_Public_Abstract_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00043C08 File Offset: 0x00041E08
		// Note: this type is marked as 'beforefieldinit'.
		static IParseSessionController()
		{
			Il2CppClassPointerStore<IParseSessionController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseSessionController");
			IParseSessionController.NativeMethodInfoPtr_GetSessionAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseSessionController>.NativeClassPtr, 100664859);
			IParseSessionController.NativeMethodInfoPtr_RevokeAsync_Public_Abstract_Virtual_New_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseSessionController>.NativeClassPtr, 100664860);
			IParseSessionController.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseSessionController>.NativeClassPtr, 100664861);
			IParseSessionController.NativeMethodInfoPtr_IsRevocableSessionToken_Public_Abstract_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseSessionController>.NativeClassPtr, 100664862);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseSessionController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_GetSessionAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_RevokeAsync_Public_Abstract_Virtual_New_Task_String_CancellationToken_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_IsRevocableSessionToken_Public_Abstract_Virtual_New_Boolean_String_0;
	}
}
