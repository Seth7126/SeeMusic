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
	// Token: 0x02000158 RID: 344
	public class IParseUserController : Il2CppObjectBase
	{
		// Token: 0x06000CEA RID: 3306 RVA: 0x000443D4 File Offset: 0x000425D4
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> SignUpAsync(IObjectState state, IDictionary<string, IParseFieldOperation> operations, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operations);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseUserController.NativeMethodInfoPtr_SignUpAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00044484 File Offset: 0x00042684
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> LogInAsync(string username, string password, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00044534 File Offset: 0x00042734
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> LogInAsync(string authType, IDictionary<string, Object> data, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_IDictionary_2_String_Object_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000445E4 File Offset: 0x000427E4
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> GetUserAsync(string sessionToken, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseUserController.NativeMethodInfoPtr_GetUserAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0004467C File Offset: 0x0004287C
		[CallerCount(0)]
		public unsafe virtual Task RequestPasswordResetAsync(string email, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(email);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseUserController.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Abstract_Virtual_New_Task_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00044714 File Offset: 0x00042914
		// Note: this type is marked as 'beforefieldinit'.
		static IParseUserController()
		{
			Il2CppClassPointerStore<IParseUserController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseUserController");
			IParseUserController.NativeMethodInfoPtr_SignUpAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseUserController>.NativeClassPtr, 100664874);
			IParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseUserController>.NativeClassPtr, 100664875);
			IParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_IDictionary_2_String_Object_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseUserController>.NativeClassPtr, 100664876);
			IParseUserController.NativeMethodInfoPtr_GetUserAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseUserController>.NativeClassPtr, 100664877);
			IParseUserController.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Abstract_Virtual_New_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseUserController>.NativeClassPtr, 100664878);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseUserController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_SignUpAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_CancellationToken_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_LogInAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_String_CancellationToken_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_LogInAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_IDictionary_2_String_Object_CancellationToken_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_GetUserAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_String_CancellationToken_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Abstract_Virtual_New_Task_String_CancellationToken_0;
	}
}
