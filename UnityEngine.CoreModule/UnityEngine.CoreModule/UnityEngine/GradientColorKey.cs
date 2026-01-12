using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000500 RID: 1280
	[StructLayout(2)]
	public struct GradientColorKey
	{
		// Token: 0x060018A1 RID: 6305 RVA: 0x00048510 File Offset: 0x00046710
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 773869, RefRangeEnd = 773900, XrefRangeStart = 773869, XrefRangeEnd = 773869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientColorKey(Color col, float time)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref col;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientColorKey.NativeMethodInfoPtr__ctor_Public_Void_Color_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00048568 File Offset: 0x00046768
		// Note: this type is marked as 'beforefieldinit'.
		static GradientColorKey()
		{
			Il2CppClassPointerStore<GradientColorKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "GradientColorKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientColorKey>.NativeClassPtr);
			GradientColorKey.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientColorKey>.NativeClassPtr, "color");
			GradientColorKey.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientColorKey>.NativeClassPtr, "time");
			GradientColorKey.NativeMethodInfoPtr__ctor_Public_Void_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientColorKey>.NativeClassPtr, 100664882);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x000485D4 File Offset: 0x000467D4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GradientColorKey>.NativeClassPtr, ref this));
		}

		// Token: 0x04000F30 RID: 3888
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04000F31 RID: 3889
		private static readonly IntPtr NativeFieldInfoPtr_time;

		// Token: 0x04000F32 RID: 3890
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Single_0;

		// Token: 0x04000F33 RID: 3891
		[FieldOffset(0)]
		public Color color;

		// Token: 0x04000F34 RID: 3892
		[FieldOffset(16)]
		public float time;
	}
}
