using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004D RID: 77
	[Serializable]
	[StructLayout(2)]
	public struct ACTkByte4
	{
		// Token: 0x060006AB RID: 1707 RVA: 0x00025330 File Offset: 0x00023530
		[CallerCount(44)]
		[CachedScanResults(RefRangeStart = 1100392, RefRangeEnd = 1100436, XrefRangeStart = 1100392, XrefRangeEnd = 1100392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Shuffle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkByte4.NativeMethodInfoPtr_Shuffle_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00025364 File Offset: 0x00023564
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 1100436, RefRangeEnd = 1100469, XrefRangeStart = 1100436, XrefRangeEnd = 1100436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnShuffle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkByte4.NativeMethodInfoPtr_UnShuffle_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00025398 File Offset: 0x00023598
		// Note: this type is marked as 'beforefieldinit'.
		static ACTkByte4()
		{
			Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Common", "ACTkByte4");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr);
			ACTkByte4.NativeFieldInfoPtr_b1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, "b1");
			ACTkByte4.NativeFieldInfoPtr_b2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, "b2");
			ACTkByte4.NativeFieldInfoPtr_b3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, "b3");
			ACTkByte4.NativeFieldInfoPtr_b4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, "b4");
			ACTkByte4.NativeMethodInfoPtr_Shuffle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, 100664397);
			ACTkByte4.NativeMethodInfoPtr_UnShuffle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, 100664398);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00025440 File Offset: 0x00023640
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ACTkByte4>.NativeClassPtr, ref this));
		}

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeFieldInfoPtr_b1;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeFieldInfoPtr_b2;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeFieldInfoPtr_b3;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeFieldInfoPtr_b4;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Public_Void_0;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeMethodInfoPtr_UnShuffle_Public_Void_0;

		// Token: 0x0400065F RID: 1631
		[FieldOffset(0)]
		public byte b1;

		// Token: 0x04000660 RID: 1632
		[FieldOffset(1)]
		public byte b2;

		// Token: 0x04000661 RID: 1633
		[FieldOffset(2)]
		public byte b3;

		// Token: 0x04000662 RID: 1634
		[FieldOffset(3)]
		public byte b4;
	}
}
