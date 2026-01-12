using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200015E RID: 350
	public static class TileLayoutUtils : Object
	{
		// Token: 0x06001139 RID: 4409 RVA: 0x00054784 File Offset: 0x00052984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937320, XrefRangeEnd = 937357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryLayoutByTiles(RectInt src, uint tileSize, out RectInt main, out RectInt topRow, out RectInt rightCol, out RectInt topRight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref src;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &main;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &topRow;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rightCol;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &topRight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileLayoutUtils.NativeMethodInfoPtr_TryLayoutByTiles_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_byref_RectInt_byref_RectInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0005483C File Offset: 0x00052A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937357, XrefRangeEnd = 937377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryLayoutByRow(RectInt src, uint tileSize, out RectInt main, out RectInt other)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref src;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &main;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &other;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileLayoutUtils.NativeMethodInfoPtr_TryLayoutByRow_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000548CC File Offset: 0x00052ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937377, XrefRangeEnd = 937397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryLayoutByCol(RectInt src, uint tileSize, out RectInt main, out RectInt other)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref src;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &main;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &other;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileLayoutUtils.NativeMethodInfoPtr_TryLayoutByCol_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0005495C File Offset: 0x00052B5C
		// Note: this type is marked as 'beforefieldinit'.
		static TileLayoutUtils()
		{
			Il2CppClassPointerStore<TileLayoutUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "TileLayoutUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileLayoutUtils>.NativeClassPtr);
			TileLayoutUtils.NativeMethodInfoPtr_TryLayoutByTiles_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_byref_RectInt_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileLayoutUtils>.NativeClassPtr, 100665148);
			TileLayoutUtils.NativeMethodInfoPtr_TryLayoutByRow_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileLayoutUtils>.NativeClassPtr, 100665149);
			TileLayoutUtils.NativeMethodInfoPtr_TryLayoutByCol_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileLayoutUtils>.NativeClassPtr, 100665150);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public TileLayoutUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CC3 RID: 3267
		private static readonly IntPtr NativeMethodInfoPtr_TryLayoutByTiles_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_byref_RectInt_byref_RectInt_0;

		// Token: 0x04000CC4 RID: 3268
		private static readonly IntPtr NativeMethodInfoPtr_TryLayoutByRow_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_0;

		// Token: 0x04000CC5 RID: 3269
		private static readonly IntPtr NativeMethodInfoPtr_TryLayoutByCol_Public_Static_Boolean_RectInt_UInt32_byref_RectInt_byref_RectInt_0;
	}
}
