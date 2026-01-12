using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000154 RID: 340
	public static class HaltonSequence : Object
	{
		// Token: 0x060010D4 RID: 4308 RVA: 0x00052BCC File Offset: 0x00050DCC
		[CallerCount(0)]
		public unsafe static float Get(int index, int radix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HaltonSequence.NativeMethodInfoPtr_Get_Public_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00052C32 File Offset: 0x00050E32
		// Note: this type is marked as 'beforefieldinit'.
		static HaltonSequence()
		{
			Il2CppClassPointerStore<HaltonSequence>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "HaltonSequence");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HaltonSequence>.NativeClassPtr);
			HaltonSequence.NativeMethodInfoPtr_Get_Public_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HaltonSequence>.NativeClassPtr, 100665110);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public HaltonSequence(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C80 RID: 3200
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_Single_Int32_Int32_0;
	}
}
