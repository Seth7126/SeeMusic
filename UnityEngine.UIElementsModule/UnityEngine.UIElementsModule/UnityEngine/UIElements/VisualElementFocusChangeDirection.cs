using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000EE RID: 238
	public class VisualElementFocusChangeDirection : FocusChangeDirection
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00038DF8 File Offset: 0x00036FF8
		public unsafe static FocusChangeDirection left
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633744, XrefRangeEnd = 633748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeDirection.NativeMethodInfoPtr_get_left_Public_Static_get_FocusChangeDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00038E40 File Offset: 0x00037040
		public unsafe static FocusChangeDirection right
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633748, XrefRangeEnd = 633752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeDirection.NativeMethodInfoPtr_get_right_Public_Static_get_FocusChangeDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00038E88 File Offset: 0x00037088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633752, XrefRangeEnd = 633756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementFocusChangeDirection(int value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusChangeDirection.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00038EE8 File Offset: 0x000370E8
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementFocusChangeDirection()
		{
			Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementFocusChangeDirection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr);
			VisualElementFocusChangeDirection.NativeFieldInfoPtr_s_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr, "s_Left");
			VisualElementFocusChangeDirection.NativeFieldInfoPtr_s_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr, "s_Right");
			VisualElementFocusChangeDirection.NativeMethodInfoPtr_get_left_Public_Static_get_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr, 100664685);
			VisualElementFocusChangeDirection.NativeMethodInfoPtr_get_right_Public_Static_get_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr, 100664686);
			VisualElementFocusChangeDirection.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusChangeDirection>.NativeClassPtr, 100664687);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00038F7C File Offset: 0x0003717C
		public VisualElementFocusChangeDirection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00038F88 File Offset: 0x00037188
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00038FB3 File Offset: 0x000371B3
		public unsafe static VisualElementFocusChangeDirection s_Left
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementFocusChangeDirection.NativeFieldInfoPtr_s_Left, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementFocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementFocusChangeDirection.NativeFieldInfoPtr_s_Left, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00038FC8 File Offset: 0x000371C8
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00038FF3 File Offset: 0x000371F3
		public unsafe static VisualElementFocusChangeDirection s_Right
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementFocusChangeDirection.NativeFieldInfoPtr_s_Right, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementFocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementFocusChangeDirection.NativeFieldInfoPtr_s_Right, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00039008 File Offset: 0x00037208
		public new static VisualElementFocusChangeDirection lastValue
		{
			get
			{
				return VisualElementFocusChangeDirection.s_Right;
			}
		}

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeFieldInfoPtr_s_Left;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeFieldInfoPtr_s_Right;

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeMethodInfoPtr_get_left_Public_Static_get_FocusChangeDirection_0;

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeMethodInfoPtr_get_right_Public_Static_get_FocusChangeDirection_0;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_0;
	}
}
