using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x0200000B RID: 11
	public static class Clipping : Object
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00004A7C File Offset: 0x00002C7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 988107, RefRangeEnd = 988108, XrefRangeStart = 988081, XrefRangeEnd = 988107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect FindCullAndClipWorldRect(List<RectMask2D> rectMaskParents, out bool validRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rectMaskParents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &validRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Clipping.NativeMethodInfoPtr_FindCullAndClipWorldRect_Public_Static_Rect_List_1_RectMask2D_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004AE8 File Offset: 0x00002CE8
		// Note: this type is marked as 'beforefieldinit'.
		static Clipping()
		{
			Il2CppClassPointerStore<Clipping>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "Clipping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Clipping>.NativeClassPtr);
			Clipping.NativeMethodInfoPtr_FindCullAndClipWorldRect_Public_Static_Rect_List_1_RectMask2D_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Clipping>.NativeClassPtr, 100663375);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000025B8 File Offset: 0x000007B8
		public Clipping(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_FindCullAndClipWorldRect_Public_Static_Rect_List_1_RectMask2D_byref_Boolean_0;
	}
}
