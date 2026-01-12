using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	[StructLayout(2)]
	public struct VertexGradient
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 907203, RefRangeEnd = 907204, XrefRangeStart = 907203, XrefRangeEnd = 907203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VertexGradient(Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000CDF8 File Offset: 0x0000AFF8
		[CallerCount(0)]
		public unsafe VertexGradient(Color color0, Color color1, Color color2, Color color3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000CE78 File Offset: 0x0000B078
		// Note: this type is marked as 'beforefieldinit'.
		static VertexGradient()
		{
			Il2CppClassPointerStore<VertexGradient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "VertexGradient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr);
			VertexGradient.NativeFieldInfoPtr_topLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, "topLeft");
			VertexGradient.NativeFieldInfoPtr_topRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, "topRight");
			VertexGradient.NativeFieldInfoPtr_bottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, "bottomLeft");
			VertexGradient.NativeFieldInfoPtr_bottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, "bottomRight");
			VertexGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, 100663570);
			VertexGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, 100663571);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000CF20 File Offset: 0x0000B120
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VertexGradient>.NativeClassPtr, ref this));
		}

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeFieldInfoPtr_topLeft;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeFieldInfoPtr_topRight;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeFieldInfoPtr_bottomLeft;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeFieldInfoPtr_bottomRight;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0;

		// Token: 0x040001B9 RID: 441
		[FieldOffset(0)]
		public Color topLeft;

		// Token: 0x040001BA RID: 442
		[FieldOffset(16)]
		public Color topRight;

		// Token: 0x040001BB RID: 443
		[FieldOffset(32)]
		public Color bottomLeft;

		// Token: 0x040001BC RID: 444
		[FieldOffset(48)]
		public Color bottomRight;
	}
}
