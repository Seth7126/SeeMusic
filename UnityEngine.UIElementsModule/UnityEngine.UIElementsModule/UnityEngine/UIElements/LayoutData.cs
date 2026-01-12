using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000293 RID: 659
	[StructLayout(2)]
	public struct LayoutData
	{
		// Token: 0x060023BC RID: 9148 RVA: 0x000A9750 File Offset: 0x000A7950
		[CallerCount(0)]
		public unsafe LayoutData Copy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_LayoutData_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000A9794 File Offset: 0x000A7994
		[CallerCount(0)]
		public unsafe void CopyFrom(ref LayoutData other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_LayoutData_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000A97DC File Offset: 0x000A79DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661520, RefRangeEnd = 661521, XrefRangeStart = 661520, XrefRangeEnd = 661520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(LayoutData lhs, LayoutData rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_LayoutData_LayoutData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000A9844 File Offset: 0x000A7A44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661522, RefRangeEnd = 661523, XrefRangeStart = 661521, XrefRangeEnd = 661522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(LayoutData other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_LayoutData_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000A9898 File Offset: 0x000A7A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661523, XrefRangeEnd = 661527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000A98F0 File Offset: 0x000A7AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661527, XrefRangeEnd = 661552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000A9934 File Offset: 0x000A7B34
		// Note: this type is marked as 'beforefieldinit'.
		static LayoutData()
		{
			Il2CppClassPointerStore<LayoutData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "LayoutData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayoutData>.NativeClassPtr);
			LayoutData.NativeFieldInfoPtr_alignContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "alignContent");
			LayoutData.NativeFieldInfoPtr_alignItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "alignItems");
			LayoutData.NativeFieldInfoPtr_alignSelf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "alignSelf");
			LayoutData.NativeFieldInfoPtr_borderBottomWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "borderBottomWidth");
			LayoutData.NativeFieldInfoPtr_borderLeftWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "borderLeftWidth");
			LayoutData.NativeFieldInfoPtr_borderRightWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "borderRightWidth");
			LayoutData.NativeFieldInfoPtr_borderTopWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "borderTopWidth");
			LayoutData.NativeFieldInfoPtr_bottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "bottom");
			LayoutData.NativeFieldInfoPtr_display = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "display");
			LayoutData.NativeFieldInfoPtr_flexBasis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "flexBasis");
			LayoutData.NativeFieldInfoPtr_flexDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "flexDirection");
			LayoutData.NativeFieldInfoPtr_flexGrow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "flexGrow");
			LayoutData.NativeFieldInfoPtr_flexShrink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "flexShrink");
			LayoutData.NativeFieldInfoPtr_flexWrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "flexWrap");
			LayoutData.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "height");
			LayoutData.NativeFieldInfoPtr_justifyContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "justifyContent");
			LayoutData.NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "left");
			LayoutData.NativeFieldInfoPtr_marginBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "marginBottom");
			LayoutData.NativeFieldInfoPtr_marginLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "marginLeft");
			LayoutData.NativeFieldInfoPtr_marginRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "marginRight");
			LayoutData.NativeFieldInfoPtr_marginTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "marginTop");
			LayoutData.NativeFieldInfoPtr_maxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "maxHeight");
			LayoutData.NativeFieldInfoPtr_maxWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "maxWidth");
			LayoutData.NativeFieldInfoPtr_minHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "minHeight");
			LayoutData.NativeFieldInfoPtr_minWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "minWidth");
			LayoutData.NativeFieldInfoPtr_paddingBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "paddingBottom");
			LayoutData.NativeFieldInfoPtr_paddingLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "paddingLeft");
			LayoutData.NativeFieldInfoPtr_paddingRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "paddingRight");
			LayoutData.NativeFieldInfoPtr_paddingTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "paddingTop");
			LayoutData.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "position");
			LayoutData.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "right");
			LayoutData.NativeFieldInfoPtr_top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "top");
			LayoutData.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, "width");
			LayoutData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_LayoutData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, 100667544);
			LayoutData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_LayoutData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, 100667545);
			LayoutData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_LayoutData_LayoutData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, 100667546);
			LayoutData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_LayoutData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, 100667547);
			LayoutData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, 100667548);
			LayoutData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, 100667549);
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000A9C70 File Offset: 0x000A7E70
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayoutData>.NativeClassPtr, ref this));
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000A9C84 File Offset: 0x000A7E84
		public static bool operator !=(LayoutData lhs, LayoutData rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040018E5 RID: 6373
		private static readonly IntPtr NativeFieldInfoPtr_alignContent;

		// Token: 0x040018E6 RID: 6374
		private static readonly IntPtr NativeFieldInfoPtr_alignItems;

		// Token: 0x040018E7 RID: 6375
		private static readonly IntPtr NativeFieldInfoPtr_alignSelf;

		// Token: 0x040018E8 RID: 6376
		private static readonly IntPtr NativeFieldInfoPtr_borderBottomWidth;

		// Token: 0x040018E9 RID: 6377
		private static readonly IntPtr NativeFieldInfoPtr_borderLeftWidth;

		// Token: 0x040018EA RID: 6378
		private static readonly IntPtr NativeFieldInfoPtr_borderRightWidth;

		// Token: 0x040018EB RID: 6379
		private static readonly IntPtr NativeFieldInfoPtr_borderTopWidth;

		// Token: 0x040018EC RID: 6380
		private static readonly IntPtr NativeFieldInfoPtr_bottom;

		// Token: 0x040018ED RID: 6381
		private static readonly IntPtr NativeFieldInfoPtr_display;

		// Token: 0x040018EE RID: 6382
		private static readonly IntPtr NativeFieldInfoPtr_flexBasis;

		// Token: 0x040018EF RID: 6383
		private static readonly IntPtr NativeFieldInfoPtr_flexDirection;

		// Token: 0x040018F0 RID: 6384
		private static readonly IntPtr NativeFieldInfoPtr_flexGrow;

		// Token: 0x040018F1 RID: 6385
		private static readonly IntPtr NativeFieldInfoPtr_flexShrink;

		// Token: 0x040018F2 RID: 6386
		private static readonly IntPtr NativeFieldInfoPtr_flexWrap;

		// Token: 0x040018F3 RID: 6387
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x040018F4 RID: 6388
		private static readonly IntPtr NativeFieldInfoPtr_justifyContent;

		// Token: 0x040018F5 RID: 6389
		private static readonly IntPtr NativeFieldInfoPtr_left;

		// Token: 0x040018F6 RID: 6390
		private static readonly IntPtr NativeFieldInfoPtr_marginBottom;

		// Token: 0x040018F7 RID: 6391
		private static readonly IntPtr NativeFieldInfoPtr_marginLeft;

		// Token: 0x040018F8 RID: 6392
		private static readonly IntPtr NativeFieldInfoPtr_marginRight;

		// Token: 0x040018F9 RID: 6393
		private static readonly IntPtr NativeFieldInfoPtr_marginTop;

		// Token: 0x040018FA RID: 6394
		private static readonly IntPtr NativeFieldInfoPtr_maxHeight;

		// Token: 0x040018FB RID: 6395
		private static readonly IntPtr NativeFieldInfoPtr_maxWidth;

		// Token: 0x040018FC RID: 6396
		private static readonly IntPtr NativeFieldInfoPtr_minHeight;

		// Token: 0x040018FD RID: 6397
		private static readonly IntPtr NativeFieldInfoPtr_minWidth;

		// Token: 0x040018FE RID: 6398
		private static readonly IntPtr NativeFieldInfoPtr_paddingBottom;

		// Token: 0x040018FF RID: 6399
		private static readonly IntPtr NativeFieldInfoPtr_paddingLeft;

		// Token: 0x04001900 RID: 6400
		private static readonly IntPtr NativeFieldInfoPtr_paddingRight;

		// Token: 0x04001901 RID: 6401
		private static readonly IntPtr NativeFieldInfoPtr_paddingTop;

		// Token: 0x04001902 RID: 6402
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04001903 RID: 6403
		private static readonly IntPtr NativeFieldInfoPtr_right;

		// Token: 0x04001904 RID: 6404
		private static readonly IntPtr NativeFieldInfoPtr_top;

		// Token: 0x04001905 RID: 6405
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x04001906 RID: 6406
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_LayoutData_0;

		// Token: 0x04001907 RID: 6407
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_LayoutData_0;

		// Token: 0x04001908 RID: 6408
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_LayoutData_LayoutData_0;

		// Token: 0x04001909 RID: 6409
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_LayoutData_0;

		// Token: 0x0400190A RID: 6410
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400190B RID: 6411
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400190C RID: 6412
		[FieldOffset(0)]
		public Align alignContent;

		// Token: 0x0400190D RID: 6413
		[FieldOffset(4)]
		public Align alignItems;

		// Token: 0x0400190E RID: 6414
		[FieldOffset(8)]
		public Align alignSelf;

		// Token: 0x0400190F RID: 6415
		[FieldOffset(12)]
		public float borderBottomWidth;

		// Token: 0x04001910 RID: 6416
		[FieldOffset(16)]
		public float borderLeftWidth;

		// Token: 0x04001911 RID: 6417
		[FieldOffset(20)]
		public float borderRightWidth;

		// Token: 0x04001912 RID: 6418
		[FieldOffset(24)]
		public float borderTopWidth;

		// Token: 0x04001913 RID: 6419
		[FieldOffset(28)]
		public Length bottom;

		// Token: 0x04001914 RID: 6420
		[FieldOffset(36)]
		public DisplayStyle display;

		// Token: 0x04001915 RID: 6421
		[FieldOffset(40)]
		public Length flexBasis;

		// Token: 0x04001916 RID: 6422
		[FieldOffset(48)]
		public FlexDirection flexDirection;

		// Token: 0x04001917 RID: 6423
		[FieldOffset(52)]
		public float flexGrow;

		// Token: 0x04001918 RID: 6424
		[FieldOffset(56)]
		public float flexShrink;

		// Token: 0x04001919 RID: 6425
		[FieldOffset(60)]
		public Wrap flexWrap;

		// Token: 0x0400191A RID: 6426
		[FieldOffset(64)]
		public Length height;

		// Token: 0x0400191B RID: 6427
		[FieldOffset(72)]
		public Justify justifyContent;

		// Token: 0x0400191C RID: 6428
		[FieldOffset(76)]
		public Length left;

		// Token: 0x0400191D RID: 6429
		[FieldOffset(84)]
		public Length marginBottom;

		// Token: 0x0400191E RID: 6430
		[FieldOffset(92)]
		public Length marginLeft;

		// Token: 0x0400191F RID: 6431
		[FieldOffset(100)]
		public Length marginRight;

		// Token: 0x04001920 RID: 6432
		[FieldOffset(108)]
		public Length marginTop;

		// Token: 0x04001921 RID: 6433
		[FieldOffset(116)]
		public Length maxHeight;

		// Token: 0x04001922 RID: 6434
		[FieldOffset(124)]
		public Length maxWidth;

		// Token: 0x04001923 RID: 6435
		[FieldOffset(132)]
		public Length minHeight;

		// Token: 0x04001924 RID: 6436
		[FieldOffset(140)]
		public Length minWidth;

		// Token: 0x04001925 RID: 6437
		[FieldOffset(148)]
		public Length paddingBottom;

		// Token: 0x04001926 RID: 6438
		[FieldOffset(156)]
		public Length paddingLeft;

		// Token: 0x04001927 RID: 6439
		[FieldOffset(164)]
		public Length paddingRight;

		// Token: 0x04001928 RID: 6440
		[FieldOffset(172)]
		public Length paddingTop;

		// Token: 0x04001929 RID: 6441
		[FieldOffset(180)]
		public Position position;

		// Token: 0x0400192A RID: 6442
		[FieldOffset(184)]
		public Length right;

		// Token: 0x0400192B RID: 6443
		[FieldOffset(192)]
		public Length top;

		// Token: 0x0400192C RID: 6444
		[FieldOffset(200)]
		public Length width;
	}
}
