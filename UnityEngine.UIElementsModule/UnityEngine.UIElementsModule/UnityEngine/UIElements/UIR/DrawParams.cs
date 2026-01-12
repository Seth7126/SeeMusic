using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000347 RID: 839
	public class DrawParams : Object
	{
		// Token: 0x06002CBF RID: 11455 RVA: 0x000D0B48 File Offset: 0x000CED48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670275, XrefRangeEnd = 670297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawParams.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000D0B8C File Offset: 0x000CED8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670297, XrefRangeEnd = 670327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawParams()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DrawParams>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawParams.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000D0BD8 File Offset: 0x000CEDD8
		// Note: this type is marked as 'beforefieldinit'.
		static DrawParams()
		{
			Il2CppClassPointerStore<DrawParams>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "DrawParams");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawParams>.NativeClassPtr);
			DrawParams.NativeFieldInfoPtr_k_UnlimitedRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, "k_UnlimitedRect");
			DrawParams.NativeFieldInfoPtr_k_FullNormalizedRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, "k_FullNormalizedRect");
			DrawParams.NativeFieldInfoPtr_view = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, "view");
			DrawParams.NativeFieldInfoPtr_scissor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, "scissor");
			DrawParams.NativeFieldInfoPtr_renderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, "renderTexture");
			DrawParams.NativeFieldInfoPtr_defaultMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, "defaultMaterial");
			DrawParams.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, 100668307);
			DrawParams.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawParams>.NativeClassPtr, 100668308);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000022B4 File Offset: 0x000004B4
		public DrawParams(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x000D0CA8 File Offset: 0x000CEEA8
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x000D0CC6 File Offset: 0x000CEEC6
		public unsafe static Rect k_UnlimitedRect
		{
			get
			{
				Rect rect;
				IL2CPP.il2cpp_field_static_get_value(DrawParams.NativeFieldInfoPtr_k_UnlimitedRect, (void*)(&rect));
				return rect;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DrawParams.NativeFieldInfoPtr_k_UnlimitedRect, (void*)(&value));
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x000D0CD8 File Offset: 0x000CEED8
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x000D0CF6 File Offset: 0x000CEEF6
		public unsafe static Rect k_FullNormalizedRect
		{
			get
			{
				Rect rect;
				IL2CPP.il2cpp_field_static_get_value(DrawParams.NativeFieldInfoPtr_k_FullNormalizedRect, (void*)(&rect));
				return rect;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DrawParams.NativeFieldInfoPtr_k_FullNormalizedRect, (void*)(&value));
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x000D0D08 File Offset: 0x000CEF08
		// (set) Token: 0x06002CC8 RID: 11464 RVA: 0x000D0D3C File Offset: 0x000CEF3C
		public unsafe Stack<Matrix4x4> view
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_view);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_view), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06002CC9 RID: 11465 RVA: 0x000D0D64 File Offset: 0x000CEF64
		// (set) Token: 0x06002CCA RID: 11466 RVA: 0x000D0D98 File Offset: 0x000CEF98
		public unsafe Stack<Rect> scissor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_scissor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<Rect>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_scissor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x000D0DC0 File Offset: 0x000CEFC0
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x000D0DF4 File Offset: 0x000CEFF4
		public unsafe List<RenderTexture> renderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_renderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_renderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06002CCD RID: 11469 RVA: 0x000D0E1C File Offset: 0x000CF01C
		// (set) Token: 0x06002CCE RID: 11470 RVA: 0x000D0E50 File Offset: 0x000CF050
		public unsafe List<Material> defaultMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_defaultMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawParams.NativeFieldInfoPtr_defaultMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F3D RID: 7997
		private static readonly IntPtr NativeFieldInfoPtr_k_UnlimitedRect;

		// Token: 0x04001F3E RID: 7998
		private static readonly IntPtr NativeFieldInfoPtr_k_FullNormalizedRect;

		// Token: 0x04001F3F RID: 7999
		private static readonly IntPtr NativeFieldInfoPtr_view;

		// Token: 0x04001F40 RID: 8000
		private static readonly IntPtr NativeFieldInfoPtr_scissor;

		// Token: 0x04001F41 RID: 8001
		private static readonly IntPtr NativeFieldInfoPtr_renderTexture;

		// Token: 0x04001F42 RID: 8002
		private static readonly IntPtr NativeFieldInfoPtr_defaultMaterial;

		// Token: 0x04001F43 RID: 8003
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04001F44 RID: 8004
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
