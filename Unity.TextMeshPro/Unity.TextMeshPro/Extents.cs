using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200001C RID: 28
	[StructLayout(2)]
	public struct Extents
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 212470, RefRangeEnd = 212473, XrefRangeStart = 212470, XrefRangeEnd = 212473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Extents(Vector2 min, Vector2 max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extents.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Vector2_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000D750 File Offset: 0x0000B950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907228, XrefRangeEnd = 907300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Extents.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000D78C File Offset: 0x0000B98C
		// Note: this type is marked as 'beforefieldinit'.
		static Extents()
		{
			Il2CppClassPointerStore<Extents>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "Extents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Extents>.NativeClassPtr);
			Extents.NativeFieldInfoPtr_zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extents>.NativeClassPtr, "zero");
			Extents.NativeFieldInfoPtr_uninitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extents>.NativeClassPtr, "uninitialized");
			Extents.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extents>.NativeClassPtr, "min");
			Extents.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Extents>.NativeClassPtr, "max");
			Extents.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extents>.NativeClassPtr, 100663576);
			Extents.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Extents>.NativeClassPtr, 100663577);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000D834 File Offset: 0x0000BA34
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Extents>.NativeClassPtr, ref this));
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000D848 File Offset: 0x0000BA48
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000D866 File Offset: 0x0000BA66
		public unsafe static Extents zero
		{
			get
			{
				Extents extents;
				IL2CPP.il2cpp_field_static_get_value(Extents.NativeFieldInfoPtr_zero, (void*)(&extents));
				return extents;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Extents.NativeFieldInfoPtr_zero, (void*)(&value));
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000D878 File Offset: 0x0000BA78
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000D896 File Offset: 0x0000BA96
		public unsafe static Extents uninitialized
		{
			get
			{
				Extents extents;
				IL2CPP.il2cpp_field_static_get_value(Extents.NativeFieldInfoPtr_uninitialized, (void*)(&extents));
				return extents;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Extents.NativeFieldInfoPtr_uninitialized, (void*)(&value));
			}
		}

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeFieldInfoPtr_zero;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeFieldInfoPtr_uninitialized;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2_Vector2_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001E2 RID: 482
		[FieldOffset(0)]
		public Vector2 min;

		// Token: 0x040001E3 RID: 483
		[FieldOffset(8)]
		public Vector2 max;
	}
}
