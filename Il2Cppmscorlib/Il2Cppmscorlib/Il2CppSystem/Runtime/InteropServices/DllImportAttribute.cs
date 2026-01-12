using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200053D RID: 1341
	public sealed class DllImportAttribute : Attribute
	{
		// Token: 0x060041A6 RID: 16806 RVA: 0x00164200 File Offset: 0x00162400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1334262, RefRangeEnd = 1334263, XrefRangeStart = 1334250, XrefRangeEnd = 1334262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Attribute GetCustomAttribute(RuntimeMethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DllImportAttribute.NativeMethodInfoPtr_GetCustomAttribute_Internal_Static_Attribute_RuntimeMethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
			}
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x00164260 File Offset: 0x00162460
		[CallerCount(0)]
		public unsafe static bool IsDefined(RuntimeMethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DllImportAttribute.NativeMethodInfoPtr_IsDefined_Internal_Static_Boolean_RuntimeMethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x001642B8 File Offset: 0x001624B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334263, XrefRangeEnd = 1334266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DllImportAttribute(string dllName, string entryPoint, CharSet charSet, bool exactSpelling, bool setLastError, bool preserveSig, CallingConvention callingConvention, bool bestFitMapping, bool throwOnUnmappableChar)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dllName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(entryPoint);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charSet;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exactSpelling;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setLastError;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveSig;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref callingConvention;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bestFitMapping;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnUnmappableChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DllImportAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_String_CharSet_Boolean_Boolean_Boolean_CallingConvention_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x001643B8 File Offset: 0x001625B8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DllImportAttribute(string dllName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dllName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DllImportAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x060041AA RID: 16810 RVA: 0x0016441C File Offset: 0x0016261C
		public unsafe string Value
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DllImportAttribute.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x00164468 File Offset: 0x00162668
		// Note: this type is marked as 'beforefieldinit'.
		static DllImportAttribute()
		{
			Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "DllImportAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr);
			DllImportAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "_val");
			DllImportAttribute.NativeFieldInfoPtr_EntryPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "EntryPoint");
			DllImportAttribute.NativeFieldInfoPtr_CharSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "CharSet");
			DllImportAttribute.NativeFieldInfoPtr_SetLastError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "SetLastError");
			DllImportAttribute.NativeFieldInfoPtr_ExactSpelling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "ExactSpelling");
			DllImportAttribute.NativeFieldInfoPtr_PreserveSig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "PreserveSig");
			DllImportAttribute.NativeFieldInfoPtr_CallingConvention = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "CallingConvention");
			DllImportAttribute.NativeFieldInfoPtr_BestFitMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "BestFitMapping");
			DllImportAttribute.NativeFieldInfoPtr_ThrowOnUnmappableChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, "ThrowOnUnmappableChar");
			DllImportAttribute.NativeMethodInfoPtr_GetCustomAttribute_Internal_Static_Attribute_RuntimeMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, 100672044);
			DllImportAttribute.NativeMethodInfoPtr_IsDefined_Internal_Static_Boolean_RuntimeMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, 100672045);
			DllImportAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_String_CharSet_Boolean_Boolean_Boolean_CallingConvention_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, 100672046);
			DllImportAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, 100672047);
			DllImportAttribute.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DllImportAttribute>.NativeClassPtr, 100672048);
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DllImportAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x060041AD RID: 16813 RVA: 0x001645B0 File Offset: 0x001627B0
		// (set) Token: 0x060041AE RID: 16814 RVA: 0x001645D9 File Offset: 0x001627D9
		public unsafe string _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr__val);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr__val), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x060041AF RID: 16815 RVA: 0x00164600 File Offset: 0x00162800
		// (set) Token: 0x060041B0 RID: 16816 RVA: 0x00164629 File Offset: 0x00162829
		public unsafe string EntryPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_EntryPoint);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_EntryPoint), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x00164650 File Offset: 0x00162850
		// (set) Token: 0x060041B2 RID: 16818 RVA: 0x00164678 File Offset: 0x00162878
		public unsafe CharSet CharSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_CharSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_CharSet)) = value;
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x060041B3 RID: 16819 RVA: 0x0016469C File Offset: 0x0016289C
		// (set) Token: 0x060041B4 RID: 16820 RVA: 0x001646C4 File Offset: 0x001628C4
		public unsafe bool SetLastError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_SetLastError);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_SetLastError)) = value;
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x060041B5 RID: 16821 RVA: 0x001646E8 File Offset: 0x001628E8
		// (set) Token: 0x060041B6 RID: 16822 RVA: 0x00164710 File Offset: 0x00162910
		public unsafe bool ExactSpelling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_ExactSpelling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_ExactSpelling)) = value;
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x060041B7 RID: 16823 RVA: 0x00164734 File Offset: 0x00162934
		// (set) Token: 0x060041B8 RID: 16824 RVA: 0x0016475C File Offset: 0x0016295C
		public unsafe bool PreserveSig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_PreserveSig);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_PreserveSig)) = value;
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x00164780 File Offset: 0x00162980
		// (set) Token: 0x060041BA RID: 16826 RVA: 0x001647A8 File Offset: 0x001629A8
		public unsafe CallingConvention CallingConvention
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_CallingConvention);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_CallingConvention)) = value;
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x001647CC File Offset: 0x001629CC
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x001647F4 File Offset: 0x001629F4
		public unsafe bool BestFitMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_BestFitMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_BestFitMapping)) = value;
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x00164818 File Offset: 0x00162A18
		// (set) Token: 0x060041BE RID: 16830 RVA: 0x00164840 File Offset: 0x00162A40
		public unsafe bool ThrowOnUnmappableChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_ThrowOnUnmappableChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DllImportAttribute.NativeFieldInfoPtr_ThrowOnUnmappableChar)) = value;
			}
		}

		// Token: 0x0400373D RID: 14141
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x0400373E RID: 14142
		private static readonly IntPtr NativeFieldInfoPtr_EntryPoint;

		// Token: 0x0400373F RID: 14143
		private static readonly IntPtr NativeFieldInfoPtr_CharSet;

		// Token: 0x04003740 RID: 14144
		private static readonly IntPtr NativeFieldInfoPtr_SetLastError;

		// Token: 0x04003741 RID: 14145
		private static readonly IntPtr NativeFieldInfoPtr_ExactSpelling;

		// Token: 0x04003742 RID: 14146
		private static readonly IntPtr NativeFieldInfoPtr_PreserveSig;

		// Token: 0x04003743 RID: 14147
		private static readonly IntPtr NativeFieldInfoPtr_CallingConvention;

		// Token: 0x04003744 RID: 14148
		private static readonly IntPtr NativeFieldInfoPtr_BestFitMapping;

		// Token: 0x04003745 RID: 14149
		private static readonly IntPtr NativeFieldInfoPtr_ThrowOnUnmappableChar;

		// Token: 0x04003746 RID: 14150
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Internal_Static_Attribute_RuntimeMethodInfo_0;

		// Token: 0x04003747 RID: 14151
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Internal_Static_Boolean_RuntimeMethodInfo_0;

		// Token: 0x04003748 RID: 14152
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_CharSet_Boolean_Boolean_Boolean_CallingConvention_Boolean_Boolean_0;

		// Token: 0x04003749 RID: 14153
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400374A RID: 14154
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;
	}
}
