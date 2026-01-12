using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000020 RID: 32
	[StructLayout(2)]
	public struct jvalue
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x000060A4 File Offset: 0x000042A4
		// Note: this type is marked as 'beforefieldinit'.
		static jvalue()
		{
			Il2CppClassPointerStore<jvalue>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine", "jvalue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<jvalue>.NativeClassPtr);
			jvalue.NativeFieldInfoPtr_z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "z");
			jvalue.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "b");
			jvalue.NativeFieldInfoPtr_c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "c");
			jvalue.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "s");
			jvalue.NativeFieldInfoPtr_i = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "i");
			jvalue.NativeFieldInfoPtr_j = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "j");
			jvalue.NativeFieldInfoPtr_f = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "f");
			jvalue.NativeFieldInfoPtr_d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "d");
			jvalue.NativeFieldInfoPtr_l = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<jvalue>.NativeClassPtr, "l");
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006188 File Offset: 0x00004388
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<jvalue>.NativeClassPtr, ref this));
		}

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_z;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_b;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_c;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_s;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_i;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_j;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeFieldInfoPtr_f;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr_d;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_l;

		// Token: 0x0400008F RID: 143
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool z;

		// Token: 0x04000090 RID: 144
		[FieldOffset(0)]
		public sbyte b;

		// Token: 0x04000091 RID: 145
		[FieldOffset(0)]
		public char c;

		// Token: 0x04000092 RID: 146
		[FieldOffset(0)]
		public short s;

		// Token: 0x04000093 RID: 147
		[FieldOffset(0)]
		public int i;

		// Token: 0x04000094 RID: 148
		[FieldOffset(0)]
		public long j;

		// Token: 0x04000095 RID: 149
		[FieldOffset(0)]
		public float f;

		// Token: 0x04000096 RID: 150
		[FieldOffset(0)]
		public double d;

		// Token: 0x04000097 RID: 151
		[FieldOffset(0)]
		public IntPtr l;
	}
}
