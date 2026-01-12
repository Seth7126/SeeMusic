using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000365 RID: 869
	public static class StyleSheetColor : Object
	{
		// Token: 0x06002F1D RID: 12061 RVA: 0x000DCC14 File Offset: 0x000DAE14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675836, RefRangeEnd = 675838, XrefRangeStart = 675829, XrefRangeEnd = 675836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetColor(string name, out Color color)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetColor.NativeMethodInfoPtr_TryGetColor_Public_Static_Boolean_String_byref_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000DCC80 File Offset: 0x000DAE80
		[CallerCount(0)]
		public unsafe static Color32 HexToColor32(uint color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetColor.NativeMethodInfoPtr_HexToColor32_Private_Static_Color32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000DCCD4 File Offset: 0x000DAED4
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSheetColor()
		{
			Il2CppClassPointerStore<StyleSheetColor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StyleSheetColor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheetColor>.NativeClassPtr);
			StyleSheetColor.NativeFieldInfoPtr_s_NameToColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheetColor>.NativeClassPtr, "s_NameToColor");
			StyleSheetColor.NativeMethodInfoPtr_TryGetColor_Public_Static_Boolean_String_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetColor>.NativeClassPtr, 100668599);
			StyleSheetColor.NativeMethodInfoPtr_HexToColor32_Private_Static_Color32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetColor>.NativeClassPtr, 100668600);
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSheetColor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x000DCD40 File Offset: 0x000DAF40
		// (set) Token: 0x06002F22 RID: 12066 RVA: 0x000DCD6B File Offset: 0x000DAF6B
		public unsafe static Dictionary<string, Color32> s_NameToColor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleSheetColor.NativeFieldInfoPtr_s_NameToColor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Color32>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleSheetColor.NativeFieldInfoPtr_s_NameToColor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400215E RID: 8542
		private static readonly IntPtr NativeFieldInfoPtr_s_NameToColor;

		// Token: 0x0400215F RID: 8543
		private static readonly IntPtr NativeMethodInfoPtr_TryGetColor_Public_Static_Boolean_String_byref_Color_0;

		// Token: 0x04002160 RID: 8544
		private static readonly IntPtr NativeMethodInfoPtr_HexToColor32_Private_Static_Color32_UInt32_0;
	}
}
