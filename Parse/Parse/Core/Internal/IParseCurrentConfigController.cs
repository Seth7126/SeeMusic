using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000113 RID: 275
	public class IParseCurrentConfigController : Il2CppObjectBase
	{
		// Token: 0x06000A0E RID: 2574 RVA: 0x00034F84 File Offset: 0x00033184
		[CallerCount(0)]
		public unsafe virtual Task<ParseConfig> GetCurrentConfigAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCurrentConfigController.NativeMethodInfoPtr_GetCurrentConfigAsync_Public_Abstract_Virtual_New_Task_1_ParseConfig_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00034FE8 File Offset: 0x000331E8
		[CallerCount(0)]
		public unsafe virtual Task SetCurrentConfigAsync(ParseConfig config)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(config);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCurrentConfigController.NativeMethodInfoPtr_SetCurrentConfigAsync_Public_Abstract_Virtual_New_Task_ParseConfig_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00035060 File Offset: 0x00033260
		[CallerCount(0)]
		public unsafe virtual Task ClearCurrentConfigAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigAsync_Public_Abstract_Virtual_New_Task_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x000350C4 File Offset: 0x000332C4
		[CallerCount(0)]
		public unsafe virtual Task ClearCurrentConfigInMemoryAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigInMemoryAsync_Public_Abstract_Virtual_New_Task_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00035128 File Offset: 0x00033328
		// Note: this type is marked as 'beforefieldinit'.
		static IParseCurrentConfigController()
		{
			Il2CppClassPointerStore<IParseCurrentConfigController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseCurrentConfigController");
			IParseCurrentConfigController.NativeMethodInfoPtr_GetCurrentConfigAsync_Public_Abstract_Virtual_New_Task_1_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCurrentConfigController>.NativeClassPtr, 100664498);
			IParseCurrentConfigController.NativeMethodInfoPtr_SetCurrentConfigAsync_Public_Abstract_Virtual_New_Task_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCurrentConfigController>.NativeClassPtr, 100664499);
			IParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigAsync_Public_Abstract_Virtual_New_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCurrentConfigController>.NativeClassPtr, 100664500);
			IParseCurrentConfigController.NativeMethodInfoPtr_ClearCurrentConfigInMemoryAsync_Public_Abstract_Virtual_New_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCurrentConfigController>.NativeClassPtr, 100664501);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseCurrentConfigController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentConfigAsync_Public_Abstract_Virtual_New_Task_1_ParseConfig_0;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentConfigAsync_Public_Abstract_Virtual_New_Task_ParseConfig_0;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeMethodInfoPtr_ClearCurrentConfigAsync_Public_Abstract_Virtual_New_Task_0;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeMethodInfoPtr_ClearCurrentConfigInMemoryAsync_Public_Abstract_Virtual_New_Task_0;
	}
}
