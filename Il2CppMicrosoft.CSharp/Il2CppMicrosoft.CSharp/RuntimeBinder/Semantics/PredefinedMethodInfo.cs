using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000077 RID: 119
	public sealed class PredefinedMethodInfo : Object
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x00023180 File Offset: 0x00021380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971888, XrefRangeEnd = 971890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredefinedMethodInfo(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique method, PredefinedType type, PredefinedName name, MethodCallingConventionEnum callingConvention, EnumPrivateSealedvaAC8vACACACACACACUnique access, int cTypeVars, Il2CppStructArray<int> signature)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref method;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref callingConvention;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cTypeVars;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMethodInfo.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_PredefinedType_PredefinedName_MethodCallingConventionEnum_EnumPrivateSealedvaAC8vACACACACACACUnique_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00023254 File Offset: 0x00021454
		// Note: this type is marked as 'beforefieldinit'.
		static PredefinedMethodInfo()
		{
			Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PredefinedMethodInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr);
			PredefinedMethodInfo.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "method");
			PredefinedMethodInfo.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "type");
			PredefinedMethodInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "name");
			PredefinedMethodInfo.NativeFieldInfoPtr_callingConvention = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "callingConvention");
			PredefinedMethodInfo.NativeFieldInfoPtr_access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "access");
			PredefinedMethodInfo.NativeFieldInfoPtr_cTypeVars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "cTypeVars");
			PredefinedMethodInfo.NativeFieldInfoPtr_signature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, "signature");
			PredefinedMethodInfo.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_PredefinedType_PredefinedName_MethodCallingConventionEnum_EnumPrivateSealedvaAC8vACACACACACACUnique_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMethodInfo>.NativeClassPtr, 100664074);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000020F4 File Offset: 0x000002F4
		public PredefinedMethodInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00023324 File Offset: 0x00021524
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0002334C File Offset: 0x0002154C
		public unsafe EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_method);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_method)) = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00023370 File Offset: 0x00021570
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00023398 File Offset: 0x00021598
		public unsafe PredefinedType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x000233BC File Offset: 0x000215BC
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x000233E4 File Offset: 0x000215E4
		public unsafe PredefinedName name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_name);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_name)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00023408 File Offset: 0x00021608
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x00023430 File Offset: 0x00021630
		public unsafe MethodCallingConventionEnum callingConvention
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_callingConvention);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_callingConvention)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x00023454 File Offset: 0x00021654
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x0002347C File Offset: 0x0002167C
		public unsafe EnumPrivateSealedvaAC8vACACACACACACUnique access
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_access);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_access)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x000234A0 File Offset: 0x000216A0
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x000234C8 File Offset: 0x000216C8
		public unsafe int cTypeVars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_cTypeVars);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_cTypeVars)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x000234EC File Offset: 0x000216EC
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00023520 File Offset: 0x00021720
		public unsafe Il2CppStructArray<int> signature
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_signature);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedMethodInfo.NativeFieldInfoPtr_signature), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeFieldInfoPtr_method;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeFieldInfoPtr_callingConvention;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeFieldInfoPtr_access;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeFieldInfoPtr_cTypeVars;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeFieldInfoPtr_signature;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_PredefinedType_PredefinedName_MethodCallingConventionEnum_EnumPrivateSealedvaAC8vACACACACACACUnique_Int32_Il2CppStructArray_1_Int32_0;
	}
}
