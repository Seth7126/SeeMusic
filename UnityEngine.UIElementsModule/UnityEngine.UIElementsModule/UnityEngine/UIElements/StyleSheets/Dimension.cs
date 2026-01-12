using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000358 RID: 856
	[Serializable]
	[StructLayout(2)]
	public struct Dimension
	{
		// Token: 0x06002E7E RID: 11902 RVA: 0x000D9AB4 File Offset: 0x000D7CB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 674704, RefRangeEnd = 674706, XrefRangeStart = 674704, XrefRangeEnd = 674704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dimension(float value, Dimension.Unit unit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr__ctor_Public_Void_Single_Unit_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000D9B0C File Offset: 0x000D7D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674706, XrefRangeEnd = 674707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Length ToLength()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_ToLength_Public_Length_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x000D9B50 File Offset: 0x000D7D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674707, XrefRangeEnd = 674708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeValue ToTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_ToTime_Public_TimeValue_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x000D9B94 File Offset: 0x000D7D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674708, XrefRangeEnd = 674709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Angle ToAngle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_ToAngle_Public_Angle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x000D9BD8 File Offset: 0x000D7DD8
		[CallerCount(0)]
		public unsafe static bool operator ==(Dimension lhs, Dimension rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Dimension_Dimension_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000D9C40 File Offset: 0x000D7E40
		[CallerCount(0)]
		public unsafe bool Equals(Dimension other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Dimension_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000D9C94 File Offset: 0x000D7E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674709, XrefRangeEnd = 674712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x000D9CEC File Offset: 0x000D7EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674712, XrefRangeEnd = 674714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x000D9D30 File Offset: 0x000D7F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674714, XrefRangeEnd = 674746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dimension.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000D9D6C File Offset: 0x000D7F6C
		// Note: this type is marked as 'beforefieldinit'.
		static Dimension()
		{
			Il2CppClassPointerStore<Dimension>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "Dimension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Dimension>.NativeClassPtr);
			Dimension.NativeFieldInfoPtr_unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dimension>.NativeClassPtr, "unit");
			Dimension.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dimension>.NativeClassPtr, "value");
			Dimension.NativeMethodInfoPtr__ctor_Public_Void_Single_Unit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668526);
			Dimension.NativeMethodInfoPtr_ToLength_Public_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668527);
			Dimension.NativeMethodInfoPtr_ToTime_Public_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668528);
			Dimension.NativeMethodInfoPtr_ToAngle_Public_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668529);
			Dimension.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Dimension_Dimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668530);
			Dimension.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Dimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668531);
			Dimension.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668532);
			Dimension.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668533);
			Dimension.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dimension>.NativeClassPtr, 100668534);
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x000D9E78 File Offset: 0x000D8078
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Dimension>.NativeClassPtr, ref this));
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x000D9E8C File Offset: 0x000D808C
		public static bool operator !=(Dimension lhs, Dimension rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040020E4 RID: 8420
		private static readonly IntPtr NativeFieldInfoPtr_unit;

		// Token: 0x040020E5 RID: 8421
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x040020E6 RID: 8422
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Unit_0;

		// Token: 0x040020E7 RID: 8423
		private static readonly IntPtr NativeMethodInfoPtr_ToLength_Public_Length_0;

		// Token: 0x040020E8 RID: 8424
		private static readonly IntPtr NativeMethodInfoPtr_ToTime_Public_TimeValue_0;

		// Token: 0x040020E9 RID: 8425
		private static readonly IntPtr NativeMethodInfoPtr_ToAngle_Public_Angle_0;

		// Token: 0x040020EA RID: 8426
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Dimension_Dimension_0;

		// Token: 0x040020EB RID: 8427
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Dimension_0;

		// Token: 0x040020EC RID: 8428
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040020ED RID: 8429
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040020EE RID: 8430
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040020EF RID: 8431
		[FieldOffset(0)]
		public Dimension.Unit unit;

		// Token: 0x040020F0 RID: 8432
		[FieldOffset(4)]
		public float value;

		// Token: 0x02000359 RID: 857
		public enum Unit
		{
			// Token: 0x040020F2 RID: 8434
			Unitless,
			// Token: 0x040020F3 RID: 8435
			Pixel,
			// Token: 0x040020F4 RID: 8436
			Percent,
			// Token: 0x040020F5 RID: 8437
			Second,
			// Token: 0x040020F6 RID: 8438
			Millisecond,
			// Token: 0x040020F7 RID: 8439
			Degree,
			// Token: 0x040020F8 RID: 8440
			Gradian,
			// Token: 0x040020F9 RID: 8441
			Radian,
			// Token: 0x040020FA RID: 8442
			Turn
		}
	}
}
