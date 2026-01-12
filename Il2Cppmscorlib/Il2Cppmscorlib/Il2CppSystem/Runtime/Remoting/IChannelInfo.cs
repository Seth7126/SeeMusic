using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000424 RID: 1060
	public class IChannelInfo : Il2CppObjectBase
	{
		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06003385 RID: 13189 RVA: 0x001215E8 File Offset: 0x0011F7E8
		public unsafe virtual Il2CppReferenceArray<Object> ChannelData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChannelInfo.NativeMethodInfoPtr_get_ChannelData_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x00121649 File Offset: 0x0011F849
		// Note: this type is marked as 'beforefieldinit'.
		static IChannelInfo()
		{
			Il2CppClassPointerStore<IChannelInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "IChannelInfo");
			IChannelInfo.NativeMethodInfoPtr_get_ChannelData_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChannelInfo>.NativeClassPtr, 100670567);
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x000068BA File Offset: 0x00004ABA
		public IChannelInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002D3F RID: 11583
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelData_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Object_0;
	}
}
