using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Yoga
{
	// Token: 0x0200003C RID: 60
	[StructLayout(2)]
	public struct YogaValue
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00007C48 File Offset: 0x00005E48
		public unsafe YogaUnit Unit
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 660796, RefRangeEnd = 660851, XrefRangeStart = 660796, XrefRangeEnd = 660851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_get_Unit_Public_get_YogaUnit_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00007C8C File Offset: 0x00005E8C
		public unsafe float Value
		{
			[CallerCount(423)]
			[CachedScanResults(RefRangeStart = 749476, RefRangeEnd = 749899, XrefRangeStart = 749476, XrefRangeEnd = 749899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_get_Value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00007CD0 File Offset: 0x00005ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161886, RefRangeEnd = 1161888, XrefRangeStart = 1161883, XrefRangeEnd = 1161886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static YogaValue Point(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_Point_Public_Static_YogaValue_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00007D24 File Offset: 0x00005F24
		[CallerCount(0)]
		public unsafe bool Equals(YogaValue other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_Equals_Public_Boolean_YogaValue_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00007D78 File Offset: 0x00005F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161888, XrefRangeEnd = 1161892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00007DD0 File Offset: 0x00005FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161892, XrefRangeEnd = 1161893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007E14 File Offset: 0x00006014
		[CallerCount(0)]
		public unsafe static YogaValue Auto()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_Auto_Public_Static_YogaValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00007E58 File Offset: 0x00006058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161896, RefRangeEnd = 1161897, XrefRangeStart = 1161893, XrefRangeEnd = 1161896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static YogaValue Percent(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_Percent_Public_Static_YogaValue_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007EAC File Offset: 0x000060AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161886, RefRangeEnd = 1161888, XrefRangeStart = 1161886, XrefRangeEnd = 1161888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator YogaValue(float pointValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaValue.NativeMethodInfoPtr_op_Implicit_Public_Static_YogaValue_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00007F00 File Offset: 0x00006100
		// Note: this type is marked as 'beforefieldinit'.
		static YogaValue()
		{
			Il2CppClassPointerStore<YogaValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.Yoga", "YogaValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<YogaValue>.NativeClassPtr);
			YogaValue.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, "value");
			YogaValue.NativeFieldInfoPtr_unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, "unit");
			YogaValue.NativeMethodInfoPtr_get_Unit_Public_get_YogaUnit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663460);
			YogaValue.NativeMethodInfoPtr_get_Value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663461);
			YogaValue.NativeMethodInfoPtr_Point_Public_Static_YogaValue_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663462);
			YogaValue.NativeMethodInfoPtr_Equals_Public_Boolean_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663463);
			YogaValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663464);
			YogaValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663465);
			YogaValue.NativeMethodInfoPtr_Auto_Public_Static_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663466);
			YogaValue.NativeMethodInfoPtr_Percent_Public_Static_YogaValue_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663467);
			YogaValue.NativeMethodInfoPtr_op_Implicit_Public_Static_YogaValue_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, 100663468);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000800C File Offset: 0x0000620C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<YogaValue>.NativeClassPtr, ref this));
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008020 File Offset: 0x00006220
		public static YogaValue Undefined()
		{
			return new YogaValue
			{
				value = float.NaN,
				unit = YogaUnit.Undefined
			};
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00008050 File Offset: 0x00006250
		public static YogaValue MarshalValue(YogaValue value)
		{
			return value;
		}

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeFieldInfoPtr_unit;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_get_Unit_Public_get_YogaUnit_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Single_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_Point_Public_Static_YogaValue_Single_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_YogaValue_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_Auto_Public_Static_YogaValue_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_Percent_Public_Static_YogaValue_Single_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_YogaValue_Single_0;

		// Token: 0x0400011C RID: 284
		[FieldOffset(0)]
		public float value;

		// Token: 0x0400011D RID: 285
		[FieldOffset(4)]
		public YogaUnit unit;
	}
}
