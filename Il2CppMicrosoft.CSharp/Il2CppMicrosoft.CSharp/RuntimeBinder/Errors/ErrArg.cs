using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000E0 RID: 224
	public class ErrArg : Object
	{
		// Token: 0x06000AED RID: 2797 RVA: 0x00040DB4 File Offset: 0x0003EFB4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00040E00 File Offset: 0x0003F000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975966, XrefRangeEnd = 975967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(int n)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00040E60 File Offset: 0x0003F060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975967, XrefRangeEnd = 975969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(Name name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00040EC4 File Offset: 0x0003F0C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975969, XrefRangeEnd = 975971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(string psz)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(psz);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00040F28 File Offset: 0x0003F128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975971, XrefRangeEnd = 975973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(CType pType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00040F8C File Offset: 0x0003F18C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 975975, RefRangeEnd = 975977, XrefRangeStart = 975973, XrefRangeEnd = 975975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(CType pType, ErrArgFlags eaf)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eaf;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_CType_ErrArgFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00041004 File Offset: 0x0003F204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975977, XrefRangeEnd = 975979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(Symbol pSym)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00041068 File Offset: 0x0003F268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975979, XrefRangeEnd = 975981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(Symbol pSym, ErrArgFlags eaf)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eaf;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Private_Void_Symbol_ErrArgFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000410E0 File Offset: 0x0003F2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975981, XrefRangeEnd = 975990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(SymWithType swt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_SymWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00041144 File Offset: 0x0003F344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975990, XrefRangeEnd = 976000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArg(MethPropWithInst mpwi)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArg>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000411A8 File Offset: 0x0003F3A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976004, RefRangeEnd = 976005, XrefRangeStart = 976000, XrefRangeEnd = 976004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator ErrArg(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00041204 File Offset: 0x0003F404
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 976010, RefRangeEnd = 976022, XrefRangeStart = 976005, XrefRangeEnd = 976010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ErrArg(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00041264 File Offset: 0x0003F464
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 976027, RefRangeEnd = 976031, XrefRangeStart = 976022, XrefRangeEnd = 976027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator ErrArg(string psz)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(psz);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x000412C4 File Offset: 0x0003F4C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 976036, RefRangeEnd = 976039, XrefRangeStart = 976031, XrefRangeEnd = 976036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ErrArg(Name name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Name_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00041324 File Offset: 0x0003F524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976044, RefRangeEnd = 976045, XrefRangeStart = 976039, XrefRangeEnd = 976044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ErrArg(Symbol pSym)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Symbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00041384 File Offset: 0x0003F584
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 976056, RefRangeEnd = 976064, XrefRangeStart = 976045, XrefRangeEnd = 976056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ErrArg(SymWithType swt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_SymWithType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x000413E4 File Offset: 0x0003F5E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 976076, RefRangeEnd = 976079, XrefRangeStart = 976064, XrefRangeEnd = 976076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ErrArg(MethPropWithInst mpwi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_MethPropWithInst_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrArg>(intPtr3) : null;
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00041444 File Offset: 0x0003F644
		// Note: this type is marked as 'beforefieldinit'.
		static ErrArg()
		{
			Il2CppClassPointerStore<ErrArg>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrArg");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrArg>.NativeClassPtr);
			ErrArg.NativeFieldInfoPtr_eak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "eak");
			ErrArg.NativeFieldInfoPtr_eaf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "eaf");
			ErrArg.NativeFieldInfoPtr_n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "n");
			ErrArg.NativeFieldInfoPtr_sk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "sk");
			ErrArg.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "name");
			ErrArg.NativeFieldInfoPtr_sym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "sym");
			ErrArg.NativeFieldInfoPtr_psz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "psz");
			ErrArg.NativeFieldInfoPtr_pType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "pType");
			ErrArg.NativeFieldInfoPtr_mpwiMemo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "mpwiMemo");
			ErrArg.NativeFieldInfoPtr_swtMemo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, "swtMemo");
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664846);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664847);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664848);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664849);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664850);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_CType_ErrArgFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664851);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664852);
			ErrArg.NativeMethodInfoPtr__ctor_Private_Void_Symbol_ErrArgFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664853);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664854);
			ErrArg.NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664855);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664856);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664857);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664858);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664859);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664860);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664861);
			ErrArg.NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArg>.NativeClassPtr, 100664862);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x000020F4 File Offset: 0x000002F4
		public ErrArg(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00041690 File Offset: 0x0003F890
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x000416B8 File Offset: 0x0003F8B8
		public unsafe ErrArgKind eak
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_eak);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_eak)) = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x000416DC File Offset: 0x0003F8DC
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00041704 File Offset: 0x0003F904
		public unsafe ErrArgFlags eaf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_eaf);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_eaf)) = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00041728 File Offset: 0x0003F928
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00041750 File Offset: 0x0003F950
		public unsafe int n
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_n);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_n)) = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00041774 File Offset: 0x0003F974
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x0004179C File Offset: 0x0003F99C
		public unsafe EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique sk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_sk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_sk)) = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x000417C0 File Offset: 0x0003F9C0
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x000417F4 File Offset: 0x0003F9F4
		public unsafe Name name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x0004181C File Offset: 0x0003FA1C
		// (set) Token: 0x06000B0B RID: 2827 RVA: 0x00041850 File Offset: 0x0003FA50
		public unsafe Symbol sym
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_sym);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_sym), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00041878 File Offset: 0x0003FA78
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x000418A1 File Offset: 0x0003FAA1
		public unsafe string psz
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_psz);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_psz), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x000418C8 File Offset: 0x0003FAC8
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x000418FC File Offset: 0x0003FAFC
		public unsafe CType pType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_pType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_pType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00041924 File Offset: 0x0003FB24
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00041958 File Offset: 0x0003FB58
		public unsafe MethPropWithInstMemo mpwiMemo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_mpwiMemo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInstMemo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_mpwiMemo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00041980 File Offset: 0x0003FB80
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000419B4 File Offset: 0x0003FBB4
		public unsafe SymWithTypeMemo swtMemo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_swtMemo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithTypeMemo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrArg.NativeFieldInfoPtr_swtMemo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B57 RID: 2903
		private static readonly IntPtr NativeFieldInfoPtr_eak;

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeFieldInfoPtr_eaf;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeFieldInfoPtr_n;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeFieldInfoPtr_sk;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeFieldInfoPtr_sym;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeFieldInfoPtr_psz;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeFieldInfoPtr_pType;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeFieldInfoPtr_mpwiMemo;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeFieldInfoPtr_swtMemo;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Name_0;

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_0;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_ErrArgFlags_0;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Symbol_0;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Symbol_ErrArgFlags_0;

		// Token: 0x04000B69 RID: 2921
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SymWithType_0;

		// Token: 0x04000B6A RID: 2922
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_0;

		// Token: 0x04000B6B RID: 2923
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Int32_0;

		// Token: 0x04000B6C RID: 2924
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_CType_0;

		// Token: 0x04000B6D RID: 2925
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_String_0;

		// Token: 0x04000B6E RID: 2926
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Name_0;

		// Token: 0x04000B6F RID: 2927
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_Symbol_0;

		// Token: 0x04000B70 RID: 2928
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_SymWithType_0;

		// Token: 0x04000B71 RID: 2929
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ErrArg_MethPropWithInst_0;
	}
}
