using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000151 RID: 337
	public static class TileSizeExtensions : Object
	{
		// Token: 0x060012F6 RID: 4854 RVA: 0x00055944 File Offset: 0x00053B44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736501, RefRangeEnd = 736502, XrefRangeStart = 736501, XrefRangeEnd = 736501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid(this TileSize tileSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tileSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileSizeExtensions.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_TileSize_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00055997 File Offset: 0x00053B97
		// Note: this type is marked as 'beforefieldinit'.
		static TileSizeExtensions()
		{
			Il2CppClassPointerStore<TileSizeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "TileSizeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileSizeExtensions>.NativeClassPtr);
			TileSizeExtensions.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_TileSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileSizeExtensions>.NativeClassPtr, 100665078);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public TileSizeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DA0 RID: 3488
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_TileSize_0;
	}
}
