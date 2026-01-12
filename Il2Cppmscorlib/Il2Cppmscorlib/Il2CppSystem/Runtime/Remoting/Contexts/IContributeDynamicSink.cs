using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000457 RID: 1111
	public class IContributeDynamicSink : Il2CppObjectBase
	{
		// Token: 0x06003658 RID: 13912 RVA: 0x0012F478 File Offset: 0x0012D678
		[CallerCount(0)]
		public unsafe virtual IDynamicMessageSink GetDynamicSink()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContributeDynamicSink.NativeMethodInfoPtr_GetDynamicSink_Public_Abstract_Virtual_New_IDynamicMessageSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDynamicMessageSink>(intPtr3) : null;
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x0012F4D9 File Offset: 0x0012D6D9
		// Note: this type is marked as 'beforefieldinit'.
		static IContributeDynamicSink()
		{
			Il2CppClassPointerStore<IContributeDynamicSink>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "IContributeDynamicSink");
			IContributeDynamicSink.NativeMethodInfoPtr_GetDynamicSink_Public_Abstract_Virtual_New_IDynamicMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContributeDynamicSink>.NativeClassPtr, 100670914);
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x000068BA File Offset: 0x00004ABA
		public IContributeDynamicSink(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F26 RID: 12070
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicSink_Public_Abstract_Virtual_New_IDynamicMessageSink_0;
	}
}
