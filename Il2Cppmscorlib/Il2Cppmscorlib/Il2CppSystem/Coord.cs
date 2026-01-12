using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000235 RID: 565
	[StructLayout(2)]
	public struct Coord
	{
		// Token: 0x06001C01 RID: 7169 RVA: 0x000A8328 File Offset: 0x000A6528
		// Note: this type is marked as 'beforefieldinit'.
		static Coord()
		{
			Il2CppClassPointerStore<Coord>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Coord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Coord>.NativeClassPtr);
			Coord.NativeFieldInfoPtr_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Coord>.NativeClassPtr, "X");
			Coord.NativeFieldInfoPtr_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Coord>.NativeClassPtr, "Y");
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x000A8380 File Offset: 0x000A6580
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Coord>.NativeClassPtr, ref this));
		}

		// Token: 0x04001B68 RID: 7016
		private static readonly IntPtr NativeFieldInfoPtr_X;

		// Token: 0x04001B69 RID: 7017
		private static readonly IntPtr NativeFieldInfoPtr_Y;

		// Token: 0x04001B6A RID: 7018
		[FieldOffset(0)]
		public short X;

		// Token: 0x04001B6B RID: 7019
		[FieldOffset(2)]
		public short Y;
	}
}
