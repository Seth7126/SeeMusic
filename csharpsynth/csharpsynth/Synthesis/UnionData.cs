using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000014 RID: 20
	[StructLayout(2)]
	public struct UnionData
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00004D70 File Offset: 0x00002F70
		// Note: this type is marked as 'beforefieldinit'.
		static UnionData()
		{
			Il2CppClassPointerStore<UnionData>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "UnionData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnionData>.NativeClassPtr);
			UnionData.NativeFieldInfoPtr_double1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnionData>.NativeClassPtr, "double1");
			UnionData.NativeFieldInfoPtr_float1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnionData>.NativeClassPtr, "float1");
			UnionData.NativeFieldInfoPtr_float2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnionData>.NativeClassPtr, "float2");
			UnionData.NativeFieldInfoPtr_int1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnionData>.NativeClassPtr, "int1");
			UnionData.NativeFieldInfoPtr_int2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnionData>.NativeClassPtr, "int2");
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00004E04 File Offset: 0x00003004
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnionData>.NativeClassPtr, ref this));
		}

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_double1;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_float1;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_float2;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_int1;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_int2;

		// Token: 0x0400008C RID: 140
		[FieldOffset(0)]
		public double double1;

		// Token: 0x0400008D RID: 141
		[FieldOffset(0)]
		public float float1;

		// Token: 0x0400008E RID: 142
		[FieldOffset(4)]
		public float float2;

		// Token: 0x0400008F RID: 143
		[FieldOffset(0)]
		public int int1;

		// Token: 0x04000090 RID: 144
		[FieldOffset(4)]
		public int int2;
	}
}
