using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000230 RID: 560
	[StructLayout(2)]
	public struct Variant
	{
		// Token: 0x06001BDC RID: 7132 RVA: 0x000A73F0 File Offset: 0x000A55F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287292, XrefRangeEnd = 1287302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Variant.NativeMethodInfoPtr_Clear_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x000A7424 File Offset: 0x000A5624
		// Note: this type is marked as 'beforefieldinit'.
		static Variant()
		{
			Il2CppClassPointerStore<Variant>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Variant");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Variant>.NativeClassPtr);
			Variant.NativeFieldInfoPtr_vt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "vt");
			Variant.NativeFieldInfoPtr_wReserved1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "wReserved1");
			Variant.NativeFieldInfoPtr_wReserved2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "wReserved2");
			Variant.NativeFieldInfoPtr_wReserved3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "wReserved3");
			Variant.NativeFieldInfoPtr_llVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "llVal");
			Variant.NativeFieldInfoPtr_lVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "lVal");
			Variant.NativeFieldInfoPtr_bVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "bVal");
			Variant.NativeFieldInfoPtr_iVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "iVal");
			Variant.NativeFieldInfoPtr_fltVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "fltVal");
			Variant.NativeFieldInfoPtr_dblVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "dblVal");
			Variant.NativeFieldInfoPtr_boolVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "boolVal");
			Variant.NativeFieldInfoPtr_bstrVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "bstrVal");
			Variant.NativeFieldInfoPtr_cVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "cVal");
			Variant.NativeFieldInfoPtr_uiVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "uiVal");
			Variant.NativeFieldInfoPtr_ulVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "ulVal");
			Variant.NativeFieldInfoPtr_ullVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "ullVal");
			Variant.NativeFieldInfoPtr_intVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "intVal");
			Variant.NativeFieldInfoPtr_uintVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "uintVal");
			Variant.NativeFieldInfoPtr_pdispVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "pdispVal");
			Variant.NativeFieldInfoPtr_bRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variant>.NativeClassPtr, "bRecord");
			Variant.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Variant>.NativeClassPtr, 100667596);
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x000A75F8 File Offset: 0x000A57F8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Variant>.NativeClassPtr, ref this));
		}

		// Token: 0x04001B13 RID: 6931
		private static readonly IntPtr NativeFieldInfoPtr_vt;

		// Token: 0x04001B14 RID: 6932
		private static readonly IntPtr NativeFieldInfoPtr_wReserved1;

		// Token: 0x04001B15 RID: 6933
		private static readonly IntPtr NativeFieldInfoPtr_wReserved2;

		// Token: 0x04001B16 RID: 6934
		private static readonly IntPtr NativeFieldInfoPtr_wReserved3;

		// Token: 0x04001B17 RID: 6935
		private static readonly IntPtr NativeFieldInfoPtr_llVal;

		// Token: 0x04001B18 RID: 6936
		private static readonly IntPtr NativeFieldInfoPtr_lVal;

		// Token: 0x04001B19 RID: 6937
		private static readonly IntPtr NativeFieldInfoPtr_bVal;

		// Token: 0x04001B1A RID: 6938
		private static readonly IntPtr NativeFieldInfoPtr_iVal;

		// Token: 0x04001B1B RID: 6939
		private static readonly IntPtr NativeFieldInfoPtr_fltVal;

		// Token: 0x04001B1C RID: 6940
		private static readonly IntPtr NativeFieldInfoPtr_dblVal;

		// Token: 0x04001B1D RID: 6941
		private static readonly IntPtr NativeFieldInfoPtr_boolVal;

		// Token: 0x04001B1E RID: 6942
		private static readonly IntPtr NativeFieldInfoPtr_bstrVal;

		// Token: 0x04001B1F RID: 6943
		private static readonly IntPtr NativeFieldInfoPtr_cVal;

		// Token: 0x04001B20 RID: 6944
		private static readonly IntPtr NativeFieldInfoPtr_uiVal;

		// Token: 0x04001B21 RID: 6945
		private static readonly IntPtr NativeFieldInfoPtr_ulVal;

		// Token: 0x04001B22 RID: 6946
		private static readonly IntPtr NativeFieldInfoPtr_ullVal;

		// Token: 0x04001B23 RID: 6947
		private static readonly IntPtr NativeFieldInfoPtr_intVal;

		// Token: 0x04001B24 RID: 6948
		private static readonly IntPtr NativeFieldInfoPtr_uintVal;

		// Token: 0x04001B25 RID: 6949
		private static readonly IntPtr NativeFieldInfoPtr_pdispVal;

		// Token: 0x04001B26 RID: 6950
		private static readonly IntPtr NativeFieldInfoPtr_bRecord;

		// Token: 0x04001B27 RID: 6951
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04001B28 RID: 6952
		[FieldOffset(0)]
		public short vt;

		// Token: 0x04001B29 RID: 6953
		[FieldOffset(2)]
		public ushort wReserved1;

		// Token: 0x04001B2A RID: 6954
		[FieldOffset(4)]
		public ushort wReserved2;

		// Token: 0x04001B2B RID: 6955
		[FieldOffset(6)]
		public ushort wReserved3;

		// Token: 0x04001B2C RID: 6956
		[FieldOffset(8)]
		public long llVal;

		// Token: 0x04001B2D RID: 6957
		[FieldOffset(8)]
		public int lVal;

		// Token: 0x04001B2E RID: 6958
		[FieldOffset(8)]
		public byte bVal;

		// Token: 0x04001B2F RID: 6959
		[FieldOffset(8)]
		public short iVal;

		// Token: 0x04001B30 RID: 6960
		[FieldOffset(8)]
		public float fltVal;

		// Token: 0x04001B31 RID: 6961
		[FieldOffset(8)]
		public double dblVal;

		// Token: 0x04001B32 RID: 6962
		[FieldOffset(8)]
		public short boolVal;

		// Token: 0x04001B33 RID: 6963
		[FieldOffset(8)]
		public IntPtr bstrVal;

		// Token: 0x04001B34 RID: 6964
		[FieldOffset(8)]
		public sbyte cVal;

		// Token: 0x04001B35 RID: 6965
		[FieldOffset(8)]
		public ushort uiVal;

		// Token: 0x04001B36 RID: 6966
		[FieldOffset(8)]
		public uint ulVal;

		// Token: 0x04001B37 RID: 6967
		[FieldOffset(8)]
		public ulong ullVal;

		// Token: 0x04001B38 RID: 6968
		[FieldOffset(8)]
		public int intVal;

		// Token: 0x04001B39 RID: 6969
		[FieldOffset(8)]
		public uint uintVal;

		// Token: 0x04001B3A RID: 6970
		[FieldOffset(8)]
		public IntPtr pdispVal;

		// Token: 0x04001B3B RID: 6971
		[FieldOffset(8)]
		public ValueTypePrivateSealedInpvpRInUnique bRecord;
	}
}
