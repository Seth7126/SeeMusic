using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000074 RID: 116
	[StructLayout(2)]
	public struct FastMemoryDesc
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x0001F950 File Offset: 0x0001DB50
		// Note: this type is marked as 'beforefieldinit'.
		static FastMemoryDesc()
		{
			Il2CppClassPointerStore<FastMemoryDesc>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "FastMemoryDesc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FastMemoryDesc>.NativeClassPtr);
			FastMemoryDesc.NativeFieldInfoPtr_inFastMemory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FastMemoryDesc>.NativeClassPtr, "inFastMemory");
			FastMemoryDesc.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FastMemoryDesc>.NativeClassPtr, "flags");
			FastMemoryDesc.NativeFieldInfoPtr_residencyFraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FastMemoryDesc>.NativeClassPtr, "residencyFraction");
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FastMemoryDesc>.NativeClassPtr, ref this));
		}

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeFieldInfoPtr_inFastMemory;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeFieldInfoPtr_residencyFraction;

		// Token: 0x040004BA RID: 1210
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool inFastMemory;

		// Token: 0x040004BB RID: 1211
		[FieldOffset(4)]
		public FastMemoryFlags flags;

		// Token: 0x040004BC RID: 1212
		[FieldOffset(8)]
		public float residencyFraction;
	}
}
