using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	[StructLayout(2)]
	public struct ACTkByte8
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x00025454 File Offset: 0x00023654
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1100469, RefRangeEnd = 1100482, XrefRangeStart = 1100469, XrefRangeEnd = 1100469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Shuffle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkByte8.NativeMethodInfoPtr_Shuffle_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00025488 File Offset: 0x00023688
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1100482, RefRangeEnd = 1100487, XrefRangeStart = 1100482, XrefRangeEnd = 1100482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnShuffle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkByte8.NativeMethodInfoPtr_UnShuffle_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000254BC File Offset: 0x000236BC
		// Note: this type is marked as 'beforefieldinit'.
		static ACTkByte8()
		{
			Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Common", "ACTkByte8");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr);
			ACTkByte8.NativeFieldInfoPtr_b1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b1");
			ACTkByte8.NativeFieldInfoPtr_b2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b2");
			ACTkByte8.NativeFieldInfoPtr_b3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b3");
			ACTkByte8.NativeFieldInfoPtr_b4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b4");
			ACTkByte8.NativeFieldInfoPtr_b5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b5");
			ACTkByte8.NativeFieldInfoPtr_b6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b6");
			ACTkByte8.NativeFieldInfoPtr_b7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b7");
			ACTkByte8.NativeFieldInfoPtr_b8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, "b8");
			ACTkByte8.NativeMethodInfoPtr_Shuffle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, 100664399);
			ACTkByte8.NativeMethodInfoPtr_UnShuffle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, 100664400);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000255B4 File Offset: 0x000237B4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ACTkByte8>.NativeClassPtr, ref this));
		}

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeFieldInfoPtr_b1;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeFieldInfoPtr_b2;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeFieldInfoPtr_b3;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeFieldInfoPtr_b4;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeFieldInfoPtr_b5;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeFieldInfoPtr_b6;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeFieldInfoPtr_b7;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeFieldInfoPtr_b8;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Public_Void_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr_UnShuffle_Public_Void_0;

		// Token: 0x0400066D RID: 1645
		[FieldOffset(0)]
		public byte b1;

		// Token: 0x0400066E RID: 1646
		[FieldOffset(1)]
		public byte b2;

		// Token: 0x0400066F RID: 1647
		[FieldOffset(2)]
		public byte b3;

		// Token: 0x04000670 RID: 1648
		[FieldOffset(3)]
		public byte b4;

		// Token: 0x04000671 RID: 1649
		[FieldOffset(4)]
		public byte b5;

		// Token: 0x04000672 RID: 1650
		[FieldOffset(5)]
		public byte b6;

		// Token: 0x04000673 RID: 1651
		[FieldOffset(6)]
		public byte b7;

		// Token: 0x04000674 RID: 1652
		[FieldOffset(7)]
		public byte b8;
	}
}
