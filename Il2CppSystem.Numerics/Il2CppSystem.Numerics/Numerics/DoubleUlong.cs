using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Numerics
{
	// Token: 0x0200000B RID: 11
	[StructLayout(2)]
	public struct DoubleUlong
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00006F5C File Offset: 0x0000515C
		// Note: this type is marked as 'beforefieldinit'.
		static DoubleUlong()
		{
			Il2CppClassPointerStore<DoubleUlong>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Numerics.dll", "System.Numerics", "DoubleUlong");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DoubleUlong>.NativeClassPtr);
			DoubleUlong.NativeFieldInfoPtr_dbl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DoubleUlong>.NativeClassPtr, "dbl");
			DoubleUlong.NativeFieldInfoPtr_uu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DoubleUlong>.NativeClassPtr, "uu");
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006FB4 File Offset: 0x000051B4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DoubleUlong>.NativeClassPtr, ref this));
		}

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr_dbl;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr_uu;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(0)]
		public double dbl;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(0)]
		public ulong uu;
	}
}
