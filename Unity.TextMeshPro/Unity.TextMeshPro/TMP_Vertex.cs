using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000023 RID: 35
	[StructLayout(2)]
	public struct TMP_Vertex
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000FA74 File Offset: 0x0000DC74
		public unsafe static TMP_Vertex zero
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907394, XrefRangeEnd = 907398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Vertex.NativeMethodInfoPtr_get_zero_Public_Static_get_TMP_Vertex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000FAB8 File Offset: 0x0000DCB8
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Vertex()
		{
			Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Vertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr);
			TMP_Vertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, "position");
			TMP_Vertex.NativeFieldInfoPtr_uv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, "uv");
			TMP_Vertex.NativeFieldInfoPtr_uv2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, "uv2");
			TMP_Vertex.NativeFieldInfoPtr_uv4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, "uv4");
			TMP_Vertex.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, "color");
			TMP_Vertex.NativeFieldInfoPtr_k_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, "k_Zero");
			TMP_Vertex.NativeMethodInfoPtr_get_zero_Public_Static_get_TMP_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, 100663587);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000FB74 File Offset: 0x0000DD74
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Vertex>.NativeClassPtr, ref this));
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000FB88 File Offset: 0x0000DD88
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0000FBA6 File Offset: 0x0000DDA6
		public unsafe static TMP_Vertex k_Zero
		{
			get
			{
				TMP_Vertex tmp_Vertex;
				IL2CPP.il2cpp_field_static_get_value(TMP_Vertex.NativeFieldInfoPtr_k_Zero, (void*)(&tmp_Vertex));
				return tmp_Vertex;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Vertex.NativeFieldInfoPtr_k_Zero, (void*)(&value));
			}
		}

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeFieldInfoPtr_uv;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeFieldInfoPtr_uv2;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeFieldInfoPtr_uv4;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_k_Zero;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeMethodInfoPtr_get_zero_Public_Static_get_TMP_Vertex_0;

		// Token: 0x0400024E RID: 590
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x0400024F RID: 591
		[FieldOffset(12)]
		public Vector2 uv;

		// Token: 0x04000250 RID: 592
		[FieldOffset(20)]
		public Vector2 uv2;

		// Token: 0x04000251 RID: 593
		[FieldOffset(28)]
		public Vector2 uv4;

		// Token: 0x04000252 RID: 594
		[FieldOffset(36)]
		public Color32 color;
	}
}
