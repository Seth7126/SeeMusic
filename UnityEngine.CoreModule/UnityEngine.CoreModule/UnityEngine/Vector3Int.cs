using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200051D RID: 1309
	[StructLayout(2)]
	public struct Vector3Int
	{
		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x00051FB0 File Offset: 0x000501B0
		// (set) Token: 0x06001AA1 RID: 6817 RVA: 0x00051FF4 File Offset: 0x000501F4
		public unsafe int x
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_get_x_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x0005203C File Offset: 0x0005023C
		// (set) Token: 0x06001AA3 RID: 6819 RVA: 0x00052080 File Offset: 0x00050280
		public unsafe int y
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 660796, RefRangeEnd = 660851, XrefRangeStart = 660796, XrefRangeEnd = 660851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_get_y_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 760509, RefRangeEnd = 760527, XrefRangeStart = 760509, XrefRangeEnd = 760527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x000520C8 File Offset: 0x000502C8
		// (set) Token: 0x06001AA5 RID: 6821 RVA: 0x0005210C File Offset: 0x0005030C
		public unsafe int z
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_get_z_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_set_z_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00052154 File Offset: 0x00050354
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 776680, RefRangeEnd = 776682, XrefRangeStart = 776680, XrefRangeEnd = 776680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3Int(int x, int y, int z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000521C0 File Offset: 0x000503C0
		[CallerCount(0)]
		public unsafe static Vector3Int Min(Vector3Int lhs, Vector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_Min_Public_Static_Vector3Int_Vector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00052228 File Offset: 0x00050428
		[CallerCount(0)]
		public unsafe static Vector3Int Max(Vector3Int lhs, Vector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_Max_Public_Static_Vector3Int_Vector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00052290 File Offset: 0x00050490
		[CallerCount(0)]
		public unsafe static implicit operator Vector3(Vector3Int v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000522E4 File Offset: 0x000504E4
		[CallerCount(0)]
		public unsafe static Vector3Int operator +(Vector3Int a, Vector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_Vector3Int_Vector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x0005234C File Offset: 0x0005054C
		[CallerCount(0)]
		public unsafe static Vector3Int operator -(Vector3Int a, Vector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_Vector3Int_Vector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000523B4 File Offset: 0x000505B4
		[CallerCount(0)]
		public unsafe static Vector3Int operator *(Vector3Int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Multiply_Public_Static_Vector3Int_Vector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0005241C File Offset: 0x0005061C
		[CallerCount(0)]
		public unsafe static Vector3Int operator /(Vector3Int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Division_Public_Static_Vector3Int_Vector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00052484 File Offset: 0x00050684
		[CallerCount(0)]
		public unsafe static bool operator ==(Vector3Int lhs, Vector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000524EC File Offset: 0x000506EC
		[CallerCount(0)]
		public unsafe static bool operator !=(Vector3Int lhs, Vector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00052554 File Offset: 0x00050754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 776682, XrefRangeEnd = 776685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000525AC File Offset: 0x000507AC
		[CallerCount(0)]
		public unsafe bool Equals(Vector3Int other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Vector3Int_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00052600 File Offset: 0x00050800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 776685, XrefRangeEnd = 776688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x00052644 File Offset: 0x00050844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 776689, RefRangeEnd = 776690, XrefRangeStart = 776688, XrefRangeEnd = 776689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00052680 File Offset: 0x00050880
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 776700, RefRangeEnd = 776701, XrefRangeStart = 776690, XrefRangeEnd = 776700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000526D4 File Offset: 0x000508D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 776720, RefRangeEnd = 776722, XrefRangeStart = 776701, XrefRangeEnd = 776720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x00052740 File Offset: 0x00050940
		public unsafe static Vector3Int zero
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 776722, XrefRangeEnd = 776724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_get_zero_Public_Static_get_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00052784 File Offset: 0x00050984
		public unsafe static Vector3Int one
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 776724, XrefRangeEnd = 776726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3Int.NativeMethodInfoPtr_get_one_Public_Static_get_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000527C8 File Offset: 0x000509C8
		// Note: this type is marked as 'beforefieldinit'.
		static Vector3Int()
		{
			Il2CppClassPointerStore<Vector3Int>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Vector3Int");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr);
			Vector3Int.NativeFieldInfoPtr_m_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "m_X");
			Vector3Int.NativeFieldInfoPtr_m_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "m_Y");
			Vector3Int.NativeFieldInfoPtr_m_Z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "m_Z");
			Vector3Int.NativeFieldInfoPtr_s_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Zero");
			Vector3Int.NativeFieldInfoPtr_s_One = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_One");
			Vector3Int.NativeFieldInfoPtr_s_Up = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Up");
			Vector3Int.NativeFieldInfoPtr_s_Down = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Down");
			Vector3Int.NativeFieldInfoPtr_s_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Left");
			Vector3Int.NativeFieldInfoPtr_s_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Right");
			Vector3Int.NativeFieldInfoPtr_s_Forward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Forward");
			Vector3Int.NativeFieldInfoPtr_s_Back = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, "s_Back");
			Vector3Int.NativeMethodInfoPtr_get_x_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665135);
			Vector3Int.NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665136);
			Vector3Int.NativeMethodInfoPtr_get_y_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665137);
			Vector3Int.NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665138);
			Vector3Int.NativeMethodInfoPtr_get_z_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665139);
			Vector3Int.NativeMethodInfoPtr_set_z_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665140);
			Vector3Int.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665141);
			Vector3Int.NativeMethodInfoPtr_Min_Public_Static_Vector3Int_Vector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665142);
			Vector3Int.NativeMethodInfoPtr_Max_Public_Static_Vector3Int_Vector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665143);
			Vector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665144);
			Vector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_Vector3Int_Vector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665145);
			Vector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_Vector3Int_Vector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665146);
			Vector3Int.NativeMethodInfoPtr_op_Multiply_Public_Static_Vector3Int_Vector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665147);
			Vector3Int.NativeMethodInfoPtr_op_Division_Public_Static_Vector3Int_Vector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665148);
			Vector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665149);
			Vector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665150);
			Vector3Int.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665151);
			Vector3Int.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665152);
			Vector3Int.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665153);
			Vector3Int.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665154);
			Vector3Int.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665155);
			Vector3Int.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665156);
			Vector3Int.NativeMethodInfoPtr_get_zero_Public_Static_get_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665157);
			Vector3Int.NativeMethodInfoPtr_get_one_Public_Static_get_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, 100665158);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00052AB4 File Offset: 0x00050CB4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vector3Int>.NativeClassPtr, ref this));
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x00052AC8 File Offset: 0x00050CC8
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x00052AE6 File Offset: 0x00050CE6
		public unsafe static Vector3Int s_Zero
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Zero, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Zero, (void*)(&value));
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00052AF8 File Offset: 0x00050CF8
		// (set) Token: 0x06001ABD RID: 6845 RVA: 0x00052B16 File Offset: 0x00050D16
		public unsafe static Vector3Int s_One
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_One, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_One, (void*)(&value));
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x00052B28 File Offset: 0x00050D28
		// (set) Token: 0x06001ABF RID: 6847 RVA: 0x00052B46 File Offset: 0x00050D46
		public unsafe static Vector3Int s_Up
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Up, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Up, (void*)(&value));
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x00052B58 File Offset: 0x00050D58
		// (set) Token: 0x06001AC1 RID: 6849 RVA: 0x00052B76 File Offset: 0x00050D76
		public unsafe static Vector3Int s_Down
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Down, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Down, (void*)(&value));
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x00052B88 File Offset: 0x00050D88
		// (set) Token: 0x06001AC3 RID: 6851 RVA: 0x00052BA6 File Offset: 0x00050DA6
		public unsafe static Vector3Int s_Left
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Left, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Left, (void*)(&value));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x00052BB8 File Offset: 0x00050DB8
		// (set) Token: 0x06001AC5 RID: 6853 RVA: 0x00052BD6 File Offset: 0x00050DD6
		public unsafe static Vector3Int s_Right
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Right, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Right, (void*)(&value));
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x00052BE8 File Offset: 0x00050DE8
		// (set) Token: 0x06001AC7 RID: 6855 RVA: 0x00052C06 File Offset: 0x00050E06
		public unsafe static Vector3Int s_Forward
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Forward, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Forward, (void*)(&value));
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x00052C18 File Offset: 0x00050E18
		// (set) Token: 0x06001AC9 RID: 6857 RVA: 0x00052C36 File Offset: 0x00050E36
		public unsafe static Vector3Int s_Back
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(Vector3Int.NativeFieldInfoPtr_s_Back, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3Int.NativeFieldInfoPtr_s_Back, (void*)(&value));
			}
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x00052C46 File Offset: 0x00050E46
		public void Set(int x, int y, int z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x170003D9 RID: 985
		public int this[int index]
		{
			get
			{
				int num;
				switch (index)
				{
				case 0:
					num = this.x;
					break;
				case 1:
					num = this.y;
					break;
				case 2:
					num = this.z;
					break;
				default:
				{
					string text = "Invalid Vector3Int index addressed: {0}!";
					Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(1L);
					il2CppReferenceArray[0] = index;
					throw new IndexOutOfRangeException(UnityString.Format(text, il2CppReferenceArray));
				}
				}
				return num;
			}
			set
			{
				switch (index)
				{
				case 0:
					this.x = value;
					break;
				case 1:
					this.y = value;
					break;
				case 2:
					this.z = value;
					break;
				default:
				{
					string text = "Invalid Vector3Int index addressed: {0}!";
					Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(1L);
					il2CppReferenceArray[0] = index;
					throw new IndexOutOfRangeException(UnityString.Format(text, il2CppReferenceArray));
				}
				}
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00052D28 File Offset: 0x00050F28
		public float magnitude
		{
			get
			{
				return Mathf.Sqrt((float)(this.x * this.x + this.y * this.y + this.z * this.z));
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x00052D6C File Offset: 0x00050F6C
		public int sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y + this.z * this.z;
			}
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00052DA8 File Offset: 0x00050FA8
		public static float Distance(Vector3Int a, Vector3Int b)
		{
			return (a - b).magnitude;
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00052DCC File Offset: 0x00050FCC
		public static Vector3Int Scale(Vector3Int a, Vector3Int b)
		{
			return new Vector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00052E10 File Offset: 0x00051010
		public void Scale(Vector3Int scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
			this.z *= scale.z;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00052E60 File Offset: 0x00051060
		public void Clamp(Vector3Int min, Vector3Int max)
		{
			this.x = Math.Max(min.x, this.x);
			this.x = Math.Min(max.x, this.x);
			this.y = Math.Max(min.y, this.y);
			this.y = Math.Min(max.y, this.y);
			this.z = Math.Max(min.z, this.z);
			this.z = Math.Min(max.z, this.z);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00052F04 File Offset: 0x00051104
		public static explicit operator Vector2Int(Vector3Int v)
		{
			return new Vector2Int(v.x, v.y);
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00052F2C File Offset: 0x0005112C
		public static Vector3Int FloorToInt(Vector3 v)
		{
			return new Vector3Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y), Mathf.FloorToInt(v.z));
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00052F64 File Offset: 0x00051164
		public static Vector3Int CeilToInt(Vector3 v)
		{
			return new Vector3Int(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y), Mathf.CeilToInt(v.z));
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x00052F9C File Offset: 0x0005119C
		public static Vector3Int RoundToInt(Vector3 v)
		{
			return new Vector3Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x00052FD4 File Offset: 0x000511D4
		public static Vector3Int operator *(Vector3Int a, Vector3Int b)
		{
			return new Vector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x00053018 File Offset: 0x00051218
		public static Vector3Int operator -(Vector3Int a)
		{
			return new Vector3Int(-a.x, -a.y, -a.z);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00053048 File Offset: 0x00051248
		public static Vector3Int operator *(int a, Vector3Int b)
		{
			return new Vector3Int(a * b.x, a * b.y, a * b.z);
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x0005307C File Offset: 0x0005127C
		public static Vector3Int up
		{
			get
			{
				return Vector3Int.s_Up;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x00053094 File Offset: 0x00051294
		public static Vector3Int down
		{
			get
			{
				return Vector3Int.s_Down;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000530AC File Offset: 0x000512AC
		public static Vector3Int left
		{
			get
			{
				return Vector3Int.s_Left;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x000530C4 File Offset: 0x000512C4
		public static Vector3Int right
		{
			get
			{
				return Vector3Int.s_Right;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x000530DC File Offset: 0x000512DC
		public static Vector3Int forward
		{
			get
			{
				return Vector3Int.s_Forward;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x000530F4 File Offset: 0x000512F4
		public static Vector3Int back
		{
			get
			{
				return Vector3Int.s_Back;
			}
		}

		// Token: 0x040010AB RID: 4267
		private static readonly IntPtr NativeFieldInfoPtr_m_X;

		// Token: 0x040010AC RID: 4268
		private static readonly IntPtr NativeFieldInfoPtr_m_Y;

		// Token: 0x040010AD RID: 4269
		private static readonly IntPtr NativeFieldInfoPtr_m_Z;

		// Token: 0x040010AE RID: 4270
		private static readonly IntPtr NativeFieldInfoPtr_s_Zero;

		// Token: 0x040010AF RID: 4271
		private static readonly IntPtr NativeFieldInfoPtr_s_One;

		// Token: 0x040010B0 RID: 4272
		private static readonly IntPtr NativeFieldInfoPtr_s_Up;

		// Token: 0x040010B1 RID: 4273
		private static readonly IntPtr NativeFieldInfoPtr_s_Down;

		// Token: 0x040010B2 RID: 4274
		private static readonly IntPtr NativeFieldInfoPtr_s_Left;

		// Token: 0x040010B3 RID: 4275
		private static readonly IntPtr NativeFieldInfoPtr_s_Right;

		// Token: 0x040010B4 RID: 4276
		private static readonly IntPtr NativeFieldInfoPtr_s_Forward;

		// Token: 0x040010B5 RID: 4277
		private static readonly IntPtr NativeFieldInfoPtr_s_Back;

		// Token: 0x040010B6 RID: 4278
		private static readonly IntPtr NativeMethodInfoPtr_get_x_Public_get_Int32_0;

		// Token: 0x040010B7 RID: 4279
		private static readonly IntPtr NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0;

		// Token: 0x040010B8 RID: 4280
		private static readonly IntPtr NativeMethodInfoPtr_get_y_Public_get_Int32_0;

		// Token: 0x040010B9 RID: 4281
		private static readonly IntPtr NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0;

		// Token: 0x040010BA RID: 4282
		private static readonly IntPtr NativeMethodInfoPtr_get_z_Public_get_Int32_0;

		// Token: 0x040010BB RID: 4283
		private static readonly IntPtr NativeMethodInfoPtr_set_z_Public_set_Void_Int32_0;

		// Token: 0x040010BC RID: 4284
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040010BD RID: 4285
		private static readonly IntPtr NativeMethodInfoPtr_Min_Public_Static_Vector3Int_Vector3Int_Vector3Int_0;

		// Token: 0x040010BE RID: 4286
		private static readonly IntPtr NativeMethodInfoPtr_Max_Public_Static_Vector3Int_Vector3Int_Vector3Int_0;

		// Token: 0x040010BF RID: 4287
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3_Vector3Int_0;

		// Token: 0x040010C0 RID: 4288
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_Vector3Int_Vector3Int_Vector3Int_0;

		// Token: 0x040010C1 RID: 4289
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_Vector3Int_Vector3Int_Vector3Int_0;

		// Token: 0x040010C2 RID: 4290
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_Vector3Int_Vector3Int_Int32_0;

		// Token: 0x040010C3 RID: 4291
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_Vector3Int_Vector3Int_Int32_0;

		// Token: 0x040010C4 RID: 4292
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector3Int_Vector3Int_0;

		// Token: 0x040010C5 RID: 4293
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector3Int_Vector3Int_0;

		// Token: 0x040010C6 RID: 4294
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040010C7 RID: 4295
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Vector3Int_0;

		// Token: 0x040010C8 RID: 4296
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040010C9 RID: 4297
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040010CA RID: 4298
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x040010CB RID: 4299
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x040010CC RID: 4300
		private static readonly IntPtr NativeMethodInfoPtr_get_zero_Public_Static_get_Vector3Int_0;

		// Token: 0x040010CD RID: 4301
		private static readonly IntPtr NativeMethodInfoPtr_get_one_Public_Static_get_Vector3Int_0;

		// Token: 0x040010CE RID: 4302
		[FieldOffset(0)]
		public int m_X;

		// Token: 0x040010CF RID: 4303
		[FieldOffset(4)]
		public int m_Y;

		// Token: 0x040010D0 RID: 4304
		[FieldOffset(8)]
		public int m_Z;
	}
}
