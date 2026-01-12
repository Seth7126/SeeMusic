using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003BE RID: 958
	[Serializable]
	public sealed class RSAParameters : ValueType
	{
		// Token: 0x06002E79 RID: 11897 RVA: 0x001070A4 File Offset: 0x001052A4
		// Note: this type is marked as 'beforefieldinit'.
		static RSAParameters()
		{
			Il2CppClassPointerStore<RSAParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr);
			RSAParameters.NativeFieldInfoPtr_Exponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "Exponent");
			RSAParameters.NativeFieldInfoPtr_Modulus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "Modulus");
			RSAParameters.NativeFieldInfoPtr_P = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "P");
			RSAParameters.NativeFieldInfoPtr_Q = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "Q");
			RSAParameters.NativeFieldInfoPtr_DP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "DP");
			RSAParameters.NativeFieldInfoPtr_DQ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "DQ");
			RSAParameters.NativeFieldInfoPtr_InverseQ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "InverseQ");
			RSAParameters.NativeFieldInfoPtr_D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr, "D");
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x00007B0B File Offset: 0x00005D0B
		public RSAParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x00107174 File Offset: 0x00105374
		public RSAParameters()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAParameters>.NativeClassPtr))
		{
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x00107188 File Offset: 0x00105388
		// (set) Token: 0x06002E7D RID: 11901 RVA: 0x001071BC File Offset: 0x001053BC
		public unsafe Il2CppStructArray<byte> Exponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_Exponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_Exponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x001071E4 File Offset: 0x001053E4
		// (set) Token: 0x06002E7F RID: 11903 RVA: 0x00107218 File Offset: 0x00105418
		public unsafe Il2CppStructArray<byte> Modulus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_Modulus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_Modulus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x00107240 File Offset: 0x00105440
		// (set) Token: 0x06002E81 RID: 11905 RVA: 0x00107274 File Offset: 0x00105474
		public unsafe Il2CppStructArray<byte> P
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_P);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_P), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x0010729C File Offset: 0x0010549C
		// (set) Token: 0x06002E83 RID: 11907 RVA: 0x001072D0 File Offset: 0x001054D0
		public unsafe Il2CppStructArray<byte> Q
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_Q);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_Q), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002E84 RID: 11908 RVA: 0x001072F8 File Offset: 0x001054F8
		// (set) Token: 0x06002E85 RID: 11909 RVA: 0x0010732C File Offset: 0x0010552C
		public unsafe Il2CppStructArray<byte> DP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_DP);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_DP), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002E86 RID: 11910 RVA: 0x00107354 File Offset: 0x00105554
		// (set) Token: 0x06002E87 RID: 11911 RVA: 0x00107388 File Offset: 0x00105588
		public unsafe Il2CppStructArray<byte> DQ
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_DQ);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_DQ), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x001073B0 File Offset: 0x001055B0
		// (set) Token: 0x06002E89 RID: 11913 RVA: 0x001073E4 File Offset: 0x001055E4
		public unsafe Il2CppStructArray<byte> InverseQ
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_InverseQ);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_InverseQ), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002E8A RID: 11914 RVA: 0x0010740C File Offset: 0x0010560C
		// (set) Token: 0x06002E8B RID: 11915 RVA: 0x00107440 File Offset: 0x00105640
		public unsafe Il2CppStructArray<byte> D
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_D);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAParameters.NativeFieldInfoPtr_D), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040028D1 RID: 10449
		private static readonly IntPtr NativeFieldInfoPtr_Exponent;

		// Token: 0x040028D2 RID: 10450
		private static readonly IntPtr NativeFieldInfoPtr_Modulus;

		// Token: 0x040028D3 RID: 10451
		private static readonly IntPtr NativeFieldInfoPtr_P;

		// Token: 0x040028D4 RID: 10452
		private static readonly IntPtr NativeFieldInfoPtr_Q;

		// Token: 0x040028D5 RID: 10453
		private static readonly IntPtr NativeFieldInfoPtr_DP;

		// Token: 0x040028D6 RID: 10454
		private static readonly IntPtr NativeFieldInfoPtr_DQ;

		// Token: 0x040028D7 RID: 10455
		private static readonly IntPtr NativeFieldInfoPtr_InverseQ;

		// Token: 0x040028D8 RID: 10456
		private static readonly IntPtr NativeFieldInfoPtr_D;
	}
}
