using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000EF RID: 239
	[StructLayout(2)]
	public struct DateTimeToken
	{
		// Token: 0x06000CC3 RID: 3267 RVA: 0x0004D04C File Offset: 0x0004B24C
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeToken()
		{
			Il2CppClassPointerStore<DateTimeToken>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DateTimeToken");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeToken>.NativeClassPtr);
			DateTimeToken.NativeFieldInfoPtr_dtt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeToken>.NativeClassPtr, "dtt");
			DateTimeToken.NativeFieldInfoPtr_suffix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeToken>.NativeClassPtr, "suffix");
			DateTimeToken.NativeFieldInfoPtr_num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeToken>.NativeClassPtr, "num");
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0004D0B8 File Offset: 0x0004B2B8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DateTimeToken>.NativeClassPtr, ref this));
		}

		// Token: 0x04000BA4 RID: 2980
		private static readonly IntPtr NativeFieldInfoPtr_dtt;

		// Token: 0x04000BA5 RID: 2981
		private static readonly IntPtr NativeFieldInfoPtr_suffix;

		// Token: 0x04000BA6 RID: 2982
		private static readonly IntPtr NativeFieldInfoPtr_num;

		// Token: 0x04000BA7 RID: 2983
		[FieldOffset(0)]
		public DateTimeParse.EnumNInternalSealedvaEnNuMoNuDaMoYeNuTiUnique dtt;

		// Token: 0x04000BA8 RID: 2984
		[FieldOffset(4)]
		public TokenType suffix;

		// Token: 0x04000BA9 RID: 2985
		[FieldOffset(8)]
		public int num;
	}
}
