using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000456 RID: 1110
	public class IContributeClientContextSink : Il2CppObjectBase
	{
		// Token: 0x06003655 RID: 13909 RVA: 0x0012F3D0 File Offset: 0x0012D5D0
		[CallerCount(0)]
		public unsafe virtual IMessageSink GetClientContextSink(IMessageSink nextSink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nextSink);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContributeClientContextSink.NativeMethodInfoPtr_GetClientContextSink_Public_Abstract_Virtual_New_IMessageSink_IMessageSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
			}
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x0012F448 File Offset: 0x0012D648
		// Note: this type is marked as 'beforefieldinit'.
		static IContributeClientContextSink()
		{
			Il2CppClassPointerStore<IContributeClientContextSink>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "IContributeClientContextSink");
			IContributeClientContextSink.NativeMethodInfoPtr_GetClientContextSink_Public_Abstract_Virtual_New_IMessageSink_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContributeClientContextSink>.NativeClassPtr, 100670913);
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x000068BA File Offset: 0x00004ABA
		public IContributeClientContextSink(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F25 RID: 12069
		private static readonly IntPtr NativeMethodInfoPtr_GetClientContextSink_Public_Abstract_Virtual_New_IMessageSink_IMessageSink_0;
	}
}
