using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x02000254 RID: 596
	[StructLayout(2)]
	public struct ColorPage
	{
		// Token: 0x06001E84 RID: 7812 RVA: 0x0008FB90 File Offset: 0x0008DD90
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 653897, RefRangeEnd = 653903, XrefRangeStart = 653889, XrefRangeEnd = 653897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ColorPage Init(UnityEngine.UIElements.UIR.RenderChain renderChain, UnityEngine.UIElements.UIR.BMPAlloc alloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alloc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPage.NativeMethodInfoPtr_Init_Public_Static_ColorPage_RenderChain_BMPAlloc_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0008FBFC File Offset: 0x0008DDFC
		// Note: this type is marked as 'beforefieldinit'.
		static ColorPage()
		{
			Il2CppClassPointerStore<ColorPage>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ColorPage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorPage>.NativeClassPtr);
			ColorPage.NativeFieldInfoPtr_isValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPage>.NativeClassPtr, "isValid");
			ColorPage.NativeFieldInfoPtr_pageAndID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPage>.NativeClassPtr, "pageAndID");
			ColorPage.NativeMethodInfoPtr_Init_Public_Static_ColorPage_RenderChain_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPage>.NativeClassPtr, 100666847);
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0008FC68 File Offset: 0x0008DE68
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ColorPage>.NativeClassPtr, ref this));
		}

		// Token: 0x040014FE RID: 5374
		private static readonly IntPtr NativeFieldInfoPtr_isValid;

		// Token: 0x040014FF RID: 5375
		private static readonly IntPtr NativeFieldInfoPtr_pageAndID;

		// Token: 0x04001500 RID: 5376
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_ColorPage_RenderChain_BMPAlloc_0;

		// Token: 0x04001501 RID: 5377
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool isValid;

		// Token: 0x04001502 RID: 5378
		[FieldOffset(4)]
		public Color32 pageAndID;
	}
}
