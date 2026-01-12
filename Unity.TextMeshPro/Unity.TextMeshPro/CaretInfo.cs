using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x020000AA RID: 170
	[StructLayout(2)]
	public struct CaretInfo
	{
		// Token: 0x06000FA7 RID: 4007 RVA: 0x00048230 File Offset: 0x00046430
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 506549, RefRangeEnd = 506589, XrefRangeStart = 506549, XrefRangeEnd = 506589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretInfo(int index, CaretPosition position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_CaretPosition_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00048288 File Offset: 0x00046488
		// Note: this type is marked as 'beforefieldinit'.
		static CaretInfo()
		{
			Il2CppClassPointerStore<CaretInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "CaretInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretInfo>.NativeClassPtr);
			CaretInfo.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretInfo>.NativeClassPtr, "index");
			CaretInfo.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretInfo>.NativeClassPtr, "position");
			CaretInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_CaretPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretInfo>.NativeClassPtr, 100664855);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x000482F4 File Offset: 0x000464F4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CaretInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_CaretPosition_0;

		// Token: 0x04000C4B RID: 3147
		[FieldOffset(0)]
		public int index;

		// Token: 0x04000C4C RID: 3148
		[FieldOffset(4)]
		public CaretPosition position;
	}
}
