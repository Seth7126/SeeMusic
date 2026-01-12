using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000045 RID: 69
	[StructLayout(2)]
	public struct KerningPairKey
	{
		// Token: 0x0600061F RID: 1567 RVA: 0x0001CC14 File Offset: 0x0001AE14
		[CallerCount(0)]
		public unsafe KerningPairKey(uint ascii_left, uint ascii_right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ascii_left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ascii_right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPairKey.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001CC6C File Offset: 0x0001AE6C
		// Note: this type is marked as 'beforefieldinit'.
		static KerningPairKey()
		{
			Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "KerningPairKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr);
			KerningPairKey.NativeFieldInfoPtr_ascii_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr, "ascii_Left");
			KerningPairKey.NativeFieldInfoPtr_ascii_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr, "ascii_Right");
			KerningPairKey.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr, "key");
			KerningPairKey.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr, 100663866);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001CCEC File Offset: 0x0001AEEC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KerningPairKey>.NativeClassPtr, ref this));
		}

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeFieldInfoPtr_ascii_Left;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeFieldInfoPtr_ascii_Right;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0;

		// Token: 0x04000463 RID: 1123
		[FieldOffset(0)]
		public uint ascii_Left;

		// Token: 0x04000464 RID: 1124
		[FieldOffset(4)]
		public uint ascii_Right;

		// Token: 0x04000465 RID: 1125
		[FieldOffset(8)]
		public uint key;
	}
}
