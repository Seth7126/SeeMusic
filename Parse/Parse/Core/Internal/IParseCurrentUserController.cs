using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000157 RID: 343
	public class IParseCurrentUserController : Il2CppObjectBase
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x00044284 File Offset: 0x00042484
		[CallerCount(0)]
		public unsafe virtual Task<string> GetCurrentSessionTokenAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCurrentUserController.NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Public_Abstract_Virtual_New_Task_1_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00044304 File Offset: 0x00042504
		[CallerCount(0)]
		public unsafe virtual Task LogOutAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCurrentUserController.NativeMethodInfoPtr_LogOutAsync_Public_Abstract_Virtual_New_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00044384 File Offset: 0x00042584
		// Note: this type is marked as 'beforefieldinit'.
		static IParseCurrentUserController()
		{
			Il2CppClassPointerStore<IParseCurrentUserController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseCurrentUserController");
			IParseCurrentUserController.NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Public_Abstract_Virtual_New_Task_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCurrentUserController>.NativeClassPtr, 100664872);
			IParseCurrentUserController.NativeMethodInfoPtr_LogOutAsync_Public_Abstract_Virtual_New_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCurrentUserController>.NativeClassPtr, 100664873);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseCurrentUserController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Public_Abstract_Virtual_New_Task_1_String_CancellationToken_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_LogOutAsync_Public_Abstract_Virtual_New_Task_CancellationToken_0;
	}
}
