using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000070 RID: 112
	public sealed class GUIWordWrapSizer : GUILayoutEntry
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x00019E30 File Offset: 0x00018030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089755, RefRangeEnd = 1089756, XrefRangeStart = 1089746, XrefRangeEnd = 1089755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIWordWrapSizer(GUIStyle style, GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIWordWrapSizer.NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_GUIContent_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00019EC4 File Offset: 0x000180C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089756, XrefRangeEnd = 1089759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CalcWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIWordWrapSizer.NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00019F08 File Offset: 0x00018108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089759, XrefRangeEnd = 1089761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CalcHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIWordWrapSizer.NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00019F4C File Offset: 0x0001814C
		// Note: this type is marked as 'beforefieldinit'.
		static GUIWordWrapSizer()
		{
			Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIWordWrapSizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr);
			GUIWordWrapSizer.NativeFieldInfoPtr_m_Content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr, "m_Content");
			GUIWordWrapSizer.NativeFieldInfoPtr_m_ForcedMinHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr, "m_ForcedMinHeight");
			GUIWordWrapSizer.NativeFieldInfoPtr_m_ForcedMaxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr, "m_ForcedMaxHeight");
			GUIWordWrapSizer.NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_GUIContent_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr, 100663861);
			GUIWordWrapSizer.NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr, 100663862);
			GUIWordWrapSizer.NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIWordWrapSizer>.NativeClassPtr, 100663863);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00019C5C File Offset: 0x00017E5C
		public GUIWordWrapSizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00019FF4 File Offset: 0x000181F4
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0001A028 File Offset: 0x00018228
		public unsafe GUIContent m_Content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIWordWrapSizer.NativeFieldInfoPtr_m_Content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIWordWrapSizer.NativeFieldInfoPtr_m_Content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0001A050 File Offset: 0x00018250
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0001A078 File Offset: 0x00018278
		public unsafe float m_ForcedMinHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIWordWrapSizer.NativeFieldInfoPtr_m_ForcedMinHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIWordWrapSizer.NativeFieldInfoPtr_m_ForcedMinHeight)) = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0001A09C File Offset: 0x0001829C
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0001A0C4 File Offset: 0x000182C4
		public unsafe float m_ForcedMaxHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIWordWrapSizer.NativeFieldInfoPtr_m_ForcedMaxHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIWordWrapSizer.NativeFieldInfoPtr_m_ForcedMaxHeight)) = value;
			}
		}

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr_m_Content;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeFieldInfoPtr_m_ForcedMinHeight;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr_m_ForcedMaxHeight;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_GUIContent_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0;
	}
}
