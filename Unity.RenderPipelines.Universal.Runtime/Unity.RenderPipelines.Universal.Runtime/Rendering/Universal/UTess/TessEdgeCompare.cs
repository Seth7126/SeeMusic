using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001EA RID: 490
	[StructLayout(2)]
	public struct TessEdgeCompare
	{
		// Token: 0x06002030 RID: 8240 RVA: 0x0008B7D0 File Offset: 0x000899D0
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessEdgeCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x0008B836 File Offset: 0x00089A36
		// Note: this type is marked as 'beforefieldinit'.
		static TessEdgeCompare()
		{
			Il2CppClassPointerStore<TessEdgeCompare>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "TessEdgeCompare");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TessEdgeCompare>.NativeClassPtr);
			TessEdgeCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessEdgeCompare>.NativeClassPtr, 100666024);
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x0008B86F File Offset: 0x00089A6F
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TessEdgeCompare>.NativeClassPtr, ref this));
		}

		// Token: 0x04001677 RID: 5751
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0;
	}
}
