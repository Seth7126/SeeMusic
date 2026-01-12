using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000024 RID: 36
	[StructLayout(2)]
	public struct TMP_Offset
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000FBB8 File Offset: 0x0000DDB8
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		public unsafe float left
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_left_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 749899, RefRangeEnd = 749950, XrefRangeStart = 749899, XrefRangeEnd = 749950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_set_left_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000FC44 File Offset: 0x0000DE44
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0000FC88 File Offset: 0x0000DE88
		public unsafe float right
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_right_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(79)]
			[CachedScanResults(RefRangeStart = 759471, RefRangeEnd = 759550, XrefRangeStart = 759471, XrefRangeEnd = 759550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_set_right_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000FCD0 File Offset: 0x0000DED0
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000FD14 File Offset: 0x0000DF14
		public unsafe float top
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_top_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(57)]
			[CachedScanResults(RefRangeStart = 759728, RefRangeEnd = 759785, XrefRangeStart = 759728, XrefRangeEnd = 759785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_set_top_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000FD5C File Offset: 0x0000DF5C
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000FDA0 File Offset: 0x0000DFA0
		public unsafe float bottom
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_bottom_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(59)]
			[CachedScanResults(RefRangeStart = 759266, RefRangeEnd = 759325, XrefRangeStart = 759266, XrefRangeEnd = 759325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_set_bottom_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000FE2C File Offset: 0x0000E02C
		public unsafe float horizontal
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_horizontal_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_set_horizontal_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000FE74 File Offset: 0x0000E074
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0000FEB8 File Offset: 0x0000E0B8
		public unsafe float vertical
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_vertical_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_set_vertical_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000FF00 File Offset: 0x0000E100
		public unsafe static TMP_Offset zero
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907398, XrefRangeEnd = 907402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_get_zero_Public_Static_get_TMP_Offset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000FF44 File Offset: 0x0000E144
		[CallerCount(461)]
		[CachedScanResults(RefRangeStart = 625163, RefRangeEnd = 625624, XrefRangeStart = 625163, XrefRangeEnd = 625624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Offset(float left, float right, float top, float bottom)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottom;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		[CallerCount(0)]
		public unsafe TMP_Offset(float horizontal, float vertical)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref horizontal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001001C File Offset: 0x0000E21C
		[CallerCount(0)]
		public unsafe static bool operator ==(TMP_Offset lhs, TMP_Offset rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TMP_Offset_TMP_Offset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00010084 File Offset: 0x0000E284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907402, XrefRangeEnd = 907405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(TMP_Offset lhs, TMP_Offset rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TMP_Offset_TMP_Offset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000100EC File Offset: 0x0000E2EC
		[CallerCount(0)]
		public unsafe static TMP_Offset operator *(TMP_Offset a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_op_Multiply_Public_Static_TMP_Offset_TMP_Offset_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00010154 File Offset: 0x0000E354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907405, XrefRangeEnd = 907409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00010198 File Offset: 0x0000E398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907409, XrefRangeEnd = 907413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000101F0 File Offset: 0x0000E3F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907413, XrefRangeEnd = 907419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TMP_Offset other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Offset.NativeMethodInfoPtr_Equals_Public_Boolean_TMP_Offset_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00010244 File Offset: 0x0000E444
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Offset()
		{
			Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Offset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr);
			TMP_Offset.NativeFieldInfoPtr_m_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, "m_Left");
			TMP_Offset.NativeFieldInfoPtr_m_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, "m_Right");
			TMP_Offset.NativeFieldInfoPtr_m_Top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, "m_Top");
			TMP_Offset.NativeFieldInfoPtr_m_Bottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, "m_Bottom");
			TMP_Offset.NativeFieldInfoPtr_k_ZeroOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, "k_ZeroOffset");
			TMP_Offset.NativeMethodInfoPtr_get_left_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663589);
			TMP_Offset.NativeMethodInfoPtr_set_left_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663590);
			TMP_Offset.NativeMethodInfoPtr_get_right_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663591);
			TMP_Offset.NativeMethodInfoPtr_set_right_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663592);
			TMP_Offset.NativeMethodInfoPtr_get_top_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663593);
			TMP_Offset.NativeMethodInfoPtr_set_top_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663594);
			TMP_Offset.NativeMethodInfoPtr_get_bottom_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663595);
			TMP_Offset.NativeMethodInfoPtr_set_bottom_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663596);
			TMP_Offset.NativeMethodInfoPtr_get_horizontal_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663597);
			TMP_Offset.NativeMethodInfoPtr_set_horizontal_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663598);
			TMP_Offset.NativeMethodInfoPtr_get_vertical_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663599);
			TMP_Offset.NativeMethodInfoPtr_set_vertical_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663600);
			TMP_Offset.NativeMethodInfoPtr_get_zero_Public_Static_get_TMP_Offset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663601);
			TMP_Offset.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663602);
			TMP_Offset.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663603);
			TMP_Offset.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TMP_Offset_TMP_Offset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663604);
			TMP_Offset.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TMP_Offset_TMP_Offset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663605);
			TMP_Offset.NativeMethodInfoPtr_op_Multiply_Public_Static_TMP_Offset_TMP_Offset_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663606);
			TMP_Offset.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663607);
			TMP_Offset.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663608);
			TMP_Offset.NativeMethodInfoPtr_Equals_Public_Boolean_TMP_Offset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, 100663609);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0001047C File Offset: 0x0000E67C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Offset>.NativeClassPtr, ref this));
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00010490 File Offset: 0x0000E690
		// (set) Token: 0x0600033C RID: 828 RVA: 0x000104AE File Offset: 0x0000E6AE
		public unsafe static TMP_Offset k_ZeroOffset
		{
			get
			{
				TMP_Offset tmp_Offset;
				IL2CPP.il2cpp_field_static_get_value(TMP_Offset.NativeFieldInfoPtr_k_ZeroOffset, (void*)(&tmp_Offset));
				return tmp_Offset;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Offset.NativeFieldInfoPtr_k_ZeroOffset, (void*)(&value));
			}
		}

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_m_Left;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_m_Right;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_m_Top;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_m_Bottom;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_k_ZeroOffset;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_get_left_Public_get_Single_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_set_left_Public_set_Void_Single_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_get_right_Public_get_Single_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_set_right_Public_set_Void_Single_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_get_top_Public_get_Single_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_set_top_Public_set_Void_Single_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_get_bottom_Public_get_Single_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_set_bottom_Public_set_Void_Single_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontal_Public_get_Single_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontal_Public_set_Void_Single_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_get_vertical_Public_get_Single_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_set_vertical_Public_set_Void_Single_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_get_zero_Public_Static_get_TMP_Offset_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TMP_Offset_TMP_Offset_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TMP_Offset_TMP_Offset_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_TMP_Offset_TMP_Offset_Single_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_TMP_Offset_0;

		// Token: 0x0400026D RID: 621
		[FieldOffset(0)]
		public float m_Left;

		// Token: 0x0400026E RID: 622
		[FieldOffset(4)]
		public float m_Right;

		// Token: 0x0400026F RID: 623
		[FieldOffset(8)]
		public float m_Top;

		// Token: 0x04000270 RID: 624
		[FieldOffset(12)]
		public float m_Bottom;
	}
}
