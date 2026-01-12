using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000292 RID: 658
	public sealed class InheritedData : ValueType
	{
		// Token: 0x06002396 RID: 9110 RVA: 0x000A8EA8 File Offset: 0x000A70A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661489, RefRangeEnd = 661490, XrefRangeStart = 661489, XrefRangeEnd = 661489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InheritedData Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InheritedData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_InheritedData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new InheritedData(intPtr);
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x000A8EF8 File Offset: 0x000A70F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661490, XrefRangeEnd = 661491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ref InheritedData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InheritedData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_InheritedData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x000A8F58 File Offset: 0x000A7158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661498, RefRangeEnd = 661499, XrefRangeStart = 661491, XrefRangeEnd = 661498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(InheritedData lhs, InheritedData rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InheritedData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_InheritedData_InheritedData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x000A8FD4 File Offset: 0x000A71D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661500, RefRangeEnd = 661501, XrefRangeStart = 661499, XrefRangeEnd = 661500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(InheritedData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InheritedData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_InheritedData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x000A9048 File Offset: 0x000A7248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661501, XrefRangeEnd = 661505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InheritedData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x000A90B4 File Offset: 0x000A72B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661519, RefRangeEnd = 661520, XrefRangeStart = 661505, XrefRangeEnd = 661519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InheritedData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000A910C File Offset: 0x000A730C
		// Note: this type is marked as 'beforefieldinit'.
		static InheritedData()
		{
			Il2CppClassPointerStore<InheritedData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "InheritedData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InheritedData>.NativeClassPtr);
			InheritedData.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "color");
			InheritedData.NativeFieldInfoPtr_fontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "fontSize");
			InheritedData.NativeFieldInfoPtr_letterSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "letterSpacing");
			InheritedData.NativeFieldInfoPtr_textShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "textShadow");
			InheritedData.NativeFieldInfoPtr_unityFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityFont");
			InheritedData.NativeFieldInfoPtr_unityFontDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityFontDefinition");
			InheritedData.NativeFieldInfoPtr_unityFontStyleAndWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityFontStyleAndWeight");
			InheritedData.NativeFieldInfoPtr_unityParagraphSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityParagraphSpacing");
			InheritedData.NativeFieldInfoPtr_unityTextAlign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityTextAlign");
			InheritedData.NativeFieldInfoPtr_unityTextOutlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityTextOutlineColor");
			InheritedData.NativeFieldInfoPtr_unityTextOutlineWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "unityTextOutlineWidth");
			InheritedData.NativeFieldInfoPtr_visibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "visibility");
			InheritedData.NativeFieldInfoPtr_whiteSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "whiteSpace");
			InheritedData.NativeFieldInfoPtr_wordSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, "wordSpacing");
			InheritedData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_InheritedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, 100667538);
			InheritedData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_InheritedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, 100667539);
			InheritedData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_InheritedData_InheritedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, 100667540);
			InheritedData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_InheritedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, 100667541);
			InheritedData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, 100667542);
			InheritedData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InheritedData>.NativeClassPtr, 100667543);
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x0000679C File Offset: 0x0000499C
		public InheritedData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x000A92CC File Offset: 0x000A74CC
		public InheritedData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InheritedData>.NativeClassPtr))
		{
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x000A92E0 File Offset: 0x000A74E0
		// (set) Token: 0x060023A0 RID: 9120 RVA: 0x000A9308 File Offset: 0x000A7508
		public unsafe Color color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x000A932C File Offset: 0x000A752C
		// (set) Token: 0x060023A2 RID: 9122 RVA: 0x000A9354 File Offset: 0x000A7554
		public unsafe Length fontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_fontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_fontSize)) = value;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x000A9378 File Offset: 0x000A7578
		// (set) Token: 0x060023A4 RID: 9124 RVA: 0x000A93A0 File Offset: 0x000A75A0
		public unsafe Length letterSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_letterSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_letterSpacing)) = value;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x000A93C4 File Offset: 0x000A75C4
		// (set) Token: 0x060023A6 RID: 9126 RVA: 0x000A93EC File Offset: 0x000A75EC
		public unsafe TextShadow textShadow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_textShadow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_textShadow)) = value;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x000A9410 File Offset: 0x000A7610
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x000A9444 File Offset: 0x000A7644
		public unsafe Font unityFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x000A946C File Offset: 0x000A766C
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x000A949E File Offset: 0x000A769E
		public FontDefinition unityFontDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityFontDefinition);
				return new FontDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityFontDefinition), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x000A94D4 File Offset: 0x000A76D4
		// (set) Token: 0x060023AC RID: 9132 RVA: 0x000A94FC File Offset: 0x000A76FC
		public unsafe FontStyle unityFontStyleAndWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityFontStyleAndWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityFontStyleAndWeight)) = value;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x000A9520 File Offset: 0x000A7720
		// (set) Token: 0x060023AE RID: 9134 RVA: 0x000A9548 File Offset: 0x000A7748
		public unsafe Length unityParagraphSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityParagraphSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityParagraphSpacing)) = value;
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x000A956C File Offset: 0x000A776C
		// (set) Token: 0x060023B0 RID: 9136 RVA: 0x000A9594 File Offset: 0x000A7794
		public unsafe TextAnchor unityTextAlign
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityTextAlign);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityTextAlign)) = value;
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000A95B8 File Offset: 0x000A77B8
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x000A95E0 File Offset: 0x000A77E0
		public unsafe Color unityTextOutlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityTextOutlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityTextOutlineColor)) = value;
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x000A9604 File Offset: 0x000A7804
		// (set) Token: 0x060023B4 RID: 9140 RVA: 0x000A962C File Offset: 0x000A782C
		public unsafe float unityTextOutlineWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityTextOutlineWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_unityTextOutlineWidth)) = value;
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x000A9650 File Offset: 0x000A7850
		// (set) Token: 0x060023B6 RID: 9142 RVA: 0x000A9678 File Offset: 0x000A7878
		public unsafe Visibility visibility
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_visibility);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_visibility)) = value;
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x060023B7 RID: 9143 RVA: 0x000A969C File Offset: 0x000A789C
		// (set) Token: 0x060023B8 RID: 9144 RVA: 0x000A96C4 File Offset: 0x000A78C4
		public unsafe WhiteSpace whiteSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_whiteSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_whiteSpace)) = value;
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x000A96E8 File Offset: 0x000A78E8
		// (set) Token: 0x060023BA RID: 9146 RVA: 0x000A9710 File Offset: 0x000A7910
		public unsafe Length wordSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_wordSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InheritedData.NativeFieldInfoPtr_wordSpacing)) = value;
			}
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000A9734 File Offset: 0x000A7934
		public static bool operator !=(InheritedData lhs, InheritedData rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040018D1 RID: 6353
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040018D2 RID: 6354
		private static readonly IntPtr NativeFieldInfoPtr_fontSize;

		// Token: 0x040018D3 RID: 6355
		private static readonly IntPtr NativeFieldInfoPtr_letterSpacing;

		// Token: 0x040018D4 RID: 6356
		private static readonly IntPtr NativeFieldInfoPtr_textShadow;

		// Token: 0x040018D5 RID: 6357
		private static readonly IntPtr NativeFieldInfoPtr_unityFont;

		// Token: 0x040018D6 RID: 6358
		private static readonly IntPtr NativeFieldInfoPtr_unityFontDefinition;

		// Token: 0x040018D7 RID: 6359
		private static readonly IntPtr NativeFieldInfoPtr_unityFontStyleAndWeight;

		// Token: 0x040018D8 RID: 6360
		private static readonly IntPtr NativeFieldInfoPtr_unityParagraphSpacing;

		// Token: 0x040018D9 RID: 6361
		private static readonly IntPtr NativeFieldInfoPtr_unityTextAlign;

		// Token: 0x040018DA RID: 6362
		private static readonly IntPtr NativeFieldInfoPtr_unityTextOutlineColor;

		// Token: 0x040018DB RID: 6363
		private static readonly IntPtr NativeFieldInfoPtr_unityTextOutlineWidth;

		// Token: 0x040018DC RID: 6364
		private static readonly IntPtr NativeFieldInfoPtr_visibility;

		// Token: 0x040018DD RID: 6365
		private static readonly IntPtr NativeFieldInfoPtr_whiteSpace;

		// Token: 0x040018DE RID: 6366
		private static readonly IntPtr NativeFieldInfoPtr_wordSpacing;

		// Token: 0x040018DF RID: 6367
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_InheritedData_0;

		// Token: 0x040018E0 RID: 6368
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_InheritedData_0;

		// Token: 0x040018E1 RID: 6369
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_InheritedData_InheritedData_0;

		// Token: 0x040018E2 RID: 6370
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_InheritedData_0;

		// Token: 0x040018E3 RID: 6371
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040018E4 RID: 6372
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
