using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000BC RID: 188
	[StructLayout(2)]
	public struct DecalSubDrawCall
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x000335C8 File Offset: 0x000317C8
		public unsafe int count
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalSubDrawCall.NativeMethodInfoPtr_get_count_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0003360C File Offset: 0x0003180C
		// Note: this type is marked as 'beforefieldinit'.
		static DecalSubDrawCall()
		{
			Il2CppClassPointerStore<DecalSubDrawCall>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalSubDrawCall");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalSubDrawCall>.NativeClassPtr);
			DecalSubDrawCall.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSubDrawCall>.NativeClassPtr, "start");
			DecalSubDrawCall.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSubDrawCall>.NativeClassPtr, "end");
			DecalSubDrawCall.NativeMethodInfoPtr_get_count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalSubDrawCall>.NativeClassPtr, 100664444);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00033678 File Offset: 0x00031878
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DecalSubDrawCall>.NativeClassPtr, ref this));
		}

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_get_Int32_0;

		// Token: 0x0400082A RID: 2090
		[FieldOffset(0)]
		public int start;

		// Token: 0x0400082B RID: 2091
		[FieldOffset(4)]
		public int end;
	}
}
