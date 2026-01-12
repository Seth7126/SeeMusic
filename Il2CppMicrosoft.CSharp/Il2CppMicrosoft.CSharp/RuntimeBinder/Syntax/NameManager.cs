using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax
{
	// Token: 0x0200002C RID: 44
	public static class NameManager : Object
	{
		// Token: 0x060001FC RID: 508 RVA: 0x0000E230 File Offset: 0x0000C430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964123, XrefRangeEnd = 964139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NameTable GetKnownNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameManager.NativeMethodInfoPtr_GetKnownNames_Private_Static_NameTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameTable>(intPtr3) : null;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000E278 File Offset: 0x0000C478
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 964152, RefRangeEnd = 964171, XrefRangeStart = 964139, XrefRangeEnd = 964152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Name Add(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameManager.NativeMethodInfoPtr_Add_Internal_Static_Name_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000E2D8 File Offset: 0x0000C4D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 964186, RefRangeEnd = 964188, XrefRangeStart = 964171, XrefRangeEnd = 964186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Name Add(string key, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameManager.NativeMethodInfoPtr_Add_Internal_Static_Name_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000E34C File Offset: 0x0000C54C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 964192, RefRangeEnd = 964203, XrefRangeStart = 964188, XrefRangeEnd = 964192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Name GetPredefinedName(PredefinedName id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameManager.NativeMethodInfoPtr_GetPredefinedName_Internal_Static_Name_PredefinedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		// Note: this type is marked as 'beforefieldinit'.
		static NameManager()
		{
			Il2CppClassPointerStore<NameManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Syntax", "NameManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameManager>.NativeClassPtr);
			NameManager.NativeFieldInfoPtr_s_predefinedNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameManager>.NativeClassPtr, "s_predefinedNames");
			NameManager.NativeFieldInfoPtr_s_names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameManager>.NativeClassPtr, "s_names");
			NameManager.NativeMethodInfoPtr_GetKnownNames_Private_Static_NameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameManager>.NativeClassPtr, 100663603);
			NameManager.NativeMethodInfoPtr_Add_Internal_Static_Name_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameManager>.NativeClassPtr, 100663604);
			NameManager.NativeMethodInfoPtr_Add_Internal_Static_Name_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameManager>.NativeClassPtr, 100663605);
			NameManager.NativeMethodInfoPtr_GetPredefinedName_Internal_Static_Name_PredefinedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameManager>.NativeClassPtr, 100663606);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000020F4 File Offset: 0x000002F4
		public NameManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000E450 File Offset: 0x0000C650
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000E47B File Offset: 0x0000C67B
		public unsafe static Il2CppReferenceArray<Name> s_predefinedNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NameManager.NativeFieldInfoPtr_s_predefinedNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Name>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NameManager.NativeFieldInfoPtr_s_predefinedNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000E490 File Offset: 0x0000C690
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000E4BB File Offset: 0x0000C6BB
		public unsafe static NameTable s_names
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NameManager.NativeFieldInfoPtr_s_names, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameTable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NameManager.NativeFieldInfoPtr_s_names, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_s_predefinedNames;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_s_names;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_GetKnownNames_Private_Static_NameTable_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Static_Name_String_0;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Static_Name_String_Int32_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefinedName_Internal_Static_Name_PredefinedName_0;
	}
}
