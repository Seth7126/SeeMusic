using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000231 RID: 561
	[ObfuscatedName("System.BRECORD")]
	[StructLayout(2)]
	public struct ValueTypePrivateSealedInpvpRInUnique
	{
		// Token: 0x06001BDF RID: 7135 RVA: 0x000A760C File Offset: 0x000A580C
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypePrivateSealedInpvpRInUnique()
		{
			Il2CppClassPointerStore<ValueTypePrivateSealedInpvpRInUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "BRECORD");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTypePrivateSealedInpvpRInUnique>.NativeClassPtr);
			ValueTypePrivateSealedInpvpRInUnique.NativeFieldInfoPtr_pvRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTypePrivateSealedInpvpRInUnique>.NativeClassPtr, "pvRecord");
			ValueTypePrivateSealedInpvpRInUnique.NativeFieldInfoPtr_pRecInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTypePrivateSealedInpvpRInUnique>.NativeClassPtr, "pRecInfo");
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x000A7664 File Offset: 0x000A5864
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTypePrivateSealedInpvpRInUnique>.NativeClassPtr, ref this));
		}

		// Token: 0x04001B3C RID: 6972
		private static readonly IntPtr NativeFieldInfoPtr_pvRecord;

		// Token: 0x04001B3D RID: 6973
		private static readonly IntPtr NativeFieldInfoPtr_pRecInfo;

		// Token: 0x04001B3E RID: 6974
		[FieldOffset(0)]
		public IntPtr pvRecord;

		// Token: 0x04001B3F RID: 6975
		[FieldOffset(8)]
		public IntPtr pRecInfo;
	}
}
