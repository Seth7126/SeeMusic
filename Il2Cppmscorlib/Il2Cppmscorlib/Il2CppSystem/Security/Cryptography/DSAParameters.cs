using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A5 RID: 933
	[Serializable]
	public sealed class DSAParameters : ValueType
	{
		// Token: 0x06002D47 RID: 11591 RVA: 0x00101628 File Offset: 0x000FF828
		// Note: this type is marked as 'beforefieldinit'.
		static DSAParameters()
		{
			Il2CppClassPointerStore<DSAParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "DSAParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr);
			DSAParameters.NativeFieldInfoPtr_P = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "P");
			DSAParameters.NativeFieldInfoPtr_Q = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "Q");
			DSAParameters.NativeFieldInfoPtr_G = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "G");
			DSAParameters.NativeFieldInfoPtr_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "Y");
			DSAParameters.NativeFieldInfoPtr_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "J");
			DSAParameters.NativeFieldInfoPtr_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "X");
			DSAParameters.NativeFieldInfoPtr_Seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "Seed");
			DSAParameters.NativeFieldInfoPtr_Counter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr, "Counter");
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x00007B0B File Offset: 0x00005D0B
		public DSAParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x001016F8 File Offset: 0x000FF8F8
		public DSAParameters()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DSAParameters>.NativeClassPtr))
		{
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x0010170C File Offset: 0x000FF90C
		// (set) Token: 0x06002D4B RID: 11595 RVA: 0x00101740 File Offset: 0x000FF940
		public unsafe Il2CppStructArray<byte> P
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_P);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_P), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x00101768 File Offset: 0x000FF968
		// (set) Token: 0x06002D4D RID: 11597 RVA: 0x0010179C File Offset: 0x000FF99C
		public unsafe Il2CppStructArray<byte> Q
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Q);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Q), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x001017C4 File Offset: 0x000FF9C4
		// (set) Token: 0x06002D4F RID: 11599 RVA: 0x001017F8 File Offset: 0x000FF9F8
		public unsafe Il2CppStructArray<byte> G
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_G);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_G), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x00101820 File Offset: 0x000FFA20
		// (set) Token: 0x06002D51 RID: 11601 RVA: 0x00101854 File Offset: 0x000FFA54
		public unsafe Il2CppStructArray<byte> Y
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Y);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Y), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x0010187C File Offset: 0x000FFA7C
		// (set) Token: 0x06002D53 RID: 11603 RVA: 0x001018B0 File Offset: 0x000FFAB0
		public unsafe Il2CppStructArray<byte> J
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_J);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_J), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x001018D8 File Offset: 0x000FFAD8
		// (set) Token: 0x06002D55 RID: 11605 RVA: 0x0010190C File Offset: 0x000FFB0C
		public unsafe Il2CppStructArray<byte> X
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_X);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_X), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x00101934 File Offset: 0x000FFB34
		// (set) Token: 0x06002D57 RID: 11607 RVA: 0x00101968 File Offset: 0x000FFB68
		public unsafe Il2CppStructArray<byte> Seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Seed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Seed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x00101990 File Offset: 0x000FFB90
		// (set) Token: 0x06002D59 RID: 11609 RVA: 0x001019B8 File Offset: 0x000FFBB8
		public unsafe int Counter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Counter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSAParameters.NativeFieldInfoPtr_Counter)) = value;
			}
		}

		// Token: 0x0400280E RID: 10254
		private static readonly IntPtr NativeFieldInfoPtr_P;

		// Token: 0x0400280F RID: 10255
		private static readonly IntPtr NativeFieldInfoPtr_Q;

		// Token: 0x04002810 RID: 10256
		private static readonly IntPtr NativeFieldInfoPtr_G;

		// Token: 0x04002811 RID: 10257
		private static readonly IntPtr NativeFieldInfoPtr_Y;

		// Token: 0x04002812 RID: 10258
		private static readonly IntPtr NativeFieldInfoPtr_J;

		// Token: 0x04002813 RID: 10259
		private static readonly IntPtr NativeFieldInfoPtr_X;

		// Token: 0x04002814 RID: 10260
		private static readonly IntPtr NativeFieldInfoPtr_Seed;

		// Token: 0x04002815 RID: 10261
		private static readonly IntPtr NativeFieldInfoPtr_Counter;
	}
}
