using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x0200001C RID: 28
	public static class FontUpdateTracker : Object
	{
		// Token: 0x060001BE RID: 446 RVA: 0x0000A238 File Offset: 0x00008438
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 990050, RefRangeEnd = 990052, XrefRangeStart = 990008, XrefRangeEnd = 990050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TrackText(Text t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontUpdateTracker.NativeMethodInfoPtr_TrackText_Public_Static_Void_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000A284 File Offset: 0x00008484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 990052, XrefRangeEnd = 990074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RebuildForFont(Font f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontUpdateTracker.NativeMethodInfoPtr_RebuildForFont_Private_Static_Void_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000A2D0 File Offset: 0x000084D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 990109, RefRangeEnd = 990111, XrefRangeStart = 990074, XrefRangeEnd = 990109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UntrackText(Text t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontUpdateTracker.NativeMethodInfoPtr_UntrackText_Public_Static_Void_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000A31C File Offset: 0x0000851C
		// Note: this type is marked as 'beforefieldinit'.
		static FontUpdateTracker()
		{
			Il2CppClassPointerStore<FontUpdateTracker>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "FontUpdateTracker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FontUpdateTracker>.NativeClassPtr);
			FontUpdateTracker.NativeFieldInfoPtr_m_Tracked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontUpdateTracker>.NativeClassPtr, "m_Tracked");
			FontUpdateTracker.NativeMethodInfoPtr_TrackText_Public_Static_Void_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontUpdateTracker>.NativeClassPtr, 100663517);
			FontUpdateTracker.NativeMethodInfoPtr_RebuildForFont_Private_Static_Void_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontUpdateTracker>.NativeClassPtr, 100663518);
			FontUpdateTracker.NativeMethodInfoPtr_UntrackText_Public_Static_Void_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontUpdateTracker>.NativeClassPtr, 100663519);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000025B8 File Offset: 0x000007B8
		public FontUpdateTracker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000A39C File Offset: 0x0000859C
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000A3C7 File Offset: 0x000085C7
		public unsafe static Dictionary<Font, HashSet<Text>> m_Tracked
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FontUpdateTracker.NativeFieldInfoPtr_m_Tracked, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Font, HashSet<Text>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FontUpdateTracker.NativeFieldInfoPtr_m_Tracked, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_m_Tracked;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_TrackText_Public_Static_Void_Text_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_RebuildForFont_Private_Static_Void_Font_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_UntrackText_Public_Static_Void_Text_0;
	}
}
