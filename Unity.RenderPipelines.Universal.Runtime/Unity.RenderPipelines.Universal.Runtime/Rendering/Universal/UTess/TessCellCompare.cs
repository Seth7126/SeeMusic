using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001EB RID: 491
	[StructLayout(2)]
	public struct TessCellCompare
	{
		// Token: 0x06002033 RID: 8243 RVA: 0x0008B884 File Offset: 0x00089A84
		[CallerCount(0)]
		public unsafe int Compare(int3 a, int3 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessCellCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int3_int3_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x0008B8EA File Offset: 0x00089AEA
		// Note: this type is marked as 'beforefieldinit'.
		static TessCellCompare()
		{
			Il2CppClassPointerStore<TessCellCompare>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "TessCellCompare");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TessCellCompare>.NativeClassPtr);
			TessCellCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int3_int3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessCellCompare>.NativeClassPtr, 100666025);
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x0008B923 File Offset: 0x00089B23
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TessCellCompare>.NativeClassPtr, ref this));
		}

		// Token: 0x04001678 RID: 5752
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int3_int3_0;
	}
}
