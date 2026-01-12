using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000134 RID: 308
	public static class Utils : Object
	{
		// Token: 0x06000BA3 RID: 2979 RVA: 0x0004A060 File Offset: 0x00048260
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 860833, RefRangeEnd = 860836, XrefRangeStart = 860829, XrefRangeEnd = 860833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstantExpression Constant(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0004A0BC File Offset: 0x000482BC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 860844, RefRangeEnd = 860849, XrefRangeStart = 860836, XrefRangeEnd = 860844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstantExpression Constant(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0004A118 File Offset: 0x00048318
		// Note: this type is marked as 'beforefieldinit'.
		static Utils()
		{
			Il2CppClassPointerStore<Utils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "Utils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utils>.NativeClassPtr);
			Utils.NativeFieldInfoPtr_BoxedFalse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedFalse");
			Utils.NativeFieldInfoPtr_BoxedTrue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedTrue");
			Utils.NativeFieldInfoPtr_BoxedIntM1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedIntM1");
			Utils.NativeFieldInfoPtr_BoxedInt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedInt0");
			Utils.NativeFieldInfoPtr_BoxedInt1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedInt1");
			Utils.NativeFieldInfoPtr_BoxedInt2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedInt2");
			Utils.NativeFieldInfoPtr_BoxedInt3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedInt3");
			Utils.NativeFieldInfoPtr_BoxedDefaultSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultSByte");
			Utils.NativeFieldInfoPtr_BoxedDefaultChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultChar");
			Utils.NativeFieldInfoPtr_BoxedDefaultInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultInt16");
			Utils.NativeFieldInfoPtr_BoxedDefaultInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultInt64");
			Utils.NativeFieldInfoPtr_BoxedDefaultByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultByte");
			Utils.NativeFieldInfoPtr_BoxedDefaultUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultUInt16");
			Utils.NativeFieldInfoPtr_BoxedDefaultUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultUInt32");
			Utils.NativeFieldInfoPtr_BoxedDefaultUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultUInt64");
			Utils.NativeFieldInfoPtr_BoxedDefaultSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultSingle");
			Utils.NativeFieldInfoPtr_BoxedDefaultDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultDouble");
			Utils.NativeFieldInfoPtr_BoxedDefaultDecimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultDecimal");
			Utils.NativeFieldInfoPtr_BoxedDefaultDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "BoxedDefaultDateTime");
			Utils.NativeFieldInfoPtr_s_true = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_true");
			Utils.NativeFieldInfoPtr_s_false = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_false");
			Utils.NativeFieldInfoPtr_s_m1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_m1");
			Utils.NativeFieldInfoPtr_s_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_0");
			Utils.NativeFieldInfoPtr_s_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_1");
			Utils.NativeFieldInfoPtr_s_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_2");
			Utils.NativeFieldInfoPtr_s_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "s_3");
			Utils.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "Empty");
			Utils.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "Null");
			Utils.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664884);
			Utils.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664885);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00002075 File Offset: 0x00000275
		public Utils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0004A3A0 File Offset: 0x000485A0
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0004A3CB File Offset: 0x000485CB
		public unsafe static Object BoxedFalse
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedFalse, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedFalse, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0004A3E0 File Offset: 0x000485E0
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0004A40B File Offset: 0x0004860B
		public unsafe static Object BoxedTrue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedTrue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedTrue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0004A420 File Offset: 0x00048620
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0004A44B File Offset: 0x0004864B
		public unsafe static Object BoxedIntM1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedIntM1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedIntM1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0004A460 File Offset: 0x00048660
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0004A48B File Offset: 0x0004868B
		public unsafe static Object BoxedInt0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedInt0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedInt0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0004A4A0 File Offset: 0x000486A0
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0004A4CB File Offset: 0x000486CB
		public unsafe static Object BoxedInt1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedInt1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedInt1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0004A4E0 File Offset: 0x000486E0
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x0004A50B File Offset: 0x0004870B
		public unsafe static Object BoxedInt2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedInt2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedInt2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0004A520 File Offset: 0x00048720
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0004A54B File Offset: 0x0004874B
		public unsafe static Object BoxedInt3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedInt3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedInt3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x0004A560 File Offset: 0x00048760
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x0004A58B File Offset: 0x0004878B
		public unsafe static Object BoxedDefaultSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0004A5A0 File Offset: 0x000487A0
		// (set) Token: 0x06000BB8 RID: 3000 RVA: 0x0004A5CB File Offset: 0x000487CB
		public unsafe static Object BoxedDefaultChar
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultChar, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultChar, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0004A5E0 File Offset: 0x000487E0
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x0004A60B File Offset: 0x0004880B
		public unsafe static Object BoxedDefaultInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x0004A620 File Offset: 0x00048820
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x0004A64B File Offset: 0x0004884B
		public unsafe static Object BoxedDefaultInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0004A660 File Offset: 0x00048860
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x0004A68B File Offset: 0x0004888B
		public unsafe static Object BoxedDefaultByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0004A6A0 File Offset: 0x000488A0
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0004A6CB File Offset: 0x000488CB
		public unsafe static Object BoxedDefaultUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0004A6E0 File Offset: 0x000488E0
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x0004A70B File Offset: 0x0004890B
		public unsafe static Object BoxedDefaultUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x0004A720 File Offset: 0x00048920
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x0004A74B File Offset: 0x0004894B
		public unsafe static Object BoxedDefaultUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x0004A760 File Offset: 0x00048960
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x0004A78B File Offset: 0x0004898B
		public unsafe static Object BoxedDefaultSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0004A7A0 File Offset: 0x000489A0
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x0004A7CB File Offset: 0x000489CB
		public unsafe static Object BoxedDefaultDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x0004A7E0 File Offset: 0x000489E0
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x0004A80B File Offset: 0x00048A0B
		public unsafe static Object BoxedDefaultDecimal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultDecimal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultDecimal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x0004A820 File Offset: 0x00048A20
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x0004A84B File Offset: 0x00048A4B
		public unsafe static Object BoxedDefaultDateTime
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_BoxedDefaultDateTime, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_BoxedDefaultDateTime, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x0004A860 File Offset: 0x00048A60
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x0004A88B File Offset: 0x00048A8B
		public unsafe static ConstantExpression s_true
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_true, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_true, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0004A8A0 File Offset: 0x00048AA0
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0004A8CB File Offset: 0x00048ACB
		public unsafe static ConstantExpression s_false
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_false, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_false, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0004A8E0 File Offset: 0x00048AE0
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0004A90B File Offset: 0x00048B0B
		public unsafe static ConstantExpression s_m1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_m1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_m1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x0004A920 File Offset: 0x00048B20
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x0004A94B File Offset: 0x00048B4B
		public unsafe static ConstantExpression s_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x0004A960 File Offset: 0x00048B60
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x0004A98B File Offset: 0x00048B8B
		public unsafe static ConstantExpression s_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0004A9A0 File Offset: 0x00048BA0
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x0004A9CB File Offset: 0x00048BCB
		public unsafe static ConstantExpression s_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0004A9E0 File Offset: 0x00048BE0
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x0004AA0B File Offset: 0x00048C0B
		public unsafe static ConstantExpression s_3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_s_3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_s_3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0004AA20 File Offset: 0x00048C20
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x0004AA4B File Offset: 0x00048C4B
		public unsafe static DefaultExpression Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0004AA60 File Offset: 0x00048C60
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x0004AA8B File Offset: 0x00048C8B
		public unsafe static ConstantExpression Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_Null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeFieldInfoPtr_BoxedFalse;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeFieldInfoPtr_BoxedTrue;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeFieldInfoPtr_BoxedIntM1;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeFieldInfoPtr_BoxedInt0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeFieldInfoPtr_BoxedInt1;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeFieldInfoPtr_BoxedInt2;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeFieldInfoPtr_BoxedInt3;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultSByte;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultChar;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultInt16;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultInt64;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultByte;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultUInt16;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultUInt32;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultUInt64;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultSingle;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultDouble;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultDecimal;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeFieldInfoPtr_BoxedDefaultDateTime;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeFieldInfoPtr_s_true;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeFieldInfoPtr_s_false;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeFieldInfoPtr_s_m1;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeFieldInfoPtr_s_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeFieldInfoPtr_s_1;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeFieldInfoPtr_s_2;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeFieldInfoPtr_s_3;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Boolean_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Int32_0;
	}
}
