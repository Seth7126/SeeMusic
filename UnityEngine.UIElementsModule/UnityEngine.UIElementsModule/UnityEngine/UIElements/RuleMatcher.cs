using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000CB RID: 203
	public sealed class RuleMatcher : ValueType
	{
		// Token: 0x06000A43 RID: 2627 RVA: 0x00035000 File Offset: 0x00033200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632949, XrefRangeEnd = 632950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuleMatcher.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00035050 File Offset: 0x00033250
		// Note: this type is marked as 'beforefieldinit'.
		static RuleMatcher()
		{
			Il2CppClassPointerStore<RuleMatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RuleMatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuleMatcher>.NativeClassPtr);
			RuleMatcher.NativeFieldInfoPtr_sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuleMatcher>.NativeClassPtr, "sheet");
			RuleMatcher.NativeFieldInfoPtr_complexSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuleMatcher>.NativeClassPtr, "complexSelector");
			RuleMatcher.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuleMatcher>.NativeClassPtr, 100664597);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0000679C File Offset: 0x0000499C
		public RuleMatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x000350BC File Offset: 0x000332BC
		public RuleMatcher()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuleMatcher>.NativeClassPtr))
		{
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x000350D0 File Offset: 0x000332D0
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00035104 File Offset: 0x00033304
		public unsafe StyleSheet sheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleMatcher.NativeFieldInfoPtr_sheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleMatcher.NativeFieldInfoPtr_sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0003512C File Offset: 0x0003332C
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x00035160 File Offset: 0x00033360
		public unsafe StyleComplexSelector complexSelector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleMatcher.NativeFieldInfoPtr_complexSelector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleComplexSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleMatcher.NativeFieldInfoPtr_complexSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000777 RID: 1911
		private static readonly IntPtr NativeFieldInfoPtr_sheet;

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeFieldInfoPtr_complexSelector;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
