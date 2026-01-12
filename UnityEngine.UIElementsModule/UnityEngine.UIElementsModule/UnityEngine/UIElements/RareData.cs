using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000294 RID: 660
	public sealed class RareData : ValueType
	{
		// Token: 0x060023C5 RID: 9157 RVA: 0x000A9CA0 File Offset: 0x000A7EA0
		[CallerCount(0)]
		public unsafe RareData Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RareData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_RareData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new RareData(intPtr);
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000A9CF0 File Offset: 0x000A7EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661552, XrefRangeEnd = 661553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ref RareData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RareData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_RareData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x000A9D50 File Offset: 0x000A7F50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661553, XrefRangeEnd = 661555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(RareData lhs, RareData rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RareData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RareData_RareData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000A9DCC File Offset: 0x000A7FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661556, RefRangeEnd = 661557, XrefRangeStart = 661555, XrefRangeEnd = 661556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(RareData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RareData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RareData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000A9E40 File Offset: 0x000A8040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661557, XrefRangeEnd = 661561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RareData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000A9EAC File Offset: 0x000A80AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661561, XrefRangeEnd = 661563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RareData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000A9F04 File Offset: 0x000A8104
		// Note: this type is marked as 'beforefieldinit'.
		static RareData()
		{
			Il2CppClassPointerStore<RareData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RareData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RareData>.NativeClassPtr);
			RareData.NativeFieldInfoPtr_cursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "cursor");
			RareData.NativeFieldInfoPtr_textOverflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "textOverflow");
			RareData.NativeFieldInfoPtr_unityBackgroundImageTintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unityBackgroundImageTintColor");
			RareData.NativeFieldInfoPtr_unityBackgroundScaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unityBackgroundScaleMode");
			RareData.NativeFieldInfoPtr_unityOverflowClipBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unityOverflowClipBox");
			RareData.NativeFieldInfoPtr_unitySliceBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unitySliceBottom");
			RareData.NativeFieldInfoPtr_unitySliceLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unitySliceLeft");
			RareData.NativeFieldInfoPtr_unitySliceRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unitySliceRight");
			RareData.NativeFieldInfoPtr_unitySliceTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unitySliceTop");
			RareData.NativeFieldInfoPtr_unityTextOverflowPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RareData>.NativeClassPtr, "unityTextOverflowPosition");
			RareData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_RareData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RareData>.NativeClassPtr, 100667550);
			RareData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_RareData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RareData>.NativeClassPtr, 100667551);
			RareData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RareData_RareData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RareData>.NativeClassPtr, 100667552);
			RareData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RareData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RareData>.NativeClassPtr, 100667553);
			RareData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RareData>.NativeClassPtr, 100667554);
			RareData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RareData>.NativeClassPtr, 100667555);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x0000679C File Offset: 0x0000499C
		public RareData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000AA074 File Offset: 0x000A8274
		public RareData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RareData>.NativeClassPtr))
		{
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x000AA088 File Offset: 0x000A8288
		// (set) Token: 0x060023CF RID: 9167 RVA: 0x000AA0BA File Offset: 0x000A82BA
		public Cursor cursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_cursor);
				return new Cursor(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Cursor>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_cursor), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Cursor>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000AA0F0 File Offset: 0x000A82F0
		// (set) Token: 0x060023D1 RID: 9169 RVA: 0x000AA118 File Offset: 0x000A8318
		public unsafe TextOverflow textOverflow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_textOverflow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_textOverflow)) = value;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x000AA13C File Offset: 0x000A833C
		// (set) Token: 0x060023D3 RID: 9171 RVA: 0x000AA164 File Offset: 0x000A8364
		public unsafe Color unityBackgroundImageTintColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityBackgroundImageTintColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityBackgroundImageTintColor)) = value;
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060023D4 RID: 9172 RVA: 0x000AA188 File Offset: 0x000A8388
		// (set) Token: 0x060023D5 RID: 9173 RVA: 0x000AA1B0 File Offset: 0x000A83B0
		public unsafe ScaleMode unityBackgroundScaleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityBackgroundScaleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityBackgroundScaleMode)) = value;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x000AA1D4 File Offset: 0x000A83D4
		// (set) Token: 0x060023D7 RID: 9175 RVA: 0x000AA1FC File Offset: 0x000A83FC
		public unsafe OverflowClipBox unityOverflowClipBox
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityOverflowClipBox);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityOverflowClipBox)) = value;
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060023D8 RID: 9176 RVA: 0x000AA220 File Offset: 0x000A8420
		// (set) Token: 0x060023D9 RID: 9177 RVA: 0x000AA248 File Offset: 0x000A8448
		public unsafe int unitySliceBottom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceBottom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceBottom)) = value;
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060023DA RID: 9178 RVA: 0x000AA26C File Offset: 0x000A846C
		// (set) Token: 0x060023DB RID: 9179 RVA: 0x000AA294 File Offset: 0x000A8494
		public unsafe int unitySliceLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceLeft)) = value;
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060023DC RID: 9180 RVA: 0x000AA2B8 File Offset: 0x000A84B8
		// (set) Token: 0x060023DD RID: 9181 RVA: 0x000AA2E0 File Offset: 0x000A84E0
		public unsafe int unitySliceRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceRight)) = value;
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x000AA304 File Offset: 0x000A8504
		// (set) Token: 0x060023DF RID: 9183 RVA: 0x000AA32C File Offset: 0x000A852C
		public unsafe int unitySliceTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unitySliceTop)) = value;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x000AA350 File Offset: 0x000A8550
		// (set) Token: 0x060023E1 RID: 9185 RVA: 0x000AA378 File Offset: 0x000A8578
		public unsafe TextOverflowPosition unityTextOverflowPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityTextOverflowPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RareData.NativeFieldInfoPtr_unityTextOverflowPosition)) = value;
			}
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000AA39C File Offset: 0x000A859C
		public static bool operator !=(RareData lhs, RareData rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0400192D RID: 6445
		private static readonly IntPtr NativeFieldInfoPtr_cursor;

		// Token: 0x0400192E RID: 6446
		private static readonly IntPtr NativeFieldInfoPtr_textOverflow;

		// Token: 0x0400192F RID: 6447
		private static readonly IntPtr NativeFieldInfoPtr_unityBackgroundImageTintColor;

		// Token: 0x04001930 RID: 6448
		private static readonly IntPtr NativeFieldInfoPtr_unityBackgroundScaleMode;

		// Token: 0x04001931 RID: 6449
		private static readonly IntPtr NativeFieldInfoPtr_unityOverflowClipBox;

		// Token: 0x04001932 RID: 6450
		private static readonly IntPtr NativeFieldInfoPtr_unitySliceBottom;

		// Token: 0x04001933 RID: 6451
		private static readonly IntPtr NativeFieldInfoPtr_unitySliceLeft;

		// Token: 0x04001934 RID: 6452
		private static readonly IntPtr NativeFieldInfoPtr_unitySliceRight;

		// Token: 0x04001935 RID: 6453
		private static readonly IntPtr NativeFieldInfoPtr_unitySliceTop;

		// Token: 0x04001936 RID: 6454
		private static readonly IntPtr NativeFieldInfoPtr_unityTextOverflowPosition;

		// Token: 0x04001937 RID: 6455
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_RareData_0;

		// Token: 0x04001938 RID: 6456
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_RareData_0;

		// Token: 0x04001939 RID: 6457
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RareData_RareData_0;

		// Token: 0x0400193A RID: 6458
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RareData_0;

		// Token: 0x0400193B RID: 6459
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400193C RID: 6460
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
