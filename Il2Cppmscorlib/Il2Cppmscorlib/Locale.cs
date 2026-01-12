using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x0200002C RID: 44
public sealed class Locale : Object
{
	// Token: 0x06000093 RID: 147 RVA: 0x00005F24 File Offset: 0x00004124
	[CallerCount(941)]
	[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetText(string msg)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Locale.NativeMethodInfoPtr_GetText_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00005F78 File Offset: 0x00004178
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 1100623, RefRangeEnd = 1100627, XrefRangeStart = 1100623, XrefRangeEnd = 1100627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetText(string fmt, Il2CppReferenceArray<Object> args = null)
	{
		if (args == null)
		{
			args = new Il2CppReferenceArray<Object>(0L);
		}
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(fmt);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Locale.NativeMethodInfoPtr_GetText_Public_Static_String_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00005FF8 File Offset: 0x000041F8
	public static string GetText(string fmt, params Object[] args)
	{
		return Locale.GetText(fmt, new Il2CppReferenceArray<Object>(args));
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0000600C File Offset: 0x0000420C
	// Note: this type is marked as 'beforefieldinit'.
	static Locale()
	{
		Il2CppClassPointerStore<Locale>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "", "Locale");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Locale>.NativeClassPtr);
		Locale.NativeMethodInfoPtr_GetText_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Locale>.NativeClassPtr, 100663378);
		Locale.NativeMethodInfoPtr_GetText_Public_Static_String_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Locale>.NativeClassPtr, 100663379);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0000215C File Offset: 0x0000035C
	public Locale(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040001AF RID: 431
	private static readonly IntPtr NativeMethodInfoPtr_GetText_Public_Static_String_String_0;

	// Token: 0x040001B0 RID: 432
	private static readonly IntPtr NativeMethodInfoPtr_GetText_Public_Static_String_String_Il2CppReferenceArray_1_Object_0;
}
