using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace Namotion.Reflection
{
	// Token: 0x02000033 RID: 51
	public static class StringBuilderExtensions : Object
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00009A00 File Offset: 0x00007C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144746, XrefRangeEnd = 1144758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder Append(this StringBuilder stringBuilder, string value1, string value2, string value3 = null, string value4 = null, string value5 = null, string value6 = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value3);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value4);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value5);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value6);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilderExtensions.NativeMethodInfoPtr_Append_Public_Static_StringBuilder_StringBuilder_String_String_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00009AF0 File Offset: 0x00007CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144758, XrefRangeEnd = 1144760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendStringToStringBuilder(StringBuilder stringBuilder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilderExtensions.NativeMethodInfoPtr_AppendStringToStringBuilder_Private_Static_Void_StringBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00009B54 File Offset: 0x00007D54
		// Note: this type is marked as 'beforefieldinit'.
		static StringBuilderExtensions()
		{
			Il2CppClassPointerStore<StringBuilderExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "StringBuilderExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringBuilderExtensions>.NativeClassPtr);
			StringBuilderExtensions.NativeMethodInfoPtr_Append_Public_Static_StringBuilder_StringBuilder_String_String_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilderExtensions>.NativeClassPtr, 100663467);
			StringBuilderExtensions.NativeMethodInfoPtr_AppendStringToStringBuilder_Private_Static_Void_StringBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilderExtensions>.NativeClassPtr, 100663468);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002BBC File Offset: 0x00000DBC
		public StringBuilderExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_Static_StringBuilder_StringBuilder_String_String_String_String_String_String_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_AppendStringToStringBuilder_Private_Static_Void_StringBuilder_String_0;
	}
}
