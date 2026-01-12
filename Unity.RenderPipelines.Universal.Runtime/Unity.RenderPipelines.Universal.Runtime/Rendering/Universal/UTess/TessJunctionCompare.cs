using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001EC RID: 492
	[StructLayout(2)]
	public struct TessJunctionCompare
	{
		// Token: 0x06002036 RID: 8246 RVA: 0x0008B938 File Offset: 0x00089B38
		[CallerCount(0)]
		public unsafe int Compare(int2 a, int2 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessJunctionCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x0008B99E File Offset: 0x00089B9E
		// Note: this type is marked as 'beforefieldinit'.
		static TessJunctionCompare()
		{
			Il2CppClassPointerStore<TessJunctionCompare>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "TessJunctionCompare");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TessJunctionCompare>.NativeClassPtr);
			TessJunctionCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessJunctionCompare>.NativeClassPtr, 100666026);
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x0008B9D7 File Offset: 0x00089BD7
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TessJunctionCompare>.NativeClassPtr, ref this));
		}

		// Token: 0x04001679 RID: 5753
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0;
	}
}
