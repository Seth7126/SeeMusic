using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000069 RID: 105
	public sealed class Function : Object
	{
		// Token: 0x0600092E RID: 2350 RVA: 0x00036D1C File Offset: 0x00034F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 694952, XrefRangeEnd = 694975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Function(string name, FunctionId id, Type result, bool IsValidateArguments, bool IsVariantArgumentList, int argumentCount, Type a1, Type a2, Type a3)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Function>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref IsValidateArguments;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref IsVariantArgumentList;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a1);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a2);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Function.NativeMethodInfoPtr__ctor_Internal_Void_String_FunctionId_Type_Boolean_Boolean_Int32_Type_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00036E2C File Offset: 0x0003502C
		// Note: this type is marked as 'beforefieldinit'.
		static Function()
		{
			Il2CppClassPointerStore<Function>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "Function");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Function>.NativeClassPtr);
			Function.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_name");
			Function.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_id");
			Function.NativeFieldInfoPtr__result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_result");
			Function.NativeFieldInfoPtr__isValidateArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_isValidateArguments");
			Function.NativeFieldInfoPtr__isVariantArgumentList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_isVariantArgumentList");
			Function.NativeFieldInfoPtr__argumentCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_argumentCount");
			Function.NativeFieldInfoPtr__parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_parameters");
			Function.NativeFieldInfoPtr_s_functionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "s_functionName");
			Function.NativeMethodInfoPtr__ctor_Internal_Void_String_FunctionId_Type_Boolean_Boolean_Int32_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100664756);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000022B0 File Offset: 0x000004B0
		public Function(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00036F10 File Offset: 0x00035110
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x00036F39 File Offset: 0x00035139
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00036F60 File Offset: 0x00035160
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x00036F88 File Offset: 0x00035188
		public unsafe FunctionId _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__id)) = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00036FAC File Offset: 0x000351AC
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00036FE0 File Offset: 0x000351E0
		public unsafe Type _result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__result);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__result), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00037008 File Offset: 0x00035208
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x00037030 File Offset: 0x00035230
		public unsafe bool _isValidateArguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__isValidateArguments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__isValidateArguments)) = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00037054 File Offset: 0x00035254
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x0003707C File Offset: 0x0003527C
		public unsafe bool _isVariantArgumentList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__isVariantArgumentList);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__isVariantArgumentList)) = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x000370A0 File Offset: 0x000352A0
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x000370C8 File Offset: 0x000352C8
		public unsafe int _argumentCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__argumentCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__argumentCount)) = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x000370EC File Offset: 0x000352EC
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x00037120 File Offset: 0x00035320
		public unsafe Il2CppReferenceArray<Type> _parameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__parameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00037148 File Offset: 0x00035348
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x00037173 File Offset: 0x00035373
		public unsafe static Il2CppStringArray s_functionName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Function.NativeFieldInfoPtr_s_functionName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Function.NativeFieldInfoPtr_s_functionName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeFieldInfoPtr__result;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeFieldInfoPtr__isValidateArguments;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeFieldInfoPtr__isVariantArgumentList;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeFieldInfoPtr__argumentCount;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeFieldInfoPtr__parameters;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeFieldInfoPtr_s_functionName;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_FunctionId_Type_Boolean_Boolean_Int32_Type_Type_Type_0;
	}
}
