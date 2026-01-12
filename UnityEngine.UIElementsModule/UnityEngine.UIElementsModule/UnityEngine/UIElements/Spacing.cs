using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200006D RID: 109
	[StructLayout(2)]
	public struct Spacing
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00019B10 File Offset: 0x00017D10
		public unsafe float horizontal
		{
			[CallerCount(114)]
			[CachedScanResults(RefRangeStart = 624929, RefRangeEnd = 625043, XrefRangeStart = 624929, XrefRangeEnd = 624929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Spacing.NativeMethodInfoPtr_get_horizontal_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00019B54 File Offset: 0x00017D54
		public unsafe float vertical
		{
			[CallerCount(120)]
			[CachedScanResults(RefRangeStart = 625043, RefRangeEnd = 625163, XrefRangeStart = 625043, XrefRangeEnd = 625043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Spacing.NativeMethodInfoPtr_get_vertical_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00019B98 File Offset: 0x00017D98
		[CallerCount(461)]
		[CachedScanResults(RefRangeStart = 625163, RefRangeEnd = 625624, XrefRangeStart = 625163, XrefRangeEnd = 625163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Spacing(float left, float top, float right, float bottom)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottom;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Spacing.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00019C18 File Offset: 0x00017E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 625624, XrefRangeEnd = 625632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect operator -(Rect r, Spacing a)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Spacing.NativeMethodInfoPtr_op_Subtraction_Public_Static_Rect_Rect_Spacing_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00019C80 File Offset: 0x00017E80
		// Note: this type is marked as 'beforefieldinit'.
		static Spacing()
		{
			Il2CppClassPointerStore<Spacing>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Spacing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Spacing>.NativeClassPtr);
			Spacing.NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Spacing>.NativeClassPtr, "left");
			Spacing.NativeFieldInfoPtr_top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Spacing>.NativeClassPtr, "top");
			Spacing.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Spacing>.NativeClassPtr, "right");
			Spacing.NativeFieldInfoPtr_bottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Spacing>.NativeClassPtr, "bottom");
			Spacing.NativeMethodInfoPtr_get_horizontal_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Spacing>.NativeClassPtr, 100663892);
			Spacing.NativeMethodInfoPtr_get_vertical_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Spacing>.NativeClassPtr, 100663893);
			Spacing.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Spacing>.NativeClassPtr, 100663894);
			Spacing.NativeMethodInfoPtr_op_Subtraction_Public_Static_Rect_Rect_Spacing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Spacing>.NativeClassPtr, 100663895);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00019D50 File Offset: 0x00017F50
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Spacing>.NativeClassPtr, ref this));
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00019D64 File Offset: 0x00017F64
		public static Rect operator +(Rect r, Spacing a)
		{
			r.x -= a.left;
			r.y -= a.top;
			r.width += a.horizontal;
			r.height += a.vertical;
			return r;
		}

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeFieldInfoPtr_left;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeFieldInfoPtr_top;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeFieldInfoPtr_right;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeFieldInfoPtr_bottom;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontal_Public_get_Single_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_get_vertical_Public_get_Single_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_Rect_Rect_Spacing_0;

		// Token: 0x040003AD RID: 941
		[FieldOffset(0)]
		public float left;

		// Token: 0x040003AE RID: 942
		[FieldOffset(4)]
		public float top;

		// Token: 0x040003AF RID: 943
		[FieldOffset(8)]
		public float right;

		// Token: 0x040003B0 RID: 944
		[FieldOffset(12)]
		public float bottom;
	}
}
