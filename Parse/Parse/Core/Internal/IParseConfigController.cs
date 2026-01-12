using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000112 RID: 274
	public class IParseConfigController : Il2CppObjectBase
	{
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00034E38 File Offset: 0x00033038
		public unsafe virtual IParseCurrentConfigController CurrentConfigController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseConfigController.NativeMethodInfoPtr_get_CurrentConfigController_Public_Abstract_Virtual_New_get_IParseCurrentConfigController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentConfigController>(intPtr3) : null;
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00034E9C File Offset: 0x0003309C
		[CallerCount(0)]
		public unsafe virtual Task<ParseConfig> FetchConfigAsync(string sessionToken, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseConfigController.NativeMethodInfoPtr_FetchConfigAsync_Public_Abstract_Virtual_New_Task_1_ParseConfig_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00034F34 File Offset: 0x00033134
		// Note: this type is marked as 'beforefieldinit'.
		static IParseConfigController()
		{
			Il2CppClassPointerStore<IParseConfigController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseConfigController");
			IParseConfigController.NativeMethodInfoPtr_get_CurrentConfigController_Public_Abstract_Virtual_New_get_IParseCurrentConfigController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseConfigController>.NativeClassPtr, 100664496);
			IParseConfigController.NativeMethodInfoPtr_FetchConfigAsync_Public_Abstract_Virtual_New_Task_1_ParseConfig_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseConfigController>.NativeClassPtr, 100664497);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseConfigController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentConfigController_Public_Abstract_Virtual_New_get_IParseCurrentConfigController_0;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeMethodInfoPtr_FetchConfigAsync_Public_Abstract_Virtual_New_Task_1_ParseConfig_String_CancellationToken_0;
	}
}
