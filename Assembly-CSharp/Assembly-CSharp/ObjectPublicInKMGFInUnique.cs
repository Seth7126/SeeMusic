using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x020003A9 RID: 937
[ObfuscatedName("NFMGEPNBALB")]
public class ObjectPublicInKMGFInUnique : Object
{
	// Token: 0x0600A696 RID: 42646 RVA: 0x003711D8 File Offset: 0x0036F3D8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 393521, RefRangeEnd = 393524, XrefRangeStart = 393520, XrefRangeEnd = 393521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_Int32_Int32_PDM_0(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A697 RID: 42647 RVA: 0x00371244 File Offset: 0x0036F444
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A698 RID: 42648 RVA: 0x00371294 File Offset: 0x0036F494
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393524, XrefRangeEnd = 393526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_0(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A699 RID: 42649 RVA: 0x00371300 File Offset: 0x0036F500
	[CallerCount(337)]
	[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInKMGFInUnique(int param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A69A RID: 42650 RVA: 0x00371360 File Offset: 0x0036F560
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393526, XrefRangeEnd = 393531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_1(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A69B RID: 42651 RVA: 0x003713CC File Offset: 0x0036F5CC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393544, RefRangeEnd = 393546, XrefRangeStart = 393531, XrefRangeEnd = 393544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_0(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A69C RID: 42652 RVA: 0x00371414 File Offset: 0x0036F614
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 393559, RefRangeEnd = 393563, XrefRangeStart = 393546, XrefRangeEnd = 393559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_1(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A69D RID: 42653 RVA: 0x0037145C File Offset: 0x0036F65C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393563, XrefRangeEnd = 393565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_0(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A69E RID: 42654 RVA: 0x003714DC File Offset: 0x0036F6DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393565, XrefRangeEnd = 393570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_1(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A69F RID: 42655 RVA: 0x0037155C File Offset: 0x0036F75C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 393570, RefRangeEnd = 393575, XrefRangeStart = 393570, XrefRangeEnd = 393570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_2(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6A0 RID: 42656 RVA: 0x003715A4 File Offset: 0x0036F7A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393575, XrefRangeEnd = 393577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_2(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6A1 RID: 42657 RVA: 0x00371624 File Offset: 0x0036F824
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393577, XrefRangeEnd = 393578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_Int32_Int32_PDM_1(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6A2 RID: 42658 RVA: 0x00371690 File Offset: 0x0036F890
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393578, XrefRangeEnd = 393580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_3(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6A3 RID: 42659 RVA: 0x00371710 File Offset: 0x0036F910
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 393593, RefRangeEnd = 393598, XrefRangeStart = 393580, XrefRangeEnd = 393593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_3(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6A4 RID: 42660 RVA: 0x00371758 File Offset: 0x0036F958
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393598, XrefRangeEnd = 393600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_2(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6A5 RID: 42661 RVA: 0x003717C4 File Offset: 0x0036F9C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393600, XrefRangeEnd = 393605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_4(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6A6 RID: 42662 RVA: 0x00371844 File Offset: 0x0036FA44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393605, XrefRangeEnd = 393610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_3(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6A7 RID: 42663 RVA: 0x003718B0 File Offset: 0x0036FAB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393610, XrefRangeEnd = 393612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_5(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6A8 RID: 42664 RVA: 0x00371930 File Offset: 0x0036FB30
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 393625, RefRangeEnd = 393626, XrefRangeStart = 393612, XrefRangeEnd = 393625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_4(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6A9 RID: 42665 RVA: 0x00371978 File Offset: 0x0036FB78
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393626, RefRangeEnd = 393628, XrefRangeStart = 393626, XrefRangeEnd = 393626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_5(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6AA RID: 42666 RVA: 0x003719C0 File Offset: 0x0036FBC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393628, XrefRangeEnd = 393630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_4(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6AB RID: 42667 RVA: 0x00371A2C File Offset: 0x0036FC2C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393630, XrefRangeEnd = 393632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_5(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6AC RID: 42668 RVA: 0x00371A98 File Offset: 0x0036FC98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393632, XrefRangeEnd = 393637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_6(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_6, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6AD RID: 42669 RVA: 0x00371B04 File Offset: 0x0036FD04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393637, XrefRangeEnd = 393642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_6(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_6, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6AE RID: 42670 RVA: 0x00371B84 File Offset: 0x0036FD84
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393642, XrefRangeEnd = 393644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_7(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_7, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6AF RID: 42671 RVA: 0x00371BF0 File Offset: 0x0036FDF0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 393657, RefRangeEnd = 393660, XrefRangeStart = 393644, XrefRangeEnd = 393657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_6(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6B0 RID: 42672 RVA: 0x00371C38 File Offset: 0x0036FE38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393660, XrefRangeEnd = 393665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_7(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_7, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6B1 RID: 42673 RVA: 0x00371CB8 File Offset: 0x0036FEB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393665, XrefRangeEnd = 393667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_8(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_8, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6B2 RID: 42674 RVA: 0x00371D24 File Offset: 0x0036FF24
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 393668, RefRangeEnd = 393674, XrefRangeStart = 393667, XrefRangeEnd = 393668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_Int32_Int32_PDM_2(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6B3 RID: 42675 RVA: 0x00371D90 File Offset: 0x0036FF90
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A6B4 RID: 42676 RVA: 0x00371DE0 File Offset: 0x0036FFE0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393674, XrefRangeEnd = 393676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_8(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_8, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6B5 RID: 42677 RVA: 0x00371E60 File Offset: 0x00370060
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x170020A1 RID: 8353
	// (get) Token: 0x0600A6B6 RID: 42678 RVA: 0x00371EB0 File Offset: 0x003700B0
	public unsafe int prop_Int32_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A6B7 RID: 42679 RVA: 0x00371F00 File Offset: 0x00370100
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393676, XrefRangeEnd = 393678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_9(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_9, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6B8 RID: 42680 RVA: 0x00371F80 File Offset: 0x00370180
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393678, XrefRangeEnd = 393680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_10(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_10, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6B9 RID: 42681 RVA: 0x00372000 File Offset: 0x00370200
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393680, XrefRangeEnd = 393685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_9(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_9, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6BA RID: 42682 RVA: 0x0037206C File Offset: 0x0037026C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393685, RefRangeEnd = 393687, XrefRangeStart = 393685, XrefRangeEnd = 393685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_PDM_7(int param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6BB RID: 42683 RVA: 0x003720B4 File Offset: 0x003702B4
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A6BC RID: 42684 RVA: 0x00372104 File Offset: 0x00370304
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393687, XrefRangeEnd = 393692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_10(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_10, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6BD RID: 42685 RVA: 0x00372170 File Offset: 0x00370370
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A6BE RID: 42686 RVA: 0x003721C0 File Offset: 0x003703C0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 393693, RefRangeEnd = 393696, XrefRangeStart = 393692, XrefRangeEnd = 393693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_Int32_Int32_PDM_3(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6BF RID: 42687 RVA: 0x0037222C File Offset: 0x0037042C
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A6C0 RID: 42688 RVA: 0x0037227C File Offset: 0x0037047C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393696, XrefRangeEnd = 393698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_11(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_11, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6C1 RID: 42689 RVA: 0x003722E8 File Offset: 0x003704E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393698, XrefRangeEnd = 393703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_11(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_11, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6C2 RID: 42690 RVA: 0x00372368 File Offset: 0x00370568
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393703, XrefRangeEnd = 393705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_12(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_12, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6C3 RID: 42691 RVA: 0x003723D4 File Offset: 0x003705D4
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A6C4 RID: 42692 RVA: 0x00372424 File Offset: 0x00370624
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393705, XrefRangeEnd = 393707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_12(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_12, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6C5 RID: 42693 RVA: 0x003724A4 File Offset: 0x003706A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393707, XrefRangeEnd = 393708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInKMGFInUnique(int param_1, int param_2, int param_3)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6C6 RID: 42694 RVA: 0x00372528 File Offset: 0x00370728
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393708, XrefRangeEnd = 393710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_13(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_13, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6C7 RID: 42695 RVA: 0x003725A8 File Offset: 0x003707A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393710, XrefRangeEnd = 393715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_14(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_14, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6C8 RID: 42696 RVA: 0x00372628 File Offset: 0x00370828
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 393724, RefRangeEnd = 393727, XrefRangeStart = 393715, XrefRangeEnd = 393724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Int32_Int32_Int32_PDM_4(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6C9 RID: 42697 RVA: 0x00372694 File Offset: 0x00370894
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393727, XrefRangeEnd = 393729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_15(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_15, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6CA RID: 42698 RVA: 0x00372714 File Offset: 0x00370914
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393729, XrefRangeEnd = 393734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_16(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_16, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6CB RID: 42699 RVA: 0x00372794 File Offset: 0x00370994
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393734, XrefRangeEnd = 393739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_17(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_17, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6CC RID: 42700 RVA: 0x00372814 File Offset: 0x00370A14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393739, XrefRangeEnd = 393741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_13(int param_0, int param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_13, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6CD RID: 42701 RVA: 0x00372880 File Offset: 0x00370A80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393741, XrefRangeEnd = 393743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_18(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_18, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6CE RID: 42702 RVA: 0x00372900 File Offset: 0x00370B00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393743, XrefRangeEnd = 393745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicInKMGFInUnique Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_19(int param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_19, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInKMGFInUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6CF RID: 42703 RVA: 0x00372980 File Offset: 0x00370B80
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicInKMGFInUnique()
	{
		Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NFMGEPNBALB");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr);
		ObjectPublicInKMGFInUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, "KMJDCNAEJOD");
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689433);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689434);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689435);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689436);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689437);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689438);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689439);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689440);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689441);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689442);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689443);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689444);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689445);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689446);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689447);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689448);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689449);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689450);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689451);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689452);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689453);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689454);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689455);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689456);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689457);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689458);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689459);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689460);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689461);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689462);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689463);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689464);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689465);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689466);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689467);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689468);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689469);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689470);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689471);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689472);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689473);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689474);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689475);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689476);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689477);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689478);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689479);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689480);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689481);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689482);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689483);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689484);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689485);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689486);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689487);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689488);
		ObjectPublicInKMGFInUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicInKMGFInUnique>.NativeClassPtr, 100689489);
	}

	// Token: 0x0600A6D0 RID: 42704 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicInKMGFInUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170020A0 RID: 8352
	// (get) Token: 0x0600A6D1 RID: 42705 RVA: 0x00372E38 File Offset: 0x00371038
	// (set) Token: 0x0600A6D2 RID: 42706 RVA: 0x00372E60 File Offset: 0x00371060
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicInKMGFInUnique.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicInKMGFInUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x04008691 RID: 34449
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x04008692 RID: 34450
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_0;

	// Token: 0x04008693 RID: 34451
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

	// Token: 0x04008694 RID: 34452
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_0;

	// Token: 0x04008695 RID: 34453
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	// Token: 0x04008696 RID: 34454
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_1;

	// Token: 0x04008697 RID: 34455
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_0;

	// Token: 0x04008698 RID: 34456
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_1;

	// Token: 0x04008699 RID: 34457
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_0;

	// Token: 0x0400869A RID: 34458
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_1;

	// Token: 0x0400869B RID: 34459
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_2;

	// Token: 0x0400869C RID: 34460
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_2;

	// Token: 0x0400869D RID: 34461
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_1;

	// Token: 0x0400869E RID: 34462
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_3;

	// Token: 0x0400869F RID: 34463
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_3;

	// Token: 0x040086A0 RID: 34464
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_2;

	// Token: 0x040086A1 RID: 34465
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_4;

	// Token: 0x040086A2 RID: 34466
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_3;

	// Token: 0x040086A3 RID: 34467
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_5;

	// Token: 0x040086A4 RID: 34468
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_4;

	// Token: 0x040086A5 RID: 34469
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_5;

	// Token: 0x040086A6 RID: 34470
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_4;

	// Token: 0x040086A7 RID: 34471
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_5;

	// Token: 0x040086A8 RID: 34472
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_6;

	// Token: 0x040086A9 RID: 34473
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_6;

	// Token: 0x040086AA RID: 34474
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_7;

	// Token: 0x040086AB RID: 34475
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_6;

	// Token: 0x040086AC RID: 34476
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_7;

	// Token: 0x040086AD RID: 34477
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_8;

	// Token: 0x040086AE RID: 34478
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_2;

	// Token: 0x040086AF RID: 34479
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_1;

	// Token: 0x040086B0 RID: 34480
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_8;

	// Token: 0x040086B1 RID: 34481
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_2;

	// Token: 0x040086B2 RID: 34482
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_Int32_0;

	// Token: 0x040086B3 RID: 34483
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_9;

	// Token: 0x040086B4 RID: 34484
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_10;

	// Token: 0x040086B5 RID: 34485
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_9;

	// Token: 0x040086B6 RID: 34486
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_PDM_7;

	// Token: 0x040086B7 RID: 34487
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_3;

	// Token: 0x040086B8 RID: 34488
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_10;

	// Token: 0x040086B9 RID: 34489
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_4;

	// Token: 0x040086BA RID: 34490
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_3;

	// Token: 0x040086BB RID: 34491
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_5;

	// Token: 0x040086BC RID: 34492
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_11;

	// Token: 0x040086BD RID: 34493
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_11;

	// Token: 0x040086BE RID: 34494
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_12;

	// Token: 0x040086BF RID: 34495
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_6;

	// Token: 0x040086C0 RID: 34496
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_12;

	// Token: 0x040086C1 RID: 34497
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

	// Token: 0x040086C2 RID: 34498
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_13;

	// Token: 0x040086C3 RID: 34499
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_14;

	// Token: 0x040086C4 RID: 34500
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Int32_Int32_Int32_PDM_4;

	// Token: 0x040086C5 RID: 34501
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_15;

	// Token: 0x040086C6 RID: 34502
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_16;

	// Token: 0x040086C7 RID: 34503
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_17;

	// Token: 0x040086C8 RID: 34504
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_PDM_13;

	// Token: 0x040086C9 RID: 34505
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_18;

	// Token: 0x040086CA RID: 34506
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicInKMGFInUnique_Int32_Int32_Int32_PDM_19;
}
