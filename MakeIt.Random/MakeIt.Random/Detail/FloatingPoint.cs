using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200024A RID: 586
	public static class FloatingPoint : Object
	{
		// Token: 0x0600109C RID: 4252 RVA: 0x00067A20 File Offset: 0x00065C20
		// Note: this type is marked as 'beforefieldinit'.
		static FloatingPoint()
		{
			Il2CppClassPointerStore<FloatingPoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "FloatingPoint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatingPoint>.NativeClassPtr);
			FloatingPoint.NativeFieldInfoPtr_fastSqrtUpper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingPoint>.NativeClassPtr, "fastSqrtUpper");
			FloatingPoint.NativeFieldInfoPtr_fastSqrtLower = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingPoint>.NativeClassPtr, "fastSqrtLower");
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00002F24 File Offset: 0x00001124
		public FloatingPoint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x00067A78 File Offset: 0x00065C78
		// (set) Token: 0x0600109F RID: 4255 RVA: 0x00067AA3 File Offset: 0x00065CA3
		public unsafe static Il2CppStructArray<uint> fastSqrtUpper
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FloatingPoint.NativeFieldInfoPtr_fastSqrtUpper, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FloatingPoint.NativeFieldInfoPtr_fastSqrtUpper, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x00067AB8 File Offset: 0x00065CB8
		// (set) Token: 0x060010A1 RID: 4257 RVA: 0x00067AE3 File Offset: 0x00065CE3
		public unsafe static Il2CppStructArray<uint> fastSqrtLower
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FloatingPoint.NativeFieldInfoPtr_fastSqrtLower, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FloatingPoint.NativeFieldInfoPtr_fastSqrtLower, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeFieldInfoPtr_fastSqrtUpper;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeFieldInfoPtr_fastSqrtLower;

		// Token: 0x0200024B RID: 587
		[StructLayout(2)]
		public struct BitwiseFloat
		{
			// Token: 0x060010A2 RID: 4258 RVA: 0x00067AF8 File Offset: 0x00065CF8
			// Note: this type is marked as 'beforefieldinit'.
			static BitwiseFloat()
			{
				Il2CppClassPointerStore<FloatingPoint.BitwiseFloat>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FloatingPoint>.NativeClassPtr, "BitwiseFloat");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatingPoint.BitwiseFloat>.NativeClassPtr);
				FloatingPoint.BitwiseFloat.NativeFieldInfoPtr_bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingPoint.BitwiseFloat>.NativeClassPtr, "bits");
				FloatingPoint.BitwiseFloat.NativeFieldInfoPtr_number = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingPoint.BitwiseFloat>.NativeClassPtr, "number");
			}

			// Token: 0x060010A3 RID: 4259 RVA: 0x00067B4B File Offset: 0x00065D4B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FloatingPoint.BitwiseFloat>.NativeClassPtr, ref this));
			}

			// Token: 0x04000C4D RID: 3149
			private static readonly IntPtr NativeFieldInfoPtr_bits;

			// Token: 0x04000C4E RID: 3150
			private static readonly IntPtr NativeFieldInfoPtr_number;

			// Token: 0x04000C4F RID: 3151
			[FieldOffset(0)]
			public uint bits;

			// Token: 0x04000C50 RID: 3152
			[FieldOffset(0)]
			public float number;
		}

		// Token: 0x0200024C RID: 588
		[StructLayout(2)]
		public struct BitwiseDouble
		{
			// Token: 0x060010A4 RID: 4260 RVA: 0x00067B60 File Offset: 0x00065D60
			// Note: this type is marked as 'beforefieldinit'.
			static BitwiseDouble()
			{
				Il2CppClassPointerStore<FloatingPoint.BitwiseDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FloatingPoint>.NativeClassPtr, "BitwiseDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatingPoint.BitwiseDouble>.NativeClassPtr);
				FloatingPoint.BitwiseDouble.NativeFieldInfoPtr_bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingPoint.BitwiseDouble>.NativeClassPtr, "bits");
				FloatingPoint.BitwiseDouble.NativeFieldInfoPtr_number = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingPoint.BitwiseDouble>.NativeClassPtr, "number");
			}

			// Token: 0x060010A5 RID: 4261 RVA: 0x00067BB3 File Offset: 0x00065DB3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FloatingPoint.BitwiseDouble>.NativeClassPtr, ref this));
			}

			// Token: 0x04000C51 RID: 3153
			private static readonly IntPtr NativeFieldInfoPtr_bits;

			// Token: 0x04000C52 RID: 3154
			private static readonly IntPtr NativeFieldInfoPtr_number;

			// Token: 0x04000C53 RID: 3155
			[FieldOffset(0)]
			public ulong bits;

			// Token: 0x04000C54 RID: 3156
			[FieldOffset(0)]
			public double number;
		}
	}
}
