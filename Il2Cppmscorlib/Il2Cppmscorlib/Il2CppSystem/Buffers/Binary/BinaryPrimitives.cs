using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Buffers.Binary
{
	// Token: 0x02000753 RID: 1875
	public static class BinaryPrimitives : Object
	{
		// Token: 0x06005BDB RID: 23515 RVA: 0x001F4840 File Offset: 0x001F2A40
		[CallerCount(0)]
		public unsafe static int ReverseEndianness(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryPrimitives.NativeMethodInfoPtr_ReverseEndianness_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BDC RID: 23516 RVA: 0x001F4894 File Offset: 0x001F2A94
		[CallerCount(0)]
		public unsafe static ushort ReverseEndianness(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryPrimitives.NativeMethodInfoPtr_ReverseEndianness_Public_Static_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BDD RID: 23517 RVA: 0x001F48E8 File Offset: 0x001F2AE8
		[CallerCount(0)]
		public unsafe static uint ReverseEndianness(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryPrimitives.NativeMethodInfoPtr_ReverseEndianness_Public_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BDE RID: 23518 RVA: 0x001F493C File Offset: 0x001F2B3C
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryPrimitives()
		{
			Il2CppClassPointerStore<BinaryPrimitives>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers.Binary", "BinaryPrimitives");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryPrimitives>.NativeClassPtr);
			BinaryPrimitives.NativeMethodInfoPtr_ReverseEndianness_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryPrimitives>.NativeClassPtr, 100675623);
			BinaryPrimitives.NativeMethodInfoPtr_ReverseEndianness_Public_Static_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryPrimitives>.NativeClassPtr, 100675624);
			BinaryPrimitives.NativeMethodInfoPtr_ReverseEndianness_Public_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryPrimitives>.NativeClassPtr, 100675625);
		}

		// Token: 0x06005BDF RID: 23519 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryPrimitives(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CC0 RID: 19648
		private static readonly IntPtr NativeMethodInfoPtr_ReverseEndianness_Public_Static_Int32_Int32_0;

		// Token: 0x04004CC1 RID: 19649
		private static readonly IntPtr NativeMethodInfoPtr_ReverseEndianness_Public_Static_UInt16_UInt16_0;

		// Token: 0x04004CC2 RID: 19650
		private static readonly IntPtr NativeMethodInfoPtr_ReverseEndianness_Public_Static_UInt32_UInt32_0;
	}
}
