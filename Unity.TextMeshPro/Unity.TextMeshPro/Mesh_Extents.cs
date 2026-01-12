using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	[StructLayout(2)]
	public struct Mesh_Extents
	{
		// Token: 0x06000280 RID: 640 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 212470, RefRangeEnd = 212473, XrefRangeStart = 212470, XrefRangeEnd = 212473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh_Extents(Vector2 min, Vector2 max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh_Extents.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Vector2_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000D900 File Offset: 0x0000BB00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907300, XrefRangeEnd = 907365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh_Extents.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000D93C File Offset: 0x0000BB3C
		// Note: this type is marked as 'beforefieldinit'.
		static Mesh_Extents()
		{
			Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "Mesh_Extents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr);
			Mesh_Extents.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr, "min");
			Mesh_Extents.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr, "max");
			Mesh_Extents.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr, 100663579);
			Mesh_Extents.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr, 100663580);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000D9BC File Offset: 0x0000BBBC
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Mesh_Extents>.NativeClassPtr, ref this));
		}

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2_Vector2_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001E8 RID: 488
		[FieldOffset(0)]
		public Vector2 min;

		// Token: 0x040001E9 RID: 489
		[FieldOffset(8)]
		public Vector2 max;
	}
}
