using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000501 RID: 1281
	[StructLayout(2)]
	public struct GradientAlphaKey
	{
		// Token: 0x060018A4 RID: 6308 RVA: 0x000485E8 File Offset: 0x000467E8
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 368085, RefRangeEnd = 368124, XrefRangeStart = 368085, XrefRangeEnd = 368124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientAlphaKey(float alpha, float time)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alpha;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientAlphaKey.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x00048640 File Offset: 0x00046840
		// Note: this type is marked as 'beforefieldinit'.
		static GradientAlphaKey()
		{
			Il2CppClassPointerStore<GradientAlphaKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "GradientAlphaKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientAlphaKey>.NativeClassPtr);
			GradientAlphaKey.NativeFieldInfoPtr_alpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientAlphaKey>.NativeClassPtr, "alpha");
			GradientAlphaKey.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientAlphaKey>.NativeClassPtr, "time");
			GradientAlphaKey.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientAlphaKey>.NativeClassPtr, 100664883);
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x000486AC File Offset: 0x000468AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GradientAlphaKey>.NativeClassPtr, ref this));
		}

		// Token: 0x04000F35 RID: 3893
		private static readonly IntPtr NativeFieldInfoPtr_alpha;

		// Token: 0x04000F36 RID: 3894
		private static readonly IntPtr NativeFieldInfoPtr_time;

		// Token: 0x04000F37 RID: 3895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0;

		// Token: 0x04000F38 RID: 3896
		[FieldOffset(0)]
		public float alpha;

		// Token: 0x04000F39 RID: 3897
		[FieldOffset(4)]
		public float time;
	}
}
