using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000137 RID: 311
	public sealed class ParamsArray : ValueType
	{
		// Token: 0x06000FB3 RID: 4019 RVA: 0x0005F1BC File Offset: 0x0005D3BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1241257, RefRangeEnd = 1241261, XrefRangeStart = 1241249, XrefRangeEnd = 1241257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParamsArray(Object arg0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0005F224 File Offset: 0x0005D424
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1241269, RefRangeEnd = 1241272, XrefRangeStart = 1241261, XrefRangeEnd = 1241269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParamsArray(Object arg0, Object arg1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0005F2A4 File Offset: 0x0005D4A4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1241280, RefRangeEnd = 1241285, XrefRangeStart = 1241272, XrefRangeEnd = 1241280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParamsArray(Object arg0, Object arg1, Object arg2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0005F33C File Offset: 0x0005D53C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1241294, RefRangeEnd = 1241297, XrefRangeStart = 1241285, XrefRangeEnd = 1241294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParamsArray(Il2CppReferenceArray<Object> args)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0005F3A4 File Offset: 0x0005D5A4
		public unsafe int Length
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 43162, RefRangeEnd = 43173, XrefRangeStart = 43162, XrefRangeEnd = 43173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700029A RID: 666
		public unsafe Object this[int index]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1241298, RefRangeEnd = 1241299, XrefRangeStart = 1241297, XrefRangeEnd = 1241298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0005F46C File Offset: 0x0005D66C
		[CallerCount(0)]
		public unsafe Object GetAtSlow(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamsArray.NativeMethodInfoPtr_GetAtSlow_Private_Object_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0005F4DC File Offset: 0x0005D6DC
		// Note: this type is marked as 'beforefieldinit'.
		static ParamsArray()
		{
			Il2CppClassPointerStore<ParamsArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ParamsArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr);
			ParamsArray.NativeFieldInfoPtr_s_oneArgArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "s_oneArgArray");
			ParamsArray.NativeFieldInfoPtr_s_twoArgArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "s_twoArgArray");
			ParamsArray.NativeFieldInfoPtr_s_threeArgArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "s_threeArgArray");
			ParamsArray.NativeFieldInfoPtr__arg0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "_arg0");
			ParamsArray.NativeFieldInfoPtr__arg1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "_arg1");
			ParamsArray.NativeFieldInfoPtr__arg2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "_arg2");
			ParamsArray.NativeFieldInfoPtr__args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, "_args");
			ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665724);
			ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665725);
			ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665726);
			ParamsArray.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665727);
			ParamsArray.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665728);
			ParamsArray.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665729);
			ParamsArray.NativeMethodInfoPtr_GetAtSlow_Private_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr, 100665730);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ParamsArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0005F624 File Offset: 0x0005D824
		public ParamsArray()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParamsArray>.NativeClassPtr))
		{
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0005F638 File Offset: 0x0005D838
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0005F663 File Offset: 0x0005D863
		public unsafe static Il2CppReferenceArray<Object> s_oneArgArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParamsArray.NativeFieldInfoPtr_s_oneArgArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParamsArray.NativeFieldInfoPtr_s_oneArgArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0005F678 File Offset: 0x0005D878
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x0005F6A3 File Offset: 0x0005D8A3
		public unsafe static Il2CppReferenceArray<Object> s_twoArgArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParamsArray.NativeFieldInfoPtr_s_twoArgArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParamsArray.NativeFieldInfoPtr_s_twoArgArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0005F6B8 File Offset: 0x0005D8B8
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0005F6E3 File Offset: 0x0005D8E3
		public unsafe static Il2CppReferenceArray<Object> s_threeArgArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParamsArray.NativeFieldInfoPtr_s_threeArgArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParamsArray.NativeFieldInfoPtr_s_threeArgArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0005F6F8 File Offset: 0x0005D8F8
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0005F72C File Offset: 0x0005D92C
		public unsafe Object _arg0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__arg0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__arg0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0005F754 File Offset: 0x0005D954
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0005F788 File Offset: 0x0005D988
		public unsafe Object _arg1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__arg1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__arg1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0005F7B0 File Offset: 0x0005D9B0
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
		public unsafe Object _arg2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__arg2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__arg2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0005F80C File Offset: 0x0005DA0C
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x0005F840 File Offset: 0x0005DA40
		public unsafe Il2CppReferenceArray<Object> _args
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__args);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParamsArray.NativeFieldInfoPtr__args), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeFieldInfoPtr_s_oneArgArray;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeFieldInfoPtr_s_twoArgArray;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeFieldInfoPtr_s_threeArgArray;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeFieldInfoPtr__arg0;

		// Token: 0x04000E7D RID: 3709
		private static readonly IntPtr NativeFieldInfoPtr__arg1;

		// Token: 0x04000E7E RID: 3710
		private static readonly IntPtr NativeFieldInfoPtr__arg2;

		// Token: 0x04000E7F RID: 3711
		private static readonly IntPtr NativeFieldInfoPtr__args;

		// Token: 0x04000E80 RID: 3712
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

		// Token: 0x04000E81 RID: 3713
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0;

		// Token: 0x04000E82 RID: 3714
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Object_Object_0;

		// Token: 0x04000E83 RID: 3715
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000E84 RID: 3716
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04000E85 RID: 3717
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0;

		// Token: 0x04000E86 RID: 3718
		private static readonly IntPtr NativeMethodInfoPtr_GetAtSlow_Private_Object_Int32_0;
	}
}
