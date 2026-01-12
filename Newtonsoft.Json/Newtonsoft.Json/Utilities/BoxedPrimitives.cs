using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000046 RID: 70
	public static class BoxedPrimitives : Object
	{
		// Token: 0x060003CF RID: 975 RVA: 0x000162F4 File Offset: 0x000144F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 881967, RefRangeEnd = 881970, XrefRangeStart = 881963, XrefRangeEnd = 881967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Get(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00016350 File Offset: 0x00014550
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 881975, RefRangeEnd = 881978, XrefRangeStart = 881970, XrefRangeEnd = 881975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Get(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000163AC File Offset: 0x000145AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 881983, RefRangeEnd = 881988, XrefRangeStart = 881978, XrefRangeEnd = 881983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Get(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00016408 File Offset: 0x00014608
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 881997, RefRangeEnd = 882003, XrefRangeStart = 881988, XrefRangeEnd = 881997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Get(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00016464 File Offset: 0x00014664
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 882008, RefRangeEnd = 882012, XrefRangeStart = 882003, XrefRangeEnd = 882008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Get(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000164C0 File Offset: 0x000146C0
		// Note: this type is marked as 'beforefieldinit'.
		static BoxedPrimitives()
		{
			Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "BoxedPrimitives");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr);
			BoxedPrimitives.NativeFieldInfoPtr_BooleanTrue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "BooleanTrue");
			BoxedPrimitives.NativeFieldInfoPtr_BooleanFalse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "BooleanFalse");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_M1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_M1");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_0");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_1");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_2");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_3");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_4");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_5");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_6");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_7");
			BoxedPrimitives.NativeFieldInfoPtr_Int32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int32_8");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_M1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_M1");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_0");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_1");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_2");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_3");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_4");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_5");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_6");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_7");
			BoxedPrimitives.NativeFieldInfoPtr_Int64_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "Int64_8");
			BoxedPrimitives.NativeFieldInfoPtr_DecimalZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "DecimalZero");
			BoxedPrimitives.NativeFieldInfoPtr_DoubleNaN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "DoubleNaN");
			BoxedPrimitives.NativeFieldInfoPtr_DoublePositiveInfinity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "DoublePositiveInfinity");
			BoxedPrimitives.NativeFieldInfoPtr_DoubleNegativeInfinity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "DoubleNegativeInfinity");
			BoxedPrimitives.NativeFieldInfoPtr_DoubleZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, "DoubleZero");
			BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, 100663814);
			BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, 100663815);
			BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, 100663816);
			BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, 100663817);
			BoxedPrimitives.NativeMethodInfoPtr_Get_Internal_Static_Object_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxedPrimitives>.NativeClassPtr, 100663818);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00002B3B File Offset: 0x00000D3B
		public BoxedPrimitives(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00016770 File Offset: 0x00014970
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0001679B File Offset: 0x0001499B
		public unsafe static Object BooleanTrue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_BooleanTrue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_BooleanTrue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000167B0 File Offset: 0x000149B0
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x000167DB File Offset: 0x000149DB
		public unsafe static Object BooleanFalse
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_BooleanFalse, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_BooleanFalse, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000167F0 File Offset: 0x000149F0
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0001681B File Offset: 0x00014A1B
		public unsafe static Object Int32_M1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_M1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_M1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00016830 File Offset: 0x00014A30
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0001685B File Offset: 0x00014A5B
		public unsafe static Object Int32_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00016870 File Offset: 0x00014A70
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0001689B File Offset: 0x00014A9B
		public unsafe static Object Int32_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000168B0 File Offset: 0x00014AB0
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x000168DB File Offset: 0x00014ADB
		public unsafe static Object Int32_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x000168F0 File Offset: 0x00014AF0
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0001691B File Offset: 0x00014B1B
		public unsafe static Object Int32_3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00016930 File Offset: 0x00014B30
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0001695B File Offset: 0x00014B5B
		public unsafe static Object Int32_4
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_4, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_4, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00016970 File Offset: 0x00014B70
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0001699B File Offset: 0x00014B9B
		public unsafe static Object Int32_5
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_5, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_5, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000169B0 File Offset: 0x00014BB0
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000169DB File Offset: 0x00014BDB
		public unsafe static Object Int32_6
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_6, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_6, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000169F0 File Offset: 0x00014BF0
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00016A1B File Offset: 0x00014C1B
		public unsafe static Object Int32_7
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_7, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_7, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00016A30 File Offset: 0x00014C30
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00016A5B File Offset: 0x00014C5B
		public unsafe static Object Int32_8
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_8, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int32_8, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00016A70 File Offset: 0x00014C70
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00016A9B File Offset: 0x00014C9B
		public unsafe static Object Int64_M1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_M1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_M1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00016AB0 File Offset: 0x00014CB0
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00016ADB File Offset: 0x00014CDB
		public unsafe static Object Int64_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00016AF0 File Offset: 0x00014CF0
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00016B1B File Offset: 0x00014D1B
		public unsafe static Object Int64_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00016B30 File Offset: 0x00014D30
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00016B5B File Offset: 0x00014D5B
		public unsafe static Object Int64_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00016B70 File Offset: 0x00014D70
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00016B9B File Offset: 0x00014D9B
		public unsafe static Object Int64_3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00016BB0 File Offset: 0x00014DB0
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00016BDB File Offset: 0x00014DDB
		public unsafe static Object Int64_4
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_4, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_4, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00016BF0 File Offset: 0x00014DF0
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00016C1B File Offset: 0x00014E1B
		public unsafe static Object Int64_5
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_5, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_5, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00016C30 File Offset: 0x00014E30
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00016C5B File Offset: 0x00014E5B
		public unsafe static Object Int64_6
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_6, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_6, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00016C70 File Offset: 0x00014E70
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00016C9B File Offset: 0x00014E9B
		public unsafe static Object Int64_7
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_7, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_7, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00016CB0 File Offset: 0x00014EB0
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00016CDB File Offset: 0x00014EDB
		public unsafe static Object Int64_8
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_8, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_Int64_8, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00016CF0 File Offset: 0x00014EF0
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00016D1B File Offset: 0x00014F1B
		public unsafe static Object DecimalZero
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_DecimalZero, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_DecimalZero, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00016D30 File Offset: 0x00014F30
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00016D5B File Offset: 0x00014F5B
		public unsafe static Object DoubleNaN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_DoubleNaN, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_DoubleNaN, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00016D70 File Offset: 0x00014F70
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x00016D9B File Offset: 0x00014F9B
		public unsafe static Object DoublePositiveInfinity
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_DoublePositiveInfinity, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_DoublePositiveInfinity, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00016DB0 File Offset: 0x00014FB0
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00016DDB File Offset: 0x00014FDB
		public unsafe static Object DoubleNegativeInfinity
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_DoubleNegativeInfinity, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_DoubleNegativeInfinity, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00016DF0 File Offset: 0x00014FF0
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00016E1B File Offset: 0x0001501B
		public unsafe static Object DoubleZero
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BoxedPrimitives.NativeFieldInfoPtr_DoubleZero, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BoxedPrimitives.NativeFieldInfoPtr_DoubleZero, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr_BooleanTrue;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr_BooleanFalse;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr_Int32_M1;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr_Int32_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr_Int32_1;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeFieldInfoPtr_Int32_2;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr_Int32_3;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr_Int32_4;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeFieldInfoPtr_Int32_5;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr_Int32_6;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeFieldInfoPtr_Int32_7;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeFieldInfoPtr_Int32_8;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeFieldInfoPtr_Int64_M1;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeFieldInfoPtr_Int64_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeFieldInfoPtr_Int64_1;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr_Int64_2;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_Int64_3;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr_Int64_4;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr_Int64_5;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr_Int64_6;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr_Int64_7;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr_Int64_8;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr_DecimalZero;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr_DoubleNaN;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr_DoublePositiveInfinity;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeFieldInfoPtr_DoubleNegativeInfinity;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeFieldInfoPtr_DoubleZero;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_Object_Boolean_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_Object_Int32_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_Object_Int64_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_Object_Decimal_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_Object_Double_0;
	}
}
