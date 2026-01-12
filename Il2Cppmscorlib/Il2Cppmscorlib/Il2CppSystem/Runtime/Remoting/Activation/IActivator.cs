using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Activation
{
	// Token: 0x02000470 RID: 1136
	public class IActivator : Il2CppObjectBase
	{
		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06003700 RID: 14080 RVA: 0x00132364 File Offset: 0x00130564
		public unsafe virtual IActivator NextActivator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IActivator.NativeMethodInfoPtr_get_NextActivator_Public_Abstract_Virtual_New_get_IActivator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr3) : null;
			}
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x001323C8 File Offset: 0x001305C8
		[CallerCount(0)]
		public unsafe virtual IConstructionReturnMessage Activate(IConstructionCallMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IActivator.NativeMethodInfoPtr_Activate_Public_Abstract_Virtual_New_IConstructionReturnMessage_IConstructionCallMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IConstructionReturnMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x00132440 File Offset: 0x00130640
		// Note: this type is marked as 'beforefieldinit'.
		static IActivator()
		{
			Il2CppClassPointerStore<IActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Activation", "IActivator");
			IActivator.NativeMethodInfoPtr_get_NextActivator_Public_Abstract_Virtual_New_get_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IActivator>.NativeClassPtr, 100670988);
			IActivator.NativeMethodInfoPtr_Activate_Public_Abstract_Virtual_New_IConstructionReturnMessage_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IActivator>.NativeClassPtr, 100670989);
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x000068BA File Offset: 0x00004ABA
		public IActivator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F84 RID: 12164
		private static readonly IntPtr NativeMethodInfoPtr_get_NextActivator_Public_Abstract_Virtual_New_get_IActivator_0;

		// Token: 0x04002F85 RID: 12165
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Abstract_Virtual_New_IConstructionReturnMessage_IConstructionCallMessage_0;
	}
}
